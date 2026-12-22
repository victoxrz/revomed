import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, linkedSignal, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideBell,
  lucideCalendarDays,
  lucideChevronLeft,
  lucideChevronRight,
  lucideFolderSymlink,
  lucideLayoutDashboard,
  lucideSettings,
  lucideUserPlus,
  lucideUsers,
} from '@ng-icons/lucide';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmSidebarImports } from '@spartan-ng/helm/sidebar';
import { HlmSkeletonImports } from '@spartan-ng/helm/skeleton';
import { HlmTableImports } from '@spartan-ng/helm/table';
import { PatientsService } from '@api';
import { parseApiError } from '@shared/api-error';
import { catchError, tap, throwError } from 'rxjs';
import { HlmNumberedPagination } from '@spartan-ng/helm/pagination';
import { TopbarAction } from '../../../core/topbar/topbar-action';

@Component({
  selector: 'revomed-patient-list',
  imports: [
    RouterLink,
    NgIcon,
    TranslocoDirective,
    TopbarAction,
    HlmButtonImports,
    HlmSidebarImports,
    HlmSkeletonImports,
    HlmTableImports,
    HlmNumberedPagination,
  ],
  providers: [
    provideTranslocoScope({ scope: 'patients/patient-list', alias: 'patientList' }),
    provideIcons({
      lucideBell,
      lucideCalendarDays,
      lucideChevronLeft,
      lucideChevronRight,
      lucideFolderSymlink,
      lucideLayoutDashboard,
      lucideSettings,
      lucideUsers,
      lucideUserPlus,
    }),
  ],
  host: { class: 'flex w-full flex-1 flex-col' },
  templateUrl: './patient-list.html',
})
export default class PatientList {
  private readonly patientsService = inject(PatientsService);

  protected readonly pageSizes = [8, 16, 32];
  protected readonly pageSize = signal(8);

  // Goes back to page 1 whenever the page size changes.
  protected readonly page = linkedSignal({
    source: this.pageSize,
    computation: () => 1,
  });

  private readonly resource = rxResource({
    params: () => ({ page: this.page(), pageSize: this.pageSize() }),
    stream: ({ params: { page, pageSize } }) =>
      this.patientsService.patientsList({ Page: page, PageSize: pageSize }).pipe(
        catchError((err: HttpErrorResponse) =>
          throwError(() => new Error(parseApiError(err).message)),
        ),
        tap(({ patients, totalCount }) => {
          const lastPage = Math.max(1, Math.ceil(totalCount / pageSize));
          if (patients.length === 0 && page > lastPage) this.page.set(lastPage);
        }),
      ),
  });

  private readonly data = computed(() =>
    this.resource.hasValue() ? this.resource.value() : undefined,
  );

  protected readonly loading = this.resource.isLoading;
  protected readonly error = computed(() => this.resource.error()?.message ?? null);
  protected readonly patients = computed(() => this.data()?.patients ?? []);

  protected readonly totalCount = linkedSignal<number | undefined, number>({
    source: () => this.data()?.totalCount,
    computation: (count, previous) => count ?? previous?.value ?? 0,
  });

  protected readonly skeletonRows = computed(() =>
    Array.from({ length: this.pageSize() }, (_, i) => i),
  );

  protected retry() {
    this.resource.reload();
  }
}
