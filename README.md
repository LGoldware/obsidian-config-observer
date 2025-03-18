# Obsidian config observer

Сервис выполняет определенные действия основанные на изменениях в файле конфигурации Obsidian для текущего пользователя.

## События и действия

Ниже приведены отслеживаемые сервисом изменения в файле конфигурации и реакция на них.

### При старте

В момент запуска сервиса, при наличии файла конфигурации, выполняются следующие действия:

- задание значение "False" в поле "Open" для каждого хранилища, с последующим сохранением файла конфигурации
- обновление списка доступных для открытия хранилищ из контекстного меню иконки приложения 

В случае отсутствия файла сервис ожидает его появления и затем выполняет действия описанные выше.

### В процессе работы

Тут можно отметить только несколько случаев:

- наличие значение "True" в поле "Open" в любом из хранилищ => задаем значение "False" в поле "Open" для каждого хранилища, сохраняем файл конфигурации
- количество хранилищ было изменено => выполняем действия как при старте сервиса

## Переназначение местонахождения файлов

По определенным причинам может возникнуть необходимость указать местонахождение файла конфигурации либо же какой файл использовать как основу для генерации нового desktop файла.
Для этого требуется изменить содержимое файла appsettings.json, находящийся рядом с исполняемым файлом.

```json
{
  // ... имеющееся содержимое по умолчанию
  
  "PathCollection" : {
    // путь к файлу концигурации Obsidian (не обязательный)
    "ConfigurationFilePath" : "/path/to/file/obsidian.json",
    // путь к генерируемому файлу desktop со списком доступных хранилищ (не обязательный)
    "UserDesktopEntryFilePath" : "/path/to/file/user-obsidian.desktop",
    // путь к файлу основе, используемый для генерации пользовательского файла desktop (не обязательный)
    "CommonDesktopEntryFilePath" : "Resources/common-obsidian.desktop"
  }
}
```

Можно использовать, как относительные, так и полные пути к файлам.

## Ручная сборка и запуск

### Сборка

Для выполнения ручной сборки приложения необходимо выполнить следующую последовательность команд:

``` bash
dotnet restore
dotnet build --no-restore
dotnet publish ObsidianConfigObserver.Desktop.Daemon --runtime linux-x64 --self-contained -p:DebugType=None -o artifacts
```

Результатом в папке `artifacts` будет 2 файла, которые требуется поместить в удобную директорию.

### Регистрация службы в SystemD

Используя шаблон ниже, создаем файл конфигурации службы.

``` text
[Unit]
Description=Obsidian configuration file watcher service.

[Service]
Type=notify
WorkingDirectory=<directoryWithExecutableFile>
ExecStart=<directoryWithExecutableFile>/obsidian-config-observer
User=<yourUserName>
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
```

<details>
  <summary>Пример</summary>
  
  ``` text
    [Unit]
    Description=Obsidian configuration file watcher service.

    [Service]
    Type=notify
    WorkingDirectory=/opt/obsidian-config-observer
    ExecStart=/opt/obsidian-config-observer/ObsidianConfigObserver.Desktop.Daemon
    User=user
    Restart=always
    RestartSec=5

    [Install]
    WantedBy=multi-user.target
  ```
</details>

SystemD ожидает, что все конфигурационные файлы будут помещены в '/etc/systemd/system/'. 
Скопируйте файл конфигурации службы в '/etc/systemd/system/obsidianConfigObserver.service'.

Затем укажите демону SystemD перезагрузить файлы конфигурации и запустить службу.

``` bash
sudo systemctl daemon-reload
sudo systemctl start obsidianConfigObserver
```

Чтобы включить автоматический запуск службы при загрузке, выполните следующую команду:

``` bash
sudo systemctl enable obsidianConfigObserver
```

