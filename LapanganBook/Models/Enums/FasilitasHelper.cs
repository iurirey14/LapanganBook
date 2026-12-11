// ===== ALIF (ORANG 2): Helper Checklist Fasilitas Lapangan =====
namespace LapanganBook.Models.Enums;

/// <summary>
/// Mengelola daftar fasilitas standar lapangan, pemetaan ikon fasilitas,
/// serta konversi data checklist fasilitas antara tampilan form (List) dan database (CSV string).
/// </summary>
public static class FasilitasHelper
{
    /// <summary>
    /// Mengembalikan daftar pilihan fasilitas standar yang bisa dicentang Admin saat menambah/mengedit lapangan.
    /// </summary>
    public static List<string> DapatkanSemuaFasilitas()
    {
        return new List<string>
        {
            "Indoor",
            "Outdoor",
            "AC",
            "WiFi",
            "Parkir Luas",
            "Mushola",
            "Ruang Ganti",
            "Toilet & Shower",
            "Kantin",
            "Sewa Alat",
            "Tribun Penonton",
            "Lampu LED"
        };
    }

    /// <summary>
    /// Mengembalikan kelas ikon Bootstrap Icons yang sesuai dengan nama fasilitas.
    /// </summary>
    public static string DapatkanIkonFasilitas(string? namaFasilitas)
    {
        return (namaFasilitas ?? "").Trim() switch
        {
            "Indoor" => "bi-house-door-fill",
            "Outdoor" => "bi-sun-fill",
            "AC" => "bi-snow",
            "WiFi" => "bi-wifi",
            "Parkir Luas" => "bi-p-circle-fill",
            "Mushola" => "bi-moon-stars-fill",
            "Ruang Ganti" => "bi-door-open-fill",
            "Toilet & Shower" => "bi-droplet-fill",
            "Kantin" => "bi-cup-hot-fill",
            "Sewa Alat" => "bi-bag-check-fill",
            "Tribun Penonton" => "bi-people-fill",
            "Lampu LED" => "bi-lightbulb-fill",
            _ => "bi-check-circle-fill"
        };
    }

    /// <summary>
    /// Menguraikan teks fasilitas yang dipisahkan tanda koma dari database menjadi List string yang bersih.
    /// </summary>
    public static List<string> UraiFasilitas(string? teksFasilitas)
    {
        if (string.IsNullOrWhiteSpace(teksFasilitas))
            return new List<string>();

        return teksFasilitas
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// Menggabungkan daftar fasilitas yang dicentang pada form menjadi satu string dipisahkan koma untuk disimpan ke database.
    /// </summary>
    public static string GabungFasilitas(IEnumerable<string>? daftarFasilitas)
    {
        if (daftarFasilitas == null)
            return string.Empty;

        var bersih = daftarFasilitas
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Select(f => f.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase);

        return string.Join(", ", bersih);
    }
}
