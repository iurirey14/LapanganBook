// ===== ALIF (ORANG 2): Service Layer untuk Katalog, Pencarian, Sorting, Upload Foto, & CRUD Lapangan =====
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace LapanganBook.Services;

/// <summary>
/// Interface kontrak layanan pengelolaan data Lapangan (PBO II - Abstraction & Loose Coupling).
/// </summary>
public interface ILapanganService
{
    List<Lapangan> CariDanUrutkanKatalog(string? jenis, string? kataKunci, string? urutanHarga);
    List<Lapangan> AmbilSemuaUntukAdmin();
    Lapangan? AmbilBerdasarkanId(int id);
    Task<(bool Sukses, string? PesanError)> SimpanLapanganAsync(LapanganFormViewModel model);
    string HapusAtauNonaktifkan(int id);
    void AktifkanKembali(int id);
}

/// <summary>
/// Implementasi logika bisnis Lapangan: menangani filter cabang olahraga, pencarian kata kunci,
/// pengurutan harga, penyimpanan upload file gambar asli, checklist fasilitas, serta penghapusan aman.
/// </summary>
public class LapanganService(AppDbContext db, IWebHostEnvironment env) : ILapanganService
{
    private static readonly string[] EkstensiGambarDiizinkan = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private const long UkuranMaksimalFotoBytes = 5 * 1024 * 1024; // Maksimal 5 MB

    /// <summary>
    /// Mengambil daftar lapangan aktif untuk halaman katalog pelanggan, dilengkapi filter jenis olahraga,
    /// pencarian nama/fasilitas/deskripsi, dan pengurutan harga (Termurah / Termahal).
    /// </summary>
    public List<Lapangan> CariDanUrutkanKatalog(string? jenis, string? kataKunci, string? urutanHarga)
    {
        var query = db.Lapangans.Where(l => l.IsAktif).AsQueryable();

        // 1. Filter berdasarkan jenis cabang olahraga jika dipilih
        if (!string.IsNullOrWhiteSpace(jenis))
        {
            query = query.Where(l => l.Jenis == jenis);
        }

        // Ambil ke memori terlebih dahulu karena SQLite tidak mendukung ORDER BY tipe decimal secara langsung di SQL
        var hasil = query.AsEnumerable();

        // 2. Filter pencarian berdasarkan nama lapangan, deskripsi, jenis, maupun fasilitas
        if (!string.IsNullOrWhiteSpace(kataKunci))
        {
            var kunci = kataKunci.Trim();
            hasil = hasil.Where(l =>
                l.Nama.Contains(kunci, StringComparison.OrdinalIgnoreCase) ||
                l.Deskripsi.Contains(kunci, StringComparison.OrdinalIgnoreCase) ||
                l.Jenis.Contains(kunci, StringComparison.OrdinalIgnoreCase) ||
                l.Fasilitas.Contains(kunci, StringComparison.OrdinalIgnoreCase));
        }

        // 3. Pengurutan harga sesuai pilihan pelanggan
        hasil = urutanHarga switch
        {
            "termurah" => hasil.OrderBy(l => l.Harga).ThenBy(l => l.Nama),
            "termahal" => hasil.OrderByDescending(l => l.Harga).ThenBy(l => l.Nama),
            _ => hasil.OrderBy(l => l.Id)
        };

        return hasil.ToList();
    }

    /// <summary>
    /// Mengambil seluruh data lapangan (termasuk yang dinonaktifkan) untuk tabel Kelola Admin.
    /// </summary>
    public List<Lapangan> AmbilSemuaUntukAdmin()
    {
        return db.Lapangans
            .AsEnumerable()
            .OrderByDescending(l => l.IsAktif)
            .ThenBy(l => l.Id)
            .ToList();
    }

    /// <summary>
    /// Mencari satu data lapangan berdasarkan ID primary key.
    /// </summary>
    public Lapangan? AmbilBerdasarkanId(int id)
    {
        return db.Lapangans.Find(id);
    }

    /// <summary>
    /// Menyimpan data lapangan baru atau memperbarui lapangan yang sudah ada,
    /// termasuk memproses upload file foto lapangan dan menggabungkan checklist fasilitas.
    /// </summary>
    public async Task<(bool Sukses, string? PesanError)> SimpanLapanganAsync(LapanganFormViewModel model)
    {
        string? fotoFinal = string.IsNullOrWhiteSpace(model.FotoUrl) ? null : model.FotoUrl.Trim();

        // Jika Admin meng-upload file gambar dari perangkat, validasi dan simpan ke wwwroot/uploads/lapangan
        if (model.FotoFile != null && model.FotoFile.Length > 0)
        {
            var hasilUpload = await SimpanFileFotoAsync(model.FotoFile);
            if (!hasilUpload.Sukses)
            {
                return (false, hasilUpload.HasilAtauError);
            }

            fotoFinal = hasilUpload.HasilAtauError;
        }

        var fasilitasTeks = FasilitasHelper.GabungFasilitas(model.FasilitasTerpilih);

        if (model.Id == 0)
        {
            // Tambah lapangan baru
            var lapanganBaru = new Lapangan
            {
                Nama = model.Nama.Trim(),
                Jenis = model.Jenis,
                Harga = model.Harga,
                Deskripsi = (model.Deskripsi ?? "").Trim(),
                FotoUrl = fotoFinal,
                Fasilitas = fasilitasTeks,
                IsAktif = true
            };

            db.Lapangans.Add(lapanganBaru);
        }
        else
        {
            // Edit lapangan yang sudah ada
            var lapanganLama = db.Lapangans.Find(model.Id);
            if (lapanganLama == null)
            {
                return (false, "Data lapangan tidak ditemukan.");
            }

            lapanganLama.Nama = model.Nama.Trim();
            lapanganLama.Jenis = model.Jenis;
            lapanganLama.Harga = model.Harga;
            lapanganLama.Deskripsi = (model.Deskripsi ?? "").Trim();
            lapanganLama.Fasilitas = fasilitasTeks;

            // Perbarui FotoUrl sesuai input URL atau hasil upload file baru
            lapanganLama.FotoUrl = fotoFinal;
        }

        await db.SaveChangesAsync();
        return (true, null);
    }

    /// <summary>
    /// Fungsi internal (private - Encapsulation) untuk memvalidasi ekstensi/ukuran gambar
    /// dan menyimpannya ke folder wwwroot/uploads/lapangan dengan nama unik.
    /// </summary>
    private async Task<(bool Sukses, string HasilAtauError)> SimpanFileFotoAsync(IFormFile fileFoto)
    {
        if (fileFoto.Length > UkuranMaksimalFotoBytes)
        {
            return (false, "Ukuran file foto maksimal 5 MB.");
        }

        var ekstensi = Path.GetExtension(fileFoto.FileName).ToLowerInvariant();
        if (!EkstensiGambarDiizinkan.Contains(ekstensi))
        {
            return (false, "Format foto harus berupa JPG, JPEG, PNG, WEBP, atau GIF.");
        }

        var folderUpload = Path.Combine(env.WebRootPath, "uploads", "lapangan");
        Directory.CreateDirectory(folderUpload);

        var namaFileUnik = $"lapangan_{Guid.NewGuid():N}{ekstensi}";
        var pathLengkap = Path.Combine(folderUpload, namaFileUnik);

        await using var stream = new FileStream(pathLengkap, FileMode.Create);
        await fileFoto.CopyToAsync(stream);

        return (true, $"/uploads/lapangan/{namaFileUnik}");
    }

    /// <summary>
    /// Menghapus lapangan secara aman: jika lapangan sudah memiliki riwayat transaksi booking,
    /// maka hanya dinonaktifkan (soft-delete) agar histori booking & laporan omzet tidak error.
    /// </summary>
    public string HapusAtauNonaktifkan(int id)
    {
        var lapangan = db.Lapangans.Find(id);
        if (lapangan == null)
            return "Lapangan tidak ditemukan.";

        bool punyaRiwayatBooking = db.Bookings.Any(b => b.LapanganId == id);
        if (punyaRiwayatBooking)
        {
            lapangan.IsAktif = false;
            db.SaveChanges();
            return $"Lapangan '{lapangan.Nama}' dinonaktifkan dari katalog karena sudah memiliki riwayat booking.";
        }

        db.Lapangans.Remove(lapangan);
        db.SaveChanges();
        return $"Lapangan '{lapangan.Nama}' berhasil dihapus permanen.";
    }

    /// <summary>
    /// Mengaktifkan kembali lapangan yang sebelumnya dinonaktifkan agar muncul lagi di katalog pelanggan.
    /// </summary>
    public void AktifkanKembali(int id)
    {
        var lapangan = db.Lapangans.Find(id);
        if (lapangan != null)
        {
            lapangan.IsAktif = true;
            db.SaveChanges();
        }
    }
}
