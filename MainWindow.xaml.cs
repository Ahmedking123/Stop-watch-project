using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Stop_wath
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer Timer = new DispatcherTimer();
        Stopwatch stopWatch = new Stopwatch();
        public MainWindow()
        {
            InitializeComponent();
            Timer.Interval = TimeSpan.FromMilliseconds(100);
            Timer.Tick += Timer_Tick; 
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            TimeSpan ts = stopWatch.Elapsed;
            label.Content = $"{ts.Minutes:00}:{ts.Seconds:00}:{ts.Milliseconds/ 10:00}";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void startButton_Click(object sender, RoutedEventArgs e)
        {
            stopWatch.Start();
            Timer.Start();
        }

        private void stopButton_Click(object sender, RoutedEventArgs e)
        {
            stopWatch.Stop();
            Timer.Stop();
        }

        private void resetButon_Click(object sender, RoutedEventArgs e)
        {
            
            stopWatch.Reset();
            label.Content = "00:00:00";
        }
    }
}
