using System;
using System.ComponentModel;
using System.IO;
using DesktopAvatar.Core.Config;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace DesktopAvatar.Service.Interface;

/// <summary>配置服务接口，保持与原实现的调用形态一致。</summary>
public interface IConfigService
{
    AppConfig Get();

    void Save();
}
