// ===== ALIF (ORANG 2): Service Layer untuk Validasi & Perhitungan Kode Voucher Promo =====
namespace LapanganBook.Services;

/// <summary>
/// Interface layanan pengelolaan dan perhitungan kode voucher promo.
/// </summary>
public interface IVoucherService
{
    List<Voucher> AmbilVoucherAktif();
    List<Voucher> AmbilSemuaVoucher();
    IDiskonStrategy BuatStrategiDiskon(Voucher? voucher);
    HasilHitungVoucherViewModel HitungDiskonBooking(decimal hargaPerJam, int durasiJam, string? kodeVoucher);
    (bool Sukses, string Pesan) TambahVoucher(VoucherFormViewModel form);
    void UbahStatusAktif(int id);
    void HapusVoucher(int id);
}

/// <summary>
/// Implementasi layanan Voucher yang menghubungkan database dengan strategi perhitungan diskon polimorfik (IDiskonStrategy).
/// </summary>
public class VoucherService(AppDbContext db) : IVoucherService
{
    /// <summary>
    /// Mengambil semua voucher yang berstatus aktif untuk ditampilkan sebagai info promo bagi pelanggan.
    /// </summary>
    public List<Voucher> AmbilVoucherAktif()
    {
        return db.Vouchers
            .Where(v => v.IsAktif)
            .OrderBy(v => v.Id)
            .ToList();
    }

    /// <summary>
    /// Mengambil seluruh daftar voucher (aktif maupun nonaktif) untuk halaman kelola Admin.
    /// </summary>
    public List<Voucher> AmbilSemuaVoucher()
    {
        return db.Vouchers
            .OrderByDescending(v => v.IsAktif)
            .ThenByDescending(v => v.Id)
            .ToList();
    }

    /// <summary>
    /// Memilih objek strategi perhitungan diskon secara Polimorfik (Polymorphism) berdasarkan tipe voucher.
    /// </summary>
    public IDiskonStrategy BuatStrategiDiskon(Voucher? voucher)
    {
        if (voucher == null || !voucher.IsAktif)
            return new TanpaDiskonStrategy();

        return voucher.Tipe switch
        {
            TipeDiskon.Persentase => new DiskonPersenStrategy(voucher.Nilai, voucher.MaksimalPotongan),
            TipeDiskon.NominalTetap => new DiskonNominalStrategy(voucher.Nilai),
            _ => new TanpaDiskonStrategy()
        };
    }

    /// <summary>
    /// Memvalidasi syarat voucher (status aktif, minimal durasi jam, minimal transaksi)
    /// lalu menghitung harga awal, besar diskon, dan total akhir yang harus dibayar pelanggan.
    /// </summary>
    public HasilHitungVoucherViewModel HitungDiskonBooking(decimal hargaPerJam, int durasiJam, string? kodeVoucher)
    {
        var durasiAman = Math.Max(1, durasiJam);
        var hargaAwal = hargaPerJam * durasiAman;

        // Jika pelanggan tidak mengisi kode voucher, kembalikan harga normal tanpa error
        if (string.IsNullOrWhiteSpace(kodeVoucher))
        {
            return HasilHitungVoucherViewModel.TanpaVoucher(hargaAwal);
        }

        var kodeBersih = kodeVoucher.Trim().ToUpperInvariant();
        var voucher = db.Vouchers.FirstOrDefault(v => v.Kode.ToUpper() == kodeBersih);

        if (voucher == null)
        {
            return HasilHitungVoucherViewModel.Gagal(hargaAwal, kodeBersih, $"Kode voucher '{kodeBersih}' tidak ditemukan.");
        }

        if (!voucher.IsAktif)
        {
            return HasilHitungVoucherViewModel.Gagal(hargaAwal, kodeBersih, $"Kode voucher '{kodeBersih}' sudah tidak aktif.");
        }

        if (durasiAman < voucher.MinimalDurasiJam)
        {
            return HasilHitungVoucherViewModel.Gagal(
                hargaAwal,
                kodeBersih,
                $"Voucher '{kodeBersih}' membutuhkan minimal booking {voucher.MinimalDurasiJam} jam.");
        }

        if (hargaAwal < voucher.MinimalTransaksi)
        {
            return HasilHitungVoucherViewModel.Gagal(
                hargaAwal,
                kodeBersih,
                $"Voucher '{kodeBersih}' berlaku untuk minimal transaksi Rp {voucher.MinimalTransaksi:N0}.");
        }

        // Menjalankan perhitungan potongan secara polimorfik melalui interface IDiskonStrategy
        IDiskonStrategy strategi = BuatStrategiDiskon(voucher);
        decimal potongan = strategi.HitungPotongan(hargaAwal);
        string infoPromo = $"{strategi.DapatkanKeteranganPromo()} berhasil diterapkan! Hemat Rp {potongan:N0}.";

        return HasilHitungVoucherViewModel.Sukses(hargaAwal, voucher.Kode, potongan, infoPromo);
    }

    /// <summary>
    /// Menambahkan kode voucher diskon baru ke database dari halaman kelola Admin.
    /// </summary>
    public (bool Sukses, string Pesan) TambahVoucher(VoucherFormViewModel form)
    {
        if (string.IsNullOrWhiteSpace(form.Kode))
            return (false, "Kode voucher tidak boleh kosong.");

        var kodeBersih = form.Kode.Trim().ToUpperInvariant().Replace(" ", "");

        if (db.Vouchers.Any(v => v.Kode.ToUpper() == kodeBersih))
            return (false, $"Kode voucher '{kodeBersih}' sudah terdaftar.");

        if (form.Tipe == TipeDiskon.Persentase && (form.Nilai <= 0 || form.Nilai > 100))
            return (false, "Diskon persentase harus bernilai antara 1% sampai 100%.");

        if (form.Tipe == TipeDiskon.NominalTetap && form.Nilai <= 0)
            return (false, "Nominal potongan harus lebih besar dari Rp 0.");

        var voucherBaru = new Voucher
        {
            Kode = kodeBersih,
            Deskripsi = form.Deskripsi.Trim(),
            Tipe = form.Tipe,
            Nilai = form.Nilai,
            MaksimalPotongan = form.Tipe == TipeDiskon.Persentase ? form.MaksimalPotongan : null,
            MinimalTransaksi = Math.Max(0, form.MinimalTransaksi),
            MinimalDurasiJam = Math.Max(1, form.MinimalDurasiJam),
            IsAktif = true
        };

        db.Vouchers.Add(voucherBaru);
        db.SaveChanges();
        return (true, $"Voucher '{kodeBersih}' berhasil ditambahkan.");
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan status voucher tanpa menghapus datanya.
    /// </summary>
    public void UbahStatusAktif(int id)
    {
        var voucher = db.Vouchers.Find(id);
        if (voucher != null)
        {
            voucher.IsAktif = !voucher.IsAktif;
            db.SaveChanges();
        }
    }

    /// <summary>
    /// Menghapus data voucher dari database berdasarkan ID.
    /// </summary>
    public void HapusVoucher(int id)
    {
        var voucher = db.Vouchers.Find(id);
        if (voucher != null)
        {
            db.Vouchers.Remove(voucher);
            db.SaveChanges();
        }
    }
}
