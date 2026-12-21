import { afterNextRender, Component, ElementRef, inject, output, viewChild } from '@angular/core';
import { GoogleIdentity } from './google-identity';
import { environment } from '../../environments/environment';

@Component({
  selector: 'revomed-google-button',
  template: `<div
    #googleButton
    class="flex h-8 justify-center [&>div>div:first-child]:hidden"
  ></div>`,
})
export class GoogleButton {
  readonly credential = output<string>();
  private readonly googleIdentity = inject(GoogleIdentity);
  private readonly googleButton = viewChild.required<ElementRef<HTMLDivElement>>('googleButton');

  constructor() {
    afterNextRender(() => void this.renderGoogleButton());
  }

  private async renderGoogleButton() {
    try {
      await this.googleIdentity.load();
    } catch {
      return; // TODO: surface error / hide the "or" divider
    }
    const element = this.googleButton().nativeElement;
    google.accounts.id.initialize({
      client_id: environment.googleClientId,
      callback: ({ credential }) => this.credential.emit(credential),
    });
    google.accounts.id.renderButton(element, {
      size: 'medium',
      type: 'standard',
      width: Math.min(element.clientWidth, 400),
    });
  }
}
