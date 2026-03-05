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

namespace quanlysinhvien
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuSinhVien_Click(object sender, RoutedEventArgs e)
        {
            QuanLySinhVienWindow qlsv = new QuanLySinhVienWindow();
            qlsv.ShowDialog();
        }

        private void MenuSinhVien_Click(object sender, MouseButtonEventArgs e)
        {
            QuanLySinhVienWindow qlsv = new QuanLySinhVienWindow();
            qlsv.ShowDialog();
        }

        private void MenuLop_Click(object sender, RoutedEventArgs e)
        {
            quanlylop qllop = new quanlylop();
            qllop.ShowDialog();
        }

        private void MenuLop_Click(object sender, MouseButtonEventArgs e)
        {
            quanlylop qllop = new quanlylop();
            qllop.ShowDialog();
        }

        private void MenuMonHoc_Click(object sender, RoutedEventArgs e)
        {
            quanlymonhoc qlmh = new quanlymonhoc();
            qlmh.ShowDialog();
        }

        private void MenuMonHoc_Click(object sender, MouseButtonEventArgs e)
        {
            quanlymonhoc qlmh = new quanlymonhoc();
            qlmh.ShowDialog();
        }

        private void MenuDiem_Click(object sender, RoutedEventArgs e)
        {
            quanlydiem qld = new quanlydiem();
            qld.ShowDialog();
        }

        private void MenuDiem_Click(object sender, MouseButtonEventArgs e)
        {
            quanlydiem qld = new quanlydiem();
            qld.ShowDialog();
        }

        private void MenuDangXuat_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                login loginWindow = new login();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}
