using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;

namespace WpfBindingLab.Services
{
    public sealed class LocalizationService
    {
        private static readonly Lazy<LocalizationService> _instance = new(() => new LocalizationService());
        public static LocalizationService Instance => _instance.Value;

        private LocalizationService()
        {
            CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        }

        public event EventHandler CultureChanged;

        public CultureInfo CurrentCulture { get; private set; }

        public string this[string key] => GetString(key);

        public string GetString(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return string.Empty;

            var app = Application.Current;
            if (app == null)
                return key;

            var res = app.TryFindResource(key);
            return res?.ToString() ?? key;
        }

        public void SetCulture(string cultureName)
        {
            SetCulture(CultureInfo.GetCultureInfo(cultureName));
        }

        public void SetCulture(CultureInfo culture)
        {
            if (culture == null)
                throw new ArgumentNullException(nameof(culture));

            if (Equals(CurrentCulture, culture))
                return;

            CurrentCulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            var app = Application.Current;
            if (app != null)
            {
                var newDict = new ResourceDictionary
                {
                    Source = new Uri($"Resources/Localization/Strings.{culture.Name}.xaml", UriKind.Relative)
                };

                var merged = app.Resources.MergedDictionaries;
                var existing = merged
                    .Select((d, i) => new { Dict = d, Index = i })
                    .FirstOrDefault(x => IsLocalizationDictionary(x.Dict));

                if (existing != null)
                    merged[existing.Index] = newDict;
                else
                    merged.Add(newDict);
            }

            CultureChanged?.Invoke(this, EventArgs.Empty);
        }

        private static bool IsLocalizationDictionary(ResourceDictionary dict)
        {
            if (dict?.Source == null)
                return false;

            var src = dict.Source.OriginalString.Replace('\\', '/');
            return src.StartsWith("Resources/Localization/Strings.", StringComparison.OrdinalIgnoreCase);
        }
    }
}

