# Dell Precision GPU Control [v1.0.5](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/tag/v1.0.5)

**Русский** · [English](README.md) · [Українська](README.uk.md) · [Скачать для Windows](https://github.com/modx-lab/Dell-Precision-GPU-Control/releases)

Утилита для ноутбуков Dell Precision позволяет ограничить частоту и мощность видеокарты NVIDIA, чтобы снизить нагрев и расход энергии.

<img src="screenshots/main-ru.png" width="600" alt="Главное окно">

*Показания видеокарты и процессы на снимках приведены для примера.*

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

| Dell Precision | Варианты видеокарт NVIDIA | Документация |
| --- | --- | --- |
| [5510](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation) | Quadro M1000M | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-m5510-workstation/resources/manuals) |
| [5520](https://i.dell.com/sites/doccontent/shared-content/data-sheets/en/Documents/Precision-5520-Spec-Sheet.pdf#page=2) | Quadro M1200 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-5520-laptop/resources/manuals) |
| [5530](https://dl.dell.com/topicspdf/precision-15-5530-laptop_specifications_en-us.pdf#page=10) | Quadro P1000, Quadro P2000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-5530-laptop/resources/manuals) |
| [5540](https://i.dell.com/sites/csdocuments/shared-content_data-sheets_documents/en/precision-5540-spec-sheet.pdf#page=4) | Quadro T1000, Quadro T2000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-5540-laptop/resources/manuals) |
| [5550](https://www.dell.com/en-us/shop/workstations-isv-certified/spd/precision-15-5550-laptop) | Quadro T1000, Quadro T2000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-5550-laptop/manuals) |
| [5560](https://downloads.dell.com/topicspdf/precision-15-5560-laptop_Owners-Manual_en-us.pdf#page=20) | T1200, **RTX A2000** | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-5560-laptop/manuals) |
| [5570](https://www.dell.com/en-us/shop/laptops-2-in-1-pcs/spd/precision-15-5570-laptop) | RTX A1000, RTX A2000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-5570-laptop/manuals) |
| [5680](https://www.dell.com/en-us/shop/laptops/spd/precision-16-5680-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-16-5680-laptop/resources/manuals) |
| [5690](https://www.dell.com/en-us/shop/dell-laptops/precision-5690-workstation/spd/precision-16-5690-laptop) | RTX 1000 Ada, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-16-5690-laptop/resources/manuals) |
| [5750](https://dl.dell.com/topicspdf/precision-17-5750-laptop_Owners-Manual_en-us.pdf#page=14) | Quadro T2000, Quadro RTX 3000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-5750-laptop/resources/manuals) |
| [5760](https://dl.dell.com/topicspdf/precision-17-5760-laptop_users-guide_en-us.pdf#page=19) | RTX A2000, RTX A3000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-5760-laptop/resources/manuals) |
| [5770](https://www.dell.com/en-us/shop/dell-laptops-and-notebooks/spd/precision-17-5770-laptop) | RTX A2000, RTX A3000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-5770-laptop/resources/manuals) |
| [7510](https://i.dell.com/sites/csdocuments/Shared-Content_data-Sheets_Documents/en/us/Dell_Precision_15_7000_Series_7510_Spec_Sheet.pdf#page=2) | Quadro M1000M, Quadro M2000M | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-m7510-workstation/resources/manuals) |
| [7520](https://i.dell.com/sites/doccontent/shared-content/data-sheets/en/Documents/Precision-7520-Spec-Sheet.pdf#page=2) | Quadro M1200, Quadro M2200 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-7520-laptop/resources/manuals) |
| [7530](https://i.dell.com/sites/csdocuments/Product_Docs/en/precision-7530-spec-sheet.pdf#page=4) | Quadro P1000, Quadro P2000, Quadro P3200 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-7530-laptop/resources/manuals) |
| [7540](https://i.dell.com/sites/csdocuments/shared-content_data-sheets_documents/en/us/861_dell_precision_7540_spec_sheet.pdf#page=4) | Quadro T1000, Quadro T2000, Quadro RTX 3000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-7540-laptop/manuals) |
| [7550](https://downloads.dell.com/topicspdf/precision-15-7550-laptop_Users-Guide_en-us.pdf#page=5) | Quadro T1000, Quadro T2000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-7550-laptop/resources/manuals) |
| [7560](https://downloads.dell.com/topicspdf/precision-15-7560-laptop_Owners-Manual6_en-us.pdf#page=4) | T1200, RTX A2000, RTX A3000, RTX A4000, RTX A5000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-15-7560-laptop/resources/manuals) |
| [7670](https://i.dell.com/sites/csdocuments/Merchandizing_Docs/ja/mws-precision-7670-spec-sheet-jp.pdf#page=7) | RTX A1000, RTX A2000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-16-7670-laptop/resources/manuals) |
| [7680](https://www.dell.com/fr-ch/shop/cty/pdp/spd/precision-16-7680-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada, GeForce RTX 4090 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-16-7680-laptop/resources/manuals) |
| [7710](https://dl.dell.com/topicspdf/precision-m7710-workstation_owners-manual_en-us.pdf#page=51) | Quadro M3000M, Quadro M4000M, Quadro M5000M | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-m7710-workstation/resources/manuals) |
| [7720](https://dl.dell.com/topicspdf/precision-17-7720-laptop_owners-manual_en-us.pdf#page=59) | Quadro M1200, Quadro P3000, Quadro P4000, Quadro P5000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-7720-laptop/resources/manuals) |
| [7730](https://i.dell.com/sites/csdocuments/Product_Docs/en/precision-7730-spec-sheet.pdf#page=4) | Quadro P3200, Quadro P4200, Quadro P5200 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-7730-laptop/resources/manuals) |
| [7740](https://downloads.dell.com/topicspdf/precision-17-7740-laptop_Owners-Manual_en-us.pdf#page=15) | Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-7740-laptop/resources/manuals) |
| [7750](https://dl.dell.com/topicspdf/precision-17-7750-laptop_users-guide_en-us.pdf#page=5) | Quadro T1000, Quadro RTX 3000, Quadro RTX 4000, Quadro RTX 5000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-7750-laptop/resources/manuals) |
| [7760](https://dl.dell.com/topicspdf/precision-17-7760-laptop_owners-manual_en-us.pdf#page=21) | T1200, RTX A3000, RTX A4000, RTX A5000 | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-7760-laptop/resources/manuals) |
| [7770](https://www.dell.com/en-us/shop/dell-laptops/precision-7770-workstation/spd/precision-17-7770-laptop) | RTX A1000, RTX A3000, RTX A4500, RTX A5500, GeForce RTX 3080 Ti | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-7770-laptop/resources/manuals) |
| [7780](https://www.dell.com/en-us/shop/dell-laptops/precision-7780-workstation/spd/precision-17-7780-laptop) | RTX A1000, RTX 2000 Ada, RTX 3500 Ada, RTX 4000 Ada, RTX 5000 Ada | [Руководства](https://www.dell.com/support/product-details/en-us/product/precision-17-7780-laptop/resources/manuals) |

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

<img src="screenshots/info-ru.png" width="600" alt="Сведения о видеокарте">

## Настройки

Нажмите на шестерёнку справа вверху. Здесь можно выбрать язык (английский, русский или украинский), тему (тёмную, светлую или системную), включить компактный режим и настроить автозапуск.

Для работы от батареи можно выбрать временный профиль. После подключения питания вернутся прежние настройки. Вместо значка в трее можно показывать температуру, мощность или загрузку.

**«Восстанавливать ограничения»** включено по умолчанию. После сна Windows или восстановления связи с драйвером программа ждёт пробуждения видеокарты и повторно применяет пределы частот. Отключение этой функции не влияет на автозапуск и профиль батареи.

В разделе **«Обновления GitHub»** нажмите **«Проверить»**, чтобы сравнить установленную версию с последним релизом. Программа обращается к GitHub только по запросу. Если вышло обновление, можно открыть страницу релиза и установить его вручную.

<img src="screenshots/settings-ru.png" width="600" alt="Настройки">

**Автозапуск включён по умолчанию.** Программа копирует себя в `C:\Program Files\Precision-GPU`, создаёт задачу в Планировщике заданий и восстанавливает настройки при входе в Windows.

У программы нет цифровой подписи, поэтому Windows SmartScreen может показать предупреждение.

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
