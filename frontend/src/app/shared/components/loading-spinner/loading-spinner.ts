import { Component, input } from '@angular/core';

@Component({
  selector: 'app-loading-spinner',
  imports: [],
  templateUrl: './loading-spinner.html',
})
export class LoadingSpinner {
  readonly label = input('Loading…');
}
