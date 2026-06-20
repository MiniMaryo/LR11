# Лабораторная работа 11

## Создание Captcha

Выполнил: Кунёв Антон

### Описание

Проект сделан на Windows Forms (.NET Framework) с использованием Entity Framework.
В работе используется база данных `DB_Users` и таблица `Users`.

В приложении реализовано:

- форма авторизации пользователя;
- проверка логина и пароля по данным из базы;
- открытие формы Captcha при ошибке авторизации;
- генерация случайного кода Captcha;
- обновление Captcha по кнопке;
- автоматическое обновление Captcha по таймеру каждые 10 секунд;
- закрытие формы Captcha при правильном вводе кода.

### Состав проекта

- `LabWork11.slnx` - файл решения;
- `LabWork11_Kunev_Anton` - проект Windows Forms;
- `UserDB.sql` - скрипт для создания базы данных и заполнения таблицы;
- `Models` - классы модели Entity Framework;
- `MainForm` - форма авторизации;
- `CaptchForm` - форма проверки Captcha.

### Как запустить

1. Открыть SQL Server Management Studio.
2. Подключиться к серверу `localhost\SQLEXPRESS` через проверку подлинности Windows.
3. Выполнить скрипт `UserDB.sql`.
4. Открыть решение `LabWork11.slnx` в Visual Studio.
5. Проверить строку подключения в `App.config`.
6. Запустить проект.

Строка подключения настроена на локальный SQL Server Express:

```xml
data source=localhost\SQLEXPRESS;initial catalog=DB_Users;integrated security=True;encrypt=False
```

