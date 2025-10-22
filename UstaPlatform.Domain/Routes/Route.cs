// Ders 06 Bilgisi: Inheritance (Kalıtım) - Bu sınıf IEnumerable<T> arayüzünden "kalıtım" alır (implement eder).
// Ders 06 Bilgisi: IEnumerable<T> - Bir sınıfın foreach döngüsüyle gezilebilmesini sağlar.
// Ders 06 Bilgisi: Collection Initializers - Bu sınıfın Add metoduna sahip olması, koleksiyon başlatıcılar ({ }) ile nesne oluşturmayı sağlar.
// Odev.pdf Bilgisi: Rota sınıfı, bir uzmanın günlük ziyaret edeceği adreslerin sırasını tutar ve IEnumerable<(int X, int Y)> arayüzünü uygular.
using System;
using System.Collections;
using System.Collections.Generic;

namespace UstaPlatform.Domain.Routes
{
    // Rota sınıfı, bir uzmanın günlük ziyaret edeceği adreslerin koordinatlarını sıralı olarak tutar.
    // IEnumerable<(int X, int Y)> arayüzünü uygular, bu da foreach ile gezilebilmesini sağlar.
    // Collection Initializers'ı desteklemek için Add metodu eklenir.
    public class Route : IEnumerable<(int X, int Y)> // Inheritance (Kalıtım) ve Interface Implementation örneği
    {
        // Rota üzerindeki adreslerin koordinatlarını tutan özel bir liste.
        // Ders 06 Bilgisi: Private olarak tanımlanmış internal member (üye).
        private readonly List<(int X, int Y)> _coordinates = new List<(int X, int Y)>();

        // Ders 06 Bilgisi: Collection Initializers ile nesne oluştururken değer eklemek için gerekli olan Add metodu.
        // Odev.pdf Bilgisi: Koleksiyon başlatıcıları desteklemek için public Add metodu.
        public void Add(int x, int y)
        {
            _coordinates.Add((x, y));
        }

        // IEnumerable<T> arayüzünü uygulamak için gerekli olan GetEnumerator metodu.
        // Ders 06 Bilgisi: Interface Implementation - IEnumerable<T> arayüzünden gelen metot.
        public IEnumerator<(int X, int Y)> GetEnumerator()
        {
            // Ders 06 Bilgisi: yield return ifadesi, koleksiyonun elemanlarını adım adım döndürür.
            // Bu, IEnumerable'in temel mekanizmasıdır.
            foreach (var coordinate in _coordinates)
            {
                yield return coordinate;
            }
        }

        // IEnumerable arayüzünü uygulamak için gerekli olan GetEnumerator metodu (non-generic).
        // Ders 06 Bilgisi: Interface Implementation - IEnumerable arayüzünden gelen metot.
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // Rota uzunluğunu almak için bir özellik.
        public int Length => _coordinates.Count;

        // Rota boş mu kontrolü.
        public bool IsEmpty => _coordinates.Count == 0;

        // Rota sonuna yeni bir koordinat eklemek için metot.
        public void AddCoordinate(int x, int y)
        {
            Add(x, y); // Yukarıda tanımlanan Add metodunu kullanır.
        }

        // Belirli bir indeksteki koordinatı almak için indexer (dizinleyici).
        // Ders 06 Bilgisi: Indexer - Belirli bir indekse göre eleman erişimi sağlar.
        // Odev.pdf Bilgisi: Indexer doğrudan istenmiyor ama ekstra fonksiyonellik olarak eklenebilir.
        public (int X, int Y) this[int index]
        {
            get
            {
                if (index < 0 || index >= _coordinates.Count)
                {
                    throw new IndexOutOfRangeException("Index rotanın sınırları dışında.");
                }
                return _coordinates[index];
            }
        }
    }
}