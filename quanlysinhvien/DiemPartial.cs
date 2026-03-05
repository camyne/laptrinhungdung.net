using System.ComponentModel.DataAnnotations.Schema;

namespace quanlysinhvien
{
    public partial class Diem
    {
        [NotMapped]
        public string TenSV { get; set; }
        
        [NotMapped]
        public string TenMon { get; set; }
        
        [NotMapped]
        public string XepLoai
        {
            get
            {
                if (!DiemGK.HasValue || !DiemCK.HasValue) return "";
                double tb = (DiemGK.Value * 0.4 + DiemCK.Value * 0.6);
                if (tb >= 8.5) return "Giỏi";
                if (tb >= 7.0) return "Khá";
                if (tb >= 5.0) return "Trung bình";
                return "Yếu";
            }
        }
    }
}
