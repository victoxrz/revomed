import { NgTemplateOutlet } from '@angular/common';
import { Component, inject } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideHospital, lucideSearch } from '@ng-icons/lucide';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { HlmInputGroupImports } from '@spartan-ng/helm/input-group';
import { HlmSidebarTrigger } from '@spartan-ng/helm/sidebar';
import { TopbarActionService } from './topbar-action';

@Component({
  selector: 'revomed-topbar',
  imports: [NgTemplateOutlet, NgIcon, TranslocoDirective, HlmInputGroupImports, HlmSidebarTrigger],
  providers: [
    provideTranslocoScope('layout'),
    provideIcons({
      lucideHospital,
      lucideSearch,
    }),
  ],
  templateUrl: './topbar.html',
})
export class Topbar {
  private readonly topbarAction = inject(TopbarActionService);
  protected readonly actionTemplate = this.topbarAction.template;
}
