import { Component, computed } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideBell,
  lucideCalendarDays,
  lucideFolderSymlink,
  lucideLayoutDashboard,
  lucideSettings,
  lucideUsers,
} from '@ng-icons/lucide';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmSidebarImports } from '@spartan-ng/helm/sidebar';
import { Topbar } from '../topbar/topbar';
import { NAV_ITEMS } from './nav-items';

@Component({
  selector: 'revomed-layout',
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    NgIcon,
    TranslocoDirective,
    Topbar,
    HlmButtonImports,
    HlmSidebarImports,
  ],
  providers: [
    provideTranslocoScope('layout'),
    provideIcons({
      lucideBell,
      lucideCalendarDays,
      lucideFolderSymlink,
      lucideLayoutDashboard,
      lucideSettings,
      lucideUsers,
    }),
  ],
  host: { class: 'block w-full flex-1' },
  templateUrl: './layout.html',
})
export default class Layout {
  protected readonly navItems = computed(
    () => NAV_ITEMS.filter((item) => !item.roles || item.roles.includes('Assistant')), // TODO: Replace with actual user role check when auth is implemented
  );
}
