import { Component, computed, inject, input, numberAttribute, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideAlertCircle,
  lucideArrowLeft,
  lucideEllipsis,
  lucideUserPlus,
} from '@ng-icons/lucide';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { HlmBadgeImports } from '@spartan-ng/helm/badge';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmSkeletonImports } from '@spartan-ng/helm/skeleton';
import { HlmTableImports } from '@spartan-ng/helm/table';
import { HlmTabsImports } from '@spartan-ng/helm/tabs';
import { AccountStatus, PatientsService } from '@api';
import { finalize } from 'rxjs';
import { TopbarAction } from '../../../core/topbar/topbar-action';
import { HlmSpinnerImports } from '@spartan-ng/helm/spinner';
import { parseBirthday } from '@shared/birthday';
import { TranslocoDatePipe } from '@jsverse/transloco-locale';
import { HlmDropdownMenuImports } from '@spartan-ng/helm/dropdown-menu';
import { toast } from '@spartan-ng/brain/sonner';
import { HttpErrorResponse } from '@angular/common/http';
import { parseApiError } from '@shared/api-error';

interface PlaceholderAppointment {
  date: string;
  clinician: string;
  visit: string;
  statusVariant: 'warning' | 'success';
  statusKey: string;
  actionVariant: 'outline' | 'ghost';
  actionKey: string;
}

interface PlaceholderVital {
  labelKey: string;
  value: string;
}

const STATUS_VARIANT = {
  Active: 'success',
  Created: 'secondary',
  Invited: 'outline',
  Suspended: 'destructive',
} as const satisfies Record<AccountStatus, string>;

@Component({
  selector: 'revomed-patient-detail',
  imports: [
    RouterLink,
    NgIcon,
    TranslocoDirective,
    TranslocoDatePipe,
    TopbarAction,
    HlmAlertImports,
    HlmBadgeImports,
    HlmButtonImports,
    HlmSkeletonImports,
    HlmDropdownMenuImports,
    HlmTableImports,
    HlmTabsImports,
    HlmSpinnerImports,
  ],
  providers: [
    provideTranslocoScope({ scope: 'patients/patient-detail', alias: 'patientDetail' }),
    provideIcons({
      lucideAlertCircle,
      lucideArrowLeft,
      lucideUserPlus,
      lucideEllipsis,
    }),
  ],
  host: { class: 'flex w-full flex-1 flex-col' },
  templateUrl: './patient-detail.html',
})
export default class PatientDetail {
  private readonly patientsService = inject(PatientsService);

  protected readonly placeholderAppointments: PlaceholderAppointment[] = [
    {
      date: '22 Dec 2026 · 09:30',
      clinician: 'Dr. Aris Thorne',
      visit: 'Cardiology follow-up',
      statusVariant: 'warning',
      statusKey: 'patientDetail.placeholders.appointments.triagePending',
      actionVariant: 'outline',
      actionKey: 'patientDetail.placeholders.appointments.recordVitals',
    },
    {
      date: '17 Dec 2026 · 11:00',
      clinician: 'Dr. Aris Thorne',
      visit: 'Initial consultation',
      statusVariant: 'success',
      statusKey: 'patientDetail.placeholders.appointments.completed',
      actionVariant: 'ghost',
      actionKey: 'patientDetail.placeholders.appointments.viewSummary',
    },
    {
      date: '04 Nov 2026 · 14:15',
      clinician: 'Dr. Mei Lin',
      visit: 'General checkup',
      statusVariant: 'success',
      statusKey: 'patientDetail.placeholders.appointments.completed',
      actionVariant: 'ghost',
      actionKey: 'patientDetail.placeholders.appointments.viewSummary',
    },
  ];

  protected readonly placeholderVitals: PlaceholderVital[] = [
    { labelKey: 'patientDetail.placeholders.vitals.temperature', value: '36.8 °C' },
    { labelKey: 'patientDetail.placeholders.vitals.heartRate', value: '72 bpm' },
    { labelKey: 'patientDetail.placeholders.vitals.systolicBp', value: '120 mmHg' },
    { labelKey: 'patientDetail.placeholders.vitals.diastolicBp', value: '80 mmHg' },
    { labelKey: 'patientDetail.placeholders.vitals.respRate', value: '16 /min' },
    { labelKey: 'patientDetail.placeholders.vitals.weight', value: '68.5 kg' },
    { labelKey: 'patientDetail.placeholders.vitals.height', value: '170 cm' },
    { labelKey: 'patientDetail.placeholders.vitals.waist', value: '78.0 cm' },
  ];

  readonly id = input.required({ transform: numberAttribute });

  private readonly resource = rxResource({
    params: () => ({ id: this.id() }),
    stream: ({ params: { id } }) => this.patientsService.patientsGet({ id }),
  });

  private readonly data = computed(() =>
    this.resource.hasValue() ? this.resource.value() : undefined,
  );

  protected readonly error = computed(() => {
    const error = this.resource.error();
    return error ? parseApiError(error as HttpErrorResponse).messageKey : null;
  });
  protected readonly patient = computed(() => this.data());

  protected readonly displayName = computed(() => {
    const patient = this.data();
    return patient ? `${patient.firstName} ${patient.lastName}`.trim() : '';
  });

  protected readonly fullLegalName = computed(() => {
    const patient = this.data();
    if (!patient) return '';

    return [patient.firstName, patient.patronymic, patient.lastName]
      .map((part) => part?.trim())
      .filter(Boolean)
      .join(' ');
  });

  protected readonly address = computed(() => {
    const patient = this.data();
    if (!patient) return '';

    return [patient.streetAddress, patient.country]
      .map((part) => part?.trim())
      .filter(Boolean)
      .join(', ');
  });

  protected readonly birthday = computed(() => {
    const value = this.patient()?.birthday;
    return value ? parseBirthday(value) : null;
  });

  readonly statusVariant = computed(() => STATUS_VARIANT[this.patient()?.status ?? 'Created']);

  // Loading state management
  readonly loading = signal(false);
  protected readonly isLoading = computed(() => this.resource.isLoading() || this.loading());
  protected retry() {
    this.loading.set(true);
    this.resource.reload();
    setTimeout(() => this.loading.set(false), 300);
  }

  // Invite state management
  private readonly inviting = signal(false);
  private readonly inviteDelay = signal(false);
  protected readonly isInviting = computed(() => this.inviting() || this.inviteDelay());

  protected sendInvite() {
    this.inviting.set(true);
    this.inviteDelay.set(true);
    setTimeout(() => this.inviteDelay.set(false), 3000);

    this.patientsService
      .patientsInvite({ id: this.id() })
      .pipe(finalize(() => this.inviting.set(false)))
      .subscribe({
        next: (response) => {
          this.resource.reload();
          // success toast, temporary like this:
          toast.success(response.acceptanceLink);
        },
        error: () => {
          // error toast, ignoring the error for now
        },
      });
  }
}
