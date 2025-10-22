// Ders 06 Bilgisi: Indexer (Dizinleyici) tanımı.
// Ders 06 Bilgisi: Dictionary<TKey, TValue> koleksiyon kullanımı.
// Odev.pdf Bilgisi: Çizelge sınıfı, tarihe göre iş emirlerini listeleyen bir dizinleyici (Indexer) içermelidir. Schedule[DateOnly gün] -> List<IsEmri>

using System;
using System.Collections.Generic;
using UstaPlatform.Domain.Models; // IsEmri sınıfına erişmek için gerekli

namespace UstaPlatform.Domain.Schedules
{
    // Ustaların iş emri takvimi.
    // Tarihe göre iş emirlerini listeleyen Indexer içerir.
    public class Schedule
    {
        // Ders 06 Bilgisi: private olarak tanımlanmış internal member (üye).
        // Ders 06 Bilgisi: Dictionary<TKey, TValue> - Anahtar-değer çiftleriyle çalışan koleksiyon.
        // Anahtar: DateOnly (Tarih), Değer: List<IsEmri> (O tarihteki iş emirleri listesi)
        private readonly Dictionary<DateOnly, List<IsEmri>> _schedule = new Dictionary<DateOnly, List<IsEmri>>();

        // Ders 06 Bilgisi: Indexer - Belirli bir indekse göre eleman erişimi sağlar.
        // Odev.pdf Bilgisi: Schedule[DateOnly gun] yapısı için Indexer.
        // Bu indexer, belirtilen tarihe ait iş emirlerini döndürür.
        // Eğer o tarihe ait bir liste yoksa, yeni bir liste oluşturur ve döner.
        public List<IsEmri> this[DateOnly date]
        {
            get
            {
                // Belirtilen tarihte daha önce iş emri kaydı yapılmadıysa,
                // yeni bir liste oluşturup sözlüğe ekler ve bu listeyi döner.
                if (!_schedule.ContainsKey(date))
                {
                    _schedule[date] = new List<IsEmri>();
                }
                return _schedule[date];
            }
            // Set accessor'ı eklemedik, çünkü dışarıdan tüm listeyi doğrudan atamak istemiyoruz.
            // Yalnızca get ile o güne ait listeye erişip, Add gibi metotlarla ekleme yapabiliriz.
        }

        // Belirli bir tarihe yeni bir iş emri eklemek için yardımcı bir metot.
        // Ders 06 Bilgisi: public metot - sınıfın dışından erişilebilir.
        public void AddWorkOrder(DateOnly date, IsEmri workOrder)
        {
            // Indexer'ı kullanarak o tarihe ait listeye erişip, iş emrini ekleriz.
            // Indexer, tarih yoksa otomatik olarak yeni liste oluşturur.
            this[date].Add(workOrder);
        }

        // Belirli bir tarihte iş emri olup olmadığını kontrol etmek için yardımcı bir metot.
        // Ders 06 Bilgisi: public metot
        public bool HasWorkOrdersOn(DateOnly date)
        {
            return _schedule.ContainsKey(date) && _schedule[date].Count > 0;
        }

        // Schedule içindeki tüm tarihleri almak için bir metot (opsiyonel, kullanım kolaylığı için).
        // Ders 06 Bilgisi: public metot
        public List<DateOnly> GetAllScheduledDates()
        {
            return new List<DateOnly>(_schedule.Keys);
        }
    }
}