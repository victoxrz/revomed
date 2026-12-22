import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowLeft, lucideHospital } from '@ng-icons/lucide';
import { HlmButtonImports } from '@spartan-ng/helm/button';
import { PatientCreateForm } from './patient-create-form/patient-create-form';
import { PatientsService, PatientsCreateRequest } from '@api';
import { parseApiError } from '@shared/api-error';
import { Location } from '@angular/common';

@Component({
  selector: 'revomed-patient-create',
  imports: [NgIcon, HlmButtonImports, PatientCreateForm],
  providers: [provideIcons({ lucideArrowLeft, lucideHospital })],
  host: { class: 'block w-full' },
  templateUrl: './patient-create.html',
})
export default class PatientCreate {
  private readonly http = inject(PatientsService);
  private readonly router = inject(Router);
  private readonly location = inject(Location);

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);

  protected register(body: PatientsCreateRequest) {
    this.submitting.set(true);
    this.error.set(null);
    this.http
      .patientsCreate({
        body,
      })
      .subscribe({
        next: () => {
          this.submitting.set(false);
          void this.router.navigate(['/']);
        },
        error: (err: HttpErrorResponse) => {
          this.submitting.set(false);
          if (err.status !== 400) return; // interceptor already dealt with it
          const parsed = parseApiError(err);
          this.error.set(parsed.message);
          console.log(parsed.fieldErrors);
          // this.fieldErrors.set(parsed.fieldErrors);
        },
      });
  }
  protected goBack() {
    // Angular numbers each navigation. Above 1 means we got here from inside the app.
    const { navigationId } = (this.location.getState() ?? {}) as { navigationId?: number };

    if ((navigationId ?? 0) > 1) {
      this.location.back();
    } else {
      this.router.navigateByUrl('/');
    }
  }
}
