using BoyamaKitabi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BoyamaKitabi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var resimListesi = new List<Resim>();

            // Resimlerin olduðu klasör
            string imgKlasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img");

            // Klasör varsa içini oku
            if (Directory.Exists(imgKlasorYolu))
            {
                // Klasördeki tüm dosyalarý al
                var dosyalar = Directory.GetFiles(imgKlasorYolu);
                int idSayaci = 1;

                foreach (var dosya in dosyalar)
                {
                    // Sadece resim dosyalarýný al (jpg, png, jpeg)
                    string uzantý = Path.GetExtension(dosya).ToLower();
                    if (uzantý != ".jpg" && uzantý != ".png" && uzantý != ".jpeg") continue;

                    string dosyaAdi = Path.GetFileName(dosya);

                    // Listeye ekle
                    resimListesi.Add(new Resim
                    {
                        Id = idSayaci++,
                        Ad = Path.GetFileNameWithoutExtension(dosyaAdi), // Dosya adý (uzantýsýz)
                        DosyaYolu = "/img/" + dosyaAdi
                    });
                }
            }

            return View(resimListesi);
        }
    }
}