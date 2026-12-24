# Prototip kontrol kaydı

## Gerçekleştirilen

- .NET 8 ile 128 karar kombinasyonunda 27.457 doğrulama. Sahte imza, mührün yanlış seçilmesi, erken varış, tekrar tetikleme, delilsiz gönderim, kayıt bozulması, dört tur sınırı, ödeme, kıyafet ve telsiz kararları kontrol edildi.
- 30 yaya hedefi için durağan kutu geometrisi üzerinden yatay yol ve bakış hattı tarandı. Bakım evinde başlangıç noktasına yaklaşan bölme kısaltıldı. Test gerçek PhysX, eğimli şekiller, yürüyen figürler veya olayların sürelerini taklit etmez.
- Yirmi gövde boyunda toplam 72.040 düz zemin adım örneği. Duruş evresinde matematiksel kayma ve taban batması 0 m. En büyük bağlantı uzunluğu hatası 4,44 × 10⁻¹⁶ m. Üç yükseklik farkı için 3.258 ek sentetik örnek. İlk sürümde görülen yaklaşık 6 mm uzama düzeltildi. Düz zeminde Ronan için dokuz Blender karesi üretildi.
- 24 VFH1 modeli, 21 kadro kimliği, 934.835 üçgen. Üçgenler tüm varlıkların toplamıdır. Sahne başına GPU yükü değildir. İndeks aralıkları, malzeme anahtarları, pivotlar, gerekli eklem adları, sonlu sayılar, sekiz Ogg başlığı ve dört yüzey çifti denetlendi.
- 112 TR/EN satırı ve End dahil 39 durum etiketi. Roslyn C# 9 sözdizimi taraması Editor için 18, oyuncu için 16 kaynak dosyasında sıfır sözdizimi hatası verdi. Unity API uyumu bu testin kapsamı dışında.

## Açık kabul testleri

1. Temiz Unity importu, HDRP global ayarları, BuildGuard, eksik shader varyantları ve boş sahnede çalışma anı başlangıcı.
2. Windows x64 oyuncu derlemesi ve Unity Cloud günlüğü. Dil, çözünürlük, yeni kayıt, devam, ses, fare kilidi ve duraklatma.
3. Yürüme, eğim, zemin katmanı, merdiven, NPC teması, her araçtan çıkış ve dorse kapılarının fiziksel açıklığı.
4. Her geçişte bir ana kamera ve bir dinleyici. Aynanın yalnız basılıyken çalışması, sahne değişiminde serbest bırakılması. Kabinde yağış sızması ve ellerin cama girmesi.
5. Üç sonun gerçek oynanışı, bozuk kayıt kurtarma ve aynı fişin kesintiden sonra tekrar tamamlanmaması.
6. Oyunda gövde, saç, göz, takı ve elbise dokularının açılardan kontrolü. Uzaktaki modeller için LOD, bellek, çekirdek ve GPU ölçümleri.

Bu sürümün Unity derlemesi alınmadı. Hatasızlık, mağazaya hazırlık veya hedef donanımda performans iddiası yok.
