# Obsidian config watcher service

This service watch of Obsidian configuration file.

When event of changing is triggered service remove property "Open" in any vault and update desktop entry current user.

## Build

Before start build service we must restore packages. 

``` bash
dotnet restore
```

## How to build

``` bash
dotnet publish -c Release -r linux-x64 --self-contained=true -p:PublishSingleFile=true -p:GenerateRuntimeConfigurationFiles=true -o artifacts
```

## How to register service

Make a configuration file for Systemd with next content:

``` text
[Unit]
Description=Obsidian configuration file watcher service.

[Service]
Type=notify
WorkingDirectory=<directoryWithExecutableFile>
ExecStart=<directoryWithExecutableFile>/ObsidianConfigWatcherService
User=<yourUserName>
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
```

<details>
  <summary>Example</summary>
  
  ``` text
    [Unit]
    Description=Obsidian configuration file watcher service.

    [Service]
    Type=notify
    WorkingDirectory=/opt/ObsidianConfigWatcherService
    ExecStart=/opt/ObsidianConfigWatcherService/ObsidianConfigWatcherService
    User=user
    Restart=always
    RestartSec=5

    [Install]
    WantedBy=multi-user.target
  ```
</details>

Systemd expects all configuration files to be put under '/etc/systemd/system/'. Copy the service configuration file to '/etc/systemd/system/obsidianConfigWatcher.service'. Then tell systemd to reload the configuration files, and start the service.


``` bash
sudo systemctl daemon-reload
sudo systemctl start obsidianConfigWatcher
```

To enable automatic startup of the service on boot, run the following command:

``` bash
sudo systemctl enable obsidianConfigWatcher
```

