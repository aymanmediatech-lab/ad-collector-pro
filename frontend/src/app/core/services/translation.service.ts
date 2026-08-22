import { Injectable, computed, effect, signal } from '@angular/core';

import { AppLang, TRANSLATIONS } from '../i18n/translations';

const STORAGE_KEY = 'acp-lang';

/**
 * Lightweight i18n layer for Arabic (RTL) / English (LTR). Signal-backed
 * so any component reading `lang()` or calling `t()` in a template
 * re-renders automatically when the language changes -- no ngx-translate,
 * no @angular/localize rebuild step, just a flat dictionary (see
 * core/i18n/translations.ts) and a couple of Signals.
 */
@Injectable({ providedIn: 'root' })
export class TranslationService {
  readonly lang = signal<AppLang>(this.readInitialLang());
  readonly isRtl = computed(() => this.lang() === 'ar');

  constructor() {
    // Keeps <html dir/lang> in sync with the current language, including
    // on first load -- runs once immediately, then again on every toggle.
    effect(() => {
      const lang = this.lang();
      if (typeof document !== 'undefined') {
        document.documentElement.dir = lang === 'ar' ? 'rtl' : 'ltr';
        document.documentElement.lang = lang;
      }
    });
  }

  setLang(lang: AppLang): void {
    this.lang.set(lang);
    try {
      localStorage.setItem(STORAGE_KEY, lang);
    } catch {
      // Private browsing / storage disabled -- language just won't persist.
    }
  }

  toggle(): void {
    this.setLang(this.lang() === 'en' ? 'ar' : 'en');
  }

  /**
   * Looks up a dotted key in the current language, falling back to English,
   * then the key itself. `params` fills in `{placeholder}` tokens (e.g.
   * `t('results.cachedBadge', { hours: 3 })`) -- kept to simple string
   * substitution rather than a full ICU MessageFormat, since nothing in this
   * app's copy needs plural rules beyond what the Arabic strings already
   * spell out literally.
   */
  t(key: string, params?: Record<string, string | number>): string {
    const template = TRANSLATIONS[this.lang()][key] ?? TRANSLATIONS.en[key] ?? key;
    if (!params) {
      return template;
    }
    return Object.entries(params).reduce(
      (text, [name, value]) => text.replaceAll(`{${name}}`, String(value)),
      template,
    );
  }

  private readInitialLang(): AppLang {
    try {
      const stored = localStorage.getItem(STORAGE_KEY);
      if (stored === 'ar' || stored === 'en') {
        return stored;
      }
    } catch {
      // Storage inaccessible -- fall through to default.
    }
    return 'en';
  }
}
