import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  effect,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { ApiError, toApiError } from '@core/http/api-error';
import { ConfirmService } from '@core/services/confirm.service';
import { ToastService } from '@core/services/toast.service';
import { WorkspaceShell } from '@core/services/workspace-shell.service';
import { CompaniesApi, Company, CompanyPayload } from './services/companies.api';

type SortColumn = 'name' | 'country';
type CompanyField = 'name' | 'country' | 'description';
type CompanyForm = { name: string; country: string; description: string };
type CompanyErrors = Partial<Record<CompanyField, string>>;

const EMPTY_FORM: CompanyForm = { name: '', country: '', description: '' };
const COMPANY_FIELDS: CompanyField[] = ['name', 'country', 'description'];
const collator = new Intl.Collator(undefined, { numeric: true, sensitivity: 'base' });

function validate(form: CompanyForm): CompanyErrors {
  const errors: CompanyErrors = {};
  const name = form.name.trim();
  if (!name) {
    errors.name = 'Company name is required.';
  } else if (name.length > 255) {
    errors.name = 'Use at most 255 characters.';
  }
  if (form.country.trim().length > 150) {
    errors.country = 'Use at most 150 characters.';
  }
  return errors;
}

function serverErrors(error: ApiError): CompanyErrors {
  const errors: CompanyErrors = {};
  for (const field of COMPANY_FIELDS) {
    const message = error.fieldError(field);
    if (message) {
      errors[field] = message;
    }
  }
  return errors;
}

function toPayload(form: CompanyForm): CompanyPayload {
  const name = form.name.trim();
  const country = form.country.trim();
  const description = form.description.trim();
  return {
    name,
    country: country || null,
    description: description || null,
  };
}

function filterCompanies(
  companies: Company[],
  query: string,
  column: SortColumn,
  ascending: boolean,
): Company[] {
  const text = query.trim().toLowerCase();
  const matches = companies.filter(
    (company) =>
      !text ||
      company.name.toLowerCase().includes(text) ||
      (company.country ?? '').toLowerCase().includes(text) ||
      (company.description ?? '').toLowerCase().includes(text),
  );

  return [...matches].sort((a, b) => {
    const result =
      column === 'name'
        ? collator.compare(a.name, b.name)
        : collator.compare(a.country ?? '', b.country ?? '');
    return ascending ? result : -result;
  });
}

@Component({
  selector: 'app-companies-page',
  imports: [MatIconModule],
  templateUrl: './companies.page.html',
  styleUrl: './companies.page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CompaniesPage {
  private readonly api = inject(CompaniesApi);
  private readonly toast = inject(ToastService);
  private readonly confirm = inject(ConfirmService);
  readonly shell = inject(WorkspaceShell);

  readonly companies = signal<Company[]>([]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly loadError = signal<string | null>(null);

  readonly formOpen = signal(false);
  readonly editingId = signal<number | null>(null);
  readonly sortColumn = signal<SortColumn>('name');
  readonly sortAsc = signal(true);
  readonly form = signal<CompanyForm>(EMPTY_FORM);
  readonly errors = signal<CompanyErrors>({});

  private readonly companyDialog = viewChild<ElementRef<HTMLDialogElement>>('companyDialog');

  readonly filteredCompanies = computed(() =>
    filterCompanies(this.companies(), this.shell.searchQuery(), this.sortColumn(), this.sortAsc()),
  );

  constructor() {
    this.shell.searchQuery.set('');

    effect(() => {
      const count = this.filteredCompanies().length;
      this.shell.configureHeader(
        {
          section: 'Workspace',
          title: 'Companies',
          countText: `${count} ${count === 1 ? 'entity' : 'entities'}`,
          searchPlaceholder: 'Search company, country, or description...',
          showSearch: true,
          primaryButtonLabel: 'New Company',
        },
        {
          onPrimary: () => this.openCreate(),
        },
      );
    });

    effect(() => {
      const dialog = this.companyDialog()?.nativeElement;
      if (!dialog) {
        return;
      }
      if (this.formOpen() && !dialog.open) {
        dialog.showModal();
      } else if (!this.formOpen() && dialog.open) {
        dialog.close();
      }
    });

    void this.load();
  }

  async load(): Promise<void> {
    this.loading.set(true);
    this.loadError.set(null);

    try {
      this.companies.set(await this.api.list());
    } catch (error) {
      this.loadError.set(toApiError(error).message);
    } finally {
      this.loading.set(false);
    }
  }

  toggleSort(column: SortColumn): void {
    if (this.sortColumn() === column) {
      this.sortAsc.update((value) => !value);
    } else {
      this.sortColumn.set(column);
      this.sortAsc.set(true);
    }
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form.set(EMPTY_FORM);
    this.errors.set({});
    this.formOpen.set(true);
  }

  openEdit(company: Company): void {
    this.editingId.set(company.id);
    this.form.set({
      name: company.name,
      country: company.country ?? '',
      description: company.description ?? '',
    });
    this.errors.set({});
    this.formOpen.set(true);
  }

  closeForm(): void {
    this.formOpen.set(false);
    this.editingId.set(null);
  }

  setField(field: CompanyField, event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.form.update((form) => ({ ...form, [field]: value }));
    if (this.errors()[field]) {
      this.errors.update((errors) => ({ ...errors, [field]: undefined }));
    }
  }

  async save(event: Event): Promise<void> {
    event.preventDefault();
    const form = this.form();
    const errors = validate(form);
    if (Object.keys(errors).length > 0) {
      this.errors.set(errors);
      return;
    }

    const payload = toPayload(form);
    const id = this.editingId();
    this.saving.set(true);

    try {
      if (id === null) {
        await this.api.create(payload);
        this.toast.success(`Added ${payload.name}.`);
      } else {
        await this.api.update(id, payload);
        this.toast.success(`Updated ${payload.name}.`);
      }
      this.closeForm();
      await this.load();
    } catch (error) {
      const apiError = toApiError(error);
      this.errors.set(serverErrors(apiError));
      this.toast.error(apiError.message);
    } finally {
      this.saving.set(false);
    }
  }

  async removeCompany(company: Company): Promise<void> {
    const confirmed = await this.confirm.confirm({
      title: 'Delete company',
      message: `Delete "${company.name}"? This action cannot be undone.`,
      confirmLabel: 'Delete',
      cancelLabel: 'Cancel',
    });

    if (!confirmed) {
      return;
    }

    this.saving.set(true);

    try {
      await this.api.remove(company.id);
      this.toast.success(`Deleted ${company.name}.`);
      await this.load();
    } catch (error) {
      const apiError = toApiError(error);
      this.toast.error(apiError.message);
    } finally {
      this.saving.set(false);
    }
  }
}
