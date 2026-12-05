using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Windows.Threading;
using ZongziTEK.BlackboardSticker.Helpers;
using ZongziTEK.BlackboardSticker.Models;

namespace ZongziTEK.BlackboardSticker.Services
{
    public sealed class SettingsService : IDisposable
    {
        public const string SettingsFileName = "Settings.json";

        private readonly DispatcherTimer _autoSaveTimer;
        private readonly List<INotifyPropertyChanged> _subscribedObjects = new();
        private bool _isLoaded;

        public Settings Settings { get; private set; } = new();

        public bool IsFirstRun { get; private set; }

        public string SettingsFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName);

        public SettingsService()
        {
            _autoSaveTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _autoSaveTimer.Tick += AutoSaveTimer_Tick;
        }

        public bool Load()
        {
            IsFirstRun = !File.Exists(SettingsFilePath);

            if (!IsFirstRun)
            {
                try
                {
                    string text = File.ReadAllText(SettingsFilePath);
                    Settings loadedSettings = JsonConvert.DeserializeObject<Settings>(text);
                    if (loadedSettings != null)
                    {
                        Settings = loadedSettings;
                    }
                }
                catch (Exception ex)
                {
                    ConsoleHelper.WriteLog("加载设置时遇到错误", "error");
                    Console.WriteLine("--- 错误信息 ---");
                    Console.WriteLine(ex);
                    Console.WriteLine("--- 错误信息末尾 ---");
                }
            }

            BindSettings(Settings);
            _isLoaded = true;

            return IsFirstRun;
        }

        public void Save()
        {
            if (!_isLoaded) return;

            _autoSaveTimer.Stop();

            try
            {
                string text = JsonConvert.SerializeObject(Settings, Formatting.Indented);
                File.WriteAllText(SettingsFilePath, text);
            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteLog("保存设置时遇到错误", "error");
                Console.WriteLine("--- 错误信息 ---");
                Console.WriteLine(ex);
                Console.WriteLine("--- 错误信息末尾 ---");
            }
        }

        public string GetDataPath()
        {
            string path;

            if (Settings.Storage.IsFilesSavingWithProgram)
            {
                path = AppDomain.CurrentDomain.BaseDirectory;
            }
            else
            {
                path = Settings.Storage.DataPath;
                if (!path.EndsWith("\\") && !path.EndsWith("/"))
                {
                    path += "\\";
                }

                if (!new DirectoryInfo(path).Exists)
                {
                    try { new DirectoryInfo(path).Create(); }
                    catch { }
                }
            }

            return path;
        }

        private void BindSettings(Settings settings)
        {
            UnbindSettings();

            settings.PropertyChanged += OnSettingsPropertyChanged;
            _subscribedObjects.Add(settings);

            foreach (PropertyInfo property in typeof(Settings).GetProperties())
            {
                if (property.GetValue(settings) is INotifyPropertyChanged child && !ReferenceEquals(child, settings))
                {
                    child.PropertyChanged += OnSettingsPropertyChanged;
                    _subscribedObjects.Add(child);
                }
            }
        }

        private void UnbindSettings()
        {
            foreach (INotifyPropertyChanged obj in _subscribedObjects)
            {
                obj.PropertyChanged -= OnSettingsPropertyChanged;
            }
            _subscribedObjects.Clear();
        }

        private void OnSettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (!_isLoaded) return;

            _autoSaveTimer.Stop();
            _autoSaveTimer.Start();
        }

        private void AutoSaveTimer_Tick(object sender, EventArgs e)
        {
            Save();
        }

        public void Dispose()
        {
            _autoSaveTimer.Stop();
            _autoSaveTimer.Tick -= AutoSaveTimer_Tick;
            UnbindSettings();
        }
    }
}
