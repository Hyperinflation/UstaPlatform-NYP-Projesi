// Ders 06 Bilgisi: Class tanımı.
// Ders 06 Bilgisi: init-only property
// Ders 06 Bilgisi: Object Initializers
using System;

namespace UstaPlatform.Domain.Models
{
    // IsEmri sınıfı, onaylanmış ve ustaya atanmış işi temsil eder.
    public class IsEmri
    {
        // init-only property: ID nesne oluşturulduktan sonra değiştirilemez.
        public int Id { get; init; }

        // init-only property: TalepId nesne oluşturulduktan sonra değiştirilemez.
        public int TalepId { get; init; }

        // init-only property: VatandasId nesne oluşturulduktan sonra değiştirilemez.
        public int VatandasId { get; init; } // Yeni eklendi

        // init-only property: UstaId nesne oluşturulduktan sonra değiştirilemez.
        public int UstaId { get; init; }

        // init-only property: Fiyat nesne oluşturulduktan sonra değiştirilemez.
        public decimal Fiyat { get; init; } = 0.0m;

        // init-only property: PlanlananTarih nesne oluşturulduktan sonra değiştirilemez.
        public DateOnly PlanlananTarih { get; init; }

        // init-only property: AtanmaZamani nesne oluşturulduktan sonra değiştirilemez.
        public DateTime AtanmaZamani { get; init; } = DateTime.Now;

        // init-only property: KayitZamani nesne oluşturulduktan sonra değiştirilemez.
        public DateTime KayitZamani { get; init; } = DateTime.Now;

        // Ders 06 Bilgisi: Constructor (Yapıcı Metot)
        // init-only property'ler nedeniyle Object Initializers ile değer atama önerilir.
        // Örnek kullanım:
        // var isEmri = new IsEmri { Id = 1, TalepId = 1, VatandasId = 1, UstaId = 1, Fiyat = 500.0m, PlanlananTarih = DateOnly.FromDateTime(DateTime.Now.AddDays(1)) };
    }
}