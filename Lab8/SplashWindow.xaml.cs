using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;

namespace Lab8
{
    public partial class SplashWindow : Window
    {
        public SplashWindow()
        {
            InitializeComponent();
            Loaded += SplashWindow_Loaded;
        }

        private async void SplashWindow_Loaded(object sender, RoutedEventArgs e)
        {
            int n = 100;
            string[] args = Environment.GetCommandLineArgs();

            if (args.Length > 1 && int.TryParse(args[1], out int parsedN))
            {
                if (parsedN >= 2 && parsedN <= 1000001)
                {
                    n = parsedN;
                }
            }

            List<TrigItem> data = await Task.Run(() => ComputeTrigonometry(n));

            MainWindow mainWindow = new MainWindow(data);
            mainWindow.Show();
            this.Close();
        }

        private List<TrigItem> ComputeTrigonometry(int n)
        {
            List<TrigItem> list = new List<TrigItem>(n);
            double step = Math.PI / (n - 1);

            for (int i = 0; i < n; i++)
            {
                double rad = i * step;
                list.Add(new TrigItem
                {
                    AngleRad = Math.Round(rad, 5),
                    Sin = Math.Round(Math.Sin(rad), 5),
                    Cos = Math.Round(Math.Cos(rad), 5),
                    Tan = Math.Round(Math.Tan(rad), 5)
                });

                if (i % 1000 == 0 || i == n - 1)
                {
                    int percent = (int)(((double)i / (n - 1)) * 100);
                    Dispatcher.Invoke(() => pbProgress.Value = percent);
                }
            }
            return list;
        }
    }

    public class TrigItem
    {
        public double AngleRad { get; set; }
        public double Sin { get; set; }
        public double Cos { get; set; }
        public double Tan { get; set; }
    }
}