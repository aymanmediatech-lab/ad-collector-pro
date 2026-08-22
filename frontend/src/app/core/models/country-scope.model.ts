/** Options for the Country Selector -- mirrors AdCollectorPro.Application.Searches.CountryScopes on the backend. */
export interface CountryScopeOption {
  value: string;
  /** Dotted key into TranslationService -- labels (incl. flag emoji) are localized, not hardcoded here. */
  labelKey: string;
}

export const COUNTRY_SCOPE_OPTIONS: readonly CountryScopeOption[] = [
  { value: '', labelKey: 'country.default' },
  { value: 'EG', labelKey: 'country.eg' },
  { value: 'SA', labelKey: 'country.sa' },
  { value: 'AE', labelKey: 'country.ae' },
  { value: 'KW', labelKey: 'country.kw' },
  { value: 'QA', labelKey: 'country.qa' },
  { value: 'GCC', labelKey: 'country.gcc' },
  { value: 'GLOBAL', labelKey: 'country.global' },
];
