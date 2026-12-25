import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { LoginForm } from './login-form/login-form';
import { GoogleButton } from '../../../core/google-button';
import { AccountsLoginRequest, AccountsService } from '@api';
import { parseApiError } from '@shared/api-error';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { lucideAlertCircle } from '@ng-icons/lucide';

@Component({
  selector: 'revomed-login',
  imports: [LoginForm, GoogleButton, TranslocoDirective, NgIcon, HlmAlertImports],
  providers: [provideTranslocoScope({ scope: 'accounts' }), provideIcons({ lucideAlertCircle })],
  template: `
    <ng-container *transloco="let t">
      <h1 class="mb-2 font-medium text-lg">{{ t('accounts.login.title') }}</h1>
      <revomed-google-button (credential)="loginWithGoogle($event)" />
      <div class="my-3 flex items-center">
        <span class="border-t flex-1 border-border"></span>
        <span class="text-md mx-2 leading-none mb-1">{{ t('accounts.or') }}</span>
        <span class="border-t flex-1 border-border"></span>
      </div>
      <revomed-login-form (submitted)="login($event)" />
      @if (formError(); as errorKey) {
        <hlm-alert variant="destructive" class="mt-2">
          <ng-icon name="lucideAlertCircle" />
          <p hlmAlertDescription>{{ t(errorKey) }}</p>
        </hlm-alert>
      }
    </ng-container>
  `,
})
export default class Login {
  private readonly http = inject(AccountsService);
  private readonly router = inject(Router);
  protected readonly formError = signal<string | null>(null);

  protected login(body: AccountsLoginRequest) {
    this.formError.set(null);
    this.http.accountsLogin({ body }).subscribe({
      next: () => this.onLoggedIn(),
      error: (err: HttpErrorResponse) => this.formError.set(this.handleError(err)),
    });
  }

  protected loginWithGoogle(idToken: string) {
    this.formError.set(null);
    this.http.accountsLoginGoogle({ body: { idToken } }).subscribe({
      next: () => this.onLoggedIn(),
      error: (err: HttpErrorResponse) => this.formError.set(this.handleError(err)),
    });
  }

  private handleError(err: HttpErrorResponse) {
    return parseApiError(err).messageKey;
  }

  private onLoggedIn() {
    this.router.navigate(['/']);
  }
}
