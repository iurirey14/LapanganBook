// ===== ALIF (ORANG 2): Abstract Base Class untuk Penerapan Inheritance (Pewarisan) PBO II =====
namespace LapanganBook.Models;

/// <summary>
/// Kelas abstrak dasar (Parent Class) yang mewariskan properti umum ke entitas turunan
/// seperti Lapangan dan Voucher. Menerapkan pilar OOP: Abstraction, Inheritance, dan Polymorphism.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Primary Key unik untuk setiap data di database.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Waktu pencatatan data pertama kali dibuat.
    /// </summary>
    public DateTime DibuatPada { get; set; } = DateTime.Now;

    /// <summary>
    /// Fungsi virtual yang dapat di-override (ditimpa) oleh kelas turunan (Polymorphism)
    /// untuk menghasilkan ringkasan informasi objek masing-masing.
    /// </summary>
    public virtual string DapatkanInfoRingkas()
    {
        return $"Entitas #{Id} (Dibuat: {DibuatPada:dd/MM/yyyy})";
    }
}
