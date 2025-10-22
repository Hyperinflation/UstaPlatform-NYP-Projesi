// Ders 06 Bilgisi: Class tanımı.
// Ders 06 Bilgisi: init-only property
// Ders 06 Bilgisi: Object Initializers
using System;

namespace UstaPlatform.Domain.Models
{
    // Talep sınıfı, vatandaşın açtığı iş talebini temsil eder.
    public class Talep
    {
        // init-only property: ID nesne oluşturulduktan sonra değiştirilemez.
        public int Id { get; init; }

        // init-only property: VatandasId nesne oluşturulduktan sonra değiştirilemez.
        public int VatandasId { get; init; }

        // init-only property: IsTanimi nesne oluşturulduktan sonra değiştirilemez.
        public string IsTanimi { get; init; } = string.Empty; // Örnek: "Sıcak su sızıntısı"

        // init-only property: Aciklama nesne oluşturulduktan sonra değiştirilemez.
        public string Aciklama { get; init; } = string.Empty;

        // init-only property: TanimZamani nesne oluşturulduktan sonra değiştirilemez.
        public DateTime TanimZamani { get; init; } = DateTime.Now;

        // init-only property: Oncelik nesne oluşturulduktan sonra değiştirilemez.
        public int Oncelik { get; init; } = 1; // Örnek: 1-5 arası skor

        // init-only property: Talep konumu (X, Y koordinatları)
        public (int X, int Y) Konum { get; init; } = (0, 0); // Varsayılan konum

        // init-only property: KayitZamani nesne oluşturulduktan sonra değiştirilemez.
        public DateTime KayitZamani { get; init; } = DateTime.Now;

        // Ders 06 Bilgisi: Constructor (Yapıcı Metot)
        // init-only property'ler nedeniyle Object Initializers ile değer atama önerilir.
        // Örnek kullanım:
        // var talep = new Talep { Id = 1, VatandasId = 1, IsTanimi = "Sıcak su sızıntısı", Aciklama = "Mutfakta sızıntı var", Konum = (10, 20), Oncelik = 3 };
    }
}