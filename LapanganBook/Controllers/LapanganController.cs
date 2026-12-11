// ===== ALIF (ORANG 2): Controller Katalog Lapangan, Upload Foto, Fasilitas, & Kelola Voucher =====
using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Controller untuk menangani tampilan katalog lapangan bagi pelanggan (filter, cari, urut harga)
/// serta fitur manajemen lapangan dan kode voucher diskon bagi Admin.
/// </summary>
public class LapanganController(ILapanganService lapanganService, IVoucherService voucherService) : Controller
{
    /// <summary>
    /// Menampilkan halaman katalog lapangan dengan fitur filter cabang olahraga,
    /// pencarian kata kunci (nama/fasilitas), pengurutan harga, dan daftar voucher promo aktif.
    /// </summary>
    public IActionResult Index(string? jenis, string? cari, string? urut)
    {
        var vm = new LapanganKatalogViewModel
        {
            DaftarLapangan = lapanganService.CariDanUrutkanKatalog(jenis, cari, urut),
            VoucherAktif = voucherService.AmbilVoucherAktif(),
            JenisTerpilih = jenis,
            KataKunci = cari,
            UrutanHarga = urut
        };

        return View(vm);
    }

    /// <summary>
    /// Menampilkan halaman khusus Admin untuk mengelola seluruh data lapangan dan kode voucher promo.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public IActionResult Kelola()
    {
        var vm = new KelolaLapanganViewModel
        {
            DaftarLapangan = lapanganService.AmbilSemuaUntukAdmin(),
            DaftarVoucher = voucherService.AmbilSemuaVoucher()
        };

        return View(vm);
    }

    /// <summary>
    /// Menampilkan form Tambah Lapangan (jika id kosong) atau form Edit Lapangan (jika id diisi).
    /// </summary>
    [Authorize(Roles = "Admin")]
    public IActionResult Form(int? id)
    {
        if (id is null)
        {
            return View(new LapanganFormViewModel());
        }

        var lapangan = lapanganService.AmbilBerdasarkanId(id.Value);
        return lapangan is null
            ? NotFound()
            : View(LapanganFormViewModel.DariEntitas(lapangan));
    }

    /// <summary>
    /// Memproses penyimpanan data lapangan baru maupun hasil edit, termasuk upload file foto asli
    /// dan penyimpanan checklist fasilitas lapangan.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(LapanganFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Err = "Mohon periksa kembali data input lapangan.";
            return View(model);
        }

        var (sukses, pesanError) = await lapanganService.SimpanLapanganAsync(model);
        if (!sukses)
        {
            ViewBag.Err = pesanError;
            return View(model);
        }

        TempData["Pesan"] = model.Id == 0
            ? $"Lapangan '{model.Nama}' berhasil ditambahkan."
            : $"Perubahan pada lapangan '{model.Nama}' berhasil disimpan.";

        return RedirectToAction(nameof(Kelola));
    }

    /// <summary>
    /// Menghapus lapangan jika belum pernah dipakai booking, atau menonaktifkannya (soft-delete)
    /// jika sudah memiliki riwayat booking agar data transaksi tidak rusak.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Hapus(int id)
    {
        TempData["Pesan"] = lapanganService.HapusAtauNonaktifkan(id);
        return RedirectToAction(nameof(Kelola));
    }

    /// <summary>
    /// Mengaktifkan kembali lapangan yang sebelumnya berstatus nonaktif agar tampil kembali di katalog.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Aktifkan(int id)
    {
        lapanganService.AktifkanKembali(id);
        TempData["Pesan"] = "Lapangan berhasil diaktifkan kembali.";
        return RedirectToAction(nameof(Kelola));
    }

    /// <summary>
    /// Menambahkan kode voucher promo baru dari form pada halaman Kelola Admin.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult TambahVoucher(VoucherFormViewModel form)
    {
        var (sukses, pesan) = voucherService.TambahVoucher(form);
        TempData[sukses ? "Pesan" : "PesanErr"] = pesan;
        return RedirectToAction(nameof(Kelola));
    }

    /// <summary>
    /// Mengubah status aktif/nonaktif sebuah kode voucher promo.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleVoucher(int id)
    {
        voucherService.UbahStatusAktif(id);
        TempData["Pesan"] = "Status voucher berhasil diperbarui.";
        return RedirectToAction(nameof(Kelola));
    }

    /// <summary>
    /// Menghapus kode voucher promo dari database.
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult HapusVoucher(int id)
    {
        voucherService.HapusVoucher(id);
        TempData["Pesan"] = "Voucher berhasil dihapus.";
        return RedirectToAction(nameof(Kelola));
    }
}
