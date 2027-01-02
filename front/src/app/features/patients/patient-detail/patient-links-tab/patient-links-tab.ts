import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { TranslocoDatePipe } from '@jsverse/transloco-locale';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { HlmBadgeImports } from '@spartan-ng/helm/badge';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmEmptyImports } from '@spartan-ng/helm/empty';
import { HlmSkeletonImports } from '@spartan-ng/helm/skeleton';
import { HlmTableImports } from '@spartan-ng/helm/table';
import { AccountStatus, PatientsService } from '@api';
import { parseApiError } from '@shared/api-error';
import InviteLinkDialog from '../invite-link-dialog/invite-link-dialog';

const STATUS_VARIANT = {
  Active: 'success',
  Created: 'secondary',
  Invited: 'outline',
  Suspended: 'destructive',
} as const satisfies Record<AccountStatus, string>;

@Component({
  selector: 'revomed-patient-links-tab',
  imports: [
    TranslocoDirective,
    TranslocoDatePipe,
    HlmAlertImports,
    HlmBadgeImports,
    HlmButtonImports,
    HlmEmptyImports,
    HlmSkeletonImports,
    HlmTableImports,
    InviteLinkDialog,
  ],
  providers: [provideTranslocoScope({ scope: 'patients/patient-detail', alias: 'patientDetail' })],
  templateUrl: './patient-links-tab.html',
})
export default class PatientLinksTab {
  private readonly patientsService = inject(PatientsService);

  readonly patientId = input.required<number>();

  private readonly resource = rxResource({
    params: () => ({ patientId: this.patientId() }),
    stream: ({ params: { patientId } }) => this.patientsService.patientsListLinks({ patientId }),
  });

  protected readonly links = computed(() =>
    this.resource.hasValue() ? this.resource.value().links : [],
  );
  protected readonly loading = computed(() => this.resource.isLoading());
  protected readonly error = computed(() => {
    const error = this.resource.error();
    return error ? parseApiError(error as HttpErrorResponse).messageKey : null;
  });
  protected readonly dialogOpen = signal(false);

  protected statusVariant(status: AccountStatus) {
    return STATUS_VARIANT[status];
  }

  protected retry() {
    this.resource.reload();
  }
}
