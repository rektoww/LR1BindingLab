namespace WpfBindingLab.Resources {
    using System;
    
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    internal class Strings {
        
        private static global::System.Resources.ResourceManager resourceMan;
        
        private static global::System.Globalization.CultureInfo resourceCulture;
        
        [global::System.Diagnostics.CodeAnalysis.SuppressMessageAttribute("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal Strings() {
        }
        
        /// <summary>
        ///   Возвращает кэшированный экземпляр ResourceManager, использованный этим классом.
        /// </summary>
        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        internal static global::System.Resources.ResourceManager ResourceManager {
            get {
                if (object.ReferenceEquals(resourceMan, null)) {
                    global::System.Resources.ResourceManager temp = new global::System.Resources.ResourceManager("WpfBindingLab.Resources.Strings", typeof(Strings).Assembly);
                    resourceMan = temp;
                }
                return resourceMan;
            }
        }
        
        /// <summary>
        ///   Перезаписывает свойство CurrentUICulture текущего потока для всех
        ///   обращений к ресурсу с помощью этого класса ресурса со строгой типизацией.
        /// </summary>
        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        internal static global::System.Globalization.CultureInfo Culture {
            get {
                return resourceCulture;
            }
            set {
                resourceCulture = value;
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Нажмите Tab для применения изменений.
        /// </summary>
        internal static string Common_PressTab {
            get {
                return ResourceManager.GetString("Common_PressTab", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Это значение видит ViewModel.
        /// </summary>
        internal static string Default_CurrentValue_Help {
            get {
                return ResourceManager.GetString("Default_CurrentValue_Help", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Текущее значение свойства в ViewModel:.
        /// </summary>
        internal static string Default_CurrentValue_Title {
            get {
                return ResourceManager.GetString("Default_CurrentValue_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Питер Паркер.
        /// </summary>
        internal static string Default_PeterName {
            get {
                return ResourceManager.GetString("Default_PeterName", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на По умолчанию Mode=OneWay - только чтение.
        /// </summary>
        internal static string Default_TextBlock_Help {
            get {
                return ResourceManager.GetString("Default_TextBlock_Help", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на TextBlock (привязка по умолчанию = OneWay):.
        /// </summary>
        internal static string Default_TextBlock_Title {
            get {
                return ResourceManager.GetString("Default_TextBlock_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на По умолчанию Mode=TwoWay - можно редактировать.
        /// </summary>
        internal static string Default_TextBox_Help {
            get {
                return ResourceManager.GetString("Default_TextBox_Help", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на TextBox (привязка по умолчанию = TwoWay):.
        /// </summary>
        internal static string Default_TextBox_Title {
            get {
                return ResourceManager.GetString("Default_TextBox_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Привязка по умолчанию (Default Binding).
        /// </summary>
        internal static string Default_Title {
            get {
                return ResourceManager.GetString("Default_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на WPF Binding Lab.
        /// </summary>
        internal static string MainWindow_Title {
            get {
                return ResourceManager.GetString("MainWindow_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Изменить значение в VM.
        /// </summary>
        internal static string OneTime_ChangeValue {
            get {
                return ResourceManager.GetString("OneTime_ChangeValue", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Текущее значение в ViewModel:.
        /// </summary>
        internal static string OneTime_CurrentValue_Title {
            get {
                return ResourceManager.GetString("OneTime_CurrentValue_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Это OneTime binding. Загрузилось один раз и больше не обновляется автоматически.
        /// </summary>
        internal static string OneTime_TextBox_Help {
            get {
                return ResourceManager.GetString("OneTime_TextBox_Help", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на TextBox с OneTime привязкой:.
        /// </summary>
        internal static string OneTime_TextBox_Title {
            get {
                return ResourceManager.GetString("OneTime_TextBox_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на OneTime Binding Demo.
        /// </summary>
        internal static string OneTime_Title {
            get {
                return ResourceManager.GetString("OneTime_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Обновить TextBox вручную.
        /// </summary>
        internal static string OneTime_UpdateTextBox {
            get {
                return ResourceManager.GetString("OneTime_UpdateTextBox", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Изменить статус (ViewModel → View).
        /// </summary>
        internal static string OneWay_ChangeStatus {
            get {
                return ResourceManager.GetString("OneWay_ChangeStatus", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Сбросить значения.
        /// </summary>
        internal static string OneWay_ResetValues {
            get {
                return ResourceManager.GetString("OneWay_ResetValues", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Mode=OneWay - данные только из ViewModel.
        /// </summary>
        internal static string OneWay_Section1_Help1 {
            get {
                return ResourceManager.GetString("OneWay_Section1_Help1", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Нельзя изменить через интерфейс.
        /// </summary>
        internal static string OneWay_Section1_Help2 {
            get {
                return ResourceManager.GetString("OneWay_Section1_Help2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на 1. TextBlock (только чтение):.
        /// </summary>
        internal static string OneWay_Section1_Title {
            get {
                return ResourceManager.GetString("OneWay_Section1_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Текущее значение: {0}%.
        /// </summary>
        internal static string OneWay_Section2_CurrentValue_Format {
            get {
                return ResourceManager.GetString("OneWay_Section2_CurrentValue_Format", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Mode=OneWay - показывает прогресс из ViewModel.
        /// </summary>
        internal static string OneWay_Section2_Help1 {
            get {
                return ResourceManager.GetString("OneWay_Section2_Help1", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Нельзя перемещать мышкой (только отображение).
        /// </summary>
        internal static string OneWay_Section2_Help2 {
            get {
                return ResourceManager.GetString("OneWay_Section2_Help2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на 2. ProgressBar (только отображение прогресса):.
        /// </summary>
        internal static string OneWay_Section2_Title {
            get {
                return ResourceManager.GetString("OneWay_Section2_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Оба свойства (StatusMessage и StatusColor) привязаны как OneWay.
        /// </summary>
        internal static string OneWay_Section3_Help {
            get {
                return ResourceManager.GetString("OneWay_Section3_Help", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Последнее обновление: {0:HH:mm:ss}.
        /// </summary>
        internal static string OneWay_Section3_LastUpdate_Format {
            get {
                return ResourceManager.GetString("OneWay_Section3_LastUpdate_Format", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на 3. Динамический статус (данные меняются в ViewModel):.
        /// </summary>
        internal static string OneWay_Section3_Title {
            get {
                return ResourceManager.GetString("OneWay_Section3_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Только показывает значение.
        /// </summary>
        internal static string OneWay_Section4_ProgressHelp {
            get {
                return ResourceManager.GetString("OneWay_Section4_ProgressHelp", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на ProgressBar (OneWay):.
        /// </summary>
        internal static string OneWay_Section4_ProgressTitle {
            get {
                return ResourceManager.GetString("OneWay_Section4_ProgressTitle", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Можно двигать --&gt; меняет свойство.
        /// </summary>
        internal static string OneWay_Section4_SliderHelp {
            get {
                return ResourceManager.GetString("OneWay_Section4_SliderHelp", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Slider (TwoWay):.
        /// </summary>
        internal static string OneWay_Section4_SliderTitle {
            get {
                return ResourceManager.GetString("OneWay_Section4_SliderTitle", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Slider меняет ProgressValue → ProgressBar автоматически обновляется.
        /// </summary>
        internal static string OneWay_Section4_Summary {
            get {
                return ResourceManager.GetString("OneWay_Section4_Summary", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на 4. Сравнение: Slider (TwoWay) vs ProgressBar (OneWay):.
        /// </summary>
        internal static string OneWay_Section4_Title {
            get {
                return ResourceManager.GetString("OneWay_Section4_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Элементы только для отображения ( ViewModel --&gt; View).
        /// </summary>
        internal static string OneWay_Subtitle {
            get {
                return ResourceManager.GetString("OneWay_Subtitle", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Односторонние привязки (OneWay Binding).
        /// </summary>
        internal static string OneWay_Title {
            get {
                return ResourceManager.GetString("OneWay_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Привязка по умолчанию.
        /// </summary>
        internal static string Tab_DefaultBinding {
            get {
                return ResourceManager.GetString("Tab_DefaultBinding", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Одноразовая привязка.
        /// </summary>
        internal static string Tab_OneTimeBinding {
            get {
                return ResourceManager.GetString("Tab_OneTimeBinding", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Односторонние привязки.
        /// </summary>
        internal static string Tab_OneWayBinding {
            get {
                return ResourceManager.GetString("Tab_OneWayBinding", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Триггеры.
        /// </summary>
        internal static string Tab_Triggers {
            get {
                return ResourceManager.GetString("Tab_Triggers", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Двухсторонняя привязка.
        /// </summary>
        internal static string Tab_TwoWayBinding {
            get {
                return ResourceManager.GetString("Tab_TwoWayBinding", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Активный.
        /// </summary>
        internal static string Triggers_Active {
            get {
                return ResourceManager.GetString("Triggers_Active", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Администратор.
        /// </summary>
        internal static string Triggers_Admin {
            get {
                return ResourceManager.GetString("Triggers_Admin", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на ⭐ Админ активен!.
        /// </summary>
        internal static string Triggers_AdminActive {
            get {
                return ResourceManager.GetString("Triggers_AdminActive", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Счётчик кликов:.
        /// </summary>
        internal static string Triggers_ClickCounter {
            get {
                return ResourceManager.GetString("Triggers_ClickCounter", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Кликни меня! (счёт: 0).
        /// </summary>
        internal static string Triggers_ClickMe {
            get {
                return ResourceManager.GetString("Triggers_ClickMe", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Введите текст: .
        /// </summary>
        internal static string Triggers_EnterText {
            get {
                return ResourceManager.GetString("Triggers_EnterText", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Триггеры сброшены.
        /// </summary>
        internal static string Triggers_MessageBox_ResetCaption {
            get {
                return ResourceManager.GetString("Triggers_MessageBox_ResetCaption", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Все триггеры сброшены к исходному состоянию.\n\nПроверьте работу каждого типа триггеров заново!.
        /// </summary>
        internal static string Triggers_MessageBox_ResetMessage {
            get {
                return ResourceManager.GetString("Triggers_MessageBox_ResetMessage", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Наведи на меня мышку или нажми.
        /// </summary>
        internal static string Triggers_PropertyButton {
            get {
                return ResourceManager.GetString("Triggers_PropertyButton", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Сбросить всё.
        /// </summary>
        internal static string Triggers_ResetAll {
            get {
                return ResourceManager.GetString("Triggers_ResetAll", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Реагирует на изменение свойств DependencyProperty элемента.
        /// </summary>
        internal static string Triggers_Section1_Description {
            get {
                return ResourceManager.GetString("Triggers_Section1_Description", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • При наведении мыши: цвет меняется на зелёный.
        /// </summary>
        internal static string Triggers_Section1_Point1 {
            get {
                return ResourceManager.GetString("Triggers_Section1_Point1", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • При нажатии: цвет меняется на красный, кнопка уменьшается.
        /// </summary>
        internal static string Triggers_Section1_Point2 {
            get {
                return ResourceManager.GetString("Triggers_Section1_Point2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • Property Trigger работает со свойствами самого элемента (IsMouseOver, IsPressed).
        /// </summary>
        internal static string Triggers_Section1_Point3 {
            get {
                return ResourceManager.GetString("Triggers_Section1_Point3", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на 1. Property Trigger (триггер свойств):.
        /// </summary>
        internal static string Triggers_Section1_Title {
            get {
                return ResourceManager.GetString("Triggers_Section1_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Реагирует на изменение данных из привязки (Binding).
        /// </summary>
        internal static string Triggers_Section2_Description {
            get {
                return ResourceManager.GetString("Triggers_Section2_Description", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • Data Trigger проверяет .
        /// </summary>
        internal static string Triggers_Section2_Point1_Part1 {
            get {
                return ResourceManager.GetString("Triggers_Section2_Point1_Part1", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на данные из привязки.
        /// </summary>
        internal static string Triggers_Section2_Point1_Part2 {
            get {
                return ResourceManager.GetString("Triggers_Section2_Point1_Part2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на  (UserInput.Length).
        /// </summary>
        internal static string Triggers_Section2_Point1_Part3 {
            get {
                return ResourceManager.GetString("Triggers_Section2_Point1_Part3", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • Цвет меняется в зависимости от длины текста (красный = 0, жёлтый = 3, зелёный = 6).
        /// </summary>
        internal static string Triggers_Section2_Point2 {
            get {
                return ResourceManager.GetString("Triggers_Section2_Point2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • Связь с ViewModel: при изменении UserInput → триггер срабатывает.
        /// </summary>
        internal static string Triggers_Section2_Point3 {
            get {
                return ResourceManager.GetString("Triggers_Section2_Point3", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на 2. Data Trigger (триггер данных):.
        /// </summary>
        internal static string Triggers_Section2_Title {
            get {
                return ResourceManager.GetString("Triggers_Section2_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Срабатывает при выполнении НЕСКОЛЬКИХ условий одновременно.
        /// </summary>
        internal static string Triggers_Section3_Description {
            get {
                return ResourceManager.GetString("Triggers_Section3_Description", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • MultiDataTrigger проверяет .
        /// </summary>
        internal static string Triggers_Section3_Point1_Part1 {
            get {
                return ResourceManager.GetString("Triggers_Section3_Point1_Part1", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на несколько условий.
        /// </summary>
        internal static string Triggers_Section3_Point1_Part2 {
            get {
                return ResourceManager.GetString("Triggers_Section3_Point1_Part2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на  из ViewModel.
        /// </summary>
        internal static string Triggers_Section3_Point1_Part3 {
            get {
                return ResourceManager.GetString("Triggers_Section3_Point1_Part3", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • Кнопка становится &quot;золотой&quot; только если ОБА флажка включены.
        /// </summary>
        internal static string Triggers_Section3_Point2 {
            get {
                return ResourceManager.GetString("Triggers_Section3_Point2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • Пример реального использования: особые права доступа.
        /// </summary>
        internal static string Triggers_Section3_Point3 {
            get {
                return ResourceManager.GetString("Triggers_Section3_Point3", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на 3. MultiDataTrigger (мульти-триггер данных):.
        /// </summary>
        internal static string Triggers_Section3_Title {
            get {
                return ResourceManager.GetString("Triggers_Section3_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Срабатывает при возникновении события, часто с анимацией.
        /// </summary>
        internal static string Triggers_Section4_Description {
            get {
                return ResourceManager.GetString("Triggers_Section4_Description", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • Event Trigger срабатывает на .
        /// </summary>
        internal static string Triggers_Section4_Point1_Part1 {
            get {
                return ResourceManager.GetString("Triggers_Section4_Point1_Part1", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на события.
        /// </summary>
        internal static string Triggers_Section4_Point1_Part2 {
            get {
                return ResourceManager.GetString("Triggers_Section4_Point1_Part2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на  (MouseEnter, Click).
        /// </summary>
        internal static string Triggers_Section4_Point1_Part3 {
            get {
                return ResourceManager.GetString("Triggers_Section4_Point1_Part3", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • При наведении: плавное изменение цвета за 0.3 секунды.
        /// </summary>
        internal static string Triggers_Section4_Point2 {
            get {
                return ResourceManager.GetString("Triggers_Section4_Point2", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • При клике: анимация увеличения/уменьшения.
        /// </summary>
        internal static string Triggers_Section4_Point3 {
            get {
                return ResourceManager.GetString("Triggers_Section4_Point3", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на • Data Trigger меняет цвет индикатора в зависимости от счётчика.
        /// </summary>
        internal static string Triggers_Section4_Point4 {
            get {
                return ResourceManager.GetString("Triggers_Section4_Point4", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на 4. Event Trigger (триггер событий):.
        /// </summary>
        internal static string Triggers_Section4_Title {
            get {
                return ResourceManager.GetString("Triggers_Section4_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Специальная кнопка.
        /// </summary>
        internal static string Triggers_SpecialButton {
            get {
                return ResourceManager.GetString("Triggers_SpecialButton", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Автоматическое изменение свойств при выполнении условий.
        /// </summary>
        internal static string Triggers_Subtitle {
            get {
                return ResourceManager.GetString("Triggers_Subtitle", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Триггеры (Triggers) в WPF.
        /// </summary>
        internal static string Triggers_Title {
            get {
                return ResourceManager.GetString("Triggers_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Переключить Активность.
        /// </summary>
        internal static string Triggers_ToggleActive {
            get {
                return ResourceManager.GetString("Triggers_ToggleActive", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Переключить Администратора.
        /// </summary>
        internal static string Triggers_ToggleAdmin {
            get {
                return ResourceManager.GetString("Triggers_ToggleAdmin", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Что здесь происходит:.
        /// </summary>
        internal static string Triggers_WhatHappens {
            get {
                return ResourceManager.GetString("Triggers_WhatHappens", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Привязано к: SpiderText.
        /// </summary>
        internal static string TwoWay_BoundToSpiderText {
            get {
                return ResourceManager.GetString("TwoWay_BoundToSpiderText", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Изменить свойство из кода.
        /// </summary>
        internal static string TwoWay_ChangeFromCode {
            get {
                return ResourceManager.GetString("TwoWay_ChangeFromCode", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Это значение видит ViewModel.
        /// </summary>
        internal static string TwoWay_CurrentValue_Help {
            get {
                return ResourceManager.GetString("TwoWay_CurrentValue_Help", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Текущее значение свойства SpiderText в ViewModel:.
        /// </summary>
        internal static string TwoWay_CurrentValue_Title {
            get {
                return ResourceManager.GetString("TwoWay_CurrentValue_Title", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Паук слева:.
        /// </summary>
        internal static string TwoWay_LeftSpider {
            get {
                return ResourceManager.GetString("TwoWay_LeftSpider", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Сбросить текст.
        /// </summary>
        internal static string TwoWay_Reset {
            get {
                return ResourceManager.GetString("TwoWay_Reset", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Паук справа:.
        /// </summary>
        internal static string TwoWay_RightSpider {
            get {
                return ResourceManager.GetString("TwoWay_RightSpider", resourceCulture);
            }
        }
        
        /// <summary>
        ///   Ищет локализованную строку, похожую на Двухсторонняя привязка (TwoWay Binding).
        /// </summary>
        internal static string TwoWay_Title {
            get {
                return ResourceManager.GetString("TwoWay_Title", resourceCulture);
            }
        }
    }
}
