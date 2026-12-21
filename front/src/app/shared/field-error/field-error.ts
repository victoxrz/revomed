import { booleanAttribute, Component, computed, effect, input, signal } from '@angular/core';
import { AbstractControl } from '@angular/forms';
import { TranslocoPipe } from '@jsverse/transloco';
import { HlmFieldError } from '@spartan-ng/helm/field';

@Component({
  selector: 'revomed-field-error',
  imports: [HlmFieldError, TranslocoPipe],
  host: { class: 'block' },
  template: `
    @if (error(); as e) {
      <hlm-field-error [forceShow]="true">{{ e.key | transloco: e.params }}</hlm-field-error>
    }
  `,
})
export class FieldError {
  readonly control = input.required<AbstractControl>();
  readonly forceShow = input(false, { transform: booleanAttribute });

  private readonly revision = signal(0);

  constructor() {
    effect((onCleanup) => {
      const sub = this.control().events.subscribe(() => this.revision.update((v) => v + 1));
      onCleanup(() => sub.unsubscribe());
    });
  }

  protected readonly error = computed(() => {
    this.revision();
    const control = this.control();
    const entry = control.errors && Object.entries(control.errors)[0];
    if (!entry) return null;
    if (!this.forceShow() && !control.touched && !control.dirty) return null;

    const [name, value] = entry;
    return {
      key: `validation.${name}`,
      params: value && typeof value === 'object' ? value : {},
    };
  });
}
