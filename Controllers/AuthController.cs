using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // giriş bilgilerini tutmak
using Web.Models;
using System.Linq; //sorgu için bu

namespace Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly ProjeContext _context;

        public AuthController(ProjeContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Email, string Sifre)
        {
            var ogrenci = _context.Kullanicilars.FirstOrDefault(k => k.Email == Email && k.Sifre == Sifre && k.Rol == "ogrenci");

            if (ogrenci != null)
            {
                HttpContext.Session.SetInt32("OgrenciId", ogrenci.Id);
                HttpContext.Session.SetString("OgrenciAd", ogrenci.Ad);
                return RedirectToAction("Index", "Ogrenci");
            }
            else
            {
                ViewBag.Hata = "E-posta veya şifre hatalı!";
                return View();
            }
        }

        [HttpGet]
        public IActionResult OgretmenLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult OgretmenLogin(string Email, string Sifre)
        {
            var hoca = _context.Kullanicilars.FirstOrDefault(k => k.Email == Email && k.Sifre == Sifre && k.Rol == "ogretmen");
            if (hoca != null)
            {
                HttpContext.Session.SetInt32("HocaId", hoca.Id);
                HttpContext.Session.SetString("HocaAd", hoca.Ad);
                return RedirectToAction("Index", "Kurslar");
            }
            else
            {
                ViewBag.Hata = "E-posta veya şifre hatalı!";
                return View();
            }
        }

        [HttpGet]
        public IActionResult OgretmenRegister()
        {
            return View();
        }

        [HttpPost]
        public IActionResult OgretmenRegister(Kullanicilar yeniOgretmen)
        {
            if (string.IsNullOrEmpty(yeniOgretmen.Sifre) || yeniOgretmen.Sifre.Length < 5)
            {
                ViewBag.Hata = "Şifreniz en az 5 karakter uzunluğunda olmalıdır!";
                return View();
            }
            bool emailVarMi = _context.Kullanicilars.Any(k => k.Email == yeniOgretmen.Email);

            if (emailVarMi)
            {
                ViewBag.Hata = "Bu e-posta adresi sistemde zaten kayıtlı!";
                return View();
            }

            yeniOgretmen.Rol = "ogretmen";
            _context.Kullanicilars.Add(yeniOgretmen);
            _context.SaveChanges();

            return RedirectToAction("OgretmenLogin");
        }

        [HttpGet]
        public IActionResult OgrenciRegister()
        {
            return View();
        }

        [HttpPost]
        public IActionResult OgrenciRegister(Kullanicilar yeniOgrenci)
        {
            if (string.IsNullOrEmpty(yeniOgrenci.Sifre) || yeniOgrenci.Sifre.Length < 5)
            {
                ViewBag.Hata = "Şifreniz en az 5 karakter uzunluğunda olmalıdır!";
                return View();
            }

            bool emailVarMi = _context.Kullanicilars.Any(k => k.Email == yeniOgrenci.Email);

            if (emailVarMi)
            {
                ViewBag.Hata = "Bu e-posta adresi sistemde zaten kayıtlı!";
                return View();
            }
            yeniOgrenci.Rol = "ogrenci";
            _context.Kullanicilars.Add(yeniOgrenci);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }
    }
}