import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideUserPlus } from '@ng-icons/lucide';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { HlmBadgeImports } from '@spartan-ng/helm/badge';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmTableImports } from '@spartan-ng/helm/table';
import { HlmTabsImports } from '@spartan-ng/helm/tabs';
import { TopbarAction } from '../../core/topbar/topbar-action';

@Component({
  selector: 'revomed-dashboard',
  imports: [
    RouterLink,
    NgIcon,
    TranslocoDirective,
    TopbarAction,
    HlmBadgeImports,
    HlmButtonImports,
    HlmFieldImports,
    HlmInputImports,
    HlmTableImports,
    HlmTabsImports,
  ],
  providers: [provideTranslocoScope('layout'), provideIcons({ lucideUserPlus })],
  host: { class: 'flex w-full flex-1 flex-col' },
  templateUrl: './dashboard.html',
})
export default class Dashboard {}
