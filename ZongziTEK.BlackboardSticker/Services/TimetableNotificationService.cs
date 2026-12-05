using System;
using ZongziTEK.BlackboardSticker.Helpers;
using ZongziTEK.BlackboardSticker.Models;
using ZongziTEK.BlackboardSticker.Views;

namespace ZongziTEK.BlackboardSticker.Services
{
    public sealed class TimetableNotificationService
    {
        private readonly SettingsService _settingsService;

        public TimetableNotificationService(SettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public void ShowClassBeginPreNotification(Lesson lesson)
        {
            if (_settingsService.Settings.TimetableSettings.IsTimetableNotificationEnabled)
            {
                string startTimeString = lesson.StartTime.ToString(@"hh\:mm");
                string endTimeString = lesson.EndTime.ToString(@"hh\:mm");

                string title = lesson.Subject + "课 即将开始";
                string subtitle = "此课程将从 " + startTimeString + " 开始，到 " + endTimeString + " 结束";

                new TimetableNotificationWindow(
                    title,
                    subtitle,
                    _settingsService.Settings.TimetableSettings.BeginNotificationTime,
                    true).Show();
            }

            if (_settingsService.Settings.TimetableSettings.IsBeginSpeechEnabled)
            {
                int timeLeft = Convert.ToInt32(_settingsService.Settings.TimetableSettings.BeginNotificationTime / 60);
                if (timeLeft > 0)
                {
                    TTSHelper.PlayText("距上课还有" + timeLeft.ToString() + "分钟。" + "准备上课，" + lesson.Subject + "课即将开始");
                }
                else
                {
                    TTSHelper.PlayText("准备上课，" + lesson.Subject + "课即将开始");
                }
            }
        }

        public void ShowClassOverNotification(Lesson lesson, Lesson nextLesson)
        {
            if (_settingsService.Settings.TimetableSettings.IsTimetableNotificationEnabled)
            {
                string startTimeString = nextLesson.StartTime.ToString(@"hh\:mm");

                string title = "下一节 " + nextLesson.Subject + "课";
                string subtitle = "课堂结束，下一节课将于 " + startTimeString + " 开始";

                if (!lesson.IsStrongClassOverNotificationEnabled)
                {
                    new TimetableNotificationWindow(
                        title,
                        subtitle,
                        _settingsService.Settings.TimetableSettings.OverNotificationTime,
                        false).Show();
                }
                else
                {
                    title = "下一节是 " + nextLesson.Subject + "课";
                    new StrongNotificationWindow(title, subtitle).Show();
                    TTSHelper.PlayText("下课。下一节是" + nextLesson.Subject + "课");
                    return;
                }
            }

            if (_settingsService.Settings.TimetableSettings.IsOverSpeechEnabled)
            {
                TTSHelper.PlayText("下课。下一节是" + nextLesson.Subject + "课");
            }
        }

        public void ShowLastClassOverNotification(bool isStrongNotificationEnabled)
        {
            if (_settingsService.Settings.TimetableSettings.IsTimetableNotificationEnabled)
            {
                if (!isStrongNotificationEnabled)
                {
                    new TimetableNotificationWindow(
                        "课堂结束",
                        "",
                        _settingsService.Settings.TimetableSettings.OverNotificationTime,
                        false).Show();
                }
                else
                {
                    new StrongNotificationWindow("课堂结束", "").Show();
                    TTSHelper.PlayText("课堂结束");
                    return;
                }
            }

            if (_settingsService.Settings.TimetableSettings.IsOverSpeechEnabled)
            {
                TTSHelper.PlayText("课堂结束");
            }
        }
    }
}
