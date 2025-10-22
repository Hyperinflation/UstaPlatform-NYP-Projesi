// Ders 06 Bilgisi: Encapsulation (Kapsülleme) - Sınıfın içindeki verileri ve işlemleri kontrol altına alır.
// Ders 06 Bilgisi: Constructor - Sınıf örneği oluşturulurken bağımlılıkları enjekte eder (Dependency Injection prensibine benzer).
// Ders 06 Bilgisi: Object Initializers - Domain nesneleriyle çalışırken kullanılır.
// Ders 06 Bilgisi: Polymorphism - PricingEngine ile.
// Ders 06 Bilgisi: Inheritance (Potansiyel olarak temel sınıflardan kalıtım alabilir).
// Odev.pdf Bilgisi: Temel İş Akışı - Vatandaş Talep açar -> Usta eşleştirilir -> IsEmri oluşturulur -> Fiyat hesaplanır -> Çizelgeye yerleştirilir.
// Odev.pdf Bilgisi: SRP - Bu sınıf, iş akışını koordine eder, her bir adım için ayrı sınıflar olabilir ama koordinasyon burada yapılır.
// Odev.pdf Bilgisi: OCP - PricingEngine sayesinde yeni kurallar eklenebilir, bu sınıfın kodu değişmeden.
// Odev.pdf Bilgisi: DIP - PricingEngine ile.

using System;
using System.Collections.Generic;
using System.Linq;
using UstaPlatform.Domain.Models;
using UstaPlatform.Domain.Schedules;
using UstaPlatform.Domain.PricingEngines; // PricingEngine için gerekli
using UstaPlatform.Domain.Helpers; // Guard gibi yardımcılar için
// Ders 06 Bilgisi: using direktifi - UstaPlatform.Domain.Routes ad alanını kullanmak için eklendi.
using UstaPlatform.Domain.Routes; // Route sınıfı için

namespace UstaPlatform.Domain.Services
{
    // UstaPlatform'un temel iş akışlarını koordine eden servis sınıfı.
    // Ders 06 Bilgisi: Encapsulation - İş akışı adımları bu sınıf içinde yönetilir.
    public class UstaPlatformService
    {
        // Ders 06 Bilgisi: private olarak tanımlanmış internal member (üye).
        // Ders 06 Bilgisi: readonly - Bu alanlar sadece constructor'da atanabilir.
        // Ders 06 Bilgisi: Dependency Injection (benzeri) - Constructor ile bağımlılıklar enjekte edilir.
        private readonly PricingEngine _pricingEngine;
        private readonly Schedule _schedule;

        // Ders 06 Bilgisi: Constructor - Sınıf örneği oluşturulurken gerekli bağımlılıkları alır.
        // Bu, DIP'ye de uygundur: Sınıf somut PricingEngine'e değil, bir örneğine bağlıdır.
        public UstaPlatformService(PricingEngine pricingEngine, Schedule schedule)
        {
            // Ders 06 Bilgisi: Guard - Doğrulama için kullanılan statik yardımcı sınıf.
            Guard.AgainstNull(pricingEngine, nameof(pricingEngine));
            Guard.AgainstNull(schedule, nameof(schedule));

            _pricingEngine = pricingEngine;
            _schedule = schedule;
        }

        // Temel iş akışını başlatan metot.
        // Vatandaş talep açar, usta eşleştirilir, iş emri oluşturulur, fiyat hesaplanır, çizelgeye yerleştirilir.
        // Ders 06 Bilgisi: Encapsulation - Bu metot, iş akışının adımlarını bir araya getirir.
        public IsEmri? ProcessRequestAndAssignMaster(Talep talep, List<Usta> availableMasters)
        {
            // 1. Usta Eşleştirme: Basit bir kural - En az yoğunluğa sahip ve talep edilen uzmanlık alanını karşılayan ustayı seç.
            // Ders 06 Bilgisi: Object Initializers - Usta listesiyle çalışırken kullanılır.
            // Ders 06 Bilgisi: LINQ - Where, OrderBy, FirstOrDefault metodları.
            var assignedMaster = availableMasters
                .Where(m => m.UzmanlikAlani.Contains(talep.IsTanimi) || talep.Aciklama.Contains(m.Yetenek)) // Basit eşleştirme
                .OrderBy(m => m.Yogunluk) // En az yoğun olandan başla
                .FirstOrDefault();

            if (assignedMaster == null)
            {
                Console.WriteLine($"Uyarı: Talep ({talep.Id}) için uygun usta bulunamadı.");
                return null; // Usta bulunamazsa iş emri oluşturulamaz.
            }

            Console.WriteLine($"Bulunan Usta: {assignedMaster.Ad} (ID: {assignedMaster.Id}, Yoğunluk: {assignedMaster.Yogunluk})");

            // 2. Fiyat Hesaplama: PricingEngine kullanarak temel fiyata kuralları uygula.
            // Ders 06 Bilgisi: Polymorphism - _pricingEngine, farklı kuralları aynı arayüz üzerinden çalıştırır.
            decimal basePrice = 100.0m; // Örnek temel fiyat
            var calculatedPrice = _pricingEngine.CalculateTotalPrice(basePrice, talep.TanimZamani);
            Console.WriteLine($"Hesaplanan Fiyat: {MoneyFormatter.Format(calculatedPrice)}");

            // 3. İş Emri Oluşturma: Object Initializers kullanarak yeni bir IsEmri oluştur.
            // Ders 06 Bilgisi: Object Initializers
            var newWorkOrder = new IsEmri
            {
                Id = GenerateId(), // Basit bir ID üretici (gerçek sistemde daha gelişmiş olur)
                TalepId = talep.Id,
                VatandasId = talep.VatandasId, // <--- YENİ EKLENDİ
                UstaId = assignedMaster.Id,
                Fiyat = calculatedPrice,
                PlanlananTarih = DateOnly.FromDateTime(talep.TanimZamani.AddDays(1)) // Basit planlama: ertesi gün
            };

            Console.WriteLine($"Yeni İş Emri Oluşturuldu: ID {newWorkOrder.Id}, Vatandaş ID {newWorkOrder.VatandasId}, Usta ID {newWorkOrder.UstaId}, Fiyat: {MoneyFormatter.Format(newWorkOrder.Fiyat)}, Tarih: {newWorkOrder.PlanlananTarih}");

            // 4. Çizelgeye Yerleştirme: Schedule sınıfının indexer'ını kullanarak belirtilen tarihe iş emrini ekle.
            // Ders 06 Bilgisi: Indexer - Schedule[DateOnly] yapısı
            _schedule[newWorkOrder.PlanlananTarih].Add(newWorkOrder);

            Console.WriteLine($"İş Emri, {newWorkOrder.PlanlananTarih} tarihine çizelgeye eklendi.");

            // Eşleştirilen ustanın yoğunluğunu artır (opsiyonel, sadece gösterim amaçlı).
            // Bu, orijinal Usta nesnesini doğrudan değiştirmez (init-only property'ler nedeniyle).
            // Gerçek sistemde bu veri bir "Repository" veya "Context" üzerinden güncellenir.
            Console.WriteLine($"Usta {assignedMaster.Ad} (ID: {assignedMaster.Id}) yoğunluğu artırıldı. (Simülasyon amaçlı, gerçek nesne değiştirilmez.)");

            return newWorkOrder;
        }

        // Basit bir ID üretici metot (gerçek sistemde GUID veya veritabanı ID'si kullanılır).
        // Ders 06 Bilgisi: private metot
        private static int GenerateId()
        {
            // Bu örnek basitlik için statik bir sayaç gibi davranabilir.
            // Daha iyi bir yol: System.Threading.Interlocked.Increment(ref _idCounter) veya GUID.
            return new Random().Next(1000, 9999);
        }

        // Mevcut çizelgeyi almak için yardımcı bir metot (opsiyonel, debug için).
        public Schedule GetSchedule()
        {
            return _schedule;
        }

        // Ders 06 Bilgisi: public metot - sınıfın dışından erişilebilir.
        // Ders 06 Bilgisi: Encapsulation - Rota hesaplama işini bu sınıf içinde yönetir.
        // Ders 06 Bilgisi: Object Initializers - Talep nesnesiyle çalışırken kullanılır.
        // Ders 06 Bilgisi: Indexer - Schedule[DateOnly] yapısı
        // Odev.pdf Bilgisi: Rota - Ustaların günlük ziyaret edeceği adreslerin sırası.
        // Odev.pdf Bilgisi: GeoHelper - Konumla ilgili hesaplamalar için kullanılır.
        // Bu metot, belirtilen tarih için çizelgedeki iş emirlerine göre basit bir rota oluşturur ve toplam mesafeyi hesaplar.
        // Basit bir algoritma: Talep konumlarına göre sırayla git. (Gerçek rota optimizasyonu daha karmaşıktır.)
        public (Route route, int totalDistance) CalculateAndSetRouteForDate(DateOnly targetDate, List<Talep> allRequests)
        {
            var workOrdersForDate = _schedule[targetDate];
            if (workOrdersForDate.Count == 0)
            {
                Console.WriteLine($"Hesaplanacak iş emri bulunmadığı için {targetDate} tarihi için rota oluşturulmadı.");
                return (new Route(), 0); // Boş rota ve 0 mesafe döndür
            }

            var route = new Route();
            int totalDistance = 0;
            // Önceki konumu tutmak için. Başlangıç konumu varsayılan (0,0) olsun.
            (int X, int Y) previousLocation = (0, 0);

            Console.WriteLine($"\n--- {targetDate} Tarihi İçin Rota Hesaplanıyor ---");

            // Basit rota: Taleplerin konumuna göre sırayla git
            foreach (var workOrder in workOrdersForDate)
            {
                // Talep ID'si ile ilgili talebi bul
                var relatedRequest = allRequests.FirstOrDefault(r => r.Id == workOrder.TalepId);
                if (relatedRequest != null)
                {
                    var currentLocation = relatedRequest.Konum;

                    // Mesafe hesapla (önceki konumdan bu konuma)
                    var distance = GeoHelper.CalculateManhattanDistance(previousLocation.X, previousLocation.Y, currentLocation.X, currentLocation.Y);
                    totalDistance += distance;

                    // Rota nesnesine konumu ekle
                    // Ders 06 Bilgisi: Collection Initializers - Add metodu sayesinde.
                    route.Add(currentLocation.X, currentLocation.Y);

                    Console.WriteLine($"  İş Emri {workOrder.Id} (Talep {workOrder.TalepId}) için konum ({currentLocation.X}, {currentLocation.Y}) rotaya eklendi. Önceki konumdan mesafe: {distance}");
                    previousLocation = currentLocation; // Gelecek mesafe hesaplaması için güncelle
                }
                else
                {
                    Console.WriteLine($"  Uyarı: İş Emri {workOrder.Id} ile ilişkili talep (ID: {workOrder.TalepId}) bulunamadı.");
                }
            }

            Console.WriteLine($"Toplam Rota Mesafesi: {totalDistance} birim.");
            Console.WriteLine("---\n");

            return (route, totalDistance);
        }
    }
}