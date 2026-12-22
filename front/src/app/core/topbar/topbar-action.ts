import { Directive, Injectable, OnDestroy, TemplateRef, inject, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class TopbarActionService {
  private readonly _template = signal<TemplateRef<unknown> | null>(null);
  readonly template = this._template.asReadonly();

  set(template: TemplateRef<unknown>): void {
    this._template.set(template);
  }

  clear(template: TemplateRef<unknown>): void {
    if (this._template() === template) {
      this._template.set(null);
    }
  }
}

@Directive({
  selector: 'ng-template[revomedTopbarAction]',
})
export class TopbarAction implements OnDestroy {
  private readonly template = inject(TemplateRef) as TemplateRef<unknown>;
  private readonly service = inject(TopbarActionService);

  constructor() {
    this.service.set(this.template);
  }

  ngOnDestroy(): void {
    this.service.clear(this.template);
  }
}
