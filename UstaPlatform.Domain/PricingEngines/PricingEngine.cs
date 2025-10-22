// Ders 06 Bilgisi: Polymorphism - IPricingRule arayüzünü uygulayan her sınıf, bu arayüz üzerinden davranabilir.
// Ders 06 Bilgisi: Inheritance - IPricingRule'dan türeyen sınıflar.
// Ders 06 Bilgisi: Interface - IPricingRule arayüzü.
// Ders 06 Bilgisi: DIP (Dependency Inversion Principle) - PricingEngine, somut kural sınıflarına değil, IPricingRule arayüzüne bağlıdır.
// Odev.pdf Bilgisi: Plug-in Mimarisi - PricingEngine, uygulama başladığında belirtilen klasördeki DLL'leri tarar, IPricingRule uygulayan sınıfları bulur ve çalıştırır.
// Odev.pdf Bilgisi: FiyatlamaMotoru - Belirtilen kuralları sırasıyla uygulayarak toplam fiyatı hesaplar.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UstaPlatform.Domain.PricingRules; // IPricingRule ve kurallar için gerekli
using UstaPlatform.Domain.Helpers; // Guard gibi yardımcılar için (opsiyonel)

namespace UstaPlatform.Domain.PricingEngines
{
    // Fiyatlandırma motoru. Belirtilen kural listesini veya belirtilen klasördeki DLL'lerdeki kuralları kullanarak fiyatı hesaplar.
    // Ders 06 Bilgisi: DIP - Bağımlılığı IPricingRule arayüzüne yönlendirir.
    public class PricingEngine
    {
        // Uygulanacak fiyatlama kuralları listesi.
        // Ders 06 Bilgisi: Polymorphism - Bu listedeki nesneler IPricingRule türünden olabilir, ancak somut sınıfların örneği olabilir.
        private readonly List<IPricingRule> _pricingRules = new List<IPricingRule>();

        // Belirli bir klasördeki DLL'leri tarayıp IPricingRule uygulayan sınıfları otomatik olarak bulur ve listeye ekler.
        // Bu, Plug-in mimarisinin temelidir.
        public PricingEngine(string? pluginsDirectoryPath = null)
        {
            // pluginsDirectoryPath null değilse, o klasördeki DLL'leri tarayalım.
            if (!string.IsNullOrEmpty(pluginsDirectoryPath))
            {
                LoadPluginsFromDirectory(pluginsDirectoryPath);
            }
        }

        // Ders 06 Bilgisi: Constructor - Sınıf örneği oluşturulduğunda çalışan metot.
        // Bu constructor, zaten oluşturulmuş kural listesiyle başlatmak için kullanılabilir.
        public PricingEngine(List<IPricingRule> rules)
        {
            // Ders 06 Bilgisi: Guard - Doğrulama için kullanılan statik yardımcı sınıf.
            // Guard.AgainstNull(rules, nameof(rules)); // Opsiyonel: Gelecek hata ayıklamaları için

            _pricingRules.AddRange(rules);
        }

        // Belirtilen klasördeki DLL'leri tarayıp IPricingRule uygulayan sınıfları bulur ve listeye ekler.
        private void LoadPluginsFromDirectory(string pluginsDirectoryPath)
        {
            // Klasörün varlığını kontrol et
            if (!Directory.Exists(pluginsDirectoryPath))
            {
                // Belki bir uyarı loglayabiliriz, ama hata fırlatmak yerine sadece işlemi geçebiliriz.
                Console.WriteLine($"Uyarı: Eklenti klasörü bulunamadı: {pluginsDirectoryPath}");
                return;
            }

            // Klasördeki tüm .dll dosyalarını al
            var dllFiles = Directory.GetFiles(pluginsDirectoryPath, "*.dll");

            foreach (var dllPath in dllFiles)
            {
                try
                {
                    // Assembly'yi (DLL'yi) yükle
                    // Ders 06 Bilgisi: Reflection - Runtime'da DLL'leri incelemek için kullanılır.
                    var assembly = Assembly.LoadFrom(dllPath);

                    // Assembly'deki tüm türleri al
                    var types = assembly.GetTypes();

                    // Her tür için kontrol et
                    foreach (var type in types)
                    {
                        // Sınıf mı ve public mi?
                        if (type.IsClass && type.IsPublic)
                        {
                            // IPricingRule arayüzünü uyguluyor mu?
                            // Ders 06 Bilgisi: Inheritance / Interface - Bir sınıfın belirli bir arayüzü uygulayıp uygulamadığını kontrol etme.
                            if (typeof(IPricingRule).IsAssignableFrom(type))
                            {
                                // Yeni bir örnek oluştur (örneğin HaftasonuEkUcretiKurali)
                                // Ders 06 Bilgisi: Reflection - Runtime'da nesne örneği oluşturma.
                                if (Activator.CreateInstance(type) is IPricingRule ruleInstance)
                                {
                                    _pricingRules.Add(ruleInstance);
                                    Console.WriteLine($"Eklenti yüklendi: {type.FullName} ({dllPath})");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // DLL yüklenirken hata oluşursa, hatayı logla ve devam et.
                    Console.WriteLine($"DLL yüklenirken hata oluştu: {dllPath}, Hata: {ex.Message}");
                }
            }
        }

        // Belirtilen temel fiyata, yüklü olan tüm kuralları sırasıyla uygular.
        // Ders 06 Bilgisi: Polymorphism - Her kural, kendi Uygula metodunu çalıştırır.
        public decimal CalculateTotalPrice(decimal basePrice, DateTime date)
        {
            decimal totalPrice = basePrice;

            // Kuralları sırayla uygula
            foreach (var rule in _pricingRules)
            {
                // Ders 06 Bilgisi: Polymorphism - rule, aslında HaftasonuEkUcretiKurali, AcilCagriKurali vs. olabilir, ama hepsi IPricingRule gibi davranır.
                totalPrice = rule.Uygula(totalPrice, date);
            }

            return totalPrice;
        }

        // Mevcut kuralları listelemek için yardımcı bir metot (opsiyonel, debug için).
        public List<string> GetLoadedRuleNames()
        {
            return _pricingRules.Select(r => r.GetType().FullName ?? "Unknown Rule").ToList();
        }
    }
}