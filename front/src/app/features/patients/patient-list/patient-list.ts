import { Component, computed, inject, linkedSignal, signal } from '@angular/core';
import { rxResource, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideAlertCircle, lucideUserPlus, lucideUsers } from '@ng-icons/lucide';
import { provideTranslocoScope, TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmEmptyImports } from '@spartan-ng/helm/empty';
import { HlmSkeletonImports } from '@spartan-ng/helm/skeleton';
import { HlmTableImports } from '@spartan-ng/helm/table';
import { PatientsService } from '@api';
import { catchError, tap, throwError } from 'rxjs';
import { HlmNumberedPagination } from '@spartan-ng/helm/pagination';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { TopbarAction } from '../../../core/topbar/topbar-action';
import { HlmSpinnerImports } from '@spartan-ng/helm/spinner';

@Component({
  selector: 'revomed-patient-list',
  imports: [
    RouterLink,
    NgIcon,
    TranslocoDirective,
    TopbarAction,
    HlmButtonImports,
    HlmEmptyImports,
    HlmAlertImports,
    HlmSkeletonImports,
    HlmTableImports,
    HlmSpinnerImports,
    HlmNumberedPagination,
  ],
  providers: [
    provideTranslocoScope({ scope: 'patients/patient-list', alias: 'patientList' }),
    provideIcons({
      lucideUsers,
      lucideUserPlus,
      lucideAlertCircle,
    }),
  ],
  host: { class: 'flex w-full flex-1 flex-col' },
  templateUrl: './patient-list.html',
})
export default class PatientList {
  private readonly patientsService = inject(PatientsService);
  private readonly transloco = inject(TranslocoService);

  private readonly activeLang = toSignal(this.transloco.langChanges$, {
    initialValue: this.transloco.getActiveLang(),
  });

  protected readonly pageSizes = [8, 16, 32];
  protected readonly pageSize = signal(this.pageSizes[0]);

  // Goes back to page 1 whenever the page size changes.
  protected readonly page = linkedSignal({
    source: this.pageSize,
    computation: () => 1,
  });

  private readonly resource = rxResource({
    params: () => ({ page: this.page(), pageSize: this.pageSize() }),
    stream: ({ params: { page, pageSize } }) =>
      this.patientsService.patientsList({ Page: page, PageSize: pageSize }).pipe(
        catchError(() => throwError(() => new Error())),
        tap(({ patients, totalCount }) => {
          const lastPage = Math.max(1, Math.ceil(totalCount / pageSize));
          if (patients.length === 0 && page > lastPage) this.page.set(lastPage);
        }),
      ),
  });

  private readonly data = computed(() =>
    this.resource.hasValue() ? this.resource.value() : undefined,
  );

  protected readonly error = computed(() => {
    const error = this.resource.error();
    if (!error) return null;
    this.activeLang();
    return error.message || this.transloco.translate('errorDescription');
  });
  protected readonly patients = computed(() => this.data()?.patients ?? []);

  protected readonly totalCount = linkedSignal<number | undefined, number>({
    source: () => this.data()?.totalCount,
    computation: (count, previous) => count ?? previous?.value ?? 0,
  });

  protected readonly skeletonRows = computed(() =>
    Array.from({ length: this.pageSize() }, (_, i) => i),
  );

  // Loading state management
  readonly loading = signal(false);
  protected readonly isLoading = computed(() => this.resource.isLoading() || this.loading());
  protected retry() {
    this.loading.set(true);
    this.resource.reload();
    setTimeout(() => this.loading.set(false), 300);
  }
}
