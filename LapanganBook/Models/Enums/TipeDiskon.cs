// ===== ALIF (ORANG 2): Enum Tipe Perhitungan Diskon Voucher =====
namespace LapanganBook.Models.Enums;

/// <summary>
/// Menentukan jenis potongan harga pada kode voucher promo:
/// Persentase (misal diskon 10%) atau NominalTetap (misal potongan Rp 20.000).
/// </summary>
public enum TipeDiskon
{
    Persentase = 1,
    NominalTetap = 2
}
