using System;
using System.ComponentModel;
using System.IO;
using DesktopAvatar.Core.Config;
using DesktopAvatar.Service.Interface;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace DesktopAvatar.Service;

/// <summary>
/// 桌面分身独立版的配置服务：AppData 下的单个 JSON 文件。
/// 分身配置的任何属性变更都会立即落盘，文件很小，代价可以忽略。
/// </summary>
public class ConfigService : IConfigService
{
    private static readonly string ConfigFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DesktopAvatar",
        "config.json");

    private readonly AppConfig _config;
    private readonly ILogger<ConfigService> _logger;

    public ConfigService(ILogger<ConfigService> logger)
    {
        _logger = logger;
        _config = Load();
        _config.ChildSessionConfig.PropertyChanged += OnChildSessionConfigPropertyChanged;
    }

    public AppConfig Get() => _config;

    public void Save()
    {
        try
        {
            var directory = Path.GetDirectoryName(ConfigFilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(
                ConfigFilePath,
                JsonConvert.SerializeObject(_config, Formatting.Indented));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "保存配置失败：{Path}", ConfigFilePath);
        }
    }

    private void OnChildSessionConfigPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        Save();
    }

    private AppConfig Load()
    {
        try
        {
            if (File.Exists(ConfigFilePath))
            {
                var config = JsonConvert.DeserializeObject<AppConfig>(
                    File.ReadAllText(ConfigFilePath));
                if (config is not null)
                {
                    return config;
                }
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "读取配置失败，使用默认配置：{Path}", ConfigFilePath);
        }

        return new AppConfig();
    }
}
