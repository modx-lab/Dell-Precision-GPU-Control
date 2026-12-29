# Dell Precision GPU Control v1.0.12

**Русский** · [English](README.md) · [Українська](README.uk.md) · [Скачать для Windows](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases)

Программа ограничивает частоты видеокарты NVIDIA, чтобы ноутбук Dell Precision меньше грелся. Выберите готовый режим или задайте свои пределы для ядра и видеопамяти. На [Dell XPS](#модели-dell-xps-варианты-видеокарт-и-руководства) она тоже может работать. При работе от батареи программа может сама включать другой режим. В окне видны температуры, потребляемая мощность, причина ограничения частоты и программы, которые используют видеокарту.

<img src="screenshots/main-ru-1.0.12.png" width="600" alt="Главное окно">

*На снимках показан пример конфигурации Precision 5560. Показания датчиков, процессы и сведения о системе приведены для иллюстрации.*

В программе три [темы](#темы): «Модерн тёмная», «Модерн светлая» и «Классическая» в духе ThrottleStop.

## Требования и первый запуск

Понадобятся 64-разрядная Windows, .NET Framework 4.7.2 или новее, драйвер NVIDIA и права администратора.

**Проверено только на Dell Precision 5560 с RTX A2000.** Доступность функций зависит от видеокарты и драйвера.

1. Скачайте файл `.exe` со [страницы релизов](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases) и запустите его от имени администратора. Установщик не нужен.
2. Выберите режим **«Средний»** и проверьте температуру и потребляемую мощность при обычной нагрузке.

У программы нет цифровой подписи, поэтому Windows SmartScreen может показать предупреждение.

**Автозапуск включён по умолчанию.** Программа копирует себя в `C:\Program Files\Precision-GPU`, создаёт задачу в Планировщике заданий и восстанавливает настройки при входе в Windows.

## Как выбрать режим

В таблице указаны **пределы частот** для Precision 5560 с RTX A2000. Текущие частоты могут быть ниже. Начните с режима «Средний». Если хотите ещё снизить нагрев, попробуйте «Тихий».

| Режим | Ядро | Видеопамять | Когда выбрать |
| --- | ---: | ---: | --- |
| **Тихий** | 1000 МГц | 5001 МГц | Когда ради меньшего нагрева можно пожертвовать частью производительности. |
| **Средний** | 1200 МГц | 5001 МГц | Для повседневных задач, которым нужна более высокая частота ядра. |
| **Стандартный** | Авто | Авто | Чтобы снять оба ограничения и вернуть управление частотами драйверу. |

Ограничение частоты может снизить производительность в играх и требовательных программах.

На других видеокартах пределы зависят от частот, которые сообщает драйвер. Режимы «Тихий» и «Средний» выбирают частоту памяти, ближайшую к 90% максимума. Подходят частоты не ниже 80% максимума, но меньше самого максимума. Если таких нет, памятью управляет драйвер.

### Ручная настройка и предел мощности

**Ручная настройка.** Когда вы двигаете ползунок, включается профиль «Вручную». Двигайте ползунок ядра или нажимайте стрелки по бокам, один шаг равен 25 МГц. Если видеокарта это поддерживает, вторым ползунком задаётся предел видеопамяти, он переключается по доступным частотам. Чтобы оставить управление памятью драйверу, выберите «Авто». Новый предел применяется сам, вскоре после того как вы отпустите ползунок или стрелку. Если драйвер отклонит команду, появится кнопка «Повторить».

**Base и Boost** под ползунком ядра показывают справочные частоты для вашей конфигурации. Если подписи не помещаются, наведите указатель на ползунок. Отметки без данных и за пределами шкалы скрыты. Они не меняют установленные ограничения.

Программа запрашивает Base и Boost у драйвера через NVAPI. Если драйвер не сообщает частоты, используется встроенная база.

**Предел мощности.** Переключатель «Снижение предела мощности» отключает Dynamic Boost независимо от режима. На тестовой видеокарте предел снизился с 45 до 40 Вт. Чтобы снять ограничения частот и снова включить Dynamic Boost, выберите «Стандартный» и выключите переключатель.

### Зачем ограничивать видеокарту

В тонком корпусе [Dell Precision 5560](https://www.notebookcheck.net/Dell-Precision-5560-workstation-review-The-Quadro-RTX-A2000-boost.568606.0.html) инженеры Dell разместили мощный процессор и дискретную видеокарту. Когда оба чипа долго работают под нагрузкой, системе охлаждения бывает трудно отвести всё тепло. Чтобы избежать перегрева, ноутбук может снижать частоты.

На моделях с [NVIDIA Dynamic Boost](https://www.nvidia.com/en-us/products/workstations/professional-laptops/) процессор (CPU) и видеокарта (GPU) делят общий лимит мощности. Если скорость работы зависит в основном от CPU, видеокарта может быть быстрее, чем нужно. В этом случае ограничение частоты GPU помогает снизить нагрев и может оставить процессору больше мощности.

> **Рекомендую** использовать Dell Precision GPU Control вместе с [ThrottleStop](https://www.techpowerup.com/download/techpowerup-throttlestop/) для настройки процессора. Если подобрать лимиты мощности CPU и GPU под свои задачи, ноутбук может меньше нагреваться и работать стабильнее при длительной нагрузке.

## Мониторинг

Блок видеокарты вверху окна одинаков во всех темах. В нём видны температуры GPU и Hot Spot, потребление и текущие частоты ядра и видеопамяти.

На совместимых системах программа считывает показания датчиков напрямую через библиотеку NVIDIA NVML. После первого опроса для обновления значка в трее больше не нужен запуск `nvidia-smi`. При открытом окне программа по-прежнему использует `nvidia-smi` для получения списка процессов и лимита мощности. Если NVML не возвращает основные показатели, программа автоматически переходит на `nvidia-smi` и через минуту снова пробует NVML.

Ошибочные показания исключаются из расчёта минимума, среднего и максимума. Вместо недостоверного лимита, например 5001 Вт, отображается прочерк. Программа не подставляет паспортную мощность вместо текущего лимита.

В таблице для восьми датчиков указаны текущее значение, минимум, среднее и максимум. В строке «Состояние» под таблицей видно, что делает видеокарта: «Режим ожидания», «Простой», «Активна» или «Перегрев». В режиме ожидания в столбце «Сейчас» стоят прочерки, а минимум, среднее и максимум остаются на экране.

Кнопка «Сбросить мин./макс.» внизу окна сбрасывает минимум, среднее и максимум.

В строке **GPU** указана температура ядра, в строке **Hot Spot** температура самой горячей точки чипа. Прочерк означает, что показание недоступно.

**Загрузка GPU** показывает долю времени, когда видеокарта выполняла хотя бы одну задачу, а **Шина VRAM** долю времени, когда шло чтение или запись видеопамяти. Проценты считает драйвер NVIDIA за последний интервал измерения. В последней строке указан объём занятой видеопамяти в ГиБ.

### Причина ограничения

Коды в строке «Причина ограничения» показывают, что сейчас ограничивает частоту видеокарты. Наведите на них указатель, чтобы увидеть расшифровку.

| Код | Причина |
| --- | --- |
| `Pwr` | Предел мощности |
| `Thrm` | Ограничение по температуре |
| `VRel` | Ограничение по надёжному напряжению |
| `VOp` | Ограничение по рабочему напряжению |
| `HW` | Аппаратное ограничение |
| `Clk` | Частота достигла предела, заданного в программе |
| `Idle` | Низкая нагрузка |

`Clk` — код самой программы. Когда частота ограничена, видеокарта часто не доходит до предела мощности, и драйвер сообщает `Idle` даже при загрузке 100%. Тогда программа показывает `Clk`, если частота дошла до вашего предела, или прочерк, если не дошла.

Цвет показывает, есть ли повод для беспокойства:

- **Зелёный:** всё в порядке, действует предел мощности, напряжения или частоты.
- **Жёлтый:** драйвер сообщает `Thrm`, но видеокарта не горячая. Такое бывает и на холодной карте.
- **Красный:** `HW` или `Thrm`, когда температура близка к порогу троттлинга. При перегреве краснеет и надпись о состоянии видеокарты.
- **Серый:** видеокарта простаивает.

### Сведения о ноутбуке и видеокарте

Нажмите кнопку **«О программе»** внизу окна. На странице указаны процессор, объём ОЗУ, редакция и сборка Windows, версия BIOS и источник питания. Для видеокарты показаны драйвер NVIDIA, VBIOS, тип видеопамяти, текущий предел мощности, состояние Dynamic Boost и другие данные. Там же версия программы и лицензия.

[Встроенная база](src/data/models.md) охватывает 118 конфигураций 41 модели Dell Precision и XPS. В разделе **«О программе»** видны результат поиска в базе, источник показаний и доступные справочные характеристики. Прочерк в строке управления частотой означает, что поддержка ещё не определена. Для проверки программа не меняет частоты.

Кнопка **«Скопировать диагностику»** копирует в буфер обмена английский отчёт о видеокарте, драйвере, лимитах мощности и отброшенных показаниях. В него не входят Service Tag, имя пользователя, пути и список процессов. Программа ничего не отправляет автоматически. Проверьте текст перед отправкой.

<img src="screenshots/info-ru-1.0.12.png" width="600" alt="Сведения о ноутбуке и видеокарте">

### Процессы на видеокарте

В таблице внизу главного окна для каждой программы указаны PID, загрузка GPU, занятая видеопамять и папка. Наведите указатель на строку, чтобы увидеть полный путь. Первыми идут программы, которые заняли больше видеопамяти. Чтобы отсортировать список по имени, PID, загрузке или видеопамяти, нажмите на заголовок столбца. Повторное нажатие меняет порядок на обратный. Программа запоминает выбор. Пока указатель мыши находится на списке, строки не переставляются. Данные о загрузке и памяти берутся из счётчиков Windows и относятся только к видеокарте NVIDIA.

## Настройки

Нажмите кнопку **«Настройки»** внизу окна. Здесь можно выбрать язык (английский, русский или украинский) и тему, включить компактный режим и настроить автозапуск.

В блоке **«Тема»** можно выбрать **«Классическую»**, **«Модерн светлую»** или **«Модерн тёмную»**. Тема меняется сразу, размер окна остаётся прежним. Датчики, профили и настройки во всех темах одинаковые.

Настройка **«При работе от батареи»** временно меняет профиль. После подключения питания вернутся прежние пределы частот. В пункте **«Значок в трее»** можно выбрать температуру, мощность или загрузку. Они показываются зелёными цифрами, как в ThrottleStop. Когда видеокарта засыпает, возвращается обычный значок.

**«Восстанавливать ограничения»** включено по умолчанию. После сна Windows или восстановления связи с драйвером программа ждёт пробуждения видеокарты и повторно применяет пределы частот. Отключение этой функции не влияет на автозапуск и профиль батареи.

<img src="screenshots/settings-ru-1.0.12.png" width="600" alt="Настройки">

### Темы

**«Модерн тёмная»** показана в начале страницы. **«Модерн светлая»** устроена так же, но на белом фоне.

<img src="screenshots/main-light-ru-1.0.12.png" width="600" alt="Тема «Модерн светлая»">

#### Классическая тема

Серое окно в духе ThrottleStop с обычными кнопками и флажками Windows.

<img src="screenshots/classic-ru-1.0.12.png" width="600" alt="Классическая тема">

Страницы **«Настройки»** и **«О программе»** устроены одинаково во всех темах.

<img src="screenshots/classic-settings-ru-1.0.12.png" width="600" alt="Настройки в классической теме">

Полоска у нижнего края окна есть на всех страницах. В ней видны модель ноутбука, объём ОЗУ, видеокарта с объёмом её памяти и питание: от сети или от батареи с уровнем заряда.

### Компактный режим

Узкое окно в один столбец, доступно во всех темах. На главной нет логотипа, а в таблице процессов нет столбца с папкой.

<img src="screenshots/compact-ru-1.0.12.png" width="380" alt="Компактный режим, тема «Модерн светлая»"> <img src="screenshots/classic-compact-ru-1.0.12.png" width="380" alt="Компактный режим, классическая тема">

## Обновления

**«Проверять обновления автоматически»** включено по умолчанию. Программа проверяет GitHub при запуске и каждые 24 часа работы. Если выключить переключатель, останется ручная проверка кнопкой **«Проверить»**. Нажатие на уведомление в трее откроет настройки.

Когда программа найдёт новую версию, кнопка **«Проверить»** сменится на **«Обновить и перезапустить»**. Нажмите её и подтвердите загрузку EXE. Программа проверит размер, SHA-256 и версию файла, сохранит рядом предыдущую версию с расширением `.bak` и перезапустится из той же папки. Если новый процесс не запустится, программа попытается восстановить резервную копию. Если в релизе нет EXE с контрольной суммой, воспользуйтесь кнопкой **«Открыть GitHub»**. Она видна всегда.

<details>
<summary>Показать пример доступного обновления</summary>

Версия 1.0.13 на снимке приведена для примера. Перед заменой программа покажет путь к EXE и запросит подтверждение.

<img src="screenshots/update-ru-1.0.12.png" width="600" alt="Доступное обновление">

</details>

## Совместимость

### Почему некоторые функции могут быть недоступны

В **Precision 5510, 5520, 5530, 7510–7530 и 7710–7730** видеокарты Quadro серий M и P построены на архитектурах Maxwell и Pascal. [NVIDIA поддерживает ограничение частоты ядра](https://docs.nvidia.com/deploy/nvidia-smi/) командой `-lgc` начиная с более новой архитектуры Volta.

Если драйвер сообщает, что команда недоступна, программа пробует устаревшую команду `-ac`. Для неё нужна пара частот памяти и ядра. Программа выбирает ближайшую доступную частоту ядра, которая не превышает заданный предел. Если драйвер не выдаёт подходящую пару или отклоняет команду, ограничение частоты не действует, но мониторинг может работать.

**«Снижение предела мощности»** работает отдельно. Переключатель неактивен, если Windows не обнаруживает устройство NVIDIA Dynamic Boost (`nvpcf`) или не может определить его состояние.

### Модели Dell Precision, варианты видеокарт и руководства

Работа программы проверена только на Precision 5560 с RTX A2000. Нажмите на номер модели, чтобы открыть официальные руководства Dell.

| Dell Precision | Варианты видеокарт NVIDIA |
| --- | --- |
| [5510](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation/resources/manuals) | Quadro M1000M |
| [5520](https://www.dell.com/support/product-details/en-us/product/precision-15-5520-laptop/resources/manuals) | Quadro M1200 |
| [5530](https://www.dell.com/support/product-details/en-us/product/precision-15-5530-laptop/resources/manuals) | Quadro P1000, Quadro P2000 |
| [5540](https://www.dell.com/support/product-details/en-us/product/precision-15-5540-laptop/resources/manuals) | Quadro T1000, Quadro T2000 |
| [5550](https://www.dell.com/support/product-details/en-us/product/precision-15-5550-laptop/manuals) | Quadro T1000, Quadro T2000 |
| [5560](https://www.dell.com/support/product-details/en-us/product/precision-15-5560-laptop/manuals) | T1200, **RTX A2000** |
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

### Модели Dell XPS, варианты видеокарт и руководства

На XPS программа не проверялась. В ней нет привязки к модели ноутбука, поэтому она может работать, если драйвер NVIDIA принимает нужные команды. На XPS 15 9560 и 9570 с архитектурой Pascal ограничение частоты может быть недоступно. Версии без видеокарты NVIDIA не подходят.

| Dell&nbsp;XPS | Варианты видеокарт NVIDIA |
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

## Удаление

1. Выберите «Стандартный» и отключите «Снижение предела мощности».
2. В настройках отключите «Запуск при входе в Windows».
3. Закройте программу через значок в области уведомлений.
4. Удалите скачанный файл и папку `C:\Program Files\Precision-GPU`, если она есть.

## Сборка из исходного кода

Откройте PowerShell в корневой папке проекта и выполните команду.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

Готовый файл: `build\Dell Precision GPU Control.exe`.

## Обратная связь

Если возникнут проблемы, можно [задать мне вопрос на GitHub](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new) или [прислать исправление через pull request](https://github.com/modx-lab/Dell-Precision-GPU-Control/compare).

---

Независимый проект. Dell и NVIDIA не участвуют в его разработке.

Лицензия: [GPL-3.0](LICENSE). Встроенные шрифты Inter распространяются по [SIL Open Font License 1.1](src/fonts/LICENSE.txt).
