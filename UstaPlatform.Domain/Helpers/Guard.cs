// Ders 06 Bilgisi: Static Class - Sadece statik üyeler içeren yardımcı sınıflar için kullanılır.
// Bu sınıf örneklenemez (new Guard(); gibi).
// Ders 06 Bilgisi: Static Method - Sınıf örneği oluşturulmadan doğrudan sınıf adı üzerinden çağrılabilir.
// Odev.pdf Bilgisi: Guard - Doğrulama işlemleri için kullanılan statik yardımcı sınıf.
using System;

namespace UstaPlatform.Domain.Helpers
{
    // Doğrulama işlemleri için kullanılan statik yardımcı sınıf.
    // Ders 06 Bilgisi: Static Class - Örneklenemez, sadece statik metotlar içerir.
    public static class Guard
    {
        // Belirtilen nesne null ise ArgumentNullException fırlatır.
        // Ders 06 Bilgisi: Static Method
        public static void AgainstNull(object? value, string parameterName)
        {
            if (value == null)
            {
                throw new ArgumentNullException(parameterName);
            }
        }

        // Belirtilen dize null veya boş ise ArgumentException fırlatır.
        // Ders 06 Bilgisi: Static Method
        public static void AgainstNullOrEmpty(string? value, string parameterName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException($"'{parameterName}' cannot be null or empty.", parameterName);
            }
        }

        // Belirtilen değer belirtilen aralığın dışında ise ArgumentOutOfRangeException fırlatır.
        // Ders 06 Bilgisi: Static Method
        public static void AgainstOutOfRange(int value, int min, int max, string parameterName)
        {
            if (value < min || value > max)
            {
                throw new ArgumentOutOfRangeException(parameterName, $"Value '{value}' is out of range [{min}, {max}].");
            }
        }

        // Belirtilen değer belirtilen aralığın dışında ise ArgumentOutOfRangeException fırlatır. (Decimal versiyon)
        // Ders 06 Bilgisi: Static Method
        public static void AgainstOutOfRange(decimal value, decimal min, decimal max, string parameterName)
        {
            if (value < min || value > max)
            {
                throw new ArgumentOutOfRangeException(parameterName, $"Value '{value}' is out of range [{min}, {max}].");
            }
        }
    }
}