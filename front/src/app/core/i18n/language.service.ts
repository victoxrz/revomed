import { inject, Injectable } from '@angular/core';
import { getBrowserLang, TranslocoService } from '@jsverse/transloco';

const STORAGE_KEY = 'revomed.lang';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly transloco = inject(TranslocoService);

  init(): void {
    const lang = this.resolveInitialLang();
    this.persist(lang);
    this.transloco.setActiveLang(lang);
  }

  set(lang: string): boolean {
    if (!this.isAvailable(lang)) {
      return false;
    }

    this.persist(lang);
    this.transloco.setActiveLang(lang);
    return true;
  }

  private resolveInitialLang(): string {
    const stored = this.readStoredLang();
    if (stored) {
      return stored;
    }

    const browserLang = getBrowserLang();
    if (browserLang && this.isAvailable(browserLang)) {
      return browserLang;
    }

    return this.transloco.getDefaultLang();
  }

  private isAvailable(lang: string): boolean {
    return this.transloco
      .getAvailableLangs()
      .some((entry) => (typeof entry === 'string' ? entry === lang : entry.id === lang));
  }

  private readStoredLang(): string | undefined {
    try {
      const value = localStorage.getItem(STORAGE_KEY);
      return value && this.isAvailable(value) ? value : undefined;
    } catch {
      return undefined;
    }
  }

  private persist(lang: string): void {
    try {
      localStorage.setItem(STORAGE_KEY, lang);
    } catch {
      // Storage can be unavailable (private mode, blocked cookies); language still applies.
    }
  }
}
