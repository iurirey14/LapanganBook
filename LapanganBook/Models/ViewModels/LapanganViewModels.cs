// ===== ALIF (ORANG 2): ViewModels untuk Enkapsulasi Data Tampilan & Validasi Input =====
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using LapanganBook.Models.Enums;

namespace LapanganBook.Models.ViewModels;

/// <summary>
/// ViewModel untuk halaman Katalog Lapangan (Index).
/// Mengenkapsulasi hasil filter olahraga, pencarian nama, pengurutan harga, dan daftar promo voucher aktif.
/// </summary>
public class LapanganKatalogViewModel
{
    public List<Lapangan> DaftarLapangan { get; set; } = new();
    public List<Voucher> VoucherAktif { get; set; } = new();
    public List<string> PilihanJenis { get; set; } = JenisLapanganHelper.DapatkanSemuaJenis();

    public string? JenisTerpilih { get; set; }
    public string? KataKunci { get; set; }
    public string? UrutanHarga { get; set; }
}

/// <summary>
/// ViewModel untuk form Tambah/Edit Lapangan oleh Admin.
/// Memisahkan input form (seperti upload file IFormFile & array checkbox fasilitas) dari entitas database.
/// </summary>
public class LapanganFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nama lapangan wajib diisi.")]
    [StringLength(100, ErrorMessage = "Nama lapangan maksimal 100 karakter.")]
    public string Nama { get; set; } = "";

    [Required(ErrorMessage = "Jenis olahraga wajib dipilih.")]
    public string Jenis { get; set; } = "Futsal";

    [Required(ErrorMessage = "Harga sewa per jam wajib diisi.")]
    [Range(10000, 10000000, ErrorMessage = "Harga harus di antara Rp 10.000 sampai Rp 10.000.000.")]
    public decimal Harga { get; set; } = 100000;

    [StringLength(500, ErrorMessage = "Deskripsi maksimal 500 karakter.")]
    public string Deskripsi { get; set; } = "";

    /// <summary>
    /// Menyimpan link URL gambar lapangan (eksternal maupun path hasil upload lokal).
    /// </summary>
    public string? FotoUrl { get; set; }

    /// <summary>
    /// Menangkap file gambar asli yang di-upload Admin dari komputer.
    /// </summary>
    public IFormFile? FotoFile { get; set; }

    /// <summary>
    /// Menampung daftar fasilitas yang dicentang Admin pada checkbox form.
    /// </summary>
    public List<string> FasilitasTerpilih { get; set; } = new();

    /// <summary>
    /// Membuat objek LapanganFormViewModel dari entitas Lapangan yang sudah ada (saat mode Edit).
    /// </summary>
    public static LapanganFormViewModel DariEntitas(Lapangan lapangan)
    {
        return new LapanganFormViewModel
        {
            Id = lapangan.Id,
            Nama = lapangan.Nama,
            Jenis = lapangan.Jenis,
            Harga = lapangan.Harga,
            Deskripsi = lapangan.Deskripsi,
            FotoUrl = lapangan.FotoUrl,
            FasilitasTerpilih = lapangan.AmbilDaftarFasilitas()
        };
    }
}

/// <summary>
/// ViewModel untuk halaman Kelola Lapangan & Voucher Promo oleh Admin.
/// </summary>
public class KelolaLapanganViewModel
{
    public List<Lapangan> DaftarLapangan { get; set; } = new();
    public List<Voucher> DaftarVoucher { get; set; } = new();
    public VoucherFormViewModel FormVoucherBaru { get; set; } = new();
}

/// <summary>
/// ViewModel untuk form pembuatan Kode Voucher Diskon baru oleh Admin.
/// </summary>
public class VoucherFormViewModel
{
    [Required(ErrorMessage = "Kode voucher wajib diisi.")]
    [StringLength(30, ErrorMessage = "Kode voucher maksimal 30 karakter.")]
    public string Kode { get; set; } = "";

    [Required(ErrorMessage = "Deskripsi promo wajib diisi.")]
    public string Deskripsi { get; set; } = "";

    public TipeDiskon Tipe { get; set; } = TipeDiskon.Persentase;

    [Range(1, 5000000, ErrorMessage = "Nilai diskon tidak valid.")]
    public decimal Nilai { get; set; } = 10;

    public decimal? MaksimalPotongan { get; set; }
    public decimal MinimalTransaksi { get; set; } = 0;
    public int MinimalDurasiJam { get; set; } = 1;
}

/// <summary>
/// Kelas hasil perhitungan diskon yang mengenkapsulasi (Encapsulation) detail harga awal,
/// nominal potongan, dan total bayar akhir dengan setter terbatas (private set) agar data aman.
/// </summary>
public class HasilHitungVoucherViewModel
{
    public bool Valid { get; private set; }
    public string KodeVoucher { get; private set; } = "";
    public string Pesan { get; private set; } = "";
    public decimal HargaAwal { get; private set; }
    public decimal PotonganDiskon { get; private set; }
    public decimal TotalAkhir { get; private set; }

    /// <summary>
    /// Membuat hasil perhitungan standar ketika pelanggan tidak memasukkan kode voucher.
    /// </summary>
    public static HasilHitungVoucherViewModel TanpaVoucher(decimal hargaAwal)
    {
        return new HasilHitungVoucherViewModel
        {
            Valid = false,
            KodeVoucher = "",
            Pesan = "",
            HargaAwal = hargaAwal,
            PotonganDiskon = 0,
            TotalAkhir = hargaAwal
        };
    }

    /// <summary>
    /// Membuat hasil perhitungan ketika kode voucher tidak valid atau syarat promo belum terpenuhi.
    /// </summary>
    public static HasilHitungVoucherViewModel Gagal(decimal hargaAwal, string kode, string pesanError)
    {
        return new HasilHitungVoucherViewModel
        {
            Valid = false,
            KodeVoucher = kode,
            Pesan = pesanError,
            HargaAwal = hargaAwal,
            PotonganDiskon = 0,
            TotalAkhir = hargaAwal
        };
    }

    /// <summary>
    /// Membuat hasil perhitungan ketika kode voucher berhasil diterapkan beserta nilai potongannya.
    /// </summary>
    public static HasilHitungVoucherViewModel Sukses(decimal hargaAwal, string kode, decimal potongan, string pesanSukses)
    {
        // Memastikan potongan tidak pernah melebihi harga awal sehingga total bayar tidak minus
        var potonganAman = Math.Clamp(potongan, 0, hargaAwal);
        return new HasilHitungVoucherViewModel
        {
            Valid = true,
            KodeVoucher = kode.ToUpperInvariant(),
            Pesan = pesanSukses,
            HargaAwal = hargaAwal,
            PotonganDiskon = potonganAman,
            TotalAkhir = hargaAwal - potonganAman
        };
    }
}
