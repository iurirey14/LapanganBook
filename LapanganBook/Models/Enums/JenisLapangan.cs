// ===== ALIF (ORANG 2): Enum Cabang Olahraga & Helper Tampilan =====
namespace LapanganBook.Models.Enums;

/// <summary>
/// Daftar cabang olahraga yang didukung pada katalog LapanganBook.
/// Menggunakan Enum agar tipe olahraga terstruktur dan meminimalisir salah ketik (magic string).
/// </summary>
public enum JenisLapangan
{
    Futsal,
    Badminton,
    MiniSoccer,
    Basket,
    Padel,
    Tenis,
    Voli
}

/// <summary>
/// Kelas helper statis untuk memetakan cabang olahraga ke nama tampilan, ikon Bootstrap, dan kelas warna CSS.
/// </summary>
public static class JenisLapanganHelper
{
    /// <summary>
    /// Mengambil seluruh daftar nama cabang olahraga yang tersedia untuk filter katalog dan dropdown form.
    /// </summary>
    public static List<string> DapatkanSemuaJenis()
    {
        return new List<string>
        {
            "Futsal",
            "Badminton",
            "Mini Soccer",
            "Basket",
            "Padel",
            "Tenis",
            "Voli"
        };
    }

    /// <summary>
    /// Mengonversi nilai enum JenisLapangan menjadi teks tampilan yang rapi (misal MiniSoccer -> "Mini Soccer").
    /// </summary>
    public static string KeNamaTampilan(JenisLapangan jenis)
    {
        return jenis switch
        {
            JenisLapangan.MiniSoccer => "Mini Soccer",
            _ => jenis.ToString()
        };
    }

    /// <summary>
    /// Menentukan nama kelas ikon Bootstrap Icons berdasarkan jenis olahraga lapangan.
    /// </summary>
    public static string DapatkanIkon(string? jenis)
    {
        return (jenis ?? "").Trim() switch
        {
            "Futsal" => "bi-dribbble",
            "Badminton" => "bi-trophy-fill",
            "Mini Soccer" => "bi-flag-fill",
            "Basket" => "bi-bullseye",
            "Padel" => "bi-lightning-charge-fill",
            "Tenis" => "bi-award-fill",
            "Voli" => "bi-globe2",
            _ => "bi-dribbble"
        };
    }

    /// <summary>
    /// Menghasilkan nama kelas CSS tanpa spasi untuk background gradien kartu lapangan.
    /// </summary>
    public static string DapatkanKelasCss(string? jenis)
    {
        if (string.IsNullOrWhiteSpace(jenis))
            return "Futsal";

        // Menghapus spasi (contoh: "Mini Soccer" menjadi "MiniSoccer") agar valid sebagai class CSS
        return jenis.Replace(" ", "");
    }
}
