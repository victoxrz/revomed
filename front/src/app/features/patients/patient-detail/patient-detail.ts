import { Component, computed, inject } from '@angular/core';
import { rxResource, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideAlertCircle, lucideArrowLeft, lucideUserPlus } from '@ng-icons/lucide';
import { provideTranslocoScope, TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { HlmBadgeImports } from '@spartan-ng/helm/badge';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmSkeletonImports } from '@spartan-ng/helm/skeleton';
import { HlmTableImports } from '@spartan-ng/helm/table';
import { HlmTabsImports } from '@spartan-ng/helm/tabs';
import { PatientsService } from '@api';
import { catchError, map, throwError } from 'rxjs';
import { TopbarAction } from '../../../core/topbar/topbar-action';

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

@Component({
  selector: 'revomed-patient-detail',
  imports: [
    RouterLink,
    NgIcon,
    TranslocoDirective,
    TopbarAction,
    HlmAlertImports,
    HlmBadgeImports,
    HlmButtonImports,
    HlmSkeletonImports,
    HlmTableImports,
    HlmTabsImports,
  ],
  providers: [
    provideTranslocoScope({ scope: 'patients/patient-detail', alias: 'patientDetail' }),
    provideIcons({
      lucideAlertCircle,
      lucideArrowLeft,
      lucideUserPlus,
    }),
  ],
  host: { class: 'flex w-full flex-1 flex-col' },
  templateUrl: './patient-detail.html',
})
export default class PatientDetail {
  private readonly route = inject(ActivatedRoute);
  private readonly transloco = inject(TranslocoService);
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

  private readonly activeLang = toSignal(this.transloco.langChanges$, {
    initialValue: this.transloco.getActiveLang(),
  });

  protected readonly patientId = toSignal(
    this.route.paramMap.pipe(map((params) => params.get('id') ?? '')),
    { initialValue: this.route.snapshot.paramMap.get('id') ?? '' },
  );

  private readonly resource = rxResource({
    params: () => ({ id: this.patientId() }),
    stream: ({ params: { id } }) => {
      const patientId = Number(id);
      if (!Number.isInteger(patientId) || patientId <= 0) {
        return throwError(() => new Error(this.transloco.translate('patientDetail.notFound')));
      }

      return this.patientsService
        .patientsGet({ id: patientId })
        .pipe(catchError(() => throwError(() => new Error(''))));
    },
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
    const value = this.data()?.birthday;
    if (!value) return null;

    const date = this.parseDate(value);
    if (!date) return { formatted: value, age: null as number | null };

    const lang = this.activeLang();
    const locale = lang === 'en' ? 'en-GB' : lang;
    const formatted = new Intl.DateTimeFormat(locale, {
      day: '2-digit',
      month: 'short',
      year: 'numeric',
    }).format(date);

    const today = new Date();
    let age = today.getFullYear() - date.getFullYear();
    const monthDiff = today.getMonth() - date.getMonth();
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < date.getDate())) {
      age--;
    }

    return { formatted, age: Math.max(0, age) };
  });

  private parseDate(value: string): Date | null {
    const [year, month, day] = value.slice(0, 10).split('-').map(Number);
    if (!year || !month || !day) return null;

    const date = new Date(year, month - 1, day);
    if (
      Number.isNaN(date.getTime()) ||
      date.getFullYear() !== year ||
      date.getMonth() !== month - 1 ||
      date.getDate() !== day
    ) {
      return null;
    }

    return date;
  }

  protected retry() {
    this.resource.reload();
  }

  protected isLoading() {
    return this.resource.isLoading();
  }
}
