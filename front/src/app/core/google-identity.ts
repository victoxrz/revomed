import { DOCUMENT, Injectable, inject } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class GoogleIdentity {
  private readonly document = inject(DOCUMENT);
  private script?: Promise<void>;

  load(): Promise<void> {
    return (this.script ??= new Promise<void>((resolve, reject) => {
      const el = this.document.createElement('script');
      el.src = 'https://accounts.google.com/gsi/client';
      el.async = true;
      el.onload = () => resolve();
      el.onerror = () => {
        this.script = undefined; // allow retry
        reject(new Error('Failed to load Google Identity Services'));
      };
      this.document.head.appendChild(el);
    }));
  }
}
