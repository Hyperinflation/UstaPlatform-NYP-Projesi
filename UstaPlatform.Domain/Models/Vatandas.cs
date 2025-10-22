// Ders 06 Bilgisi: Class tanımı.
// Ders 06 Bilgisi: init-only property
// Ders 06 Bilgisi: Object Initializers
using System;

namespace UstaPlatform.Domain.Models
{
    // Vatandas sınıfı, hizmet talep eden kişiyi temsil eder.
    public class Vatandas
    {
        // init-only property: ID nesne oluşturulduktan sonra değiştirilemez.
        public int Id { get; init; }

        // init-only property: Ad nesne oluşturulduktan sonra değiştirilemez.
        public string Ad { get; init; } = string.Empty;

        // init-only property: Adres nesne oluşturulduktan sonra değiştirilemez.
        public string Adres { get; init; } = string.Empty;

        // init-only property: KayitZamani nesne oluşturulduktan sonra değiştirilemez.
        public DateTime KayitZamani { get; init; } = DateTime.Now;

        // Ders 06 Bilgisi: Constructor (Yapıcı Metot)
        // init-only property'ler nedeniyle Object Initializers ile değer atama önerilir.
        // Örnek kullanım:
        // var vatandas = new Vatandas { Id = 1, Ad = "Mehmet Yılmaz", Adres = "Cankaya, Ankara" };
    }
}