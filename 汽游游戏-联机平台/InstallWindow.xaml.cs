using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace 汽游游戏_联机平台
{
    /// <summary>
    /// InstallWindow.xaml 的交互逻辑
    /// </summary>
    public partial class InstallWindow : Window
    {
        public InstallWindow()
        {
            InitializeComponent();
        }

        // 阶段1→阶段3（立即安装）
        private void Step1ToStep3(object sender, RoutedEventArgs e)
        {
            Step1.Visibility = Visibility.Collapsed;
            Step3.Visibility = Visibility.Visible;
            SimulateProgress();
        }

        // 阶段1→阶段2（自定义安装）
        private void Step1ToStep2(object sender, MouseButtonEventArgs e)
        {
            Step1.Visibility = Visibility.Collapsed;
            Step2.Visibility = Visibility.Visible;
        }

        // 阶段2→阶段1（返回）
        private void Step2ToStep1(object sender, RoutedEventArgs e)
        {
            Step2.Visibility = Visibility.Collapsed;
            Step1.Visibility = Visibility.Visible;
        }

        // 阶段2→阶段3（立即安装）
        private void Step2ToStep3(object sender, RoutedEventArgs e)
        {
            Step2.Visibility = Visibility.Collapsed;
            Step3.Visibility = Visibility.Visible;
            SimulateProgress();
        }

        // 模拟安装进度
        private async void SimulateProgress()
        {
            for (int i = 22; i <= 100; i += 5)
            {
                ProgressBar.Value = i;
                ProgressText.Text = $"{i}%";
                await Task.Delay(500);
            }
            // 进度完成→阶段4
            Step3.Visibility = Visibility.Collapsed;
            Step4.Visibility = Visibility.Visible;
        }

        // 关闭弹窗
        private void CloseWindow(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
