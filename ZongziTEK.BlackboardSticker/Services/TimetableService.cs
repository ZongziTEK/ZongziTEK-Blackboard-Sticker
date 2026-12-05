using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using ZongziTEK.BlackboardSticker.Helpers;
using ZongziTEK.BlackboardSticker.Models;

namespace ZongziTEK.BlackboardSticker.Services
{
    public sealed class TimetableService
    {
        public const string TimetableFileName = "Timetable.json";
        public const string CurriculumsFileName = "Curriculums.json";

        private readonly SettingsService _settingsService;
        private readonly List<Lesson> _sharedLessons = new();

        private bool _isClassIslandConnectorRegistered;
        private bool _isClassIslandConnected;
        private bool _isTimetableSyncEnabled;

        public Timetable Timetable { get; private set; } = new();
        public Curriculums Curriculums { get; private set; } = new();
        public int SelectedDayIndex { get; private set; } = (int)DateTime.Today.DayOfWeek;
        public IReadOnlyList<Lesson> CurrentLessons { get; private set; } = Array.Empty<Lesson>();
        public string CurrentCurriculumText { get; private set; } = "";

        public bool IsClassIslandSource =>
            _isClassIslandConnectorRegistered && _isClassIslandConnected && _isTimetableSyncEnabled;

        public bool IsStructuredMode =>
            _settingsService.Settings.TimetableSettings.IsTimetableEnabled ||
            (_isClassIslandConnectorRegistered && _isTimetableSyncEnabled);

        public bool IsDaySelectionEnabled => !IsClassIslandSource;

        public event EventHandler TimetableChanged;

        public TimetableService(SettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public void Load()
        {
            LoadLocalTimetable();
            LoadCurriculums();
            RefreshSnapshot();
        }

        public void Refresh()
        {
            LoadLocalTimetable();
            LoadCurriculums();
            RefreshSnapshot();
        }

        public void SelectDay(int dayIndex)
        {
            if (dayIndex < 0 || dayIndex > 7) return;

            SelectedDayIndex = dayIndex;
            Refresh();
        }

        public void SelectToday()
        {
            SelectDay((int)DateTime.Today.DayOfWeek);
        }

        public void UpdateClassIslandState(
            bool isConnectorRegistered,
            bool isConnected,
            bool isTimetableSyncEnabled,
            IReadOnlyList<Lesson> sharedLessons)
        {
            _isClassIslandConnectorRegistered = isConnectorRegistered;
            _isClassIslandConnected = isConnected;
            _isTimetableSyncEnabled = isTimetableSyncEnabled;

            _sharedLessons.Clear();
            if (sharedLessons != null)
            {
                _sharedLessons.AddRange(sharedLessons);
            }

            RefreshSnapshot();
        }

        public Timetable CreateEditingSnapshot()
        {
            return CloneTimetable(Timetable);
        }

        public bool SaveTimetable(Timetable timetable)
        {
            if (timetable == null) return false;

            Timetable.Sort(timetable);

            try
            {
                File.WriteAllText(
                    _settingsService.GetDataPath() + TimetableFileName,
                    JsonConvert.SerializeObject(timetable, Formatting.Indented));
            }
            catch (Exception ex)
            {
                LogError("保存本地课程表时遇到错误", ex);
                return false;
            }

            Timetable = CloneTimetable(timetable);
            RefreshSnapshot();
            return true;
        }

        public bool SaveCurriculums(Curriculums curriculums)
        {
            if (curriculums == null) return false;

            curriculums = NormalizeCurriculums(curriculums);
            Curriculums = curriculums;

            try
            {
                File.WriteAllText(
                    _settingsService.GetDataPath() + CurriculumsFileName,
                    JsonConvert.SerializeObject(curriculums, Formatting.Indented));
            }
            catch (Exception ex)
            {
                LogError("保存本地课程表时遇到错误", ex);
                return false;
            }

            RefreshSnapshot();
            return true;
        }

        public void ExportTimetable(Timetable timetable, string filePath)
        {
            File.WriteAllText(filePath, JsonConvert.SerializeObject(timetable, Formatting.Indented));
        }

        public Timetable ImportTimetable(string filePath)
        {
            string text = File.ReadAllText(filePath);
            return NormalizeTimetable(JsonConvert.DeserializeObject<Timetable>(text));
        }

        public Timetable ImportCses(string filePath)
        {
            string text = File.ReadAllText(filePath);
            return Timetable.ConvertFromCses(text);
        }

        public static List<Lesson> GetDay(Timetable timetable, int dayIndex)
        {
            if (timetable == null) return new List<Lesson>();

            switch (dayIndex)
            {
                case 1:
                    return timetable.Monday;
                case 2:
                    return timetable.Tuesday;
                case 3:
                    return timetable.Wednesday;
                case 4:
                    return timetable.Thursday;
                case 5:
                    return timetable.Friday;
                case 6:
                    return timetable.Saturday;
                case 0:
                    return timetable.Sunday;
                case 7:
                    return timetable.Temp;
                default:
                    return timetable.Monday;
            }
        }

        public static int ToEditorDayIndex(int dayIndex)
        {
            return dayIndex == 7 ? 7 : (dayIndex + 6) % 7;
        }

        public static int ToSelectedDayIndex(int editorDayIndex)
        {
            if (editorDayIndex < 0 || editorDayIndex > 7) return 1;
            return editorDayIndex == 7 ? 7 : (editorDayIndex + 1) % 7;
        }

        private void LoadLocalTimetable()
        {
            string filePath = _settingsService.GetDataPath() + TimetableFileName;
            if (!File.Exists(filePath)) return;

            try
            {
                string text = File.ReadAllText(filePath);
                Timetable = NormalizeTimetable(JsonConvert.DeserializeObject<Timetable>(text));
            }
            catch (Exception ex)
            {
                LogError("加载本地课程表时遇到错误", ex);
            }
        }

        private void LoadCurriculums()
        {
            string filePath = _settingsService.GetDataPath() + CurriculumsFileName;
            if (!File.Exists(filePath)) return;

            try
            {
                string text = File.ReadAllText(filePath);
                Curriculums = NormalizeCurriculums(
                    JsonConvert.DeserializeObject<Curriculums>(text));
            }
            catch { }
        }

        private void RefreshSnapshot()
        {
            if (IsClassIslandSource)
            {
                CurrentLessons = _sharedLessons.ToArray();
            }
            else
            {
                CurrentLessons = GetDay(Timetable, SelectedDayIndex);
            }

            CurrentCurriculumText = GetCurriculumText(Curriculums, SelectedDayIndex);
            TimetableChanged?.Invoke(this, EventArgs.Empty);
        }

        private static string GetCurriculumText(Curriculums curriculums, int dayIndex)
        {
            if (curriculums == null) return "";

            switch (dayIndex)
            {
                case 1:
                    return curriculums.Monday?.Curriculums ?? "";
                case 2:
                    return curriculums.Tuesday?.Curriculums ?? "";
                case 3:
                    return curriculums.Wednesday?.Curriculums ?? "";
                case 4:
                    return curriculums.Thursday?.Curriculums ?? "";
                case 5:
                    return curriculums.Friday?.Curriculums ?? "";
                case 6:
                    return curriculums.Saturday?.Curriculums ?? "";
                case 0:
                    return curriculums.Sunday?.Curriculums ?? "";
                case 7:
                    return curriculums.Temp?.Curriculums ?? "";
                default:
                    return "";
            }
        }

        private static Curriculums NormalizeCurriculums(Curriculums curriculums)
        {
            curriculums ??= new Curriculums();
            curriculums.Monday ??= new Monday();
            curriculums.Tuesday ??= new Tuesday();
            curriculums.Wednesday ??= new Wednesday();
            curriculums.Thursday ??= new Thursday();
            curriculums.Friday ??= new Friday();
            curriculums.Saturday ??= new Saturday();
            curriculums.Sunday ??= new Sunday();
            curriculums.Temp ??= new Temp();
            curriculums.Monday.Curriculums ??= "";
            curriculums.Tuesday.Curriculums ??= "";
            curriculums.Wednesday.Curriculums ??= "";
            curriculums.Thursday.Curriculums ??= "";
            curriculums.Friday.Curriculums ??= "";
            curriculums.Saturday.Curriculums ??= "";
            curriculums.Sunday.Curriculums ??= "";
            curriculums.Temp.Curriculums ??= "";
            return curriculums;
        }

        private static Timetable NormalizeTimetable(Timetable timetable)
        {
            timetable ??= new Timetable();
            timetable.Monday ??= new List<Lesson>();
            timetable.Tuesday ??= new List<Lesson>();
            timetable.Wednesday ??= new List<Lesson>();
            timetable.Thursday ??= new List<Lesson>();
            timetable.Friday ??= new List<Lesson>();
            timetable.Saturday ??= new List<Lesson>();
            timetable.Sunday ??= new List<Lesson>();
            timetable.Temp ??= new List<Lesson>();
            return timetable;
        }

        private static Timetable CloneTimetable(Timetable timetable)
        {
            if (timetable == null) return new Timetable();

            return NormalizeTimetable(
                JsonConvert.DeserializeObject<Timetable>(
                    JsonConvert.SerializeObject(timetable)));
        }

        private static void LogError(string message, Exception exception)
        {
            ConsoleHelper.WriteLog(message, "error");
            Console.WriteLine("--- 错误信息 ---");
            Console.WriteLine(exception);
            Console.WriteLine("--- 错误信息末尾 ---");
        }
    }
}
