using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using CodingSeb.Localization;
using CodingSeb.Localization.Loaders;

namespace WpfBindingLab
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            InitializeLocalization();
            base.OnStartup(e);
        }

        private static void InitializeLocalization()
        {
            // Загружаем json файл с языками
            LocalizationLoader.Instance.FileLanguageLoaders.Add(new JsonFileLoader());

            var locDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Localization");
            if (Directory.Exists(locDir))
                LocalizationLoader.Instance.AddDirectory(locDir);

            // Применяем язык
            var savedLanguage = LanguagePreference.Load();
            if (!string.IsNullOrWhiteSpace(savedLanguage))
            {
                Loc.Instance.CurrentLanguage = savedLanguage.Trim();
                return;
            }

            var osLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var available = Loc.Instance.AvailableLanguages;
            Loc.Instance.CurrentLanguage = available.Contains(osLang) ? osLang : (available.Contains("ru") ? "ru" : available.FirstOrDefault() ?? "en");
        }
    }

    internal static class LanguagePreference
    {
        private static string PrefFilePath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WpfBindingLab",
                "language.txt");

        public static string Load()
        {
            try
            {
                return File.Exists(PrefFilePath) ? File.ReadAllText(PrefFilePath).Trim() : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public static void Save(string languageId)
        {
            try
            {
                var dir = Path.GetDirectoryName(PrefFilePath);
                if (!string.IsNullOrWhiteSpace(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllText(PrefFilePath, languageId?.Trim() ?? string.Empty);
            }
            catch
            {
                // игнорим ошибки сохранения, пусть работает прилжение дальше
            }
        }
    }
}
