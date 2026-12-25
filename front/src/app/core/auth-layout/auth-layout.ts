import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'revomed-auth-layout',
  imports: [RouterOutlet],
  template: `
    <main class="flex min-h-screen items-center justify-center p-4">
      <div class="flex w-full max-w-xs flex-col">
        <router-outlet />
      </div>
    </main>
  `,
})
export default class AuthLayout {}
