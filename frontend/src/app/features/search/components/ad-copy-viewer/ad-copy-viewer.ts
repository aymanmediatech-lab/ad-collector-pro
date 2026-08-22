import { Component, computed, inject, input, output, signal } from '@angular/core';

import { TranslationService } from '../../../../core/services/translation.service';
import { WinningAd } from '../../../../core/models/winning-ad.model';

/**
 * Full ad copy in a modal, with a one-click copy button (project §3 item 9 /
 * §19). Purely presentational -- the parent (AdCard) owns open/closed state.
 */
@Component({
  selector: 'app-ad-copy-viewer',
  imports: [],
  templateUrl: './ad-copy-viewer.html',
})
export class AdCopyViewer {
  protected readonly translation = inject(TranslationService);

  readonly ad = input.required<WinningAd>();
  readonly open = input(false);
  readonly closed = output<void>();

  protected readonly justCopied = signal(false);

  protected readonly copyText = computed(() => {
    const ad = this.ad();
    const lines = [ad.headline, ad.primaryText, ad.description, ad.callToAction ? `CTA: ${ad.callToAction}` : null];
    return lines.filter((line): line is string => !!line?.trim()).join('\n\n');
  });

  protected async copyToClipboard(): Promise<void> {
    try {
      await navigator.clipboard.writeText(this.copyText());
      this.justCopied.set(true);
      setTimeout(() => this.justCopied.set(false), 2000);
    } catch {
      // Clipboard API can be denied by browser permissions/insecure
      // context -- fail silently rather than throw into the UI; the text
      // is still fully visible and selectable for a manual copy.
    }
  }

  protected onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.closed.emit();
    }
  }
}
