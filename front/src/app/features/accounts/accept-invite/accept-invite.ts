import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { GoogleButton } from '../../../core/google-button';
import { AcceptInviteForm, AcceptInviteFormValue } from './accept-invite-form/accept-invite-form';
import { AccountsInviteInfoResponse, AccountsService } from '@api';
import { parseApiError } from '@shared/api-error';
import { TranslocoPipe } from '@jsverse/transloco';

@Component({
  selector: 'revomed-accept-invite',
  imports: [GoogleButton, AcceptInviteForm, TranslocoPipe],
  template: `
    <h1 class="mb-2 font-medium text-lg">Accept invitation</h1>
    @if (error(); as errorKey) {
      <p class="text-sm text-destructive">{{ errorKey | transloco }}</p>
    } @else if (invite(); as invite) {
      <p class="mb-3 text-sm text-muted-foreground">{{ invite.email }}</p>
      @if (canUseGoogle()) {
        <revomed-google-button (credential)="acceptWithGoogle($event)" />
      }
      @if (canUseGoogle() && canUsePassword()) {
        <div class="my-3 flex items-center">
          <span class="border-t flex-1 border-border"></span>
          <span class="text-md mx-2 leading-none mb-1">or</span>
          <span class="border-t flex-1 border-border"></span>
        </div>
      }
      @if (canUsePassword()) {
        <revomed-accept-invite-form (submitted)="accept($event)" />
      }
    }
  `,
  host: {
    class: 'flex w-full max-w-xs flex-col',
  },
})
export default class AcceptInvite implements OnInit {
  private readonly http = inject(AccountsService);
  private readonly router = inject(Router);
  private readonly query = inject(ActivatedRoute).snapshot.queryParamMap;
  private readonly userId = Number(this.query.get('userId'));
  private readonly token = this.query.get('token') ?? '';

  protected readonly invite = signal<AccountsInviteInfoResponse | null>(null);
  protected readonly error = signal<string | null>(null);
  protected readonly canUseGoogle = computed(() => this.invite()?.methods.includes('google'));
  protected readonly canUsePassword = computed(() => this.invite()?.methods.includes('password'));

  ngOnInit() {
    if (!this.userId || !this.token) {
      this.error.set('errors.invalidInvite');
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
        error: () => this.error.set('errors.invalidInvite'),
      });
  }

  protected accept({ password }: AcceptInviteFormValue) {
    this.http
      .accountsAcceptInvite({
        body: {
          userId: this.userId,
          token: this.token,
          password,
        },
      })
      .subscribe({
        next: () => this.onAccepted(),
        error: (err: HttpErrorResponse) => this.handleError(err),
      });
  }

  protected acceptWithGoogle(idToken: string) {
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

  private onAccepted() {
    this.router.navigate(['/']);
  }
}
