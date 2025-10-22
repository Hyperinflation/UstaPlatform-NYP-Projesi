// Ders 06 Bilgisi: Interface (Arayüz) tanımı.
// Ders 06 Bilgisi: Polymorphism (Çok-biçimlilik) - Arayüzü uygulayan her sınıf, bu arayüzün bir örneği gibi davranabilir.
// Ders 06 Bilgisi: DIP (Dependency Inversion Principle) - Yüksek seviyeli modüller doğrudan düşük seviyeli modüllere bağlı olmamalıdır. Her ikisi de soyutlamalara (arayüzlere) bağlı olmalıdır.
// Odev.pdf Bilgisi: Plug-in Mimarisi - Fiyatlandırma motoru (PricingEngine), somut kural sınıflarına değil, IPricingRule arayüzüne bağımlı olacak.
using System;

namespace UstaPlatform.Domain.PricingRules
{
    // Fiyatlandırma kurallarının uygulaması gereken arayüz.
    // DIP'ye uymak ve Polymorphism sağlamak için kullanılır.
    public interface IPricingRule
    {
        // Belirli bir fiyata bu kuralı uygulayan metot.
        // Bu metot, arayüzü uygulayan her sınıf tarafından farklı şekilde tanımlanabilir.
        // Ders 06 Bilgisi: Interface Polymorphism - Arayüzü uygulayan her sınıf, bu arayüz üzerinden davranabilir.
        decimal Uygula(decimal mevcutFiyat, DateTime tarih);
    }
}