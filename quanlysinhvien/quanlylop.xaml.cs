using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace quanlysinhvien
{
    public partial class quanlylop : Window
    {
        AppDbContext db = new AppDbContext();
        private int? selectedMaLop = null;

        public quanlylop()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            db = new AppDbContext();
            dgLop.ItemsSource = db.Lops.ToList();
        }

        private void dgLop_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgLop.SelectedItem != null)
            {
                Lop lop = dgLop.SelectedItem as Lop;
                if (lop != null)
                {
                    selectedMaLop = lop.MaLop;
                    txtMaLop.Text = lop.MaLop.ToString();
                    txtMaLop.IsEnabled = false;
                    txtTenLop.Text = lop.TenLop ?? "";
                }
            }
            else
            {
                selectedMaLop = null;
                txtMaLop.IsEnabled = true;
            }
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Vui lòng nhập mã lớp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int maLop;
            if (!int.TryParse(txtMaLop.Text, out maLop))
            {
                MessageBox.Show("Mã lớp phải là số nguyên!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (maLop < 0)
            {
                MessageBox.Show("Mã lớp không được là số âm!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var dbCheck = new AppDbContext())
            {
                if (dbCheck.Lops.Any(l => l.MaLop == maLop))
                {
                    MessageBox.Show("Mã lớp đã tồn tại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập tên lớp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string tenLop = txtTenLop.Text.Trim();
            using (var dbCheck = new AppDbContext())
            {
                if (dbCheck.Lops.Any(l => l.TenLop.ToLower() == tenLop.ToLower()))
                {
                    MessageBox.Show("Tên lớp đã tồn tại! Vui lòng nhập tên khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            using (var dbAdd = new AppDbContext())
            {
                Lop lop = new Lop
                {
                    MaLop = maLop,
                    TenLop = txtTenLop.Text
                };

                dbAdd.Lops.Add(lop);
                dbAdd.SaveChanges();
            }
            
            LoadData();
            ClearForm();
            MessageBox.Show("Thêm lớp thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMaLop == null)
            {
                MessageBox.Show("Vui lòng chọn lớp cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập tên lớp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string tenLop = txtTenLop.Text.Trim();
            using (var dbCheck = new AppDbContext())
            {
                if (dbCheck.Lops.Any(l => l.TenLop.ToLower() == tenLop.ToLower() && l.MaLop != selectedMaLop.Value))
                {
                    MessageBox.Show("Tên lớp đã tồn tại! Vui lòng nhập tên khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            using (var dbUpdate = new AppDbContext())
            {
                Lop lop = dbUpdate.Lops.Find(selectedMaLop.Value);

                if (lop != null)
                {
                    lop.TenLop = txtTenLop.Text;
                    dbUpdate.SaveChanges();
                }
            }
            
            LoadData();
            ClearForm();
            MessageBox.Show("Cập nhật lớp thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMaLop == null)
            {
                MessageBox.Show("Vui lòng chọn lớp cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var dbCheck = new AppDbContext())
            {
                int soSinhVien = dbCheck.SinhViens.Count(s => s.MaLop == selectedMaLop.Value);
                
                if (soSinhVien > 0)
                {
                    MessageBoxResult confirmResult = MessageBox.Show(
                        $"Lớp này có {soSinhVien} sinh viên. Bạn có muốn xóa lớp và bỏ liên kết lớp của các sinh viên này không?",
                        "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    
                    if (confirmResult == MessageBoxResult.Yes)
                    {
                        var sinhViens = dbCheck.SinhViens.Where(s => s.MaLop == selectedMaLop.Value).ToList();
                        foreach (var sv in sinhViens)
                        {
                            sv.MaLop = null;
                        }
                        
                        Lop lop = dbCheck.Lops.Find(selectedMaLop.Value);
                        if (lop != null)
                        {
                            dbCheck.Lops.Remove(lop);
                        }
                        
                        dbCheck.SaveChanges();
                        LoadData();
                        ClearForm();
                        MessageBox.Show("Xóa lớp thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    return;
                }
            }

            MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa lớp này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var dbDelete = new AppDbContext())
                {
                    Lop lop = dbDelete.Lops.Find(selectedMaLop.Value);

                    if (lop != null)
                    {
                        dbDelete.Lops.Remove(lop);
                        dbDelete.SaveChanges();
                    }
                }
                
                LoadData();
                ClearForm();
                MessageBox.Show("Xóa lớp thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            ClearForm();
            dgLop.SelectedItem = null;
        }

        private void ClearForm()
        {
            selectedMaLop = null;
            txtMaLop.Text = "";
            txtMaLop.IsEnabled = true;
            txtTenLop.Text = "";
        }
    }
}
