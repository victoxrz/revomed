import { Component, inject, input, output } from '@angular/core';
import {
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmNativeSelectImports } from '@spartan-ng/helm/native-select';
import { BLOOD_TYPE, BloodType, GENDER, Gender, PatientsCreateRequest } from '@api';
import { FieldError } from '@shared/field-error/field-error';

export const idnp: ValidatorFn = (c) =>
  !c.value || /^\d{13}$/.test(c.value) ? null : { idnp: true };

@Component({
  selector: 'revomed-patient-create-form',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    TranslocoDirective,
    HlmButtonImports,
    HlmFieldImports,
    HlmInputImports,
    HlmNativeSelectImports,
    FieldError,
  ],
  providers: [provideTranslocoScope('patient-create')],
  host: { class: 'flex flex-1 flex-col' },
  templateUrl: './patient-create-form.html',
})
export class PatientCreateForm {
  readonly submitting = input(false);
  readonly submitted = output<PatientsCreateRequest>();

  protected readonly genders = GENDER;
  protected readonly bloodTypes = BLOOD_TYPE;

  protected readonly patientForm = inject(NonNullableFormBuilder).group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    patronymic: [null as string | null],
    idnp: ['', [Validators.required, idnp]],
    birthday: ['', Validators.required],
    gender: [null as Gender | null, Validators.required],
    bloodType: [null as BloodType | null, Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phone: ['', Validators.required],
    streetAddress: ['', Validators.required],
    country: ['', Validators.required],
    job: ['', Validators.required],
    insurancePolicy: [''],
  });

  protected onSubmit() {
    if (this.patientForm.invalid) {
      this.patientForm.markAllAsTouched();
      return;
    }

    const { gender, bloodType, ...rest } = this.patientForm.getRawValue();
    if (!gender || !bloodType) return; // unreachable if validators pass; satisfies TS

    const v = Object.fromEntries(
      Object.entries(rest).map(([key, value]) => [key, value?.trim()]),
    ) as typeof rest;

    this.submitted.emit({
      ...v,
      gender,
      bloodType,
    });
  }
}

/*
@Directive({
  selector: 'input[trimOnBlur]',
  host: { '(blur)': 'trim()' },
})
export class TrimOnBlur {
  private readonly ngControl = inject(NgControl);

  protected trim() {
    const value = this.ngControl.value;
    if (typeof value === 'string' && value !== value.trim()) {
      this.ngControl.control?.setValue(value.trim());
    }
  }
}
Patronymic starts as null, but if a user types something and deletes it, it becomes ''.
Decide whether the backend should store '' or null for "no patronymic", and
normalize it in the mapping (string.IsNullOrWhiteSpace(x) ? null : x) so you don't end up with both.
*/
