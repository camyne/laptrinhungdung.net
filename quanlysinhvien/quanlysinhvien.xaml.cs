using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace quanlysinhvien
{
    public partial class QuanLySinhVienWindow : Window
    {
        AppDbContext db = new AppDbContext();
        private int? selectedMaSV = null;

        public QuanLySinhVienWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            LoadLopData();
        }

        private void LoadData()
        {
            db = new AppDbContext();
            dgSinhvien.ItemsSource = db.SinhViens.Include(s => s.Lop).ToList();
        }

        private void LoadLopData()
        {
            using (var dbLop = new AppDbContext())
            {
                var lopList = dbLop.Lops.ToList();
                lopList.Insert(0, new Lop { MaLop = 0, TenLop = "-- Chọn lớp --" });
                cboLop.ItemsSource = lopList;
                cboLop.SelectedIndex = 0;
            }
        }

        private void dgSinhvien_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSinhvien.SelectedItem != null)
            {
                SinhVien sv = dgSinhvien.SelectedItem as SinhVien;
                if (sv != null)
                {
                    selectedMaSV = sv.MaSV;
                    txtMASV.Text = sv.MaSV.ToString();
                    txtMASV.IsEnabled = false;
                    txtHoten.Text = sv.TenSV ?? "";
                    dpNgaysinh.SelectedDate = sv.NgaySinh;
                    
                    if (sv.GioiTinh == "Nam")
                        rbNam.IsChecked = true;
                    else
                        rbNu.IsChecked = true;
                    
                    txtDiachi.Text = sv.DiaChi ?? "";
                    txtEmail.Text = sv.Email ?? "";
                    txtSDT.Text = sv.SDT ?? "";

                    if (sv.MaLop.HasValue && sv.MaLop.Value > 0)
                        cboLop.SelectedValue = sv.MaLop.Value;
                    else
                        cboLop.SelectedIndex = 0;
                }
            }
            else
            {
                selectedMaSV = null;
                txtMASV.IsEnabled = true;
            }
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMASV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int maSV;
            if (!int.TryParse(txtMASV.Text, out maSV))
            {
                MessageBox.Show("Mã sinh viên phải là số nguyên!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (maSV < 0)
            {
                MessageBox.Show("Mã sinh viên không được là số âm!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var dbCheck = new AppDbContext())
            {
                if (dbCheck.SinhViens.Any(s => s.MaSV == maSV))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên sinh viên!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var dbAdd = new AppDbContext())
            {
                SinhVien sv = new SinhVien();
                sv.MaSV = maSV;
                sv.TenSV = txtHoten.Text;

                if (dpNgaysinh.SelectedDate != null)
                    sv.NgaySinh = dpNgaysinh.SelectedDate.Value;

                sv.GioiTinh = rbNam.IsChecked == true ? "Nam" : "Nữ";
                sv.DiaChi = txtDiachi.Text;
                sv.Email = txtEmail.Text;
                sv.SDT = txtSDT.Text;

                if (cboLop.SelectedValue != null)
                {
                    int maLop = (int)cboLop.SelectedValue;
                    if (maLop > 0)
                        sv.MaLop = maLop;
                }

                dbAdd.SinhViens.Add(sv);
                dbAdd.SaveChanges();
            }

            LoadData();
            ClearForm();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMaSV == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên sinh viên!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var dbUpdate = new AppDbContext())
            {
                SinhVien sv = dbUpdate.SinhViens.Find(selectedMaSV.Value);

                if (sv != null)
                {
                    sv.TenSV = txtHoten.Text;

                    if (dpNgaysinh.SelectedDate != null)
                        sv.NgaySinh = dpNgaysinh.SelectedDate.Value;
                    else
                        sv.NgaySinh = null;

                    sv.GioiTinh = rbNam.IsChecked == true ? "Nam" : "Nữ";
                    sv.DiaChi = txtDiachi.Text;
                    sv.Email = txtEmail.Text;
                    sv.SDT = txtSDT.Text;

                    if (cboLop.SelectedValue != null)
                    {
                        int maLop = (int)cboLop.SelectedValue;
                        sv.MaLop = maLop > 0 ? maLop : (int?)null;
                    }
                    else
                    {
                        sv.MaLop = null;
                    }

                    dbUpdate.SaveChanges();
                }
            }
            
            LoadData();
            ClearForm();
            MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMaSV == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var dbCheck = new AppDbContext())
            {
                int soDiem = dbCheck.Diems.Count(d => d.MaSV == selectedMaSV.Value);
                
                if (soDiem > 0)
                {
                    MessageBoxResult confirmResult = MessageBox.Show(
                        $"Sinh viên này có {soDiem} bản ghi điểm. Xóa sinh viên sẽ xóa luôn tất cả điểm liên quan. Bạn có chắc chắn muốn xóa?",
                        "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    
                    if (confirmResult != MessageBoxResult.Yes)
                        return;
                }
                else
                {
                    MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (result != MessageBoxResult.Yes)
                        return;
                }
            }
            
            using (var dbDelete = new AppDbContext())
            {
                var diems = dbDelete.Diems.Where(d => d.MaSV == selectedMaSV.Value).ToList();
                dbDelete.Diems.RemoveRange(diems);
                
                SinhVien sv = dbDelete.SinhViens.Find(selectedMaSV.Value);

                if (sv != null)
                {
                    dbDelete.SinhViens.Remove(sv);
                    dbDelete.SaveChanges();
                }
            }
            LoadData();
            ClearForm();
            MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            ClearForm();
            dgSinhvien.SelectedItem = null;
        }

        private void ClearForm()
        {
            selectedMaSV = null;
            txtMASV.Text = "";
            txtMASV.IsEnabled = true;
            txtHoten.Text = "";
            dpNgaysinh.SelectedDate = null;
            rbNam.IsChecked = true;
            txtDiachi.Text = "";
            txtEmail.Text = "";
            txtSDT.Text = "";
            cboLop.SelectedIndex = 0;
        }
    }
}