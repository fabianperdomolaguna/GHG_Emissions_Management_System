import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { WorkspaceShell } from '@core/services/workspace-shell.service';

interface NavItem {
  label: string;
  route: string | null;
  icon: string;
}

const WORKSPACE_NAV: NavItem[] = [
  { label: 'Companies', route: '/companies', icon: 'domain' },
  { label: 'Locations', route: null, icon: 'location_on' },
  { label: 'Sources', route: null, icon: 'factory' },
  { label: 'Activity Levels', route: null, icon: 'analytics' },
  { label: 'Emissions', route: null, icon: 'eco' },
];

const TOOLS_NAV: NavItem[] = [
  { label: 'Analysis', route: null, icon: 'monitoring' },
  { label: 'Reports', route: null, icon: 'description' },
];

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, MatIconModule],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Sidebar {
  readonly shell = inject(WorkspaceShell);
  readonly workspaceNav = WORKSPACE_NAV;
  readonly toolsNav = TOOLS_NAV;

  onBrandClick(): void {
    if (this.shell.sidebarCollapsed()) {
      this.shell.toggleSidebar();
    }
    this.shell.closeMobileSidebar();
  }
}
