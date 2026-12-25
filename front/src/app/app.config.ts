import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideI18n } from './core/i18n/i18n';
import { routes } from './app.routes';
import { provideTranslocoLocale } from '@jsverse/transloco-locale';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideTranslocoLocale({
      langToLocaleMapping: { en: 'en-US', ro: 'ro-MD' }, // add your other languages
    }),
    provideHttpClient(),
    provideI18n(),
  ],
};
