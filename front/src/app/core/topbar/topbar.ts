import { Component } from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideHospital, lucideSearch, lucideUserPlus } from '@ng-icons/lucide';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { RouterLink } from '@angular/router';
import { HlmInputGroupImports } from '@spartan-ng/helm/input-group';
import { HlmSidebarTrigger } from '@spartan-ng/helm/sidebar';

@Component({
  selector: 'revomed-topbar',
  imports: [RouterLink, NgIcon, HlmButtonImports, HlmInputGroupImports, HlmSidebarTrigger],
  providers: [
    provideIcons({
      lucideHospital,
      lucideSearch,
      lucideUserPlus,
    }),
  ],
  templateUrl: './topbar.html',
})
export class Topbar {}
