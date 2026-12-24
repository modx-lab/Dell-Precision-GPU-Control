# Dell Precision GPU Control [v1.0.6](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/tag/v1.0.6)

**Русский** · [English](README.md) · [Українська](README.uk.md) · [Скачать для Windows](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases)

Утилита для ноутбуков Dell Precision позволяет ограничить частоты ядра и видеопамяти NVIDIA, следить за мощностью, температурой GPU и Hot Spot и видеть причины троттлинга. Для работы от батареи можно выбрать отдельный профиль.

<img src="screenshots/main-ru.png" width="600" alt="Главное окно">

*В главном окне выбран «Средний» режим, в компактном — «Тихий». Показания датчиков и процессы приведены для примера.*

## Что нового в 1.0.6

- Если загружены GPU, контроллер памяти, видеокодер или декодер, программа показывает «Под нагрузкой», даже когда драйвер сообщает о простое. Процент на карточке по-прежнему отражает только загрузку GPU.
- Если все показатели загрузки нулевые, но карта потребляет от 15 Вт при частоте ядра от 800 МГц, появляется статус «Активна».
- При открытом окне показания обновляются примерно каждые 1,5 секунды при активности и каждые 4 секунды в простое. Спящую карту программа не будит.

## Зачем ограничивать видеокарту

В тонком корпусе [Dell Precision 5560](https://www.notebookcheck.net/Dell-Precision-5560-workstation-review-The-Quadro-RTX-A2000-boost.568606.0.html) инженеры Dell разместили мощный процессор и дискретную видеокарту. Когда оба чипа долго работают под нагрузкой, системе охлаждения бывает трудно отвести всё тепло. Чтобы избежать перегрева, ноутбук может снижать частоты.

На моделях с [NVIDIA Dynamic Boost](https://www.nvidia.com/en-us/products/workstations/professional-laptops/) процессор (CPU) и видеокарта (GPU) делят общий лимит мощности. Если скорость работы зависит в основном от CPU, запас производительности видеокарты может оказаться избыточным. В этом случае ограничение частоты GPU помогает снизить нагрев и может оставить процессору больше мощности.

> **Моя рекомендация** — использовать Dell Precision GPU Control вместе с [ThrottleStop](https://www.techpowerup.com/download/techpowerup-throttlestop/) для настройки процессора. Если подобрать лимиты мощности CPU и GPU под свои задачи, ноутбук может меньше нагреваться и работать стабильнее при длительной нагрузке.

## Как выбрать режим

В таблице указаны **пределы частот** для Precision 5560 с RTX A2000. Текущие частоты могут быть ниже. Начните со «Среднего» режима. Если хотите ещё снизить нагрев, попробуйте «Тихий».

| Режим | Ядро | Видеопамять | Когда выбрать |
| --- | ---: | ---: | --- |
| **Тихий** | 1000 МГц | 5001 МГц | Когда ради меньшего нагрева можно пожертвовать частью производительности. |
| **Средний** | 1200 МГц | 5001 МГц | Для повседневных задач, которым нужна более высокая частота ядра. |
| **Стандартный** | Авто | Авто | Чтобы снять оба ограничения и вернуть управление частотами драйверу. |

> При обновлении с **v1.0.3** программа сохраняет прежние пределы частот. Если вы использовали режим «Тихий», выберите его ещё раз, чтобы применить новый предел частоты видеопамяти.

На других видеокартах пределы зависят от частот, которые сообщает драйвер. Оба режима выбирают частоту памяти, ближайшую к 90% максимума. Программа учитывает только частоты от 80% до 100% максимума, исключая сам максимум. Если подходящих значений нет, памятью управляет драйвер.

**Ручная настройка.** Задайте предел частоты ядра и, если доступен второй ползунок, видеопамяти. Чтобы оставить управление памятью драйверу, выберите «Авто». Нажмите «Применить».

**Предел мощности.** Переключатель «Снижение предела мощности» отключает Dynamic Boost независимо от режима. На тестовой видеокарте предел снизился с 45 до 40 Вт. Чтобы вернуть все штатные настройки, выберите «Стандартный» и выключите переключатель.

Ограничение частоты может снизить производительность в играх и при высокой нагрузке.

## Совместимость

**Проверено только на Dell Precision 5560 с RTX A2000.** Доступность функций зависит от видеокарты и драйвера.

Если возникнут проблемы, вы всегда можете [задать мне вопрос на GitHub](https://github.com/modx-lab/Dell-Precision-GPU-Control/issues/new) или [прислать исправление через pull request](https://github.com/modx-lab/Dell-Precision-GPU-Control/compare).

Нажмите на номер модели, чтобы открыть официальные руководства Dell.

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

### Почему некоторые функции могут быть недоступны

В **Precision 5510, 5520, 5530, 7510–7530 и 7710–7730** видеокарты Quadro серий M и P построены на архитектурах Maxwell и Pascal. [NVIDIA поддерживает ограничение частоты ядра](https://docs.nvidia.com/deploy/nvidia-smi/) командой `-lgc` начиная с более новой архитектуры Volta.

Если драйвер сообщает, что команда недоступна, программа пробует устаревшую команду `-ac`. Для неё нужна пара частот памяти и ядра. Программа выбирает ближайшую доступную частоту ядра, которая не превышает заданный предел. Если драйвер не выдаёт подходящую пару или отклоняет команду, мониторинг может работать, а ограничение частоты — нет.

**«Снижение предела мощности»** работает отдельно. Переключатель неактивен, если Windows не обнаруживает устройство NVIDIA Dynamic Boost (`nvpcf`) или не может определить его состояние.

Понадобятся 64-разрядная Windows, .NET Framework 4.7.2 или новее, драйвер NVIDIA и права администратора.

## Первый запуск

1. Скачайте файл `.exe` со [страницы релизов](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases) и запустите его от имени администратора. Установщик не нужен.
2. Выберите режим и проверьте температуру и мощность при обычной нагрузке. В окне также видны частоты, загрузка GPU, состояние ожидания и процессы, которые используют видеокарту.

## Сведения о видеокарте

Нажмите **ⓘ**, чтобы увидеть версию программы, BIOS ноутбука, драйвер NVIDIA, VBIOS, тип видеопамяти, текущий предел мощности и состояние Dynamic Boost. Кнопка **«Скопировать информацию»** помещает сведения со страницы в буфер обмена. Перед отправкой проверьте текст.

В карточке **GPU / Hot Spot** слева показана температура ядра, справа — самой горячей точки чипа. Прочерк означает, что показание недоступно. Внизу указан максимум температуры ядра за сеанс по данным опроса.

Наведите указатель на карточки для подробной статистики. Индикатор под названием ноутбука различает сон видеокарты, простой и активную работу. Он также показывает ограничения по температуре и питанию, о которых сообщает драйвер.

Карточка **«Загрузка»** показывает, какую долю времени за последний интервал измерения NVIDIA графический процессор выполнял хотя бы одну задачу. Ниже указан объём занятой видеопамяти. Даже при 0% статус может быть «Под нагрузкой», если занят контроллер памяти, видеокодер или декодер.

<img src="screenshots/info-ru.png" width="600" alt="Сведения о видеокарте">

## Настройки

Нажмите на шестерёнку справа вверху. Здесь можно выбрать язык (английский, русский или украинский), тему (тёмную, светлую или системную), включить компактный режим и настроить автозапуск.

Для работы от батареи можно выбрать временный профиль. После подключения питания вернутся прежние настройки. Вместо значка в трее можно показывать температуру, мощность или загрузку.

**«Восстанавливать ограничения»** включено по умолчанию. После сна Windows или восстановления связи с драйвером программа ждёт пробуждения видеокарты и повторно применяет пределы частот. Отключение этой функции не влияет на автозапуск и профиль батареи.

<img src="screenshots/settings-ru.png" width="600" alt="Настройки">

**Автозапуск включён по умолчанию.** Программа копирует себя в `C:\Program Files\Precision-GPU`, создаёт задачу в Планировщике заданий и восстанавливает настройки при входе в Windows.

У программы нет цифровой подписи, поэтому Windows SmartScreen может показать предупреждение.

### Обновления

**«Проверять обновления автоматически»** включено по умолчанию. Программа проверяет GitHub при запуске и каждые 24 часа работы. Если выключить переключатель, останется ручная проверка кнопкой **«Проверить»**. Нажатие на уведомление в трее откроет настройки.

Нажмите **«Обновить и перезапустить»** и подтвердите загрузку EXE. Программа проверит размер, SHA-256 и версию файла, сохранит рядом предыдущую версию с расширением `.bak` и перезапустится по прежнему пути. Если новый процесс не запустится, программа попытается восстановить резервную копию. Если в релизе нет EXE с контрольной суммой, воспользуйтесь кнопкой **«Открыть GitHub»**.

<details>
<summary>Показать пример доступного обновления</summary>

Версия 1.0.6 на снимке приведена для примера. Перед заменой программа покажет путь к EXE и запросит подтверждение.

<img src="screenshots/update-ru.png" width="600" alt="Показать пример доступного обновления">

</details>

### Компактный режим · Светлая тема

<img src="screenshots/compact-ru.png" width="400" alt="Компактный режим · Светлая тема">

### Процессы на видеокарте

Нажмите на карточку процессов, чтобы увидеть имена программ и пути к файлам.

<img src="screenshots/processes-ru.png" width="600" alt="Процессы на видеокарте">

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

Готовый файл — `build\Dell Precision GPU Control.exe`.

---

Независимый проект. Dell и NVIDIA не участвуют в его разработке.
