using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace quanlysinhvien
{
    public partial class quanlydiem : Window
    {
        AppDbContext db = new AppDbContext();

        public quanlydiem()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            using (var dbCombo = new AppDbContext())
            {
                cbSinhVien.ItemsSource = dbCombo.SinhViens.ToList();
                cbMonHoc.ItemsSource = dbCombo.MonHocs.ToList();
            }
        }

        private void LoadData()
        {
            db = new AppDbContext();
            var diemList = db.Diems.Include(d => d.SinhVien).Include(d => d.MonHoc).ToList();
            foreach (var diem in diemList)
            {
                diem.TenSV = diem.SinhVien?.TenSV ?? "";
                diem.TenMon = diem.MonHoc?.TenMon ?? "";
            }
            dgDiem.ItemsSource = diemList;
        }

        private void dgDiem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDiem.SelectedItem != null)
            {
                Diem diem = dgDiem.SelectedItem as Diem;
                if (diem != null)
                {
                    foreach (var item in cbSinhVien.Items)
                    {
                        var sv = item as SinhVien;
                        if (sv != null && sv.MaSV == diem.MaSV)
                        {
                            cbSinhVien.SelectedItem = item;
                            break;
                        }
                    }

                    foreach (var item in cbMonHoc.Items)
                    {
                        var mh = item as MonHoc;
                        if (mh != null && mh.MaMon == diem.MaMon)
                        {
                            cbMonHoc.SelectedItem = item;
                            break;
                        }
                    }

                    txtDiemGK.Text = diem.DiemGK?.ToString() ?? "";
                    txtDiemCK.Text = diem.DiemCK?.ToString() ?? "";
                }
            }
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (cbSinhVien.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbMonHoc.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn môn học!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double diemGK, diemCK;
            if (!double.TryParse(txtDiemGK.Text, out diemGK) || diemGK < 0 || diemGK > 10)
            {
                MessageBox.Show("Điểm GK phải là số từ 0 đến 10!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(txtDiemCK.Text, out diemCK) || diemCK < 0 || diemCK > 10)
            {
                MessageBox.Show("Điểm CK phải là số từ 0 đến 10!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SinhVien sv = cbSinhVien.SelectedItem as SinhVien;
            MonHoc mh = cbMonHoc.SelectedItem as MonHoc;

            Diem diem = new Diem
            {
                MaSV = sv.MaSV,
                MaMon = mh.MaMon,
                DiemGK = diemGK,
                DiemCK = diemCK
            };

            db.Diems.Add(diem);
            db.SaveChanges();
            LoadData();
            ClearForm();
            MessageBox.Show("Thêm điểm thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            if (dgDiem.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn điểm cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbSinhVien.SelectedItem == null || cbMonHoc.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên và môn học!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double diemGK, diemCK;
            if (!double.TryParse(txtDiemGK.Text, out diemGK) || diemGK < 0 || diemGK > 10)
            {
                MessageBox.Show("Điểm GK phải là số từ 0 đến 10!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(txtDiemCK.Text, out diemCK) || diemCK < 0 || diemCK > 10)
            {
                MessageBox.Show("Điểm CK phải là số từ 0 đến 10!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Diem selectedDiem = dgDiem.SelectedItem as Diem;
            Diem diem = db.Diems.Find(selectedDiem.MaDiem);
            SinhVien sv = cbSinhVien.SelectedItem as SinhVien;
            MonHoc mh = cbMonHoc.SelectedItem as MonHoc;

            if (diem != null)
            {
                diem.MaSV = sv.MaSV;
                diem.MaMon = mh.MaMon;
                diem.DiemGK = diemGK;
                diem.DiemCK = diemCK;
                db.SaveChanges();
                LoadData();
                ClearForm();
                MessageBox.Show("Cập nhật điểm thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            if (dgDiem.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn điểm cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa điểm này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Diem selectedDiem = dgDiem.SelectedItem as Diem;
                Diem diem = db.Diems.Find(selectedDiem.MaDiem);

                if (diem != null)
                {
                    db.Diems.Remove(diem);
                    db.SaveChanges();
                    LoadData();
                    ClearForm();
                    MessageBox.Show("Xóa điểm thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            LoadComboBoxes();
            ClearForm();
            dgDiem.SelectedItem = null;
        }

        private void ClearForm()
        {
            cbSinhVien.SelectedItem = null;
            cbMonHoc.SelectedItem = null;
            txtDiemGK.Text = "";
            txtDiemCK.Text = "";
        }
    }
}
