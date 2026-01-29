using System;
using System.Drawing; // Resim işlemleri için gerekli
using System.Drawing.Imaging;

namespace BoyamaKitabi.Models
{
    public class ResimCevirici
    {
        public static void BoyamaSayfasinaDonustur(string girisYolu, string cikisYolu)
        {
            // 1. Resmi yükle
            using (Bitmap orjinalResim = new Bitmap(girisYolu))
            {
                // Yeni boş bir resim oluştur (aynı boyutta)
                using (Bitmap yeniResim = new Bitmap(orjinalResim.Width, orjinalResim.Height))
                {
                    // 2. Her pikseli tek tek gez
                    // (Kenarları bulmak için basit bir mantık kullanacağız)
                    for (int x = 0; x < orjinalResim.Width - 1; x++)
                    {
                        for (int y = 0; y < orjinalResim.Height - 1; y++)
                        {
                            // Şu anki pikselin rengini al
                            Color mevcutRenk = orjinalResim.GetPixel(x, y);
                            // Bir yanındaki pikselin rengini al
                            Color yanRenk = orjinalResim.GetPixel(x + 1, y + 1);

                            // İki renk arasındaki farkı hesapla (Fark büyükse orası kenardır)
                            int fark = Math.Abs(mevcutRenk.R - yanRenk.R) +
                                       Math.Abs(mevcutRenk.G - yanRenk.G) +
                                       Math.Abs(mevcutRenk.B - yanRenk.B);

                            // Eğer fark 30'dan büyükse orayı SİYAH yap (Kenar), değilse BEYAZ yap
                            if (fark > 30)
                            {
                                yeniResim.SetPixel(x, y, Color.Black);
                            }
                            else
                            {
                                yeniResim.SetPixel(x, y, Color.White);
                            }
                        }
                    }

                    // 3. Sonucu kaydet
                    yeniResim.Save(cikisYolu, ImageFormat.Png);
                }
            }
        }
    }
}