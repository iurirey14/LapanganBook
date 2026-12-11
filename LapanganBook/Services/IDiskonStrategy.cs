// ===== ALIF (ORANG 2): Interface, Abstract Class & Polymorphism untuk Perhitungan Diskon Voucher =====
namespace LapanganBook.Services;

/// <summary>
/// Interface (Kontrak OOP) untuk seluruh strategi perhitungan potongan harga voucher.
/// Setiap jenis diskon wajib mengimplementasikan kontrak ini.
/// </summary>
public interface IDiskonStrategy
{
    /// <summary>
    /// Menghitung besar nominal potongan Rupiah berdasarkan harga awal sebelum diskon.
    /// </summary>
    decimal HitungPotongan(decimal hargaAwal);

    /// <summary>
    /// Menghasilkan teks penjelasan promo untuk ditampilkan ke pelanggan.
    /// </summary>
    string DapatkanKeteranganPromo();
}

/// <summary>
/// Kelas abstrak dasar yang mengimplementasikan IDiskonStrategy (Inheritance & Template Method).
/// Menyediakan fungsi pengaman agar potongan tidak pernah melebihi harga awal.
/// </summary>
public abstract class DiskonStrategyBase : IDiskonStrategy
{
    /// <summary>
    /// Method abstrak yang wajib di-override oleh masing-masing kelas strategi diskon turunan (Polymorphism).
    /// </summary>
    public abstract decimal HitungPotongan(decimal hargaAwal);

    /// <summary>
    /// Method abstrak untuk menampilkan deskripsi potongan sesuai tipe diskonnya.
    /// </summary>
    public abstract string DapatkanKeteranganPromo();

    /// <summary>
    /// Fungsi helper terproteksi (Encapsulation - protected) untuk membatasi agar diskon tidak minus atau melebihi subtotal.
    /// </summary>
    protected decimal BatasiPotonganAman(decimal potonganMentah, decimal hargaAwal)
    {
        if (hargaAwal <= 0 || potonganMentah <= 0)
            return 0;

        return Math.Min(potonganMentah, hargaAwal);
    }
}

/// <summary>
/// Strategi diskon tanpa voucher (potongan Rp 0).
/// Digunakan saat pelanggan tidak memakai kode promo.
/// </summary>
public class TanpaDiskonStrategy : DiskonStrategyBase
{
    /// <summary>
    /// Mengembalikan potongan 0 karena tidak ada voucher yang digunakan.
    /// </summary>
    public override decimal HitungPotongan(decimal hargaAwal) => 0;

    /// <summary>
    /// Mengembalikan keterangan default tanpa promo.
    /// </summary>
    public override string DapatkanKeteranganPromo() => "Harga normal tanpa voucher.";
}

/// <summary>
/// Strategi diskon berbasis persentase (contoh: Diskon 10%, dengan batas maksimal potongan opsional).
/// Menerapkan Polymorphism dengan menimpa (override) cara hitung dari DiskonStrategyBase.
/// </summary>
public class DiskonPersenStrategy : DiskonStrategyBase
{
    private readonly decimal _persen;
    private readonly decimal? _maksimalPotongan;

    /// <summary>
    /// Konstruktor untuk menginisialisasi besar persentase diskon dan batas maksimum potongan Rupiah.
    /// </summary>
    public DiskonPersenStrategy(decimal persen, decimal? maksimalPotongan = null)
    {
        _persen = persen;
        _maksimalPotongan = maksimalPotongan;
    }

    /// <summary>
    /// Menghitung potongan harga berdasarkan rumus persentase: (HargaAwal * Persen / 100),
    /// lalu dibatasi oleh MaksimalPotongan jika diatur.
    /// </summary>
    public override decimal HitungPotongan(decimal hargaAwal)
    {
        var potongan = Math.Round(hargaAwal * (_persen / 100m), 0);

        if (_maksimalPotongan.HasValue && _maksimalPotongan.Value > 0 && potongan > _maksimalPotongan.Value)
        {
            potongan = _maksimalPotongan.Value;
        }

        return BatasiPotonganAman(potongan, hargaAwal);
    }

    /// <summary>
    /// Menampilkan keterangan promo diskon persen beserta batas maksimalnya jika ada.
    /// </summary>
    public override string DapatkanKeteranganPromo()
    {
        if (_maksimalPotongan.HasValue && _maksimalPotongan.Value > 0)
            return $"Diskon {_persen:N0}% (Maks. potongan Rp {_maksimalPotongan.Value:N0})";

        return $"Diskon {_persen:N0}%";
    }
}

/// <summary>
/// Strategi diskon berbasis nominal Rupiah tetap (contoh: Potongan langsung Rp 20.000).
/// Menerapkan Polymorphism dengan rumus yang berbeda dari DiskonPersenStrategy namun melalui interface yang sama.
/// </summary>
public class DiskonNominalStrategy : DiskonStrategyBase
{
    private readonly decimal _nominalPotongan;

    /// <summary>
    /// Konstruktor untuk menyimpan nominal potongan tetap dalam Rupiah.
    /// </summary>
    public DiskonNominalStrategy(decimal nominalPotongan)
    {
        _nominalPotongan = nominalPotongan;
    }

    /// <summary>
    /// Menghitung potongan langsung sebesar nominal voucher, namun tetap aman tidak melebihi harga awal.
    /// </summary>
    public override decimal HitungPotongan(decimal hargaAwal)
    {
        return BatasiPotonganAman(_nominalPotongan, hargaAwal);
    }

    /// <summary>
    /// Menampilkan keterangan promo potongan nominal tetap.
    /// </summary>
    public override string DapatkanKeteranganPromo()
    {
        return $"Potongan langsung Rp {_nominalPotongan:N0}";
    }
}
