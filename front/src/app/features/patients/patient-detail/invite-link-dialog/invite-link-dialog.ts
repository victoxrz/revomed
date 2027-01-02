import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, model, output, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { provideTranslocoScope, TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { toast } from '@spartan-ng/brain/sonner';
import type { BrnDialogState } from '@spartan-ng/brain/dialog';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmDialogImports } from '@spartan-ng/helm/dialog';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmNativeSelectImports } from '@spartan-ng/helm/native-select';
import { HlmSpinnerImports } from '@spartan-ng/helm/spinner';
import { PATIENT_RELATIONSHIP, PatientRelationship, PatientsService } from '@api';
import { parseApiError } from '@shared/api-error';
import { FieldError } from '@shared/field-error/field-error';
import { finalize } from 'rxjs';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideAlertCircle } from '@ng-icons/lucide';

@Component({
  selector: 'revomed-invite-link-dialog',
  imports: [
    TranslocoDirective,
    ReactiveFormsModule,
    HlmButtonImports,
    HlmDialogImports,
    HlmFieldImports,
    HlmInputImports,
    HlmNativeSelectImports,
    HlmSpinnerImports,
    HlmAlertImports,
    NgIcon,
    FieldError,
  ],
  providers: [
    provideTranslocoScope({ scope: 'patients/patient-detail', alias: 'patientDetail' }),
    provideIcons({
      lucideAlertCircle,
    }),
  ],
  templateUrl: './invite-link-dialog.html',
})
export default class InviteLinkDialog {
  private readonly patientsService = inject(PatientsService);
  private readonly transloco = inject(TranslocoService);

  readonly patientId = input.required<number>();
  readonly open = model(false);
  readonly linked = output<void>();

  protected readonly relationships = PATIENT_RELATIONSHIP;
  protected readonly form = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email]],
    relationship: ['Self' as PatientRelationship, Validators.required],
  });

  protected readonly busy = signal<'link' | 'invite' | null>(null);
  protected readonly error = signal<string | null>(null);
  protected readonly linkFailed = signal(false);

  protected onStateChanged(state: BrnDialogState) {
    this.open.set(state === 'open');
  }

  protected onClosed() {
    this.form.reset({ email: '', relationship: 'Self' });
    this.error.set(null);
    this.linkFailed.set(false);
    this.busy.set(null);
  }

  protected link() {
    if (!this.validate()) return;

    const { email, relationship } = this.form.getRawValue();
    this.busy.set('link');
    this.error.set(null);
    this.linkFailed.set(false);

    this.patientsService
      .patientsCreateLink({
        patientId: this.patientId(),
        body: { email: email.trim(), relationship },
      })
      .pipe(finalize(() => this.busy.set(null)))
      .subscribe({
        next: () => this.succeed('linked'),
        error: (err: HttpErrorResponse) => {
          // If the link fails because the user doesn't exist,
          // we show a prompt to invite them instead.
          if (err.status === 404) this.linkFailed.set(true);
          else this.error.set(parseApiError(err).messageKey);
        },
      });
  }

  protected inviteAndLink() {
    if (!this.validate()) return;

    const { email, relationship } = this.form.getRawValue();
    this.busy.set('invite');
    this.error.set(null);

    this.patientsService
      .patientsInviteAndLink({
        patientId: this.patientId(),
        body: { email: email.trim(), relationship },
      })
      .pipe(finalize(() => this.busy.set(null)))
      .subscribe({
        next: ({ acceptanceLink }) => this.succeed('invited', { link: acceptanceLink }),
        error: (err: HttpErrorResponse) => {
          this.error.set(parseApiError(err).messageKey);
        },
      });
  }

  private validate() {
    if (this.form.valid) return true;
    this.form.markAllAsTouched();
    return false;
  }

  private succeed(key: 'linked' | 'invited', params?: Record<string, string>) {
    this.open.set(false);
    this.linked.emit();
    toast.success(this.transloco.translate(`patientDetail.links.toast.${key}`, params));
  }
}
