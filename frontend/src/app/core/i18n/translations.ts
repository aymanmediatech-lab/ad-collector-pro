/**
 * Flat, dotted-key translation dictionaries for the two supported UI
 * languages. Kept as a plain object (not ngx-translate/@angular/localize)
 * so the whole i18n layer is a small Signal-backed service -- see
 * TranslationService.
 */
export type AppLang = 'en' | 'ar';

export const TRANSLATIONS: Record<AppLang, Record<string, string>> = {
  en: {
    // Nav
    'nav.brand': 'Ad Collector Pro',
    'nav.search': 'Search',
    'nav.saved': 'Saved Ads',
    'nav.langToggle': 'العربية',

    // Hero
    'hero.badge': '⚡ Meta Ad Intelligence Engine',
    'hero.title': 'Spy on competitor ads. Find the winners.',
    'hero.subtitle':
      "Find long-running competitor ads and see which creatives look like potential winners.",

    // Search bar
    'search.queryLabel': 'Page name, handle, URL, or Page ID',
    'search.placeholder': 'Page name, Facebook/Instagram URL, or Page ID…',
    'search.errorRequired': 'Enter a page name, handle, URL, or Page ID.',
    'search.errorMaxLength': "That's too long -- 512 characters max.",
    'search.countryLabel': 'Country',
    'search.button': 'Search',
    'search.buttonLoading': 'Searching…',
    'search.suggestionsLabel': 'Popular:',

    // Country options
    'country.default': '🌐 Default (Egypt, Saudi Arabia, UAE)',
    'country.eg': '🇪🇬 Egypt',
    'country.sa': '🇸🇦 Saudi Arabia',
    'country.ae': '🇦🇪 UAE',
    'country.kw': '🇰🇼 Kuwait',
    'country.qa': '🇶🇦 Qatar',
    'country.gcc': '🌐 All Gulf',
    'country.global': '🌍 Global',

    // Results header
    'results.adsCollected': 'ads collected',
    'results.global': 'Global',
    'results.exportCsv': 'Export CSV',
    'results.exportJson': 'Export JSON',
    'results.cachedBadge': '⚡ Cached results from {hours}h ago',
    'results.cachedBadgeJustNow': '⚡ Cached results (checked moments ago)',
    'results.forceRefresh': 'Force Refresh',
    'results.forceRefreshing': 'Refreshing…',

    // Stats bar
    'stats.totalAds': 'Total Ads',
    'stats.videos': 'Videos',
    'stats.images': 'Images',
    'stats.topRunning': 'Top Running Duration',
    'stats.days': 'days',

    // Filters
    'filters.minDays': 'Min Days',
    'filters.sortBy': 'Sort by',
    'filters.media.all': 'All',
    'filters.media.video': 'Videos Only',
    'filters.media.image': 'Images Only',
    'filters.minDays.0': 'All (0+ days)',
    'filters.minDays.7': '7+ days',
    'filters.minDays.14': '14+ days',
    'filters.minDays.30': '30+ days',
    'filters.minDays.60': '60+ days (Winners)',
    'filters.sort.WinningScore': 'Winning Score',
    'filters.sort.RunningDays': 'Longest Running',
    'filters.sort.ActiveVariationCount': 'Most Variations',
    'filters.sort.StartDate': 'Newest',

    // Ad card
    'adCard.daysActive': 'days active',
    'adCard.variation': 'variation',
    'adCard.variations': 'variations',
    'adCard.viewCopy': 'View ad copy',
    'adCard.viewOnMeta': 'View on Meta',
    'adCard.downloadMedia': 'Download media',
    'adCard.save': 'Save for later',
    'adCard.unsave': 'Remove from saved',
    'adCard.previewUnavailable': 'Preview unavailable',
    'adCard.noCopy': 'No ad copy available.',

    // Ad copy modal
    'modal.title': 'Ad copy',
    'modal.headline': 'Headline',
    'modal.primaryText': 'Primary text',
    'modal.description': 'Description',
    'modal.cta': 'Call to action',
    'modal.copyButton': 'Copy ad copy',
    'modal.copied': 'Copied!',
    'modal.close': 'Close',

    // Empty states
    'empty.search.title': 'Search a page to get started',
    'empty.search.message':
      "Enter a competitor's Facebook page name, URL, or Page ID above to find their longest-running, highest-scale ads.",
    'empty.error.title': 'Something went wrong',
    'empty.failed.title': "Couldn't complete this search",
    'empty.failed.message': 'No advertiser could be resolved for that input.',
    'empty.noMatch.title': 'No ads match these filters',
    'empty.noMatch.message':
      'Try widening the Min Days filter, or see every ad this advertiser is currently running.',
    'empty.noMatch.action': 'Show All Ads',
    'empty.noWinning.title': 'No winning creatives found',
    'empty.noWinning.message':
      "This advertiser doesn't have any ads running 60+ days yet -- try again later, or search another page.",
    'empty.savedError.title': "Couldn't load saved ads",
    'empty.savedEmpty.title': 'No saved ads yet',
    'empty.savedEmpty.message': "Save a creative from the search results to see it here.",

    // Saved page
    'saved.title': 'Saved Ads',
    'saved.subtitle': "Creatives you've bookmarked for later review.",
    'saved.loading': 'Loading saved ads…',
  },
  ar: {
    // Nav
    'nav.brand': 'أد كوليكتور برو',
    'nav.search': 'بحث',
    'nav.saved': 'الإعلانات المحفوظة',
    'nav.langToggle': 'EN',

    // Hero
    'hero.badge': '⚡ منصة ذكاء وتجسس إعلانات ميتا',
    'hero.title': 'تجسّس على إعلانات منافسيك. اكتشف الإعلانات الرابحة.',
    'hero.subtitle': 'اعثر على إعلانات المنافسين طويلة الأمد واكتشف الإعلانات الأكثر احتمالاً للنجاح.',

    // Search bar
    'search.queryLabel': 'اسم الصفحة، أو الرابط، أو معرّف الصفحة',
    'search.placeholder': 'اسم الصفحة، رابط فيسبوك/انستجرام، أو معرّف الصفحة…',
    'search.errorRequired': 'أدخل اسم الصفحة أو الرابط أو معرّف الصفحة.',
    'search.errorMaxLength': 'النص طويل جدًا -- الحد الأقصى 512 حرفًا.',
    'search.countryLabel': 'الدولة',
    'search.button': 'بحث',
    'search.buttonLoading': 'جارٍ البحث…',
    'search.suggestionsLabel': 'الأكثر بحثًا:',

    // Country options
    'country.default': '🌐 افتراضي (مصر، السعودية، الإمارات)',
    'country.eg': '🇪🇬 مصر',
    'country.sa': '🇸🇦 السعودية',
    'country.ae': '🇦🇪 الإمارات',
    'country.kw': '🇰🇼 الكويت',
    'country.qa': '🇶🇦 قطر',
    'country.gcc': '🌐 كل الخليج',
    'country.global': '🌍 العالم',

    // Results header
    'results.adsCollected': 'إعلان تم تجميعه',
    'results.global': 'عالمي',
    'results.exportCsv': 'تصدير CSV',
    'results.exportJson': 'تصدير JSON',
    'results.cachedBadge': '⚡ نتائج مخزنة مؤقتاً (تم الفحص منذ {hours} ساعة)',
    'results.cachedBadgeJustNow': '⚡ نتائج مخزنة مؤقتاً (تم الفحص للتو)',
    'results.forceRefresh': 'تحديث البيانات الآن',
    'results.forceRefreshing': 'جارٍ التحديث…',

    // Stats bar
    'stats.totalAds': 'إجمالي الإعلانات',
    'stats.videos': 'فيديوهات',
    'stats.images': 'صور',
    'stats.topRunning': 'أطول مدة تشغيل',
    'stats.days': 'يوم',

    // Filters
    'filters.minDays': 'الحد الأدنى للأيام',
    'filters.sortBy': 'الترتيب حسب',
    'filters.media.all': 'الكل',
    'filters.media.video': 'فيديوهات فقط',
    'filters.media.image': 'صور فقط',
    'filters.minDays.0': 'الكل (0+ يوم)',
    'filters.minDays.7': '7+ أيام',
    'filters.minDays.14': '14+ يوم',
    'filters.minDays.30': '30+ يوم',
    'filters.minDays.60': '60+ يوم (الرابحة)',
    'filters.sort.WinningScore': 'نقاط الفوز',
    'filters.sort.RunningDays': 'الأطول تشغيلاً',
    'filters.sort.ActiveVariationCount': 'الأكثر تنوعًا',
    'filters.sort.StartDate': 'الأحدث',

    // Ad card
    'adCard.daysActive': 'يوم تشغيل',
    'adCard.variation': 'نسخة',
    'adCard.variations': 'نسخ',
    'adCard.viewCopy': 'عرض نص الإعلان',
    'adCard.viewOnMeta': 'عرض على ميتا',
    'adCard.downloadMedia': 'تحميل الوسائط',
    'adCard.save': 'حفظ لوقت لاحق',
    'adCard.unsave': 'إزالة من المحفوظات',
    'adCard.previewUnavailable': 'المعاينة غير متاحة',
    'adCard.noCopy': 'لا يوجد نص إعلاني متاح.',

    // Ad copy modal
    'modal.title': 'نص الإعلان',
    'modal.headline': 'العنوان',
    'modal.primaryText': 'النص الأساسي',
    'modal.description': 'الوصف',
    'modal.cta': 'دعوة لاتخاذ إجراء',
    'modal.copyButton': 'نسخ النص',
    'modal.copied': 'تم النسخ!',
    'modal.close': 'إغلاق',

    // Empty states
    'empty.search.title': 'ابحث عن صفحة للبدء',
    'empty.search.message':
      'أدخل اسم صفحة المنافس على فيسبوك، أو الرابط، أو معرّف الصفحة أعلاه للعثور على أطول إعلاناته تشغيلاً وأكبرها انتشارًا.',
    'empty.error.title': 'حدث خطأ ما',
    'empty.failed.title': 'تعذر إكمال هذا البحث',
    'empty.failed.message': 'تعذر التعرف على المعلن من هذا الإدخال.',
    'empty.noMatch.title': 'لا توجد إعلانات مطابقة لهذه الفلاتر',
    'empty.noMatch.message': 'جرّب توسيع فلتر الحد الأدنى للأيام، أو شاهد كل الإعلانات التي يعرضها هذا المعلن حاليًا.',
    'empty.noMatch.action': 'عرض كل الإعلانات',
    'empty.noWinning.title': 'لم يتم العثور على إعلانات رابحة',
    'empty.noWinning.message':
      'لا يوجد لدى هذا المعلن إعلانات تعمل منذ 60+ يومًا بعد -- حاول لاحقًا، أو ابحث عن صفحة أخرى.',
    'empty.savedError.title': 'تعذر تحميل الإعلانات المحفوظة',
    'empty.savedEmpty.title': 'لا توجد إعلانات محفوظة بعد',
    'empty.savedEmpty.message': 'احفظ إعلانًا من نتائج البحث لتراه هنا.',

    // Saved page
    'saved.title': 'الإعلانات المحفوظة',
    'saved.subtitle': 'الإعلانات التي حفظتها لمراجعتها لاحقًا.',
    'saved.loading': 'جارٍ تحميل الإعلانات المحفوظة…',
  },
};
