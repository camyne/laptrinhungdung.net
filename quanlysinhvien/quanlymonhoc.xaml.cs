using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace quanlysinhvien
{
    public partial class quanlymonhoc : Window
    {
        AppDbContext db = new AppDbContext();
        private int? selectedMaMon = null;

        public quanlymonhoc()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            cbSoTinChi.SelectedIndex = 0;
        }

        private void LoadData()
        {
            db = new AppDbContext();
            dgMonHoc.ItemsSource = db.MonHocs.ToList();
        }

        private void dgMonHoc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgMonHoc.SelectedItem != null)
            {
                MonHoc mh = dgMonHoc.SelectedItem as MonHoc;
                if (mh != null)
                {
                    selectedMaMon = mh.MaMon;
                    txtMaMon.Text = mh.MaMon.ToString();
                    txtMaMon.IsEnabled = false;
                    txtTenMon.Text = mh.TenMon ?? "";
                    cbSoTinChi.SelectedIndex = mh.SoTinChi - 1;
                }
            }
            else
            {
                selectedMaMon = null;
                txtMaMon.IsEnabled = true;
            }
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng nhập mã môn học!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int maMon;
            if (!int.TryParse(txtMaMon.Text, out maMon))
            {
                MessageBox.Show("Mã môn phải là số nguyên!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (maMon < 0)
            {
                MessageBox.Show("Mã môn không được là số âm!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var dbCheck = new AppDbContext())
            {
                if (dbCheck.MonHocs.Any(m => m.MaMon == maMon))
                {
                    MessageBox.Show("Mã môn đã tồn tại!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập tên môn học!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string tenMon = txtTenMon.Text.Trim();
            using (var dbCheck = new AppDbContext())
            {
                if (dbCheck.MonHocs.Any(m => m.TenMon.ToLower() == tenMon.ToLower()))
                {
                    MessageBox.Show("Tên môn học đã tồn tại! Vui lòng nhập tên khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            using (var dbAdd = new AppDbContext())
            {
                MonHoc mh = new MonHoc
                {
                    MaMon = maMon,
                    TenMon = txtTenMon.Text,
                    SoTinChi = cbSoTinChi.SelectedIndex + 1
                };

                dbAdd.MonHocs.Add(mh);
                dbAdd.SaveChanges();
            }
            
            LoadData();
            ClearForm();
            MessageBox.Show("Thêm môn học thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMaMon == null)
            {
                MessageBox.Show("Vui lòng chọn môn học cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập tên môn học!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string tenMon = txtTenMon.Text.Trim();
            using (var dbCheck = new AppDbContext())
            {
                if (dbCheck.MonHocs.Any(m => m.TenMon.ToLower() == tenMon.ToLower() && m.MaMon != selectedMaMon.Value))
                {
                    MessageBox.Show("Tên môn học đã tồn tại! Vui lòng nhập tên khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            using (var dbUpdate = new AppDbContext())
            {
                MonHoc mh = dbUpdate.MonHocs.Find(selectedMaMon.Value);

                if (mh != null)
                {
                    mh.TenMon = txtTenMon.Text;
                    mh.SoTinChi = cbSoTinChi.SelectedIndex + 1;
                    dbUpdate.SaveChanges();
                }
            }
            
            LoadData();
            ClearForm();
            MessageBox.Show("Cập nhật môn học thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMaMon == null)
            {
                MessageBox.Show("Vui lòng chọn môn học cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var dbCheck = new AppDbContext())
            {
                int soDiem = dbCheck.Diems.Count(d => d.MaMon == selectedMaMon.Value);
                
                if (soDiem > 0)
                {
                    MessageBoxResult confirmResult = MessageBox.Show(
                        $"Môn học này có {soDiem} bản ghi điểm. Xóa môn học sẽ xóa luôn tất cả điểm liên quan. Bạn có chắc chắn muốn xóa?",
                        "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    
                    if (confirmResult != MessageBoxResult.Yes)
                        return;
                }
                else
                {
                    MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa môn học này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (result != MessageBoxResult.Yes)
                        return;
                }
            }

            using (var dbDelete = new AppDbContext())
            {
                var diems = dbDelete.Diems.Where(d => d.MaMon == selectedMaMon.Value).ToList();
                dbDelete.Diems.RemoveRange(diems);
                
                MonHoc mh = dbDelete.MonHocs.Find(selectedMaMon.Value);

                if (mh != null)
                {
                    dbDelete.MonHocs.Remove(mh);
                    dbDelete.SaveChanges();
                }
            }
            
            LoadData();
            ClearForm();
            MessageBox.Show("Xóa môn học thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            ClearForm();
            dgMonHoc.SelectedItem = null;
        }

        private void ClearForm()
        {
            selectedMaMon = null;
            txtMaMon.Text = "";
            txtMaMon.IsEnabled = true;
            txtTenMon.Text = "";
            cbSoTinChi.SelectedIndex = 0;
        }
    }
}
