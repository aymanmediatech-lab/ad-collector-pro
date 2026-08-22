import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import { TranslationService } from './core/services/translation.service';
import { NavBar } from './shared/components/nav-bar/nav-bar';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, NavBar],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  // Injected here (rather than lazily wherever a component first needs it)
  // so <html dir/lang> is set from localStorage before first paint, not
  // whenever some deeper component happens to construct the service.
  private readonly translation = inject(TranslationService);
}
