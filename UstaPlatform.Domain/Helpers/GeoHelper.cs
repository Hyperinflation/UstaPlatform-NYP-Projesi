// Ders 06 Bilgisi: Static Class - Sadece statik üyeler içeren yardımcı sınıflar için kullanılır.
// Odev.pdf Bilgisi: GeoHelper - Konumla ilgili hesaplamalar (örneğin mesafe) için kullanılan statik yardımcı sınıf.
using System;

namespace UstaPlatform.Domain.Helpers
{
    // Konumla ilgili hesaplamalar (örneğin mesafe) için kullanılan statik yardımcı sınıf.
    // Ders 06 Bilgisi: Static Class
    public static class GeoHelper
    {
        // İki koordinat (X, Y) arasındaki Manhattan mesafesini hesaplar.
        // Ders 06 Bilgisi: Static Method
        public static int CalculateManhattanDistance(int x1, int y1, int x2, int y2)
        {
            return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
        }

        // İki koordinat (X, Y) arasındaki Öklid (Euclidean) mesafesini hesaplar.
        // Ders 06 Bilgisi: Static Method
        public static double CalculateEuclideanDistance(int x1, int y1, int x2, int y2)
        {
            var deltaX = x1 - x2;
            var deltaY = y1 - y2;
            return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
        }

        // Koordinatların geçerli bir aralıkta olup olmadığını kontrol eder.
        // Ders 06 Bilgisi: Static Method
        public static bool IsValidCoordinate(int x, int y, int minX = 0, int minY = 0, int maxX = 100, int maxY = 100)
        {
            return x >= minX && x <= maxX && y >= minY && y <= maxY;
        }
    }
}