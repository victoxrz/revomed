import { Component, inject, output } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { AccountsLoginRequest } from '@api';
import { FieldError } from '@shared/field-error/field-error';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';

@Component({
  selector: 'revomed-login-form',
  imports: [
    ReactiveFormsModule,
    TranslocoDirective,
    HlmButtonImports,
    HlmInputImports,
    HlmFieldImports,
    FieldError,
  ],
  providers: [provideTranslocoScope({ scope: 'accounts', alias: 'accounts' })],
  templateUrl: './login-form.html',
})
export class LoginForm {
  readonly submitted = output<AccountsLoginRequest>();

  protected readonly loginForm = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  protected onSubmit() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    this.submitted.emit(this.loginForm.getRawValue());
  }
}
