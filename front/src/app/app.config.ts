import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideI18n } from './core/i18n/i18n';
import { routes } from './app.routes';
import { provideTranslocoLocale } from '@jsverse/transloco-locale';
import { provideSpartanHlm } from '@spartan-ng/helm/utils';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    provideTranslocoLocale({
      langToLocaleMapping: { en: 'en-US', ro: 'ro-MD' },
    }),
    provideHttpClient(),
    provideSpartanHlm(),
    provideI18n(),
  ],
};
