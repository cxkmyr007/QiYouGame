using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace 汽游游戏_联机平台;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    
    //// 记录当前选中的Border（关联按钮）
    //private Border _currentSelectedBorder;
    private readonly SolidColorBrush _selectedBrush = new(Color.FromArgb(136, 136, 136, 136)); // 50%透明灰色 #88888888

    // 记录当前选中的Border（默认选中MOD中心）
    private System.Windows.Controls.Border _currentSelectedBorder;
    public MainWindow()
    {
        InitializeComponent();
        // 初始化：MOD中心设为选中状态（透明背景+圆角）
        _currentSelectedBorder = BorderModCenter;
        BorderModCenter.Background = _selectedBrush;
        //SetSelectedStyle(BtnModCenter, BorderModCenter);
        //_currentSelectedBtn = BtnModCenter;
        //_currentSelectedBorder = BorderModCenter;
        MainFrame.Navigate(new ModCenterPage());
    }

    #region 核心：样式切换逻辑
    // 重置所有按钮为默认样式（#222背景、白色文字）
    //private void ResetNavButtonStyle()
    //{

    //    //// MOD中心Border重置
    //    //BorderModCenter.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#222"));
    //    //BorderModCenter.CornerRadius = new CornerRadius(15, 0, 0, 15); // 左侧半圆角
    //    //BtnModCenter.FontWeight = FontWeights.Normal;

    //    //// 联机大厅Border重置
    //    //BorderLobby.Background = new SolidColorBrush(Transparent);
    //    //BorderLobby.CornerRadius = new CornerRadius(15, 0, 0, 15);
    //    //BtnLobby.FontWeight = FontWeights.Normal;
    //    foreach (var btn in _navButtons)
    //    {
    //        btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#222"));
    //        btn.Foreground = Brushes.White;
    //        btn.FontWeight = FontWeights.Normal; // 取消加粗
    //        btn.BorderThickness = new Thickness(0); // 无边框
    //    }
    //}

    // 设置选中按钮的高亮样式（主色#00C853背景、加粗、白色文字）
    private void SetSelectedStyle(Button selectedBtn, Border selectedBorder)
    {
        //selectedBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00C853")); // 你的主色
        //selectedBtn.Foreground = Brushes.White;
        //selectedBtn.FontWeight = FontWeights.Bold; // 加粗突出
        // 选中Border高亮背景
        selectedBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00C853"));
        // 保留半圆角（可修改为其他半圆样式，比如右侧半圆：0,15,15,0）
        selectedBorder.CornerRadius = new CornerRadius(15, 0, 0, 15);
    }
    #endregion

    #region 按钮点击事件（核心切换逻辑）
    //private void NavBtn_Click(object sender, RoutedEventArgs e)
    //{
    //    // 获取点击的按钮
    //    Button clickBtn = sender as Button;
    //    Border targetBorder = null;

    //    // 确定点击的按钮对应哪个Border
    //    if (clickBtn == BtnModCenter)
    //    {
    //        targetBorder = BorderModCenter;
    //    }
    //    else if (clickBtn == BtnLobby)
    //    {
    //        targetBorder = BorderLobby;
    //    }

    //    // 避免重复点击同一按钮
    //    if (clickBtn == null || clickBtn == _currentSelectedBtn) return;
    //    if (targetBorder == null || targetBorder == _currentSelectedBorder) return;
    //    // 1. 重置所有按钮样式
    //    ResetNavButtonStyle();
    //    // 2. 设置当前按钮为选中样式
    //    SetSelectedStyle(clickBtn, targetBorder);
    //    // 3. 更新当前选中按钮记录
    //    _currentSelectedBtn = clickBtn;
    //    _currentSelectedBorder = targetBorder;

    //    // 可选：切换对应内容（比如点击MOD中心显示MOD列表，联机大厅显示大厅内容）
    //    // 4. 根据按钮切换页面
    //    switch (clickBtn.Name)
    //    {
    //        case "BtnModCenter":
    //            MainFrame.Navigate(new ModCenterPage());
    //            break;
    //        case "BtnLobby":
    //            MainFrame.Navigate(new LobbyPage());
    //            break;
    //        case "BtnMyDownload":
    //            MainFrame.Navigate(new MyDownloadPage());
    //            break;
    //    }
    //}

    // 导航按钮点击事件核心逻辑
    private void NavBtn_Click(object sender, RoutedEventArgs e)
    {
        Button clickBtn = sender as Button;
        if (clickBtn == null) return;
        switch (clickBtn.Name)
        {
            case "BtnModCenter":
                // 重置所有Border为默认样式（#222背景+圆角）
                ResetNavBorderStyle();
                // 设置MOD中心为选中状态（透明背景+保留圆角）
                BorderModCenter.Background = _selectedBrush;
                _currentSelectedBorder = BorderModCenter;
                MainFrame.Navigate(new ModCenterPage());
                break;
            case "BtnLobby":
                // 重置所有Border为默认样式
                ResetNavBorderStyle();
                // 设置联机大厅为选中状态（透明背景+保留圆角）
                BorderLobby.Background = _selectedBrush;
                _currentSelectedBorder = BorderLobby;
                MainFrame.Navigate(new LobbyPage());
                break;
            case "BtnMyDownload":
                MainFrame.Navigate(new MyDownloadPage());
                break;
        }
       
    }

    // 重置所有导航Border为原始样式（#222背景+圆角）
    private void ResetNavBorderStyle()
    {
        BorderModCenter.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#222222"));
        BorderLobby.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#222222"));
    }
    #endregion

    //// 所有导航按钮的点击事件
    //private void NavBtn_Click(object sender, RoutedEventArgs e)
    //{
    //    // 1. 获取当前点击的按钮
    //    Button clickBtn = sender as Button;
    //    if (clickBtn == null) return;

    //    // 2. 重置所有导航按钮的样式为默认
    //    ResetNavBtnStyle();

    //    // 3. 设置当前点击按钮为选中样式
    //    SetActiveBtnStyle(clickBtn);

    //    // 4. 根据按钮切换页面
    //    switch (clickBtn.Name)
    //    {
    //        case "BtnModCenter":
    //            MainFrame.Navigate(new ModCenterPage());
    //            break;
    //        case "BtnLobby":
    //            MainFrame.Navigate(new LobbyPage());
    //            break;
    //        case "BtnMyDownload":
    //            MainFrame.Navigate(new MyDownloadPage());
    //            break;
    //    }
    //}

    // 重置所有导航按钮为默认样式
    private void ResetNavBtnStyle()
    {
        // 遍历所有导航按钮，恢复默认样式
        var navBtns = new List<Button> { BtnModCenter, BtnLobby, BtnMyDownload };
        foreach (var btn in navBtns)
        {
            btn.Background = new SolidColorBrush(Color.FromRgb(34, 34, 34)); // #222
            btn.Foreground = new SolidColorBrush(Colors.White);
            btn.FontWeight = FontWeights.Normal;
        }
    }

    // 设置选中按钮的样式
    private void SetActiveBtnStyle(Button btn)
    {
        // 1. 设置Button基础样式
        btn.Foreground = Brushes.White;
        btn.FontWeight = FontWeights.Bold;

        // 2. 找到模板内的Border，设置高亮+圆角
        var border = btn.Template.FindName("BtnBorder", btn) as Border;
        if (border != null)
        {
            border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00C853"));
            // 可选：改为左侧半圆角（按钮高度30→圆角15）
            // border.CornerRadius = new CornerRadius(15, 0, 0, 15);
            border.CornerRadius = new CornerRadius(15); // 全圆角
        }
    }

    // 切换到MOD中心
    private void ModCenterBtn_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new ModCenterPage());
    }

    // 切换到联机大厅（后续实现）
    private void LobbyBtn_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new LobbyPage());
    }


    // 1. 折叠/最小化窗口（BtnMin点击事件）
    private void BtnMin_Click(object sender, RoutedEventArgs e)
    {
        // 将窗口最小化到任务栏
        this.WindowState = WindowState.Minimized;
    }

    // 2. 放大/还原窗口（BtnMax点击事件）
    private void BtnMax_Click(object sender, RoutedEventArgs e)
    {
        // 判断当前窗口状态，切换最大化/还原
        if (this.WindowState == WindowState.Normal)
        {
            // 窗口最大化
            this.WindowState = WindowState.Maximized;
        }
        else
        {
            // 还原为普通尺寸
            this.WindowState = WindowState.Normal;
        }
    }

    // 3. 关闭窗口（BtnClose点击事件）
    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        // 关闭当前窗口（退出程序，若这是主窗口）
        this.Close();
    }
}