import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  effect,
  inject,
  viewChild,
} from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { ConfirmService } from '@core/services/confirm.service';

@Component({
  selector: 'app-confirm-dialog',
  imports: [MatIconModule],
  templateUrl: './confirm-dialog.html',
  styleUrl: './confirm-dialog.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ConfirmDialog {
  readonly confirm = inject(ConfirmService);

  private readonly dialog = viewChild<ElementRef<HTMLDialogElement>>('confirmDialog');

  constructor() {
    effect(() => {
      const dialog = this.dialog()?.nativeElement;
      if (!dialog) {
        return;
      }
      if (this.confirm.request() && !dialog.open) {
        dialog.showModal();
      } else if (!this.confirm.request() && dialog.open) {
        dialog.close();
      }
    });
  }

  onClose(): void {
    if (this.confirm.request()) {
      this.confirm.respond(false);
    }
  }
}
