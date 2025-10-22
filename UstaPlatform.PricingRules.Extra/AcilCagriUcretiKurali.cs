using System;
using UstaPlatform.Domain.PricingRules; // IPricingRule için

namespace UstaPlatform.PricingRules.Extra
{
    // Acil çağrı ek ücretini hesaplayan fiyatlandırma kuralı.
    public class AcilCagriUcretiKurali : IPricingRule // Inheritance (Kalıtım) ve Polymorphism örneği
    {
        private const decimal EK_ORAN = 0.30m; // %30 acil ek ücreti

        public decimal Uygula(decimal mevcutFiyat, DateTime tarih)
        {
            // Bu örnek basitçe her zaman ek ücret uygular.
            // Gerçek senaryoda, talep türü veya zamanına göre kontrol yapılabilir.
            return mevcutFiyat + (mevcutFiyat * EK_ORAN);
        }
    }
}