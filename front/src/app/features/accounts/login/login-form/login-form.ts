import { Component, inject, output } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { HlmInputImports } from '@spartan-ng/helm/input';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { AccountsLoginRequest } from '@api';

@Component({
  selector: 'revomed-login-form',
  imports: [ReactiveFormsModule, HlmButtonImports, HlmInputImports, HlmFieldImports],
  templateUrl: './login-form.html',
})
export class LoginForm {
  readonly submitted = output<AccountsLoginRequest>();

  protected readonly loginForm = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  protected readonly email = this.loginForm.controls.email;
  protected readonly password = this.loginForm.controls.password;

  protected onSubmit() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    this.submitted.emit(this.loginForm.getRawValue());
  }
}
