using System.Collections.Generic;

// Ключ — русский текст, значения — украинский и английский.
static class L
{
    public static int Cur = 2; // 0 русский, 1 украинский, 2 английский
    public static readonly List<string> Missing = new List<string>();

    public static bool Has(string s) { return s != null && D.ContainsKey(s); }
    public static string T(string s)
    {
        string[] v;
        if (!D.TryGetValue(s, out v)) { if (!Missing.Contains(s)) Missing.Add(s); return s; }
        return Cur == 0 ? s : v[Cur - 1];
    }

    static readonly Dictionary<string, string[]> D = new Dictionary<string, string[]>
    {
        { "Режим ожидания", new[] { "Режим очікування", "Standby" } },
        { "Активный режим", new[] { "Активний режим", "Active" } },
        { "режим ожидания", new[] { "режим очікування", "standby" } },
        { "Видеокарта в режиме ожидания", new[] { "Відеокарта в режимі очікування", "Graphics card in standby" } },
        { "Энергопотребление минимальное. Показатели отобразятся после перехода видеокарты в активный режим.", new[] { "Енергоспоживання мінімальне. Показники відобразяться після переходу відеокарти в активний режим.", "Power consumption is minimal. Readings will appear when the graphics card becomes active." } },
        { "Процессы, использующие видеокарту", new[] { "Процеси, що використовують відеокарту", "Processes using the graphics card" } },
        { "Нет активных процессов", new[] { "Немає активних процесів", "No active processes" } },
        { "Процессы", new[] { "Процеси", "Processes" } },
        { "Название процесса и путь к файлу", new[] { "Назва процесу та шлях до файлу", "Process name and file path" } },
        { "Путь недоступен", new[] { "Шлях недоступний", "Path not available" } },
        { "Мощность", new[] { "Потужність", "Power draw" } },
        { "Температура", new[] { "Температура", "Temperature" } },
        { "Частота ядра", new[] { "Частота ядра", "Core clock" } },
        { "Вт", new[] { "Вт", "W" } },
        { "МГц", new[] { "МГц", "MHz" } },
        { " МГц", new[] { " МГц", " MHz" } },
        { "Открыть", new[] { "Відкрити", "Open" } },
        { "Выход", new[] { "Вихід", "Exit" } },
        { "Тихий", new[] { "Тихий", "Quiet" } },
        { "Средний", new[] { "Середній", "Balanced" } },
        { "Стандартный", new[] { "Стандартний", "Standard" } },
        { "Стандартный, без ограничений", new[] { "Стандартний, без обмежень", "Standard, no limit" } },
        { "Тихий, до ", new[] { "Тихий, до ", "Quiet, up to " } },
        { "Средний, до ", new[] { "Середній, до ", "Balanced, up to " } },
        { "до ", new[] { "до ", "up to " } },
        { "Предел ", new[] { "Межа ", "Limit " } },
        { "Не действует", new[] { "Не діє", "Not in effect" } },
        { "Без ограничений", new[] { "Без обмежень", "No limit" } },
        { "без ограничений", new[] { "без обмежень", "no limit" } },
        { "ограничение не действует", new[] { "обмеження не діє", "limit not in effect" } },
        { "Определение модели…", new[] { "Визначення моделі…", "Detecting model…" } },
        { "Видеокарта NVIDIA не обнаружена", new[] { "Відеокарту NVIDIA не виявлено", "No NVIDIA graphics card detected" } },
        { "Убедитесь, что видеокарта включена и драйвер NVIDIA установлен, затем перезапустите программу.", new[] { "Переконайтеся, що відеокарту ввімкнено та драйвер NVIDIA встановлено, потім перезапустіть програму.", "Make sure that the graphics card is enabled and the NVIDIA driver is installed, then restart the application." } },
        { "Ограничение частоты не поддерживается этой видеокартой.", new[] { "Обмеження частоти не підтримується цією відеокартою.", "Clock limits are not supported by this graphics card." } },
        { "Команда отклонена драйвером: ", new[] { "Команду відхилено драйвером: ", "Command rejected by the driver: " } },
        { "Не удалось сохранить параметр: ", new[] { "Не вдалося зберегти параметр: ", "Failed to save the setting: " } },
        { "Ограничение применено драйвером", new[] { "Обмеження застосовано драйвером", "The limit has been applied by the driver" } },
        { "Ограничение отклонено драйвером", new[] { "Обмеження відхилено драйвером", "The limit was rejected by the driver" } },
        { "Установлен предел ", new[] { "Встановлено межу ", "Limit set to " } },
        { " МГц, фактическая частота ядра ", new[] { " МГц, фактична частота ядра ", " MHz, actual core clock " } },
        { "Ограничение частоты не установлено", new[] { "Обмеження частоти не встановлено", "No clock limit is set" } },
        { "Отключено. После перезагрузки ограничение не сохраняется", new[] { "Вимкнено. Після перезавантаження обмеження не зберігається", "Disabled. The limit is not retained after a restart" } },
        { "В области уведомлений, с пределом частоты ", new[] { "В області сповіщень, з межею частоти ", "In the notification area, with the clock limited to " } },
        { "В области уведомлений", new[] { "В області сповіщень", "In the notification area" } },
        { "Функция Dynamic Boost не обнаружена", new[] { "Функцію Dynamic Boost не виявлено", "Dynamic Boost was not detected" } },
        { "Функция Dynamic Boost отключена", new[] { "Функцію Dynamic Boost вимкнено", "Dynamic Boost is disabled" } },
        { "Отключает функцию Dynamic Boost, повышающую предел мощности видеокарты", new[] { "Вимикає функцію Dynamic Boost, що підвищує межу потужності відеокарти", "Disables Dynamic Boost, which raises the graphics card power limit" } },
        { "Отключение Dynamic Boost…", new[] { "Вимкнення Dynamic Boost…", "Disabling Dynamic Boost…" } },
        { "Включение Dynamic Boost…", new[] { "Увімкнення Dynamic Boost…", "Enabling Dynamic Boost…" } },
        { "Не удалось настроить автозапуск: ", new[] { "Не вдалося налаштувати автозапуск: ", "Failed to configure startup: " } },
        { "Не удалось получить данные видеокарты: ", new[] { "Не вдалося отримати дані відеокарти: ", "Failed to read data from the graphics card: " } },
        { "Завершите работу предыдущей версии: щёлкните её значок в области уведомлений правой кнопкой мыши и выберите «Выход».", new[] { "Завершіть роботу попередньої версії: клацніть її значок в області сповіщень правою кнопкою миші та виберіть «Выход».", "Close the previous version: right-click its icon in the notification area and select “Выход” (Exit)." } },
        { "код ", new[] { "код ", "code " } },
        { "для завершения требуется перезагрузка", new[] { "для завершення потрібне перезавантаження", "a restart is required to complete the operation" } },
        { "Максимальная частота ядра", new[] { "Максимальна частота ядра", "Maximum core clock" } },
        { "Применить", new[] { "Застосувати", "Apply" } },
        { "Другое значение, МГц", new[] { "Інше значення, МГц", "Custom value, MHz" } },
        { "Другое значение", new[] { "Інше значення", "Custom value" } },
        { "Настройки", new[] { "Налаштування", "Settings" } },
        { "Снижение предела мощности", new[] { "Зниження межі потужності", "Reduced power limit" } },
        { "Запуск при входе в Windows", new[] { "Запуск під час входу у Windows", "Start at Windows sign-in" } },
        { "Назад", new[] { "Назад", "Back" } },
        { "Тема", new[] { "Тема", "Theme" } },
        { "Тёмная", new[] { "Темна", "Dark" } },
        { "Светлая", new[] { "Світла", "Light" } },
        { "Системная", new[] { "Системна", "System" } },
        { "Загрузка", new[] { "Завантаження", "Utilization" } },
        { "предел ", new[] { "межа ", "limit " } },
        { "память ", new[] { "пам’ять ", "memory " } },
        { "норма", new[] { "норма", "normal" } },
        { "повышенная", new[] { "підвищена", "elevated" } },
        { "критическая", new[] { "критична", "critical" } },
        { "без нагрузки", new[] { "без навантаження", "idle" } },
        { "под нагрузкой", new[] { "під навантаженням", "in use" } },
        { "Снижение частоты уменьшает нагрев и энергопотребление", new[] { "Зниження частоти зменшує нагрівання та енергоспоживання", "A lower clock reduces heat and power consumption" } },
        { "Язык, оформление и автозапуск", new[] { "Мова, оформлення та автозапуск", "Language, appearance and startup" } },
        { "Компактный режим", new[] { "Компактний режим", "Compact mode" } },
        { "Узкое окно, показатели в два ряда", new[] { "Вузьке вікно, показники у два ряди", "Narrow window with readings in two rows" } },
        { "Язык", new[] { "Мова", "Language" } },
    };
}
