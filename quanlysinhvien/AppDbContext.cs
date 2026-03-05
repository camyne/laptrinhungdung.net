namespace quanlysinhvien
{
    using System.Data.Entity;

    public class AppDbContext : DbContext
    {
        public AppDbContext()
            : base("name=AppDbConnection")
        {
            Database.SetInitializer(new CreateDatabaseIfNotExists<AppDbContext>());
            this.Configuration.LazyLoadingEnabled = false;
        }

        public virtual DbSet<SinhVien> SinhViens { get; set; }
        public virtual DbSet<Lop> Lops { get; set; }
        public virtual DbSet<MonHoc> MonHocs { get; set; }
        public virtual DbSet<Diem> Diems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SinhVien>().ToTable("SinhViens");
            modelBuilder.Entity<SinhVien>().HasKey(s => s.MaSV);
            modelBuilder.Entity<SinhVien>().Property(s => s.MaSV)
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
            modelBuilder.Entity<SinhVien>().Property(s => s.SDT).HasColumnName("SDT").IsOptional();

            modelBuilder.Entity<Lop>().ToTable("Lops");
            modelBuilder.Entity<Lop>().HasKey(l => l.MaLop);
            modelBuilder.Entity<Lop>().Property(l => l.MaLop)
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            modelBuilder.Entity<MonHoc>().ToTable("MonHocs");
            modelBuilder.Entity<MonHoc>().HasKey(m => m.MaMon);
            modelBuilder.Entity<MonHoc>().Property(m => m.MaMon)
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            modelBuilder.Entity<Diem>().ToTable("Diems");
            modelBuilder.Entity<Diem>().HasKey(d => d.MaDiem);
            modelBuilder.Entity<Diem>().Property(d => d.MaDiem)
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            modelBuilder.Entity<SinhVien>()
                .HasOptional(s => s.Lop)
                .WithMany(l => l.SinhViens)
                .HasForeignKey(s => s.MaLop)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Diem>()
                .HasRequired(d => d.SinhVien)
                .WithMany(s => s.Diems)
                .HasForeignKey(d => d.MaSV)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Diem>()
                .HasRequired(d => d.MonHoc)
                .WithMany(m => m.Diems)
                .HasForeignKey(d => d.MaMon)
                .WillCascadeOnDelete(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}
