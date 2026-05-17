using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Session işlemleri için şart
using System.Linq;
using System.Collections.Generic; // Dictionary kullanmak için ekledik
using Web.Models;

namespace Web.Controllers
{
    public class KurslarController : Controller
    {
        private readonly ProjeContext _context;

        public KurslarController(ProjeContext context)
        {
            _context = context;
        }
        //GİRİŞ YAPAN HOCAYI LİSTELE
        public IActionResult Index()
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            string hocaAd = HttpContext.Session.GetString("HocaAd");

            if (hocaId == null)
            {
                return RedirectToAction("OgretmenLogin", "Auth");
            }

            ViewBag.HocaAd = hocaAd;

            var hocaKurslari = _context.Kurslars.Where(k => k.OgretmenId == hocaId).ToList();

            // Hocanın sahip olduğu kursların sadece ID'lerini bir listeye alalım
            var hocaKursIdleri = hocaKurslari.Select(k => k.Id).ToList();

            ViewBag.ToplamKursSayisi = hocaKurslari.Count;

            var kursOgrenciSayilari = new Dictionary<int, int>();

            foreach (var kurs in hocaKurslari)
            {
                // Bu kısım tablodaki kurs bazlı sayı için doğru (Hangi kurs kaç KERE satıldı)
                int sayi = _context.OgrenciKurslari.Count(ok => ok.KursId == kurs.Id);
                kursOgrenciSayilari.Add(kurs.Id, sayi);
            }
            // Hocanın kurslarını alan tüm kayıtları bul, sadece Öğrenci ID'lerini seç ve .Distinct() ile aynı olanları teke düşür!
            int benzersizOgrenciSayisi = _context.OgrenciKurslari
                                                 .Where(ok => hocaKursIdleri.Contains(ok.KursId))
                                                 .Select(ok => ok.OgrenciId)
                                                 .Distinct()
                                                 .Count();

            ViewBag.ToplamOgrenciSayisi = benzersizOgrenciSayisi;
            ViewBag.KursOgrenciSayilari = kursOgrenciSayilari;

            return View(hocaKurslari);
        }
        // yeni jurs ekleme
        [HttpGet]
        public IActionResult Create()
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            if (hocaId == null) return RedirectToAction("OgretmenLogin", "Auth");

            return View();
        }

        // KURSU O HOCAYA OTOMATİK BAĞLAYARAK KAYDETME
        [HttpPost]
        public IActionResult Create(Kurslar yeniKurs)
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            if (hocaId == null) return RedirectToAction("OgretmenLogin", "Auth");

            yeniKurs.OgretmenId = hocaId.Value;

            _context.Kurslars.Add(yeniKurs);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //KURS DÜZENLEME SAYFASINI AÇMA
        [HttpGet]
        public IActionResult Edit(int id)
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            if (hocaId == null) return RedirectToAction("OgretmenLogin", "Auth");

            var kurs = _context.Kurslars.FirstOrDefault(k => k.Id == id && k.OgretmenId == hocaId);
            if (kurs == null) return NotFound();

            return View(kurs);
        }
        //kurs düzenleme kaydeder
        [HttpPost]
        public IActionResult Edit(Kurslar guncelKurs)
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            if (hocaId == null) return RedirectToAction("OgretmenLogin", "Auth");

            guncelKurs.OgretmenId = hocaId.Value;

            _context.Kurslars.Update(guncelKurs);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        // KURS SİLME İŞLEMİ
        public IActionResult Delete(int id)
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            if (hocaId == null) return RedirectToAction("OgretmenLogin", "Auth");

            var kurs = _context.Kurslars.FirstOrDefault(k => k.Id == id && k.OgretmenId == hocaId);

            if (kurs != null)
            {
                _context.Kurslars.Remove(kurs);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        //KURS İÇERİK YÖNETİMİ 

        [HttpGet]
        public IActionResult IcerikYonetimi(int id)
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            if (hocaId == null) return RedirectToAction("OgretmenLogin", "Auth");

            var kurs = _context.Kurslars.FirstOrDefault(k => k.Id == id && k.OgretmenId == hocaId);
            if (kurs == null) return NotFound("Bu kurs size ait değil veya bulunamadı.");

            ViewBag.KursAdi = kurs.KursAdi;
            ViewBag.KursId = kurs.Id;

            var icerikler = _context.DersIcerikleris
                                    .Where(d => d.KursId == id)
                                    .OrderBy(d => d.Sira)
                                    .ToList();

            return View(icerikler);
        }

        [HttpPost]
        public IActionResult IcerikEkle(int KursId, string Baslik, string VideoUrl, string PdfUrl, string MetinIcerik)
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            if (hocaId == null) return RedirectToAction("OgretmenLogin", "Auth");

            int sonSira = _context.DersIcerikleris.Where(d => d.KursId == KursId).Max(d => (int?)d.Sira) ?? 0;

            var yeniIcerik = new DersIcerikleri
            {
                KursId = KursId,
                Baslik = Baslik,
                VideoUrl = VideoUrl,
                PdfUrl = PdfUrl,
                MetinIcerik = MetinIcerik,
                Sira = sonSira + 1
            };

            _context.DersIcerikleris.Add(yeniIcerik);
            _context.SaveChanges();

            return RedirectToAction("IcerikYonetimi", new { id = KursId });
        }

        // İÇERİK SİLME
        [HttpGet]
        public IActionResult IcerikSil(int id, int kursId)
        {
            var icerik = _context.DersIcerikleris.FirstOrDefault(x => x.Id == id);
            if (icerik != null)
            {
                _context.DersIcerikleris.Remove(icerik);
                _context.SaveChanges();
            }
            return RedirectToAction("IcerikYonetimi", new { id = kursId });
        }

        // ÖĞRETMEN HESABINI SİLME
        [HttpGet]
        public IActionResult HesabimiSil()
        {
            int? hocaId = HttpContext.Session.GetInt32("HocaId");
            if (hocaId == null) return RedirectToAction("OgretmenLogin", "Auth");

            var hocaninKurslari = _context.Kurslars.Where(k => k.OgretmenId == hocaId).ToList();

            foreach (var kurs in hocaninKurslari)
            {
                var icerikler = _context.DersIcerikleris.Where(d => d.KursId == kurs.Id).ToList();
                if (icerikler.Any()) _context.DersIcerikleris.RemoveRange(icerikler);

                var ogrenciKayitlari = _context.OgrenciKurslari.Where(ok => ok.KursId == kurs.Id).ToList();
                if (ogrenciKayitlari.Any()) _context.OgrenciKurslari.RemoveRange(ogrenciKayitlari);
            }

            if (hocaninKurslari.Any())
            {
                _context.Kurslars.RemoveRange(hocaninKurslari);
            }

            var hoca = _context.Kullanicilars.FirstOrDefault(k => k.Id == hocaId);
            if (hoca != null)
            {
                _context.Kullanicilars.Remove(hoca);
            }
            _context.SaveChanges();
            HttpContext.Session.Clear();
            return RedirectToAction("OgretmenLogin", "Auth");
        }
    }
}