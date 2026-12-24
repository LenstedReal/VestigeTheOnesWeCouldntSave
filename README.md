# VESTIGE: The Ones We COULDN'T Save

LenstedReal Studio · Route 17 · PC · Türkçe / English

Kışın bir sevkiyat işi alan Daniel F. Veylor, teslim ettiği yüklerin kendisinden önce kayda geçtiğini fark eder. Coldwater’a geri döndüğünde kahve hâlâ sıcaktır. Kasanın saati 02.17’de durmuştur.

## Durum

0.1.0 geliştirme prototipi. Unity Editor ve Windows oyuncu derlemesi henüz doğrulanmadı. Kontrol edilenler için [doğrulama notlarına](docs/TESTLER.md), üretim araçları ve kullanım koşulları için [kaynaklara](docs/KAYNAKLAR.md) bakın.

## Proje

Unity Hub üzerinden Assets, Packages ve ProjectSettings klasörlerini içeren bu dizini açın. Proje Unity 6000.3.27f1 ve HDRP 17.3.0 hedefliyor. Unity Cloud proje yolu deponun köküdür. İlk içe aktarmadan sonra HDRP ayarlarını, materyalleri ve Console hatalarını kontrol edin. Assets/Scenes/Bootstrap.unity ile başlatın. Başlangıç sahnesi boş görünür. NightShift çalışma anında sahneleri kurar.

## Kontroller

- WASD ile yürü, Shift ile koş, Ctrl ile eğil, fare ile bak, F ile feneri aç. E ile hedefe yakınken etkileş. J ile sevk defterini aç.
- Araçta P park freni, W gaz, S fren, A/D direksiyon, R dururken geri vites, L far, V silecek. Q veya X basılıyken yan ayna, C ile parkta dış kamera. Teslimat çizgisinde durup P ve E kullan.
- F5 güvenli durumda kaydet, F9 yükle. F12 ekran görüntüsünü Application.persistentDataPath altına yazar. Escape duraklatır.
- Karakterler menüsünde A/D ile döndür, yakın planı dene. Vanessa için iki görünüm var.

## Bağımsız kontroller

Proje kökünde .NET 8 ile `dotnet run --project Tests/Shift.csproj` ve Python 3 ile `python3 Tools/audit.py` çalıştırılır. İkinci komut NumPy ister. Blender gerektirmez. Üreticileri tekrar çalıştırmadan önce kaynak ve model değişikliklerini ayrı dalda saklayın.

## Geliştirmeye devam etmek için

[Teknik devir ve görev listesi](docs/CLAUDE-VESTIGE.md) dört döngüyü, üç sonun koşullarını, kayıt biçimini, kadroyu, araçları ve eksik işleri öncelik sırasıyla açıklar. Hikâyenin sonunu içerir.

İlk kontrol için [test kapsamını](docs/TESTLER.md) inceleyin. Sayısal yürüyüş testlerini Unity içindeki fizik ve animasyon kontrollerinden ayrı değerlendirin. Model üretimi ve Blender önizlemeleri için [araçlar ve lisanslar](docs/KAYNAKLAR.md) belgesini kullanın.
