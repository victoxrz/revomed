import { Component, inject, output } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { FieldError } from '@shared/field-error/field-error';

export interface AcceptInviteFormValue {
  password: string;
}

@Component({
  selector: 'revomed-accept-invite-form',
  imports: [ReactiveFormsModule, HlmButtonImports, HlmInputImports, HlmFieldImports, FieldError],
  templateUrl: './accept-invite-form.html',
})
export class AcceptInviteForm {
  readonly submitted = output<AcceptInviteFormValue>();

  protected readonly inviteForm = inject(NonNullableFormBuilder).group({
    password: ['', [Validators.required, Validators.minLength(8)]],
  });

  protected onSubmit() {
    if (this.inviteForm.invalid) {
      this.inviteForm.markAllAsTouched();
      return;
    }
    this.submitted.emit(this.inviteForm.getRawValue());
  }
}
