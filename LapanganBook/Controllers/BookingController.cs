// ===== ORANG 3: Booking + cek bentrok + jam terisi =====
using System.Security.Claims; using Microsoft.AspNetCore.Authorization; using Microsoft.EntityFrameworkCore;

// ===== ALIF (ORANG 2): Injeksi IVoucherService untuk perhitungan Kode Voucher Diskon =====
[Authorize] public class BookingController(AppDbContext db, IVoucherService voucherService) : Controller {
  int Uid => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

  public IActionResult Create(int id){
    var l = db.Lapangans.Find(id);
    if(l == null || !l.IsAktif) return NotFound();
    // ===== ALIF (ORANG 2): Mengirim daftar voucher aktif ke halaman form booking =====
    ViewBag.VoucherAktif = voucherService.AmbilVoucherAktif();
    return View(l);
  }

  [HttpGet] public IActionResult JamTerisi(int id, DateTime tanggal){
    var t = tanggal.Date;
    var jam = db.Bookings
      .Where(b => b.LapanganId == id && b.Tanggal == t && b.Status != "Dibatalkan" && b.Status != "Ditolak")
      .AsEnumerable().SelectMany(b => Enumerable.Range(b.JamMulai, b.Durasi)).ToList();
    return Json(jam); }

  // ===== ALIF (ORANG 2): Endpoint AJAX untuk mengecek validitas Kode Voucher & menghitung potongan harga =====
  /// <summary>
  /// Memvalidasi kode voucher yang diketik pelanggan pada halaman booking secara langsung (tanpa reload)
  /// dan mengembalikan rincian harga awal, potongan diskon, serta total bayar akhir dalam format JSON.
  /// </summary>
  [HttpGet]
  public IActionResult CekVoucher(int id, int durasi, string? kode)
  {
    var lapangan = db.Lapangans.Find(id);
    if (lapangan == null) return NotFound();

    var hasil = voucherService.HitungDiskonBooking(lapangan.Harga, durasi, kode);
    return Json(new
    {
      valid = hasil.Valid,
      kode = hasil.KodeVoucher,
      pesan = hasil.Pesan,
      hargaAwal = hasil.HargaAwal,
      potongan = hasil.PotonganDiskon,
      totalAkhir = hasil.TotalAkhir
    });
  }

  [HttpPost] public IActionResult Create(int id, DateTime tanggal, int jam, int durasi, string? kodeVoucher){
    var l = db.Lapangans.Find(id); if(l==null || !l.IsAktif) return NotFound(); string? err=null; var t=tanggal.Date;
    if(t < DateTime.Today) err="Tanggal tidak boleh sudah lewat.";
    else if(durasi < 1 || jam < 8 || jam+durasi > 23) err="Booking hanya berlaku jam 08:00 maksimal sampai jam 23:00.";
    else if(db.Bookings.Any(b => b.LapanganId==id && b.Tanggal==t && b.Status!="Dibatalkan" && b.Status!="Ditolak" && b.JamMulai < jam+durasi && jam < b.JamMulai+b.Durasi)) err="Jadwal bentrok, pilih jam lain.";

    // ===== ALIF (ORANG 2): Validasi & perhitungan potongan Kode Voucher Diskon di sisi server =====
    var hasilVoucher = voucherService.HitungDiskonBooking(l.Harga, durasi, kodeVoucher);
    if (err == null && !string.IsNullOrWhiteSpace(kodeVoucher) && !hasilVoucher.Valid)
    {
      err = hasilVoucher.Pesan;
    }

    if(err!=null){
      ViewBag.Err = err;
      ViewBag.KodeVoucher = kodeVoucher;
      ViewBag.VoucherAktif = voucherService.AmbilVoucherAktif();
      return View(l);
    }

    db.Bookings.Add(new Booking{
      UserId = Uid,
      LapanganId = id,
      Tanggal = t,
      JamMulai = jam,
      Durasi = durasi,
      Total = hasilVoucher.TotalAkhir,
      KodeVoucher = hasilVoucher.Valid ? hasilVoucher.KodeVoucher : null,
      PotonganDiskon = hasilVoucher.PotonganDiskon
    });
    db.SaveChanges();
    return RedirectToAction("Saya"); }

  public IActionResult Saya() => View(db.Bookings.Include(b=>b.Lapangan).Where(b=>b.UserId==Uid).OrderByDescending(b=>b.Id).ToList());
  [HttpPost] public IActionResult Batal(int id){ var b=db.Bookings.FirstOrDefault(x=>x.Id==id&&x.UserId==Uid); if(b!=null&&b.Status=="Menunggu"){ b.Status="Dibatalkan"; db.SaveChanges(); } return RedirectToAction("Saya"); }
}
