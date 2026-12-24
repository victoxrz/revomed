import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { LoginForm } from './login-form/login-form';
import { GoogleButton } from '../../../core/google-button';
import { AccountsLoginRequest, AccountsService } from '@api';
import { parseApiError } from '@shared/api-error';

@Component({
  selector: 'revomed-login',
  imports: [LoginForm, GoogleButton],
  template: `
    <h1 class="mb-2 font-medium text-lg">Sign in</h1>
    <revomed-google-button (credential)="loginWithGoogle($event)" />
    <div class="my-3 flex items-center">
      <span class="border-t flex-1 border-border"></span>
      <span class="text-md mx-2 leading-none mb-1">or</span>
      <span class="border-t flex-1 border-border"></span>
    </div>
    <revomed-login-form (submitted)="login($event)" />
  `,
  host: {
    class: 'flex w-full max-w-xs flex-col',
  },
})
export default class Login {
  private readonly http = inject(AccountsService);
  private readonly router = inject(Router);

  protected login(body: AccountsLoginRequest) {
    this.http.accountsLogin({ body }).subscribe({
      next: () => this.onLoggedIn(),
      error: (err: HttpErrorResponse) => this.handleError(err),
    });
  }

  protected loginWithGoogle(idToken: string) {
    this.http.accountsLoginGoogle({ body: { idToken } }).subscribe({
      next: () => this.onLoggedIn(),
      error: (err: HttpErrorResponse) => this.handleError(err),
    });
  }

  private handleError(err: HttpErrorResponse) {
    const { messageKey } = parseApiError(err);
    if (messageKey) {
      // TODO: toast this
      console.warn('API error message key:', messageKey);
    }
  }

  private onLoggedIn() {
    this.router.navigate(['/']);
  }
}
