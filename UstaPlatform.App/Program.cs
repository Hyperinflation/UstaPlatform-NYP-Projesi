using System;
using System.Collections.Generic;
using System.Linq;
using UstaPlatform.Domain.Models;
using UstaPlatform.Domain.Schedules;
using UstaPlatform.Domain.PricingEngines;
using UstaPlatform.Domain.Services;
using UstaPlatform.Domain.PricingRules; // IPricingRule ve HaftasonuEkUcretiKurali için
using UstaPlatform.Domain.Helpers; // MoneyFormatter gibi yardımcılar için
using UstaPlatform.Domain.Routes; // Route sınıfı için

namespace UstaPlatform.App
{
    class Program
    {
        // Uygulama başlatma klasörü (örnek eklenti DLL'leri için)
        // Not: Gerçek bir senaryoda bu klasör uygulamanın dışına konur ve DLL'ler oraya bırakılır.
        // Burada test amaçlı olarak, derleme çıktısı klasöründe (bin/Debug/net8.0 gibi) bir "Plugins" klasörü oluşturup,
        // oraya yeni DLL'leri koyarsanız, uygulama başladığında onları okur.
        private const string PLUGIN_DIR = "./Plugins";

        static void Main(string[] args)
        {
            Console.WriteLine("=== UstaPlatform - Arcadia Uzmanlık Platformu Demo ===\n");

            // 1. Fiyatlandırma Motorunu Başlat (Eklenti klasörünü belirtiyoruz)
            // Bu, Plug-in mimarisinin gösterildiği yerdir.
            // Ders 06 Bilgisi: DIP - PricingEngine, somut kurallara değil, IPricingRule arayüzüne bağlıdır.
            var pricingEngine = new PricingEngine(PLUGIN_DIR); // Plugin klasöründen DLL'leri yükler

            // 2. Çizelgeyi Başlat
            var schedule = new Schedule();

            // 3. Ana Servisi Başlat
            // Ders 06 Bilgisi: Constructor - Bağımlılıkları enjekte eder (DIP).
            var platformService = new UstaPlatformService(pricingEngine, schedule);

            // --- Gerçekçi Test Verileri Oluştur ---
            Console.WriteLine("--- Test Verileri Oluşturuluyor ---");

            // Vatandaşlar
            var vatandaslar = new List<Vatandas>
            {
                new Vatandas { Id = 201, Ad = "Mehmet Yılmaz", Adres = "Cankaya, Ankara" },
                new Vatandas { Id = 202, Ad = "Ayşe Demir", Adres = "Kızılay, Ankara" }
            };

            // Ustalar
            var ustalar = new List<Usta>
            {
                new Usta { Id = 1, Ad = "Ahmet Tesisatçı", UzmanlikAlani = "Tesisat", Yetenek = "Sıcak Su Sistemi", Puan = 4.5, Yogunluk = 2 },
                new Usta { Id = 2, Ad = "Mehmet Elektrikçi", UzmanlikAlani = "Elektrik", Yetenek = "Anahtar Arızası", Puan = 4.2, Yogunluk = 1 },
                new Usta { Id = 3, Ad = "Ayşe Tesisatçı", UzmanlikAlani = "Tesisat", Yetenek = "Batarya Değişimi", Puan = 4.7, Yogunluk = 3 }
            };

            // Talepler (konum bilgisi eklenmiş)
            var talepler = new List<Talep>
            {
                new Talep
                {
                    Id = 101,
                    VatandasId = 201, // Mehmet Yılmaz'dan
                    IsTanimi = "Tesisat",
                    Aciklama = "Mutfakta sıcak su sızıntısı var.",
                    Konum = (10, 15), // Cankaya civarı
                    TanimZamani = DateTime.Now.AddDays(1), // Yarınki tarih (hafta içi)
                    Oncelik = 3
                },
                new Talep
                {
                    Id = 102,
                    VatandasId = 202, // Ayşe Demir'den
                    IsTanimi = "Elektrik",
                    Aciklama = "Oda ışığı çalışmıyor.",
                    Konum = (20, 25), // Kızılay civarı
                    TanimZamani = DateTime.Now.AddDays(1), // Aynı gün
                    Oncelik = 2
                }
            };

            Console.WriteLine($"Vatandaşlar:");
            foreach (var v in vatandaslar)
            {
                Console.WriteLine($"  - ID: {v.Id}, Ad: {v.Ad}, Adres: {v.Adres}");
            }
            Console.WriteLine($"Ustalar:");
            foreach (var u in ustalar)
            {
                Console.WriteLine($"  - ID: {u.Id}, Ad: {u.Ad}, Uzmanlık: {u.UzmanlikAlani}, Yoğunluk: {u.Yogunluk}");
            }
            Console.WriteLine($"Talepler:");
            foreach (var t in talepler)
            {
                var musteri = vatandaslar.FirstOrDefault(v => v.Id == t.VatandasId);
                Console.WriteLine($"  - ID: {t.Id}, Vatandaş: {musteri?.Ad ?? "Bilinmiyor"}, Tanım: {t.IsTanimi}, Açıklama: {t.Aciklama}, Konum: ({t.Konum.X}, {t.Konum.Y})");
            }
            Console.WriteLine($"Yüklenen Fiyat Kuralları: {string.Join(", ", pricingEngine.GetLoadedRuleNames())}");
            Console.WriteLine("---\n");

            // --- İş Akışını Çalıştır (Talep 101 için) ---
            Console.WriteLine("--- İş Akışı Başlatılıyor (Mehmet Yılmaz - Sıcak Su Sızıntısı - Talep 101) ---");
            var musteri1 = vatandaslar.First(v => v.Id == talepler[0].VatandasId);
            var olusturulanIsEmri = platformService.ProcessRequestAndAssignMaster(talepler[0], ustalar);

            if (olusturulanIsEmri != null)
            {
                var atanmisUsta = ustalar.First(u => u.Id == olusturulanIsEmri.UstaId);
                Console.WriteLine($"\nİŞ EMRİ OLUŞTURULDU ve ÇİZELGEYE EKLENDİ!");
                Console.WriteLine($"  - Talep: {talepler[0].Aciklama} (Talep ID: {talepler[0].Id})");
                Console.WriteLine($"  - Vatandaş: {musteri1.Ad} (ID: {musteri1.Id})");
                Console.WriteLine($"  - Atanan Usta: {atanmisUsta.Ad} (ID: {atanmisUsta.Id})");
                Console.WriteLine($"  - Hesaplanan Fiyat: {MoneyFormatter.Format(olusturulanIsEmri.Fiyat)}");
                Console.WriteLine($"  - Planlanan Tarih: {olusturulanIsEmri.PlanlananTarih}");
                Console.WriteLine($"  - İş Emri ID: {olusturulanIsEmri.Id}");
            }
            else
            {
                Console.WriteLine("\nİŞ EMRİ OLUŞTURULAMADI. Uygun usta bulunamadı.");
            }
            Console.WriteLine("---\n");

            // --- İş Akışını Çalıştır (Talep 102 için) ---
            Console.WriteLine("--- İş Akışı Başlatılıyor (Ayşe Demir - Işık Arızası - Talep 102) ---");
            var musteri2 = vatandaslar.First(v => v.Id == talepler[1].VatandasId);
            var olusturulanIsEmri2 = platformService.ProcessRequestAndAssignMaster(talepler[1], ustalar);

            if (olusturulanIsEmri2 != null)
            {
                var atanmisUsta2 = ustalar.First(u => u.Id == olusturulanIsEmri2.UstaId);
                Console.WriteLine($"\nİKİNCİ İŞ EMRİ OLUŞTURULDU ve ÇİZELGEYE EKLENDİ!");
                Console.WriteLine($"  - Talep: {talepler[1].Aciklama} (Talep ID: {talepler[1].Id})");
                Console.WriteLine($"  - Vatandaş: {musteri2.Ad} (ID: {musteri2.Id})");
                Console.WriteLine($"  - Atanan Usta: {atanmisUsta2.Ad} (ID: {atanmisUsta2.Id})");
                Console.WriteLine($"  - Hesaplanan Fiyat: {MoneyFormatter.Format(olusturulanIsEmri2.Fiyat)}");
                Console.WriteLine($"  - Planlanan Tarih: {olusturulanIsEmri2.PlanlananTarih}");
                Console.WriteLine($"  - İş Emri ID: {olusturulanIsEmri2.Id}");
            }
            else
            {
                Console.WriteLine("\nİKİNCİ İŞ EMRİ OLUŞTURULAMADI. Uygun usta bulunamadı.");
            }
            Console.WriteLine("---\n");

            // --- Çizelgeyi Göster (Yarınki tarih için) ---
            Console.WriteLine($"--- {olusturulanIsEmri?.PlanlananTarih ?? DateOnly.FromDateTime(DateTime.Now.AddDays(1))} Tarihi İçin Güncellenmiş Çizelge ---");
            var planlananTarih = olusturulanIsEmri?.PlanlananTarih ?? DateOnly.FromDateTime(DateTime.Now.AddDays(1));
            var isEmirleri = platformService.GetSchedule()[planlananTarih];
            if (isEmirleri.Count > 0)
            {
                foreach (var emir in isEmirleri)
                {
                    var musteri = vatandaslar.FirstOrDefault(v => v.Id == emir.VatandasId);
                    var usta = ustalar.FirstOrDefault(u => u.Id == emir.UstaId);
                    Console.WriteLine($"  - İş Emri ID: {emir.Id}, Vatandaş: {musteri?.Ad ?? "Bilinmiyor"}, Usta: {usta?.Ad ?? "Bilinmiyor"}, Fiyat: {MoneyFormatter.Format(emir.Fiyat)}");
                }
            }
            else
            {
                Console.WriteLine("  (Bu tarihte planlanmış iş emri yok.)");
            }
            Console.WriteLine("---\n");

            // --- Rota Hesapla (Yarınki tarih için) ---
            Console.WriteLine("--- Rota Hesaplama Başlatılıyor (Yarınki Tarih İçin) ---");
            if (isEmirleri.Count > 0)
            {
                var (hesaplananRota, toplamMesafe) = platformService.CalculateAndSetRouteForDate(planlananTarih, talepler);
                Console.WriteLine($"Hesaplanan Rota Uzunluğu: {hesaplananRota.Length}");
                Console.WriteLine($"Hesaplanan Toplam Mesafe: {toplamMesafe} birim.");
                Console.WriteLine("Usta Rota Sırası:");
                int sira = 1;
                foreach (var point in hesaplananRota)
                {
                    // Talep konumuna göre ilgili talep ve müşteriyi bul
                    var ilgiliTalep = talepler.FirstOrDefault(t => t.Konum.X == point.X && t.Konum.Y == point.Y);
                    var ilgiliMusteri = vatandaslar.FirstOrDefault(v => v.Id == ilgiliTalep?.VatandasId);
                    Console.WriteLine($"  - {sira}. Durak: ({point.X}, {point.Y}) - Müşteri: {ilgiliMusteri?.Ad ?? "Bilinmiyor"}");
                    sira++;
                }
            }
            else
            {
                Console.WriteLine("Bu tarihte iş emri olmadığı için rota hesaplanamadı.");
            }
            Console.WriteLine("---\n");

            Console.WriteLine("=== Demo Tamamlandı ===");
            Console.WriteLine("\nUygulama tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}