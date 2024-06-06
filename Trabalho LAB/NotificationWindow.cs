using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using System.Windows;

namespace Trabalho_LAB
{
    public class NotificationWindow : Window
    {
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
            Background = System.Windows.Media.Brushes.GreenYellow;

            var textBlock = new TextBlock
            {
                Text = message,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            Content = textBlock;

            Loaded += (sender, e) =>
            {
                var timer = new System.Timers.Timer(3000);
                timer.Elapsed += (s, ee) =>
                {
                    timer.Stop();
                    Dispatcher.Invoke(() => Close());
                };
                timer.Start();
            };
        }
    }
}
