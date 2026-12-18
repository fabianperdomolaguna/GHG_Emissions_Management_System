import { Injectable, signal } from '@angular/core';

export interface HeaderConfig {
  section: string;
  title: string;
  countText: string;
  searchPlaceholder: string;
  showSearch: boolean;
  primaryButtonLabel: string | null;
}

export interface HeaderActions {
  onPrimary?: () => void;
}

@Injectable({ providedIn: 'root' })
export class WorkspaceShell {
  readonly sidebarCollapsed = signal(false);
  readonly mobileSidebarOpen = signal(false);
  readonly searchQuery = signal('');

  readonly headerConfig = signal<HeaderConfig>({
    section: '',
    title: '',
    countText: '',
    searchPlaceholder: '',
    showSearch: false,
    primaryButtonLabel: null,
  });

  private actions: HeaderActions = {};

  configureHeader(config: HeaderConfig, actions: HeaderActions = {}): void {
    this.headerConfig.set(config);
    this.actions = actions;
  }

  triggerPrimaryAction(): void {
    this.actions.onPrimary?.();
  }

  toggleSidebar(): void {
    this.sidebarCollapsed.update((value) => !value);
  }

  toggleMobileSidebar(): void {
    this.mobileSidebarOpen.update((value) => !value);
  }

  closeMobileSidebar(): void {
    this.mobileSidebarOpen.set(false);
  }
}
