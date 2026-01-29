using Microsoft.AspNetCore.Mvc;
using BoyamaKitabi.Models;
using System.Diagnostics;

namespace BoyamaKitabi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _env;

        public HomeController(ILogger<HomeController> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public IActionResult Index()
        {
            // Resimlerin olduğu klasör
            var resimYolu = Path.Combine(_env.WebRootPath, "img");
            List<Resim> resimler = new List<Resim>();

            // Klasör var mı kontrol et
            if (Directory.Exists(resimYolu))
            {
                var dosyalar = Directory.GetFiles(resimYolu);
                foreach (var dosya in dosyalar)
                {
                    var dosyaAdi = Path.GetFileName(dosya);
                    // Sadece resim dosyalarını listeye ekle
                    if (dosyaAdi.EndsWith(".jpg") || dosyaAdi.EndsWith(".png") || dosyaAdi.EndsWith(".jpeg") || dosyaAdi.EndsWith(".webp"))
                    {
                        resimler.Add(new Resim { Ad = dosyaAdi, DosyaYolu = "/img/" + dosyaAdi });
                    }
                }
            }

            return View(resimler);
        }
    }
}
