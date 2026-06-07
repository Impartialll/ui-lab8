using System.Collections.Generic;
using System.Windows;

namespace Lab8
{
    public partial class MainWindow : Window
    {
        public MainWindow(List<TrigItem> data)
        {
            InitializeComponent();
            listView1.ItemsSource = data;
        }
    }
}