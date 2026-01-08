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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace 汽游游戏_联机平台
{
    /// <summary>
    /// ModCenterPage.xaml 的交互逻辑
    /// </summary>
    public partial class ModCenterPage : Page
    {
        // 记录当前选中的按钮
        private Button _currentSelectedBtn;
        public ModCenterPage()
        {
            InitializeComponent();
            // 初始化：默认选中“全部”按钮
            _currentSelectedBtn = BtnAll;
            // 显示默认内容
        }
       

        #region 分类按钮点击事件（统一处理）
        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. 取消上一个选中按钮的样式
            if (_currentSelectedBtn != null)
            {
                _currentSelectedBtn.Tag = null; // 移除选中标记
            }

            // 2. 设置当前按钮为选中态
            Button clickedBtn = sender as Button;
            clickedBtn.Tag = "Selected"; // 触发样式触发器
            _currentSelectedBtn = clickedBtn;

            // 3. 根据选中的按钮切换显示内容
            switch (clickedBtn.Name)
            {
                case "BtnAll":
                    
                    // 这里替换为你的“显示全部卡片”逻辑
                    break;
                case "BtnRolePlay":
                    ContentTextBlock.Text = "显示角色扮演类游戏内容";
                    // 这里替换为你的“显示角色扮演卡片”逻辑
                    break;
                case "BtnHistory":
                    ContentTextBlock.Text = "显示历史军事类游戏内容";
                    // 这里替换为你的“显示历史军事卡片”逻辑
                    break;
            }
        }
        #endregion


        // 安装按钮点击：打开安装弹窗
        private void InstallBtn_Click(object sender, RoutedEventArgs e)
        {
            InstallWindow installWindow = new InstallWindow();
            installWindow.Owner = Application.Current.MainWindow;
            installWindow.ShowDialog();
        }
    }
}
