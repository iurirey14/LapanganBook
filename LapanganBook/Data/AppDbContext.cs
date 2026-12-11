// ===== Iuri: Database + data awal =====
using Microsoft.AspNetCore.Identity; using Microsoft.EntityFrameworkCore;
public class AppDbContext(DbContextOptions<AppDbContext> o) : DbContext(o) {
  public DbSet<User> Users => Set<User>(); public DbSet<Lapangan> Lapangans => Set<Lapangan>(); public DbSet<Booking> Bookings => Set<Booking>();
  // ===== ALIF (ORANG 2): Tabel Database Baru untuk Kode Voucher Diskon =====
  public DbSet<Voucher> Vouchers => Set<Voucher>();
}
public static class Seed { public static void Run(AppDbContext db, IPasswordHasher<User> h) {
  if(db.Users.Any()) return;
  var a = new User{Nama="Admin",Email="admin@gmail.com",Role="Admin"}; a.PasswordHash = h.HashPassword(a,"admin123"); db.Users.Add(a);

  // ===== ALIF (ORANG 2): Upgrade Seed Data Lapangan (Cabang Olahraga Baru, Foto, & Checklist Fasilitas) =====
  db.Lapangans.AddRange(
   new Lapangan{
     Nama="Arena Futsal A",
     Jenis="Futsal",
     Harga=120000,
     Deskripsi="Rumput sintetis standar FIFA, indoor sejuk dengan ruang ganti nyaman.",
     FotoUrl="/images/lapangan/futsal.svg",
     Fasilitas="Indoor, AC, Ruang Ganti, Parkir Luas, Lampu LED"
   },
   new Lapangan{
     Nama="Arena Futsal B",
     Jenis="Futsal",
     Harga=100000,
     Deskripsi="Lantai interlocking vinyl anti-slip, cocok untuk latihan tim dan turnamen.",
     Fasilitas="Indoor, WiFi, Ruang Ganti, Mushola, Kantin"
   },
   new Lapangan{
     Nama="Court Badminton 1",
     Jenis="Badminton",
     Harga=60000,
     Deskripsi="Karpet vinyl standar BWF dengan pencahayaan anti-silau.",
     FotoUrl="/images/lapangan/badminton.svg",
     Fasilitas="Indoor, Lampu LED, Toilet & Shower, Sewa Alat, Parkir Luas"
   },
   new Lapangan{
     Nama="Court Badminton 2",
     Jenis="Badminton",
     Harga=55000,
     Deskripsi="Court ekonomis dan nyaman untuk latihan rutin harian.",
     Fasilitas="Indoor, Mushola, Kantin, Parkir Luas"
   },
   new Lapangan{
     Nama="Stadion Mini Soccer Premiere",
     Jenis="Mini Soccer",
     Harga=350000,
     Deskripsi="Lapangan 7v7 rumput sintetis premium dengan lampu sorot malam hari.",
     FotoUrl="/images/lapangan/minisoccer.svg",
     Fasilitas="Outdoor, Lampu LED, Tribun Penonton, Ruang Ganti, Toilet & Shower, Parkir Luas"
   },
   new Lapangan{
     Nama="Hoops Arena Basket",
     Jenis="Basket",
     Harga=180000,
     Deskripsi="Lapangan basket kayu parket standar kompetisi dengan papan skor digital.",
     FotoUrl="/images/lapangan/basket.svg",
     Fasilitas="Indoor, AC, Tribun Penonton, Ruang Ganti, WiFi"
   },
   new Lapangan{
     Nama="Padel Club Panoramic",
     Jenis="Padel",
     Harga=250000,
     Deskripsi="Court padel kaca tempered panoramik modern lengkap penyewaan raket.",
     FotoUrl="/images/lapangan/padel.svg",
     Fasilitas="Indoor, AC, Sewa Alat, WiFi, Toilet & Shower, Kantin"
   },
   new Lapangan{
     Nama="Grand Tennis Court",
     Jenis="Tenis",
     Harga=140000,
     Deskripsi="Lapangan tenis hard-court permukaan akrilik berkualitas turnamen.",
     Fasilitas="Outdoor, Lampu LED, Parkir Luas, Ruang Ganti, Sewa Alat"
   },
   new Lapangan{
     Nama="Smash Volley Hall",
     Jenis="Voli",
     Harga=110000,
     Deskripsi="Gedung voli indoor berlantai taraflex empuk dan aman untuk lompatan.",
     Fasilitas="Indoor, Tribun Penonton, Ruang Ganti, Mushola, Parkir Luas"
   });

  // ===== ALIF (ORANG 2): Seed Data Awal Kode Voucher Promo =====
  db.Vouchers.AddRange(
   new Voucher{
     Kode="HEMAT10",
     Deskripsi="Diskon 10% semua lapangan tanpa minimal jam",
     Tipe=TipeDiskon.Persentase,
     Nilai=10,
     MaksimalPotongan=50000,
     MinimalTransaksi=0,
     MinimalDurasiJam=1,
     IsAktif=true
   },
   new Voucher{
     Kode="MAIN2JAM",
     Deskripsi="Diskon 15% khusus booking minimal 2 jam (Maks. Rp 75.000)",
     Tipe=TipeDiskon.Persentase,
     Nilai=15,
     MaksimalPotongan=75000,
     MinimalTransaksi=0,
     MinimalDurasiJam=2,
     IsAktif=true
   },
   new Voucher{
     Kode="POTONG20RB",
     Deskripsi="Potongan langsung Rp 20.000 (Min. transaksi Rp 100.000)",
     Tipe=TipeDiskon.NominalTetap,
     Nilai=20000,
     MinimalTransaksi=100000,
     MinimalDurasiJam=1,
     IsAktif=true
   });

  db.SaveChanges(); } }
