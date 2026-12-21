import { Component } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideBell,
  lucideCalendarDays,
  lucideFolderSymlink,
  lucideLayoutDashboard,
  lucideSettings,
  lucideUsers,
} from '@ng-icons/lucide';
import { HlmBadgeImports } from '@spartan-ng/helm/badge';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmSidebarImports } from '@spartan-ng/helm/sidebar';
import { HlmTableImports } from '@spartan-ng/helm/table';
import { HlmTabsImports } from '@spartan-ng/helm/tabs';
import { Topbar } from '../../core/topbar/topbar';

@Component({
  selector: 'revomed-dashboard',
  imports: [
    NgIcon,
    Topbar,
    HlmBadgeImports,
    HlmButtonImports,
    HlmFieldImports,
    HlmInputImports,
    HlmSidebarImports,
    HlmTableImports,
    HlmTabsImports,
  ],
  providers: [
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
  templateUrl: './dashboard.html',
})
export default class Dashboard {}
