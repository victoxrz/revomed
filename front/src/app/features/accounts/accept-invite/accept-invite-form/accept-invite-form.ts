import { Component, inject, output } from '@angular/core';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { FieldError } from '@shared/field-error/field-error';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';

export interface AcceptInviteFormValue {
  password: string;
  confirmPassword: string;
}

const matchPasswordValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const password = control.parent?.get('password')?.value;

  return control.value === password ? null : { passwordMismatch: true };
};

@Component({
  selector: 'revomed-accept-invite-form',
  imports: [
    ReactiveFormsModule,
    TranslocoDirective,
    HlmButtonImports,
    HlmInputImports,
    HlmFieldImports,
    FieldError,
  ],
  providers: [provideTranslocoScope({ scope: 'accounts', alias: 'accounts' })],
  templateUrl: './accept-invite-form.html',
})
export class AcceptInviteForm {
  constructor() {
    this.inviteForm.controls.password.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.inviteForm.controls.confirmPassword.updateValueAndValidity());
  }

  readonly submitted = output<AcceptInviteFormValue>();

  protected readonly inviteForm = inject(NonNullableFormBuilder).group({
    password: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', [Validators.required, matchPasswordValidator]],
  });

  protected onSubmit() {
    if (this.inviteForm.invalid) {
      this.inviteForm.markAllAsTouched();
      return;
    }
    this.submitted.emit(this.inviteForm.getRawValue());
  }
}
