// ===== iuri: Models =====
public class User { public int Id{get;set;} public string Nama{get;set;}=""; public string Email{get;set;}=""; public string PasswordHash{get;set;}=""; public string Role{get;set;}="User"; }

// ===== ALIF (ORANG 2): Upgrade Model Lapangan (Inheritance dari BaseEntity, Foto, Fasilitas, Soft-Delete) =====
public class Lapangan : BaseEntity
{
    public string Nama { get; set; } = "";
    public string Jenis { get; set; } = "Futsal";
    public decimal Harga { get; set; }
    public string Deskripsi { get; set; } = "";

    // Tambahan Alif: URL atau path file foto lapangan yang di-upload
    public string? FotoUrl { get; set; }

    // Tambahan Alif: Daftar fasilitas lapangan disimpan dalam format teks dipisahkan koma
    public string Fasilitas { get; set; } = "";

    // Tambahan Alif: Status aktif untuk mencegah error Foreign Key saat lapangan yang punya riwayat booking dihapus
    public bool IsAktif { get; set; } = true;

    /// <summary>
    /// Fungsi untuk mengambil daftar fasilitas lapangan dalam bentuk List string siap tampil di UI.
    /// </summary>
    public List<string> AmbilDaftarFasilitas()
    {
        return FasilitasHelper.UraiFasilitas(Fasilitas);
    }

    /// <summary>
    /// Override method dari BaseEntity (Polymorphism) untuk menampilkan info singkat lapangan.
    /// </summary>
    public override string DapatkanInfoRingkas()
    {
        return $"{Nama} ({Jenis}) - Rp {Harga:N0}/jam";
    }
}

public class Booking { public int Id{get;set;} public int UserId{get;set;} public User? User{get;set;} public int LapanganId{get;set;} public Lapangan? Lapangan{get;set;}
  public DateTime Tanggal{get;set;} public int JamMulai{get;set;} public int Durasi{get;set;} public decimal Total{get;set;} public string Status{get;set;}="Menunggu";
  // ===== ALIF (ORANG 2): Penyimpanan Kode Voucher & Nominal Diskon pada Transaksi Booking =====
  public string? KodeVoucher { get; set; }
  public decimal PotonganDiskon { get; set; }
}

// ===== ALIF (ORANG 2): Entitas Baru Voucher Promo (Inheritance dari BaseEntity) =====
/// <summary>
/// Menyimpan data kode promo / voucher diskon yang dapat digunakan pelanggan saat melakukan booking.
/// </summary>
public class Voucher : BaseEntity
{
    public string Kode { get; set; } = "";
    public string Deskripsi { get; set; } = "";
    public TipeDiskon Tipe { get; set; } = TipeDiskon.Persentase;
    public decimal Nilai { get; set; }
    public decimal? MaksimalPotongan { get; set; }
    public decimal MinimalTransaksi { get; set; }
    public int MinimalDurasiJam { get; set; } = 1;
    public bool IsAktif { get; set; } = true;

    /// <summary>
    /// Override method dari BaseEntity (Polymorphism) untuk menampilkan ringkasan aturan voucher.
    /// </summary>
    public override string DapatkanInfoRingkas()
    {
        var labelNilai = Tipe == TipeDiskon.Persentase ? $"{Nilai:N0}%" : $"Rp {Nilai:N0}";
        return $"{Kode} (Diskon {labelNilai})";
    }
}
