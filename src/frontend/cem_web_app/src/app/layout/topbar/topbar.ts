import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { WorkspaceShell } from '@core/services/workspace-shell.service';

@Component({
  selector: 'app-topbar',
  imports: [MatIconModule],
  templateUrl: './topbar.html',
  styleUrl: './topbar.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Topbar {
  readonly shell = inject(WorkspaceShell);

  onSearch(event: Event): void {
    this.shell.searchQuery.set((event.target as HTMLInputElement).value);
  }

  clearSearch(): void {
    this.shell.searchQuery.set('');
  }
}
