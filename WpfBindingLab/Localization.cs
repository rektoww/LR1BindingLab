using System;
using System.Globalization;
using System.Resources;
using System.Threading;
using System.Windows;

namespace WpfBindingLab
{
    public static class Localization
    {
        private static readonly ResourceManager ResourceManager =
            new ResourceManager("WpfBindingLab.Resources.Strings",
                               typeof(Localization).Assembly);

        // Событие, которое будет уведомлять об изменении языка
        public static event EventHandler LanguageChanged;

        public static string GetString(string key)
        {
            try
            {
                return ResourceManager.GetString(key, Thread.CurrentThread.CurrentUICulture) ?? key;
            }
            catch
            {
                return key;
            }
        }

        public static void SetLanguage(string cultureCode)
        {
            var culture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            // уедомляем , что язык изменился
            LanguageChanged?.Invoke(null, EventArgs.Empty);
        }
    }

    public class LocExtension : System.Windows.Markup.MarkupExtension
    {
        public string Key { get; set; }

        public LocExtension(string key)
        {
            Key = key;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Localization.GetString(Key);
        }
    }
}