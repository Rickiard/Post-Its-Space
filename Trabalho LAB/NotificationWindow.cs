using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using System.Windows;
using System.Timers;
using System.Windows.Media;

namespace Trabalho_LAB
{
    public class NotificationWindow : Window
    {
        private static Queue<string> notificationQueue = new Queue<string>();
        private static bool isNotificationShowing = false;
        private System.Timers.Timer timer;

        public NotificationWindow(string message)
        {
            Width = 700;
            Height = 100;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Top = SystemParameters.WorkArea.Height - Height;
            Left = SystemParameters.WorkArea.Width - Width - 10;
            ShowInTaskbar = false;
            Topmost = true;
            ShowActivated = false;
            ResizeMode = ResizeMode.NoResize;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.GreenYellow;

            var textBlock = new TextBlock
            {
                Text = message,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10)
            };

            Content = textBlock;

            Loaded += (sender, e) =>
            {
                timer = new System.Timers.Timer(3000); // Duração da notificação
                timer.Elapsed += (s, ee) =>
                {
                    timer.Stop();
                    Dispatcher.Invoke(() =>
                    {
                        Close();
                        isNotificationShowing = false;
                        ShowNextNotification();
                    });
                };
                timer.Start();
            };

            Closing += (sender, e) =>
            {
                timer?.Dispose();
            };
        }

        public static void EnqueueNotification(string message)
        {
            notificationQueue.Enqueue(message);
            ShowNextNotification();
        }

        private static void ShowNextNotification()
        {
            if (!isNotificationShowing && notificationQueue.Count > 0)
            {
                isNotificationShowing = true;
                string nextMessage = notificationQueue.Dequeue();
                Application.Current.Dispatcher.Invoke(() =>
                {
                    var notificationWindow = new NotificationWindow(nextMessage);
                    notificationWindow.Show();
                });
            }
        }
    }

}
