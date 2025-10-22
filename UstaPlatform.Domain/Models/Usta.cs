// Ders 06 Bilgisi: Class tanımı. Inheritance (kalıtım) için temel olacak sınıf veya soyut sınıf (abstract) olabilir.
// Ders 06 Bilgisi: init-only property (sadece nesne oluşturulurken atanabilir)
// Ders 06 Bilgisi: Object Initializers ile nesne oluştururken değer atama: new Usta { Id = 1, Ad = "Ahmet" }
using System;

namespace UstaPlatform.Domain.Models
{
    // Usta sınıfı, hizmet veren uzmanı temsil eder.
    public class Usta
    {
        // init-only property: ID nesne oluşturulduktan sonra değiştirilemez.
        // Ders 06 Bilgisi: init-only özelliği (C# 9.0)
        public int Id { get; init; }

        // init-only property: Ad nesne oluşturulduktan sonra değiştirilemez.
        public string Ad { get; init; } = string.Empty;

        // init-only property: UzmanlikAlani nesne oluşturulduktan sonra değiştirilemez.
        public string UzmanlikAlani { get; init; } = string.Empty;

        // init-only property: Yetenek nesne oluşturulduktan sonra değiştirilemez.
        public string Yetenek { get; init; } = string.Empty;

        // init-only property: Puan nesne oluşturulduktan sonra değiştirilemez.
        public double Puan { get; init; } = 0.0;

        // init-only property: Yogunluk nesne oluşturulduktan sonra değiştirilemez.
        public int Yogunluk { get; init; } = 0; // Örnek: 0-10 arası skor

        // init-only property: KayitZamani nesne oluşturulduktan sonra değiştirilemez.
        // Ders 06 Bilgisi: init-only özelliği
        public DateTime KayitZamani { get; init; } = DateTime.Now;

        // Ders 06 Bilgisi: Constructor (Yapıcı Metot) - Sınıf örneği oluşturulduğunda çalışan özel metot.
        // Bu sınıf için varsayılan (parameterless) constructor ve parametreli constructor tanımlanabilir.
        // Ancak init-only property'ler nedeniyle, bu property'ler sadece nesne başlatma sırasında (initialization) atanabilir.
        // Bu nedenle Object Initializers ile değer atama önerilir.
        // Örnek kullanım:
        // var usta = new Usta { Id = 1, Ad = "Ahmet", UzmanlikAlani = "Tesisat", Yetenek = "Sıcak Su Sistemi", Puan = 4.5, Yogunluk = 5 };
    }
}