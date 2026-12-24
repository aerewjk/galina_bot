# En
# Galina_bot
Galinabot (aka Galya) is a local, voice-controlled bot currently under development, designed to handle routine commands.

### Installation:
1. Download the latest release from the GitHub page.
2. Extract the downloaded .zip archive.
3. Run `galina_bot.exe`.

Note: Upon the first launch, the bot will prompt you to download one of the available models, which will process your commands locally. The **best** models are marked as **"recommend"** or **"recommend+"**.
Once selected, the model will be automatically downloaded and saved to the following path: `Users/USER/AppData/Galina`.

### Usage:
**The bot uses a voice-based control system.**
Press and hold the hotkeys (by default, **Ctrl + Alt**, then press and hold the **"-" (minus) key**), speak your command, and then release the minus key. The bot will receive the command, process it, and then execute it.

### List of available commands **(Supports only Russian command forms)**:
* "Привет" (Hello) — Triggers an audible signal.
* "Галя" (Galya) — Triggers an audible signal.
* "Найди [QUERY]" (Find [QUERY]) — Opens your web browser with the specified search query. Example: "Find photos of cute cats."
* "Таймер [TIME]" (Timer [TIME]) — Sets a timer for the specified duration. Example: "Set a timer for 3 hours, 15 minutes, and 22 seconds."
* "Добавь автозагрузку" (Add to startup) — Adds the current instance of the bot to your system's startup programs. Example: "Add yourself to startup."

### Technology Stack:
* **Speech Recognition:** [Whisper.net](https://github.com/sandrohanea/whisper.net) (a C# wrapper) and the [OpenAI Whisper](link) model. * **Mathematical parsing:** [NCalc](https://github.com/ncalc/ncalc) – for calculating timers.
* **Keyboard hooks:** [WindowsInput](https://github.com/MediatedCommunications/WindowsInput) – for intercepting hotkeys.
* **Changelog generation:** [git-cliff](https://github.com/orhun/git-cliff)
# Ru
# Galina_bot
Galinabot (aka Галя) - разрабатывающийся локальный бот с голосовым управлением, нацеленный на работу с рутинными командами.

### Установка:
1. Установите последний доступный релиз со страницы на GitHub
2. Распакуйте полученный архив .zip
3. Запустите galina_bot.exe

Примечание: при первом запуске бот предложит скачать вам одну из доступных моделей, которая будет локально обрабатывать ваши команды. **Лучшие** модели отмечены **"recommend" и "recommend+"**
После выбора модель автоматически скачается и сохранится в по пути **Users/USER/AppData/Galina**

### Использование:
**Бот использует голосовую систему управления.**
Зажмите горячие клавиши (по умолчанию ***ctrl + alt, а затем зажмите клавишу "-"*** (минус)), произнесите команду, а затем отпустите клавишу минуса. Бот получит команду, и после обработки выполнит команду

### Список доступных команд:
* "Привет" - Подает звуковой сигнал
* "Галя" - Подает звуковой сигнал
* "Найди [ЗАПРОС]" - Открывает браузер, с открытым запросом. Пример: "Найди фото милых котиков" 
* "Таймер [ВРЕМЯ]" - Запускает таймер на указанное время. Пример: "Поставь таймер на 3 часа, 15 минут и 22 секунды" 
* "Добавь автозагрузку" - Добавляет запущенную версию бота в автозагрузку. Пример: "Добавь себя в автозагрузку."

### Стек технологий:
* **Распознавание речи:** [Whisper.net](https://github.com/sandrohanea/whisper.net) (обертка для C#) и модель [OpenAI Whisper](link).
* **Парсинг математики:** [NCalc](https://github.com/ncalc/ncalc) - для вычисления таймеров.
* **Хуки клавиатуры:** [WindowsInput](https://github.com/MediatedCommunications/WindowsInput) - для перехвата горячих клавиш.
* **Генерация Changelog:** [git-cliff](https://github.com/orhun/git-cliff)
>>>>>>> ff8d2d1b6e8f04901239e803e085b11ee47343d3
