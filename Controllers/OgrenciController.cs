using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Web.Models;

namespace Web.Controllers
{
    public class OgrenciController : Controller
    {
        private readonly ProjeContext _context;

        public OgrenciController(ProjeContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int? ogrenciId = HttpContext.Session.GetInt32("OgrenciId");
            string ogrenciAd = HttpContext.Session.GetString("OgrenciAd");

            if (ogrenciId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.OgrenciAd = ogrenciAd;
            var tumKurslar = _context.Kurslars.ToList();

            return View(tumKurslar);
        }

        public IActionResult KursuAl(int id)
        {
            int? ogrenciId = HttpContext.Session.GetInt32("OgrenciId");
            if (ogrenciId == null) return RedirectToAction("Login", "Auth");

            bool dahaOnceAldiMi = _context.OgrenciKurslari.Any(ok => ok.OgrenciId == ogrenciId && ok.KursId == id);

            if (dahaOnceAldiMi)
            {
                // Zaten aldıysa hata mesajı gönder
                TempData["Hata"] = "Bu kurs zaten kütüphanenizde mevcut!";
                return RedirectToAction("Index");
            }

            //almadıysa kaydet
            var yeniKayit = new OgrenciKurs
            {
                OgrenciId = ogrenciId.Value,
                KursId = id
            };

            _context.OgrenciKurslari.Add(yeniKayit);
            _context.SaveChanges();

            return RedirectToAction("AldigimKurslar");
        }

        //KURSU İPTAL ET
        public IActionResult KursuIptalEt(int id)
        {
            int? ogrenciId = HttpContext.Session.GetInt32("OgrenciId");
            if (ogrenciId == null) return RedirectToAction("Login", "Auth");

            var kayit = _context.OgrenciKurslari.FirstOrDefault(ok => ok.OgrenciId == ogrenciId && ok.KursId == id);

            if (kayit != null)
            {
                _context.OgrenciKurslari.Remove(kayit);
                _context.SaveChanges();
            }

            return RedirectToAction("AldigimKurslar");
        }

        public IActionResult AldigimKurslar()
        {
            int? ogrenciId = HttpContext.Session.GetInt32("OgrenciId");
            if (ogrenciId == null) return RedirectToAction("Login", "Auth");

            ViewBag.OgrenciAd = HttpContext.Session.GetString("OgrenciAd");

            var aldigiKursIdleri = _context.OgrenciKurslari
                                           .Where(ok => ok.OgrenciId == ogrenciId)
                                           .Select(ok => ok.KursId)
                                           .ToList();

            var benimKurslarim = _context.Kurslars
                                         .Where(k => aldigiKursIdleri.Contains(k.Id))
                                         .ToList();

            return View(benimKurslarim);
        }

        [HttpGet]
        public IActionResult KursIzle(int id)
        {
            int? ogrenciId = HttpContext.Session.GetInt32("OgrenciId");
            if (ogrenciId == null) return RedirectToAction("Login", "Auth");

            var kurs = _context.Kurslars.FirstOrDefault(k => k.Id == id);
            if (kurs == null) return NotFound("Kurs bulunamadı!");

            ViewBag.KursAdi = kurs.KursAdi;

            var icerikler = _context.DersIcerikleris
                                    .Where(d => d.KursId == id)
                                    .OrderBy(d => d.Sira)
                                    .ToList();

            return View(icerikler);
        }
        // ÖĞRENCİ HESABINI KOMPLE SİLME
        [HttpGet]
        public IActionResult HesabimiSil()
        {
            int? ogrenciId = HttpContext.Session.GetInt32("OgrenciId");
            if (ogrenciId == null) return RedirectToAction("Login", "Auth");

            //Öbu öğrencinin tüm kurs kayıtlarını sil
            var kursKayitlari = _context.OgrenciKurslari.Where(x => x.OgrenciId == ogrenciId).ToList();
            if (kursKayitlari.Any())
            {
                _context.OgrenciKurslari.RemoveRange(kursKayitlari);
            }

            // Sonra öğrencinin hesabını sil
            var ogrenci = _context.Kullanicilars.FirstOrDefault(x => x.Id == ogrenciId);
            if (ogrenci != null)
            {
                _context.Kullanicilars.Remove(ogrenci);
            }
            _context.SaveChanges();
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}