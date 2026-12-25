import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { GoogleButton } from '../../../core/google-button';
import { AcceptInviteForm, AcceptInviteFormValue } from './accept-invite-form/accept-invite-form';
import { AccountsInviteInfoResponse, AccountsService } from '@api';
import { parseApiError } from '@shared/api-error';
import { provideTranslocoScope, TranslocoDirective } from '@jsverse/transloco';
import { HlmAlertImports } from '@spartan-ng/helm/alert';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideAlertCircle } from '@ng-icons/lucide';

@Component({
  selector: 'revomed-accept-invite',
  imports: [GoogleButton, AcceptInviteForm, NgIcon, TranslocoDirective, HlmAlertImports],
  providers: [provideTranslocoScope({ scope: 'accounts' }), provideIcons({ lucideAlertCircle })],
  template: `
    <ng-container *transloco="let t">
      <h1 class="mb-2 font-medium text-lg">{{ t('accounts.acceptInvite.title') }}</h1>
      @if (pageError(); as errorKey) {
        <hlm-alert variant="destructive">
          <ng-icon name="lucideAlertCircle" />
          <p hlmAlertDescription>{{ t(errorKey) }}</p>
        </hlm-alert>
      } @else if (invite(); as invite) {
        <p class="mb-3 text-sm text-muted-foreground">{{ invite.email }}</p>
        @if (canUseGoogle()) {
          <revomed-google-button (credential)="acceptWithGoogle($event)" />
        }
        @if (canUseGoogle() && canUsePassword()) {
          <div class="my-3 flex items-center">
            <span class="border-t flex-1 border-border"></span>
            <span class="text-md mx-2 leading-none mb-1">{{ t('accounts.or') }}</span>
            <span class="border-t flex-1 border-border"></span>
          </div>
        }
        @if (canUsePassword()) {
          <revomed-accept-invite-form (submitted)="accept($event)" />
        }
        @if (formError(); as errorKey) {
          <hlm-alert variant="destructive" class="mt-2">
            <ng-icon name="lucideAlertCircle" />
            <p hlmAlertDescription>{{ t(errorKey) }}</p>
          </hlm-alert>
        }
      }
    </ng-container>
  `,
})
export default class AcceptInvite implements OnInit {
  private readonly http = inject(AccountsService);
  private readonly router = inject(Router);
  private readonly query = inject(ActivatedRoute).snapshot.queryParamMap;

  private readonly userId = Number(this.query.get('userId'));
  private readonly token = this.query.get('token') ?? '';

  protected readonly invite = signal<AccountsInviteInfoResponse | null>(null);

  protected readonly pageError = signal<string | null>(null);
  protected readonly formError = signal<string | null>(null);

  protected readonly canUseGoogle = computed(() => this.invite()?.methods.includes('google'));
  protected readonly canUsePassword = computed(() => this.invite()?.methods.includes('password'));

  ngOnInit() {
    if (!this.userId || !this.token) {
      this.pageError.set('errors.invalidInvite');
      return;
    }
    this.http
      .accountsInviteInfo({
        body: {
          token: this.token,
          userId: this.userId,
        },
      })
      .subscribe({
        next: (invite) => this.invite.set(invite),
        error: (err: HttpErrorResponse) => this.pageError.set(this.handleError(err)),
      });
  }

  protected accept({ password, confirmPassword }: AcceptInviteFormValue) {
    this.formError.set(null);
    this.http
      .accountsAcceptInvite({
        body: {
          userId: this.userId,
          token: this.token,
          password,
          confirmPassword,
        },
      })
      .subscribe({
        next: () => this.onAccepted(),
        error: (err: HttpErrorResponse) => this.formError.set(this.handleError(err)),
      });
  }

  protected acceptWithGoogle(idToken: string) {
    this.formError.set(null);
    this.http
      .accountsAcceptInviteGoogle({
        body: {
          userId: this.userId,
          token: this.token,
          idToken,
        },
      })
      .subscribe({
        next: () => this.onAccepted(),
        error: (err: HttpErrorResponse) => this.formError.set(this.handleError(err)),
      });
  }

  private handleError(err: HttpErrorResponse): string | null {
    return parseApiError(err).messageKey;
  }

  private onAccepted() {
    this.router.navigate(['/']);
  }
}
