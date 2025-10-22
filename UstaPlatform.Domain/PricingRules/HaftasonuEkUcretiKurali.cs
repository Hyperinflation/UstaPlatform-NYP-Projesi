// Ders 06 Bilgisi: Inheritance (Kalıtım) - Bu sınıf IPricingRule arayüzünden "kalıtım" alır (implement eder).
// Ders 06 Bilgisi: Polymorphism (Çok-biçimlilik) - Bu sınıf, IPricingRule arayüzünün bir örneği gibi davranabilir.
// Odev.pdf Bilgisi: Plug-in Mimarisi - Bu sınıf, PricingEngine tarafından dinamik olarak bulunup kullanılabilir.

using System;

namespace UstaPlatform.Domain.PricingRules
{
    // Hafta sonu ek ücretini hesaplayan fiyatlandırma kuralı.
    public class HaftasonuEkUcretiKurali : IPricingRule // Inheritance (Kalıtım) ve Polymorphism örneği
    {
        // Hafta sonu ek oranı, örneğin %20
        private const decimal EK_ORAN = 0.20m;

        // IPricingRule arayüzünden gelen Uygula metodunu tanımlıyoruz (override edilmez, implement edilir).
        // Ders 06 Bilgisi: Interface Polymorphism - Bu metot, arayüz üzerinden çağrılabilir.
        public decimal Uygula(decimal mevcutFiyat, DateTime tarih)
        {
            // Hafta sonu mu kontrolü
            if (tarih.DayOfWeek == DayOfWeek.Saturday || tarih.DayOfWeek == DayOfWeek.Sunday)
            {
                // Ek ücreti hesapla ve uygula
                return mevcutFiyat + (mevcutFiyat * EK_ORAN);
            }
            // Hafta içi ise fiyat değişmez
            return mevcutFiyat;
        }
    }
}