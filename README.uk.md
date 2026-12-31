<h1>
<picture>
  <source media="(prefers-color-scheme: light)" srcset="screenshots/logo-light.png">
  <img src="screenshots/logo-dark.png" width="360" alt="Dell Precision GPU Control">
</picture>
</h1>

<a href="https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/latest" title="Останній випуск"><img src="https://img.shields.io/github/v/release/modx-lab/Dell-Precision-GPU-Control?label=%D0%92%D0%B5%D1%80%D1%81%D1%96%D1%8F&amp;color=2f81f7&amp;logo=github&amp;logoColor=white" alt="Версія"></a>
<a href="https://github.com/modx-lab/Dell-Precision-GPU-Control/releases" title="Усі випуски"><img src="https://img.shields.io/github/downloads/modx-lab/Dell-Precision-GPU-Control/total?label=%D0%97%D0%B0%D0%B2%D0%B0%D0%BD%D1%82%D0%B0%D0%B6%D0%B5%D0%BD%D0%BD%D1%8F&amp;color=2ea043&amp;logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0id2hpdGUiIGQ9Ik0xMC41IDFoM3YxMWw0LTQgMiAyLTcuNSA3LjVMNC41IDEwbDItMiA0IDR6TTIgMTZoM3Y0aDE0di00aDN2N0gyeiIvPjwvc3ZnPg%3D%3D&amp;logoColor=white" alt="Завантаження"></a>
<a href="https://github.com/modx-lab/Dell-Precision-GPU-Control" title="Поставити зірку проєкту на GitHub"><img src="https://img.shields.io/github/stars/modx-lab/Dell-Precision-GPU-Control?style=flat&amp;label=%D0%97%D1%96%D1%80%D0%BA%D0%B8&amp;color=b77909&amp;logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0id2hpdGUiIGQ9Ik0xMiAxbDMuNCA3IDcuNiAxLjEtNS41IDUuNCAxLjMgNy42LTYuOC0zLjYtNi44IDMuNiAxLjMtNy42TDEgOS4xIDguNiA4eiIvPjwvc3ZnPg%3D%3D" alt="GitHub Зірки"></a>
<a href="LICENSE" title="Текст ліцензії"><img src="https://img.shields.io/github/license/modx-lab/Dell-Precision-GPU-Control?label=%D0%9B%D1%96%D1%86%D0%B5%D0%BD%D0%B7%D1%96%D1%8F&amp;color=8957e5&amp;logo=gnu&amp;logoColor=white" alt="Ліцензія"></a>

<a href="#вимоги-та-перший-запуск" title="Вимоги та перший запуск"><img src="https://img.shields.io/badge/Windows-x64-0078D4?logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0id2hpdGUiIGQ9Ik0xIDFoMTB2MTBIMXpNMTMgMWgxMHYxMEgxM3pNMSAxM2gxMHYxMEgxek0xMyAxM2gxMHYxMEgxM3oiLz48L3N2Zz4%3D" alt="Windows x64"></a>
<a href="#вимоги-та-перший-запуск" title="Запуск EXE без встановлення"><img src="https://img.shields.io/badge/Portable-EXE-087f72?logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPHBhdGggZmlsbD0id2hpdGUiIGQ9Ik03IDFoMTB2NmgydjEzbC0zIDNIOGwtMy0zVjdoMnptMiAydjRoNlYzem0xIDEzdjJoNHYtMnoiLz48L3N2Zz4%3D" alt="Portable EXE"></a>
<a href="#вбудована-база-відеокарт" title="Вбудована база відеокарт"><img src="https://img.shields.io/badge/NVIDIA-GPU-578B00?logo=nvidia&amp;logoColor=white" alt="NVIDIA GPU"></a>
<a href="#сумісність" title="Сумісність ноутбуків"><img src="https://img.shields.io/badge/Dell-Precision%20%2F%20XPS-0672ce?logo=dell&amp;logoColor=white" alt="Dell Precision / XPS"></a>

<a href="README.md">English</a> · <a href="README.ru.md">Русский</a> · <b>Українська</b>

<a href="https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/latest/download/Dell.Precision.GPU.Control.exe"><img src="screenshots/download-uk.png" height="32" alt="Завантажити для Windows"></a>

Програма обмежує частоти відеокарти NVIDIA, щоб ноутбук Dell Precision менше нагрівався. Виберіть готовий режим або задайте власні межі для ядра й відеопам’яті. Під час роботи від батареї програма може сама вмикати інший режим.

У вікні видно температури, споживану потужність, причину обмеження частоти та програми, які використовують відеокарту. Параметри відеокарт для Precision і XPS зберігаються у [вбудованій базі](#вбудована-база-відеокарт), інтернет для неї не потрібен. На [Dell XPS](#моделі-dell-xps-варіанти-відеокарт-і-посібники) програма теж може працювати.

<img src="screenshots/main-light-uk-1.0.15.png" width="640" alt="Головне вікно">

<sub>На знімках показано приклад конфігурації Precision 5560. Показники датчиків, процеси та відомості про систему наведено для ілюстрації.</sub>

У програмі три [теми](#теми): «Модерн світла», «Модерн темна» та «Класична» в дусі ThrottleStop.

## Зміст

- [Вимоги та перший запуск](#вимоги-та-перший-запуск)
- [Як вибрати режим](#як-вибрати-режим)
- [Моніторинг](#моніторинг)
- [Налаштування](#налаштування)
- [Оновлення](#оновлення)
- [Сумісність](#сумісність)
- [Видалення](#видалення)
- [Збирання з вихідного коду](#збирання-з-вихідного-коду)
- [Зворотний зв’язок](#зворотний-звязок)

## Вимоги та перший запуск

Потрібні 64-розрядна Windows, .NET Framework 4.7.2 або новіша версія, драйвер NVIDIA та права адміністратора.

1. Завантажте файл `.exe` зі [сторінки випусків](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases) і запустіть його від імені адміністратора. Інсталятор не потрібен.
2. Виберіть режим **«Середній»** і перевірте температуру та споживану потужність за звичного навантаження.

Програма не має цифрового підпису, тому Windows SmartScreen може показати попередження.

**Автозапуск увімкнено за замовчуванням.** Програма копіює себе до `C:\Program Files\Dell Precision GPU Control`, створює завдання в Планувальнику завдань і відновлює параметри під час входу у Windows.

Налаштування зберігаються у файлі `options.ini` поруч із EXE. Під час першого запуску програма переносить із реєстру відсутні у файлі налаштування й після успішного запису видаляє перенесені налаштування. Інші значення в реєстрі зберігаються. Якщо автозапуск увімкнено, програма вибирає новішу з двох копій `options.ini`.

## Як вибрати режим

У таблиці наведено **межі частот** для Precision 5560 з RTX A2000. Поточні частоти можуть бути нижчими. Почніть із режиму «Середній». Якщо хочете ще зменшити нагрівання, спробуйте «Тихий».

| Режим | Ядро | Відеопам’ять | Коли вибрати |
| --- | ---: | ---: | --- |
| **Тихий** | 1000 МГц | 5001 МГц | Коли заради меншого нагрівання можна пожертвувати частиною продуктивності. |
| **Середній** | 1200 МГц | 5001 МГц | Для повсякденних завдань, які потребують вищої частоти ядра. |
| **Стандартний** | Авто | Авто | Щоб зняти обидва обмеження й повернути керування частотами драйверу. |

Обмеження частоти може знизити продуктивність в іграх і вимогливих програмах.

На інших відеокартах межі залежать від частот, які повідомляє драйвер. Режими «Тихий» і «Середній» вибирають частоту пам’яті, найближчу до 90% максимуму. Підходять частоти не нижче 80% максимуму, але менші за сам максимум. Якщо таких немає, пам’яттю керує драйвер.

### Ручне налаштування й межа потужності

**Ручне налаштування.** Коли ви рухаєте повзунок, вмикається профіль «Вручну». Пересувайте повзунок ядра або натискайте стрілки з боків, один крок дорівнює 25 МГц. Якщо відеокарта це підтримує, другим повзунком задається межа відеопам’яті, він перемикається за доступними частотами. Щоб залишити керування пам’яттю драйверу, виберіть «Авто». Нова межа застосовується сама, невдовзі після того як ви відпустите повзунок або стрілку. Якщо драйвер відхилить команду, з’явиться кнопка «Повторити».

**Base і Boost** під повзунком ядра показують довідкові частоти для вашої конфігурації. Якщо підписи не вміщаються, наведіть вказівник на повзунок. Позначки без даних і за межами шкали приховано. Вони не змінюють установлених обмежень.

Програма запитує Base і Boost у драйвера через NVAPI. Якщо драйвер не надає частот, використовується [вбудована база](#вбудована-база-відеокарт).

**Межа потужності.** Перемикач «Зниження межі потужності» вимикає Dynamic Boost незалежно від режиму. На Precision 5560 з RTX A2000 межа знизилася з 45 до 40 Вт. Щоб зняти обмеження частот і знову ввімкнути Dynamic Boost, виберіть «Стандартний» і вимкніть перемикач.

### Навіщо обмежувати частоту відеокарти

У ноутбуках Dell Precision і Dell XPS потужний процесор і дискретна відеокарта працюють в одному корпусі, де мало місця для охолодження. Коли обидва чипи довго працюють під навантаженням, системі охолодження буває складно відвести все тепло. Щоб уникнути перегрівання, ноутбук може знижувати частоти.

На моделях із [NVIDIA Dynamic Boost](https://www.nvidia.com/en-us/products/workstations/professional-laptops/) процесор (CPU) і відеокарта (GPU) мають спільний ліміт потужності. Якщо швидкість роботи залежить переважно від CPU, відеокарта може бути швидшою, ніж потрібно. У такому разі обмеження частоти GPU допомагає зменшити нагрівання й може залишити більше потужності для процесора.

> **Рекомендую** використовувати Dell Precision GPU Control разом із [ThrottleStop](https://www.techpowerup.com/download/techpowerup-throttlestop/) для налаштування процесора. Якщо підібрати ліміти потужності CPU та GPU під свої завдання, ноутбук може менше нагріватися й працювати стабільніше під тривалим навантаженням.

### Чому не MSI Afterburner

MSI Afterburner розрахований насамперед на розгін. Повзунок частоти в ньому задає зсув відносно заводських значень і працює, лише якщо драйвер дозволяє такий зсув.

На Dell Precision 5560 з RTX A2000 драйвер NVIDIA 621.47 його не дозволяє: допустимий діапазон для ядра та відеопам’яті від 0 до 0 МГц. Повзунок заблокований, і ввімкнення низькорівневого доступу до обладнання в налаштуваннях не допомагає. Ні розігнати відеокарту, ні знизити її частоту цим повзунком не можна. Показники датчиків Afterburner на цьому ноутбуці теж зчитує не завжди.

Dell Precision GPU Control не зсуває частоти, а задає їхню верхню межу окремою командою драйвера. На тій самій відеокарті вона працює.

Що це дає:

- **Прямі межі частот.** Ви задаєте максимум для ядра і, якщо відеокарта це підтримує, для відеопам’яті. Криву напруги налаштовувати не потрібно.
- **Запасний спосіб зчитування датчиків.** Якщо NVML не відповідає, програма переходить на `nvidia-smi`. Недостовірних значень вона не показує.
- **Не заважає відеокарті спати.** У режимі очікування опитування датчиків зупиняється.
- **Враховує живлення.** Під час роботи від батареї може вмикатися інший режим, а після підключення до мережі повертаються попередні межі.
- **Мало важить.** Це один EXE розміром 2,3 МБ без інсталятора. У треї програма займає близько 35 МБ ОЗП.

Якщо потрібні розгін, налаштування напруги або показники поверх гри, вибирайте Afterburner.

## Моніторинг

Блок відеокарти вгорі вікна однаковий в усіх темах. У ньому видно температури GPU та Hot Spot, споживання й поточні частоти ядра та відеопам’яті.

На сумісних системах програма зчитує показники датчиків безпосередньо через бібліотеку NVIDIA NVML. Список процесів, межа потужності й керування частотами теж працюють через NVML. `nvidia-smi` запускається під час старту програми, щоб визначити відеокарту, і ще раз після виходу Windows зі сну. Якщо NVML не відповідає або не повертає потрібних даних, програма автоматично переходить на `nvidia-smi`. Опитування датчиків через NVML вона повторює за хвилину.

Хибні показники не враховуються під час обчислення мінімуму, середнього й максимуму. Замість недостовірної межі, наприклад 5001 Вт, відображається прочерк. Програма не підставляє паспортну потужність замість поточної межі.

У таблиці для восьми датчиків вказано поточне значення, мінімум, середнє й максимум. У рядку «Стан» під таблицею видно, що робить відеокарта: «Режим очікування», «Простій», «Активна» або «Перегрів». У режимі очікування в стовпці «Зараз» стоять риски, а мінімум, середнє й максимум залишаються на екрані.

Кнопка **↻** у заголовку таблиці датчиків скидає мінімум, середнє й максимум. Історія графіків зберігається.

У рядку **GPU** вказано температуру ядра, у рядку **Hot Spot** температуру найгарячішої точки чипа. Риска означає, що показник недоступний.

**Завант. GPU** показує частку часу, коли відеокарта виконувала принаймні одне завдання, а **Шина VRAM** частку часу, коли тривало читання або запис відеопам’яті. Відсотки рахує драйвер NVIDIA за останній інтервал вимірювання. В останньому рядку вказано обсяг зайнятої відеопам’яті в ГіБ.

### Графіки

Відкрийте **«Графіки»**, щоб переглянути температуру GPU, споживання енергії, частоту ядра й завантаження GPU за останні 1, 5 або 15 хвилин. Наведіть вказівник на графік, щоб побачити всі чотири значення у вибраний момент.

<img src="screenshots/graphs-uk-1.0.15.png" width="640" alt="Графіки">

Програма зберігає в оперативній пам’яті до 15 хвилин показань. Графіки використовують звичайне опитування датчиків, тому в треї вимірювання можуть бути рідшими. Розриви на лініях означають, що дані були недоступні.

### Причина обмеження

Коди в рядку «Причина обмеження» показують, що саме зараз обмежує частоту відеокарти. Наведіть на них вказівник, щоб побачити розшифрування.

| Код | Причина |
| --- | --- |
| `Pwr` | Межа потужності |
| `Thrm` | Обмеження за температурою |
| `VRel` | Обмеження за надійною напругою |
| `VOp` | Обмеження за робочою напругою |
| `HW` | Апаратне обмеження |
| `Clk` | Частота досягла межі, заданої в програмі |
| `Idle` | Низьке навантаження |

`Clk` — код самої програми. Коли частоту обмежено, відеокарта часто не доходить до межі потужності, і драйвер повідомляє `Idle` навіть за навантаження 100%. Тоді програма показує `Clk`, якщо частота дійшла до вашої межі, або риску, якщо не дійшла.

Колір показує, чи є привід для занепокоєння:

- **Зелений:** усе гаразд, діє межа потужності, напруги або частоти.
- **Жовтий:** драйвер повідомляє `Thrm`, але відеокарта не гаряча. Таке буває й на холодній карті.
- **Червоний:** `HW` або `Thrm`, коли температура близька до порога тротлінгу. Під час перегрівання червоніє й напис про стан відеокарти.
- **Сірий:** відеокарта простоює.

### Відомості про ноутбук і відеокарту

Натисніть кнопку **«Про програму»** внизу вікна. На сторінці вказано процесор, обсяг ОЗП, редакцію та збірку Windows, версію BIOS і джерело живлення. Для відеокарти показано драйвер NVIDIA, VBIOS, тип відеопам’яті, поточну межу потужності, стан Dynamic Boost та інші дані. Там само версія програми й ліцензія.

У розділі **«Про програму»** також видно, чи знайдено ноутбук у [вбудованій базі](#вбудована-база-відеокарт), звідки беруться показники та які довідкові характеристики доступні. Прочерк у рядку керування частотою означає, що підтримку ще не визначено. Для перевірки програма не змінює частоти.

Кнопка **«Скопіювати діагностику»** копіює в буфер обміну англомовний звіт про відеокарту, драйвер, межі потужності та відхилені показники. Звіт не містить Service Tag, імені користувача, шляхів і списку процесів. Програма нічого не надсилає автоматично. Перевірте текст перед надсиланням.

<img src="screenshots/info-uk-1.0.15.png" width="640" alt="Відомості про ноутбук і відеокарту">

### Вбудована база відеокарт

У програму вбудовано [базу параметрів відеокарт](src/data/models.md): 118 конфігурацій 41 моделі Dell Precision і XPS. Вона міститься всередині EXE, тому працює без інтернету.

Як це влаштовано:

1. Програма визначає модель ноутбука, відеокарту й обсяг відеопам’яті та шукає в базі точний збіг.
2. Частоти Base і Boost вона спочатку запитує в драйвера NVIDIA. Якщо драйвер їх не надає, бере значення з бази.
3. Частоти позначено на повзунку ядра. У розділі **«Про програму»** видно, чи знайдено збіг, і вказано довідкову потужність відеокарти (TGP).

Це довідкові дані. Вони не змінюють ваших обмежень і не підміняють показників датчиків. Якщо параметр ще не підтверджено, програма його не показує.

**База постійно поповнюється актуальними даними** з документів Dell, оглядів, записів VBIOS і показників драйвера на реальних ноутбуках. Нові дані надходять разом з оновленнями програми. Якщо для вашого ноутбука чогось бракує, [надішліть мені його параметри](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new).

### Процеси на відеокарті

У таблиці внизу головного вікна для кожної програми вказано PID, завантаження GPU, зайняту відеопам’ять і папку. Наведіть вказівник на рядок, щоб побачити повний шлях. Першими йдуть програми, які зайняли більше відеопам’яті. Щоб відсортувати список за назвою, PID, завантаженням або відеопам’яттю, натисніть заголовок стовпця. Повторне натискання змінює порядок на зворотний. Програма запам’ятовує вибір. Поки вказівник миші на списку, рядки не переставляються. Дані про завантаження й пам’ять беруться з лічильників Windows і стосуються лише відеокарти NVIDIA. У класичній темі список завжди видно в головному вікні.

## Налаштування

Натисніть кнопку **«Налаштування»** внизу вікна. Тут можна вибрати мову (англійську, російську або українську) й тему, увімкнути компактний режим і налаштувати автозапуск.

У блоці **«Тема»** можна вибрати **«Класичну»**, **«Модерн світлу»** або **«Модерн темну»**. Тема змінюється одразу, розмір вікна залишається тим самим. Датчики, профілі й налаштування в усіх темах однакові.

Параметр **«Живлення від батареї»** тимчасово змінює профіль. Після підключення живлення повернуться попередні межі частот. У пункті **«Піктограма в треї»** можна вибрати температуру, потужність або завантаження. Вони показуються зеленими цифрами, як у ThrottleStop. Коли відеокарта засинає, повертається звичайна піктограма. Якщо навести вказівник на піктограму, видно назву й стан відеокарти, режим із межами, температуру, потужність, завантаження, частоти та зайняту відеопам’ять.

**«Відновлювати обмеження»** увімкнено за замовчуванням. Після виходу Windows зі сну або відновлення зв’язку з драйвером програма чекає на пробудження відеокарти й повторно застосовує обмеження частот. Вимкнення цієї функції не впливає на автозапуск і профіль батареї.

<img src="screenshots/settings-uk-1.0.15.png" width="640" alt="Налаштування">

### Теми

На знімку зліва направо: **«Модерн світла»**, **«Модерн темна»** і **«Класична»**. Натисніть на нього, щоб роздивитися вікна більшими.

<img src="screenshots/themes-uk-1.0.15.png" width="100%" alt="Три теми поруч: «Модерн світла», «Модерн темна» і «Класична»">

Обидві теми «Модерн» влаштовані однаково й відрізняються лише кольорами. «Класична» зроблена в дусі ThrottleStop: сіре вікно зі звичайними кнопками та прапорцями Windows.

Сторінки **«Налаштування»** і **«Про програму»** влаштовані однаково в усіх темах.

<img src="screenshots/classic-settings-uk-1.0.15.png" width="640" alt="Налаштування в класичній темі">

Смужка біля нижнього краю вікна є на всіх сторінках. У ній видно модель ноутбука, обсяг ОЗП, відеокарту з обсягом її пам’яті та живлення: від мережі або від батареї з рівнем заряду.

### Компактний режим

Вузьке вікно в один стовпець, доступне в усіх темах. На головній немає логотипа, а в таблиці процесів немає стовпця з папкою.

<img src="screenshots/compact-uk-1.0.15.png" width="400" alt="Компактний режим, тема «Модерн світла»"> <img src="screenshots/classic-compact-uk-1.0.15.png" width="400" alt="Компактний режим, класична тема">

## Оновлення

**«Автоматично перевіряти оновлення»** увімкнено за замовчуванням. Програма перевіряє GitHub під час запуску й кожні 24 години роботи. Якщо вимкнути перемикач, залишиться ручна перевірка кнопкою **«Перевірити»**. Натисніть сповіщення в треї, щоб відкрити налаштування.

Коли програма знайде нову версію, кнопка **«Перевірити»** зміниться на **«Оновити й перезапустити»**. Натисніть її та підтвердьте завантаження EXE. Програма перевірить розмір, SHA-256 і версію файлу, збереже поруч попередню версію з розширенням `.bak` і перезапуститься з тієї самої папки. Якщо новий процес не запуститься, програма спробує відновити резервну копію. Якщо у випуску немає EXE з контрольною сумою, скористайтеся кнопкою **«Відкрити GitHub»**. Її видно завжди.

<details>
<summary>Показати приклад доступного оновлення</summary>

Версію 1.0.15 на знімку наведено для прикладу. Перед заміною програма покаже шлях до EXE та запитає підтвердження.

<img src="screenshots/update-uk-1.0.15.png" width="640" alt="Доступне оновлення">

</details>

## Сумісність

Програму тестували на одній моделі: Dell Precision 5560 з RTX A2000. На інших Dell Precision і Dell XPS доступність функцій залежить від відеокарти й драйвера.

### Чому деякі функції можуть бути недоступні

У **Precision 5510, 5520, 5530, 7510–7530 і 7710–7730** відеокарти Quadro серій M і P побудовані на архітектурах Maxwell і Pascal. [NVIDIA підтримує обмеження частоти ядра](https://docs.nvidia.com/deploy/nvidia-smi/) командою `-lgc` починаючи з новішої архітектури Volta.

Якщо драйвер повідомляє, що команда недоступна, програма пробує застарілий спосіб, частоти застосунків (`-ac` у `nvidia-smi`). Для нього потрібна пара частот пам’яті та ядра. Програма вибирає найближчу доступну частоту ядра, яка не перевищує заданої межі. Якщо драйвер не надає відповідної пари або відхиляє команду, обмеження частоти не діє, але моніторинг може працювати.

**«Зниження межі потужності»** працює окремо. Перемикач неактивний, якщо Windows не виявляє пристрій NVIDIA Dynamic Boost (`nvpcf`) або не може визначити його стан.

### Моделі Dell Precision, варіанти відеокарт і посібники

Натисніть номер моделі, щоб відкрити офіційні посібники Dell.

| Dell Precision | Варіанти відеокарт NVIDIA |
| --- | --- |
| [5510](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation/resources/manuals) | Quadro M1000M |
| [5520](https://www.dell.com/support/product-details/en-us/product/precision-15-5520-laptop/resources/manuals) | Quadro M1200 |
| [5530](https://www.dell.com/support/product-details/en-us/product/precision-15-5530-laptop/resources/manuals) | Quadro P1000, Quadro P2000 |
| [5540](https://www.dell.com/support/product-details/en-us/product/precision-15-5540-laptop/resources/manuals) | Quadro T1000, Quadro T2000 |
| [5550](https://www.dell.com/support/product-details/en-us/product/precision-15-5550-laptop/manuals) | Quadro T1000, Quadro T2000 |
| [5560](https://www.dell.com/support/product-details/en-us/product/precision-15-5560-laptop/manuals) | T1200, RTX A2000 |
| [5570](https://www.dell.com/support/product-details/en-us/product/precision-15-5570-laptop/manuals) | RTX A1000, RTX A2000 |
| [5680](https://www.dell.com/support/product-details/en-us/product/precision-16-5680-laptop/resources/manuals) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 |
| [5690](https://www.dell.com/support/product-details/en-us/product/precision-16-5690-laptop/resources/manuals) | RTX 1000 Ada, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada |
| [5750](https://www.dell.com/support/product-details/en-us/product/precision-17-5750-laptop/resources/manuals) | Quadro T2000, Quadro RTX 3000 |
| [5760](https://www.dell.com/support/product-details/en-us/product/precision-17-5760-laptop/resources/manuals) | RTX A2000, RTX A3000 |
| [5770](https://www.dell.com/support/product-details/en-us/product/precision-17-5770-laptop/resources/manuals) | RTX A2000, RTX A3000 |
| [7510](https://www.dell.com/support/product-details/en-us/product/precision-m7510-workstation/resources/manuals) | Quadro M1000M, Quadro M2000M |
| [7520](https://www.dell.com/support/product-details/en-us/product/precision-15-7520-laptop/resources/manuals) | Quadro M1200, Quadro M2200 |
| [7530](https://www.dell.com/support/product-details/en-us/product/precision-15-7530-laptop/resources/manuals) | Quadro P1000, Quadro P2000, Quadro P3200 |
| [7540](https://www.dell.com/support/product-details/en-us/product/precision-15-7540-laptop/manuals) | Quadro T1000, Quadro T2000, Quadro RTX 3000 |
| [7550](https://www.dell.com/support/product-details/en-us/product/precision-15-7550-laptop/resources/manuals) | Quadro T1000, Quadro T2000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 |
| [7560](https://www.dell.com/support/product-details/en-us/product/precision-15-7560-laptop/resources/manuals) | T1200, RTX A2000, RTX A3000, RTX A4000, RTX A5000 |
| [7670](https://www.dell.com/support/product-details/en-us/product/precision-16-7670-laptop/resources/manuals) | RTX A1000, RTX A2000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti |
| [7680](https://www.dell.com/support/product-details/en-us/product/precision-16-7680-laptop/resources/manuals) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 |
| [7710](https://www.dell.com/support/product-details/en-us/product/precision-m7710-workstation/resources/manuals) | Quadro M3000M, Quadro M4000M, Quadro M5000M |
| [7720](https://www.dell.com/support/product-details/en-us/product/precision-17-7720-laptop/resources/manuals) | Quadro M1200, Quadro P3000, Quadro P4000, Quadro P5000 |
| [7730](https://www.dell.com/support/product-details/en-us/product/precision-17-7730-laptop/resources/manuals) | Quadro P3200, Quadro P4200, Quadro P5200 |
| [7740](https://www.dell.com/support/product-details/en-us/product/precision-17-7740-laptop/resources/manuals) | Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 |
| [7750](https://www.dell.com/support/product-details/en-us/product/precision-17-7750-laptop/resources/manuals) | Quadro T1000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 |
| [7760](https://www.dell.com/support/product-details/en-us/product/precision-17-7760-laptop/resources/manuals) | T1200, RTX A3000, RTX A4000, RTX A5000 |
| [7770](https://www.dell.com/support/product-details/en-us/product/precision-17-7770-laptop/resources/manuals) | RTX A1000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti |
| [7780](https://www.dell.com/support/product-details/en-us/product/precision-17-7780-laptop/resources/manuals) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada |

### Моделі Dell XPS, варіанти відеокарт і посібники

Програма не прив’язана до моделі ноутбука, тому може працювати, якщо драйвер NVIDIA приймає потрібні команди. На XPS 15 9560 і 9570 з архітектурою Pascal обмеження частоти може бути недоступним. Версії без відеокарти NVIDIA не підходять.

| Dell&nbsp;XPS | Варіанти відеокарт NVIDIA |
| --- | --- |
| [14 9440](https://www.dell.com/support/product-details/en-us/product/xps-14-9440-laptop/resources/manuals) | GeForce RTX 4050 |
| [15 7590](https://www.dell.com/support/product-details/en-us/product/xps-15-7590-laptop/resources/manuals) | GeForce GTX 1650 |
| [15 9500](https://www.dell.com/support/product-details/en-us/product/xps-15-9500-laptop/resources/manuals) | GeForce GTX 1650 Ti |
| [15 9510](https://www.dell.com/support/product-details/en-us/product/xps-15-9510-laptop/resources/manuals) | GeForce RTX 3050, GeForce RTX 3050 Ti |
| [15 9520](https://www.dell.com/support/product-details/en-us/product/xps-15-9520-laptop/resources/manuals) | GeForce RTX 3050, GeForce RTX 3050 Ti |
| [15 9530](https://www.dell.com/support/product-details/en-us/product/xps-15-9530-laptop/resources/manuals) | GeForce RTX 4050, GeForce RTX 4060, GeForce RTX 4070 |
| [15 9560](https://www.dell.com/support/product-details/en-us/product/xps-15-9560-laptop/resources/manuals) | GeForce GTX 1050 |
| [15 9570](https://www.dell.com/support/product-details/en-us/product/xps-15-9570-laptop/resources/manuals) | GeForce GTX 1050, GeForce GTX 1050 Ti |
| [16 9640](https://www.dell.com/support/product-details/en-us/product/xps-16-9640-laptop/resources/manuals) | GeForce RTX 4050, GeForce RTX 4060, GeForce RTX 4070 |
| [17 9700](https://www.dell.com/support/product-details/en-us/product/xps-17-9700-laptop/resources/manuals) | GeForce GTX 1650 Ti, GeForce RTX 2060 |
| [17 9710](https://www.dell.com/support/product-details/en-us/product/xps-17-9710-laptop/resources/manuals) | GeForce RTX 3050, GeForce RTX 3060 |
| [17 9720](https://www.dell.com/support/product-details/en-us/product/xps-17-9720-laptop/resources/manuals) | GeForce RTX 3050, GeForce RTX 3060 |
| [17 9730](https://www.dell.com/support/product-details/en-us/product/xps-17-9730-laptop/resources/manuals) | GeForce RTX 4050, GeForce RTX 4060, GeForce RTX 4070, GeForce RTX 4080 |

## Видалення

1. Виберіть «Стандартний» і вимкніть «Зниження межі потужності».
2. У налаштуваннях вимкніть «Запуск під час входу у Windows».
3. Закрийте програму через піктограму в області сповіщень.
4. Видаліть завантажений EXE, файл `options.ini` поруч із ним і папку `C:\Program Files\Dell Precision GPU Control`, якщо вона є.

## Збирання з вихідного коду

Відкрийте PowerShell у кореневій папці проєкту й виконайте команду.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

Готовий файл: `build\Dell Precision GPU Control.exe`.

Інтерфейс написано англійською. Переклади містяться в `src/lang/ru.json` і `src/lang/uk.json`, ключем є англійський текст. Якщо набори ключів у файлах різняться, збирання зупиниться.

## Зворотний зв’язок

Якщо виникнуть проблеми, можна [поставити мені запитання на GitHub](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new) або [надіслати виправлення через pull request](https://github.com/modx-lab/Dell-Precision-GPU-Control/compare).

---

Незалежний проєкт. Dell і NVIDIA не беруть участі в його розробці.

Ліцензія: [GPL-3.0](LICENSE). Вбудовані шрифти Inter поширюються за [SIL Open Font License 1.1](src/fonts/LICENSE.txt).
