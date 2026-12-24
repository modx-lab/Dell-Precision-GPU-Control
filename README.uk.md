# Dell Precision GPU Control [v1.0.5](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/tag/v1.0.5)

[English](README.md) · [Русский](README.ru.md) · **Українська** · [Завантажити для Windows](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases)

Утиліта для ноутбуків Dell Precision дає змогу обмежити частоту й потужність відеокарти NVIDIA, щоб зменшити нагрівання та споживання енергії.

<img src="screenshots/main-uk.png" width="600" alt="Головне вікно">

*Показники відеокарти й процеси на знімках наведено для прикладу.*

## Навіщо обмежувати частоту відеокарти

У тонкому корпусі [Dell Precision 5560](https://www.notebookcheck.net/Dell-Precision-5560-workstation-review-The-Quadro-RTX-A2000-boost.568606.0.html) інженери Dell розмістили потужний процесор і дискретну відеокарту. Коли обидва чипи довго працюють під навантаженням, системі охолодження буває складно відвести все тепло. Щоб уникнути перегрівання, ноутбук може знижувати частоти.

На моделях із [NVIDIA Dynamic Boost](https://www.nvidia.com/en-us/products/workstations/professional-laptops/) процесор (CPU) і відеокарта (GPU) мають спільний ліміт потужності. Якщо швидкість роботи залежить переважно від CPU, продуктивність відеокарти може бути надлишковою. У такому разі обмеження частоти GPU допомагає зменшити нагрівання й може залишити більше потужності для процесора.

> **Рекомендую** використовувати Dell Precision GPU Control разом із [ThrottleStop](https://www.techpowerup.com/download/techpowerup-throttlestop/) для налаштування процесора. Якщо підібрати ліміти потужності CPU та GPU під свої завдання, ноутбук може менше нагріватися й працювати стабільніше під тривалим навантаженням.

## Як вибрати режим

У таблиці наведено **межі частот** для Precision 5560 з RTX A2000. Поточні частоти можуть бути нижчими. Почніть із режиму «Середній». Якщо хочете ще зменшити нагрівання, спробуйте «Тихий».

| Режим | Ядро | Відеопам’ять | Коли вибрати |
| --- | ---: | ---: | --- |
| **Тихий** | 1000 МГц | 5001 МГц | Коли заради меншого нагрівання можна пожертвувати частиною продуктивності. |
| **Середній** | 1200 МГц | 5001 МГц | Для повсякденних завдань, які потребують вищої частоти ядра. |
| **Стандартний** | Авто | Авто | Щоб зняти обидва обмеження й повернути керування частотами драйверу. |

> Після оновлення з **v1.0.3** програма зберігає попередні межі частот. Якщо ви користувалися режимом «Тихий», виберіть його ще раз, щоб застосувати нову межу частоти відеопам’яті.

На інших відеокартах межі залежать від частот, які повідомляє драйвер. Обидва режими вибирають частоту пам’яті, найближчу до 90% максимуму. Програма враховує лише частоти від 80% до 100% максимуму, за винятком самого максимуму. Якщо відповідних значень немає, пам’яттю керує драйвер.

**Ручне налаштування.** Задайте межу частоти ядра та, якщо доступний другий повзунок, відеопам’яті. Щоб залишити керування пам’яттю драйверу, виберіть «Авто». Натисніть «Застосувати».

**Межа потужності.** Перемикач «Зниження межі потужності» вимикає Dynamic Boost незалежно від режиму. На тестовій відеокарті межа знизилася з 45 до 40 Вт. Щоб відновити всі початкові налаштування, виберіть «Стандартний» і вимкніть перемикач.

Обмеження частоти може знизити продуктивність в іграх і під час роботи з вимогливими програмами.

## Сумісність

**Перевірено лише на Dell Precision 5560 з RTX A2000.** Доступність функцій залежить від відеокарти й драйвера.

Якщо виникнуть проблеми, ви завжди можете [поставити мені запитання на GitHub](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new) або [надіслати виправлення через pull request](https://github.com/modx-lab/Dell-Precision-GPU-Control/compare).

| Dell Precision | Варіанти відеокарт NVIDIA | Документація |
| --- | --- | --- |
| [5510](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation) | Quadro M1000M | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation/resources/manuals) |
| [5520](https://i.dell.com/sites/doccontent/shared-content/data-sheets/en/Documents/Precision-5520-Spec-Sheet.pdf#page=2) | Quadro M1200 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-5520-laptop/resources/manuals) |
| [5530](https://dl.dell.com/topicspdf/precision-15-5530-laptop_specifications_en-us.pdf#page=10) | Quadro P1000, Quadro P2000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-5530-laptop/resources/manuals) |
| [5540](https://i.dell.com/sites/csdocuments/shared-content_data-sheets_documents/en/precision-5540-spec-sheet.pdf#page=4) | Quadro T1000, Quadro T2000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-5540-laptop/resources/manuals) |
| [5550](https://www.dell.com/en-us/shop/workstations-isv-certified/spd/precision-15-5550-laptop) | Quadro T1000, Quadro T2000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-5550-laptop/manuals) |
| [5560](https://downloads.dell.com/topicspdf/precision-15-5560-laptop_Owners-Manual_en-us.pdf#page=20) | T1200, **RTX A2000** | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-5560-laptop/manuals) |
| [5570](https://www.dell.com/en-us/shop/laptops-2-in-1-pcs/spd/precision-15-5570-laptop) | RTX A1000, RTX A2000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-5570-laptop/manuals) |
| [5680](https://www.dell.com/en-us/shop/laptops/spd/precision-16-5680-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-16-5680-laptop/resources/manuals) |
| [5690](https://www.dell.com/en-us/shop/dell-laptops/precision-5690-workstation/spd/precision-16-5690-laptop) | RTX 1000 Ada, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-16-5690-laptop/resources/manuals) |
| [5750](https://dl.dell.com/topicspdf/precision-17-5750-laptop_Owners-Manual_en-us.pdf#page=14) | Quadro T2000, Quadro RTX 3000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-5750-laptop/resources/manuals) |
| [5760](https://dl.dell.com/topicspdf/precision-17-5760-laptop_users-guide_en-us.pdf#page=19) | RTX A2000, RTX A3000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-5760-laptop/resources/manuals) |
| [5770](https://www.dell.com/en-us/shop/dell-laptops-and-notebooks/spd/precision-17-5770-laptop) | RTX A2000, RTX A3000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-5770-laptop/resources/manuals) |
| [7510](https://i.dell.com/sites/csdocuments/Shared-Content_data-Sheets_Documents/en/us/Dell_Precision_15_7000_Series_7510_Spec_Sheet.pdf#page=2) | Quadro M1000M, Quadro M2000M | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-m7510-workstation/resources/manuals) |
| [7520](https://i.dell.com/sites/doccontent/shared-content/data-sheets/en/Documents/Precision-7520-Spec-Sheet.pdf#page=2) | Quadro M1200, Quadro M2200 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-7520-laptop/resources/manuals) |
| [7530](https://i.dell.com/sites/csdocuments/Product_Docs/en/precision-7530-spec-sheet.pdf#page=4) | Quadro P1000, Quadro P2000, Quadro P3200 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-7530-laptop/resources/manuals) |
| [7540](https://i.dell.com/sites/csdocuments/shared-content_data-sheets_documents/en/us/861_dell_precision_7540_spec_sheet.pdf#page=4) | Quadro T1000, Quadro T2000, Quadro RTX 3000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-7540-laptop/manuals) |
| [7550](https://downloads.dell.com/topicspdf/precision-15-7550-laptop_Users-Guide_en-us.pdf#page=5) | Quadro T1000, Quadro T2000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-7550-laptop/resources/manuals) |
| [7560](https://downloads.dell.com/topicspdf/precision-15-7560-laptop_Owners-Manual6_en-us.pdf#page=4) | T1200, RTX A2000, RTX A3000, RTX A4000, RTX A5000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-15-7560-laptop/resources/manuals) |
| [7670](https://i.dell.com/sites/csdocuments/Merchandizing_Docs/ja/mws-precision-7670-spec-sheet-jp.pdf#page=7) | RTX A1000, RTX A2000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-16-7670-laptop/resources/manuals) |
| [7680](https://www.dell.com/fr-ch/shop/cty/pdp/spd/precision-16-7680-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-16-7680-laptop/resources/manuals) |
| [7710](https://dl.dell.com/topicspdf/precision-m7710-workstation_owners-manual_en-us.pdf#page=51) | Quadro M3000M, Quadro M4000M, Quadro M5000M | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-m7710-workstation/resources/manuals) |
| [7720](https://dl.dell.com/topicspdf/precision-17-7720-laptop_owners-manual_en-us.pdf#page=59) | Quadro M1200, Quadro P3000, Quadro P4000, Quadro P5000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-7720-laptop/resources/manuals) |
| [7730](https://i.dell.com/sites/csdocuments/Product_Docs/en/precision-7730-spec-sheet.pdf#page=4) | Quadro P3200, Quadro P4200, Quadro P5200 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-7730-laptop/resources/manuals) |
| [7740](https://downloads.dell.com/topicspdf/precision-17-7740-laptop_Owners-Manual_en-us.pdf#page=15) | Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-7740-laptop/resources/manuals) |
| [7750](https://dl.dell.com/topicspdf/precision-17-7750-laptop_users-guide_en-us.pdf#page=5) | Quadro T1000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-7750-laptop/resources/manuals) |
| [7760](https://dl.dell.com/topicspdf/precision-17-7760-laptop_owners-manual_en-us.pdf#page=21) | T1200, RTX A3000, RTX A4000, RTX A5000 | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-7760-laptop/resources/manuals) |
| [7770](https://www.dell.com/en-us/shop/dell-laptops/precision-7770-workstation/spd/precision-17-7770-laptop) | RTX A1000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-7770-laptop/resources/manuals) |
| [7780](https://www.dell.com/en-us/shop/dell-laptops/precision-7780-workstation/spd/precision-17-7780-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada | [Посібники](https://www.dell.com/support/product-details/en-us/product/precision-17-7780-laptop/resources/manuals) |

### Чому деякі функції можуть бути недоступні

У **Precision 5510, 5520, 5530, 7510–7530 і 7710–7730** відеокарти Quadro серій M і P побудовані на архітектурах Maxwell і Pascal. [NVIDIA підтримує обмеження частоти ядра](https://docs.nvidia.com/deploy/nvidia-smi/) командою `-lgc` починаючи з новішої архітектури Volta.

Якщо драйвер повідомляє, що команда недоступна, програма пробує застарілу команду `-ac`. Для неї потрібна пара частот пам’яті та ядра. Програма вибирає найближчу доступну частоту ядра, яка не перевищує заданої межі. Якщо драйвер не надає відповідної пари або відхиляє команду, моніторинг може працювати, а обмеження частоти — ні.

**«Зниження межі потужності»** працює окремо. Перемикач неактивний, якщо Windows не виявляє пристрій NVIDIA Dynamic Boost (`nvpcf`) або не може визначити його стан.

Потрібні 64-розрядна Windows, .NET Framework 4.7.2 або новіша версія, драйвер NVIDIA та права адміністратора.

## Перший запуск

1. Завантажте файл `.exe` зі [сторінки випусків](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases) і запустіть його від імені адміністратора. Інсталятор не потрібен.
2. Виберіть режим і перевірте температуру та потужність за звичного навантаження. У вікні також видно частоти, завантаження відеокарти, стан очікування й активні процеси.

## Відомості про відеокарту

Натисніть **ⓘ**, щоб переглянути версію програми, BIOS ноутбука, драйвер NVIDIA, VBIOS, тип відеопам’яті, поточну межу потужності та стан Dynamic Boost. Кнопка **«Скопіювати інформацію»** копіює відомості зі сторінки в буфер обміну. Перед надсиланням перевірте текст.

У картці **GPU / Hot Spot** ліворуч показано температуру ядра, праворуч — найгарячішої точки чипа. Риска означає, що показник недоступний. Унизу вказано найвищу зафіксовану температуру ядра за сеанс.

Наведіть вказівник на картки, щоб переглянути докладну статистику. Індикатор під назвою ноутбука розрізняє сон відеокарти, простій і активну роботу. Він також показує обмеження за температурою та живленням, про які повідомляє драйвер.

<img src="screenshots/info-uk.png" width="600" alt="Відомості про відеокарту">

## Налаштування

Натисніть піктограму шестірні вгорі праворуч. Тут можна вибрати мову (англійську, російську або українську), тему (темну, світлу або системну), увімкнути компактний режим і налаштувати автозапуск.

Для роботи від батареї можна вибрати тимчасовий профіль. Після підключення до мережі відновляться попередні налаштування. Замість піктограми в треї можна показувати температуру, потужність або завантаження.

**«Відновлювати обмеження»** увімкнено за замовчуванням. Після виходу Windows зі сну або відновлення зв’язку з драйвером програма чекає на пробудження відеокарти й повторно застосовує обмеження частот. Вимкнення цієї функції не впливає на автозапуск і профіль батареї.

У розділі **«Оновлення з GitHub»** натисніть **«Перевірити»**, щоб порівняти встановлену версію з останнім випуском. Програма звертається до GitHub лише на запит. Якщо є оновлення, можна відкрити сторінку випуску й установити його вручну.

<img src="screenshots/settings-uk.png" width="600" alt="Налаштування">

**Автозапуск типово ввімкнено.** Програма копіює себе до `C:\Program Files\Precision-GPU`, створює завдання в Планувальнику завдань і відновлює параметри під час входу у Windows.

Програма не має цифрового підпису, тому Windows SmartScreen може показати попередження.

### Компактний режим · Світла тема

<img src="screenshots/compact-uk.png" width="400" alt="Компактний режим · Світла тема">

### Процеси на відеокарті

Натисніть картку процесів, щоб переглянути назви програм і шляхи до файлів.

<img src="screenshots/processes-uk.png" width="600" alt="Процеси на відеокарті">

## Видалення

1. Виберіть «Стандартний» і вимкніть «Зниження межі потужності».
2. У налаштуваннях вимкніть «Запуск під час входу у Windows».
3. Закрийте програму через піктограму в області сповіщень.
4. Видаліть завантажений файл і папку `C:\Program Files\Precision-GPU`, якщо вона є.

## Збирання з вихідного коду

Відкрийте PowerShell у кореневій папці проєкту й виконайте команду.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

Готовий файл — `build\Dell Precision GPU Control.exe`.

---

Незалежний проєкт. Dell і NVIDIA не беруть участі в його розробці.
