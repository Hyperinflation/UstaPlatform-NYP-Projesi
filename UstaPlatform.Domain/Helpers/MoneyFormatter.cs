// Ders 06 Bilgisi: Static Class - Sadece statik üyeler içeren yardımcı sınıflar için kullanılır.
// Odev.pdf Bilgisi: MoneyFormatter - Para birimi formatlama işlemleri için kullanılan statik yardımcı sınıf.
using System;

namespace UstaPlatform.Domain.Helpers
{
    // Para birimi formatlama işlemleri için kullanılan statik yardımcı sınıf.
    // Ders 06 Bilgisi: Static Class
    public static class MoneyFormatter
    {
        // Decimal bir değeri para birimine uygun string olarak formatlar.
        // Ders 06 Bilgisi: Static Method
        public static string Format(decimal amount)
        {
            // Basit bir formatlama örneği. Gerçek projelerde CultureInfo gibi detaylar eklenebilir.
            // Örnek: 500.00 -> "500.00 TL"
            return $"{amount:F2} TL";
        }

        // Decimal bir değeri belirtilen para birimine uygun string olarak formatlar.
        // Ders 06 Bilgisi: Static Method (Overloading - Statik Polymorphism örneği)
        public static string Format(decimal amount, string currencyCode)
        {
            // Örnek: 500.00, "USD" -> "500.00 USD"
            return $"{amount:F2} {currencyCode}";
        }
    }
}