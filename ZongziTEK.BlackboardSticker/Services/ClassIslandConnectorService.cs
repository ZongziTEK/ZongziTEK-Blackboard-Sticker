using dotnetCampus.Ipc.CompilerServices.GeneratedProxies;
using dotnetCampus.Ipc.IpcRouteds.DirectRouteds;
using dotnetCampus.Ipc.Pipes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using dotnetCampus.Ipc.Context;
using ZongziTEK.BlackboardSticker.Helpers;
using ZongziTEK.BlackboardSticker.Interfaces;
using ZongziTEK.BlackboardSticker.Models;
using ZongziTEK.BlackboardSticker.Shared.IPC;

namespace ZongziTEK.BlackboardSticker.Services
{
    public class ClassIslandConnectorService : IManagedService
    {
        public bool IsConnected => _isConnected;
        public bool IsTimetableSyncEnabled => _isTimetableSyncEnabled;
        public List<Lesson> TimetableShared => _timetableShared;

        private readonly TimetableService _timetableService;

        private IpcProvider? _ipcProvider;
        private PeerProxy? _peerProxy;
        private IConnectService? _connectService;
        private JsonIpcDirectRoutedProvider? _ipcDirectRoutedProvider;

        private bool _isConnected;
        private bool _isTimetableSyncEnabled;
        private List<Lesson> _timetableShared = new();

        public ClassIslandConnectorService(TimetableService timetableService)
        {
            _timetableService = timetableService;
        }

        private void RegisterNotificationHandlers()
        {
            _ipcDirectRoutedProvider!.AddNotifyHandler(
                "ZongziTEK_Blackboard_Sticker_Connector.ServiceStarted",
                OnClassIslandPluginConnectionStarted);
            ConsoleHelper.WriteLog("订阅 ClassIsland 插件 ConnectService 启动完毕事件", "info");

            _ipcDirectRoutedProvider!.AddNotifyHandler(
                "ZongziTEK_Blackboard_Sticker_Connector.ServiceStopped",
                OnClassIslandPluginConnectionStopped);
            ConsoleHelper.WriteLog("订阅 ClassIsland 插件 ConnectService 停止事件", "info");

            _ipcDirectRoutedProvider!.AddNotifyHandler(
                "ZongziTEK_Blackboard_Sticker_Connector.TimetableUpdated",
                OnClassIslandTimetableUpdated);
            ConsoleHelper.WriteLog("订阅 ClassIsland 课程表变化事件", "info");

            _ipcDirectRoutedProvider!.AddNotifyHandler(
                "ZongziTEK_Blackboard_Sticker_Connector.IsTimetableSyncEnabledChanged",
                OnIsTimetableSyncEnabledChanged);
            ConsoleHelper.WriteLog("订阅 IsTimetableSyncEnabledChanged 事件", "info");

            _ipcDirectRoutedProvider!.AddNotifyHandler(
                "ZongziTEK_Blackboard_Sticker_Connector.IslandTerritoryChanged",
                OnIslandTerritoryChanged);
            ConsoleHelper.WriteLog("订阅 IslandTerritoryChanged 事件", "info");
        }

        public async Task StartAsync(CancellationToken _)
        {
            _ipcProvider = new IpcProvider("ZongziTEK_Blackboard_Sticker", new IpcConfiguration { AutoReconnectPeers = true });
            _ipcDirectRoutedProvider = new JsonIpcDirectRoutedProvider(_ipcProvider);

            // add notify handler
            RegisterNotificationHandlers();

            // connect
            _ipcDirectRoutedProvider.StartServer();
            ConsoleHelper.WriteLog("启动 IPC 服务器", "info");

            ConsoleHelper.WriteLog("开始连接 ClassIsland 插件", "info");
            _peerProxy = await _ipcProvider.GetAndConnectToPeerAsync("ZongziTEK_Blackboard_Sticker_Connector");
            _connectService = _ipcProvider.CreateIpcProxy<IConnectService>(_peerProxy);
            ConsoleHelper.WriteLog("连接到 ClassIsland 成功", "info");
            _isConnected = true;

            // get initial value
            _isTimetableSyncEnabled = await _connectService.GetIsTimetableSyncEnabled();

            // call methods once
            await UpdateTimetableServiceAsync();
            OnIslandTerritoryChanged();
        }

        public Task StopAsync(CancellationToken _)
        {
            _isConnected = false;

            UpdateTimetableServiceState(false);
            ResetIslandTerritory();

            if (_ipcDirectRoutedProvider != null)
            {
                _ipcDirectRoutedProvider.IpcProvider.Dispose();
                _ipcDirectRoutedProvider = null;
            }

            return Task.CompletedTask;
        }

        private async Task OnClassIslandPluginConnectionStarted() // 接收到通知时触发
        {
            ConsoleHelper.WriteLog("ClassIsland 插件 ConnectService 启动完毕事件触发", "info");
            _isConnected = true;
            await UpdateTimetableServiceAsync();
        }

        private void OnClassIslandPluginConnectionStopped() // 接收到通知时触发
        {
            ConsoleHelper.WriteLog("ClassIsland 插件 ConnectService 停止事件触发", "info");
            _isConnected = false;

            UpdateTimetableServiceState(true);
            ResetIslandTerritory();
        }

        private void ResetIslandTerritory()
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                var mainWindow = App.Current.MainWindow as MainWindow;

                if (mainWindow == null) return;

                mainWindow.Creep(0, true);
                ConsoleHelper.WriteLog("取消避让 ClassIsland 主界面", "info");
            });
        }

        private async void OnClassIslandTimetableUpdated()
        {
            ConsoleHelper.WriteLog("ClassIsland 课程表变化", "info");
            await UpdateTimetableServiceAsync();
        }

        private async void OnIsTimetableSyncEnabledChanged()
        {
            ConsoleHelper.WriteLog("IsTimetableSyncEnabled 变化", "info");
            _isTimetableSyncEnabled = await _connectService.GetIsTimetableSyncEnabled();

            await UpdateTimetableServiceAsync();
        }

        private async void OnIslandTerritoryChanged()
        {
            var islandTerritoryHeight = await _connectService.GetIslandTerritoryHeight();
            var islandDockingLocation = await _connectService.GetIslandDockingLocation();
            bool isTop = islandDockingLocation <= 2;

            App.Current.Dispatcher.Invoke(() =>
            {
                var mainWindow = App.Current.MainWindow as MainWindow;
                mainWindow.Creep(islandTerritoryHeight - 16, isTop);
            });

            ConsoleHelper.WriteLog("黑板贴避让 ClassIsland 主界面", "info");
        }

        private async Task UpdateTimetableServiceAsync()
        {
            if (_connectService != null)
            {
                _timetableShared = await _connectService.GetCurrentTimetable() ?? new List<Lesson>();
            }

            UpdateTimetableServiceState(true);
            ConsoleHelper.WriteLog("由 ClassIsland Connector 更新正在显示的课程表", "info");
        }

        private void UpdateTimetableServiceState(bool isConnectorRegistered)
        {
            void Update()
            {
                _timetableService.UpdateClassIslandState(
                    isConnectorRegistered,
                    _isConnected,
                    _isTimetableSyncEnabled,
                    _timetableShared);
            }

            if (App.Current.Dispatcher.CheckAccess())
            {
                Update();
            }
            else
            {
                App.Current.Dispatcher.Invoke(Update);
            }
        }
    }
}
