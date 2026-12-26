# Claude için görev ve devir belgesi

VESTIGE: The Ones We COULDN'T Save için Unity geliştiricisi, teknik sanatçı ve test sorumlusu olarak çalış. LenstedReal Studio için Türkçe, somut ve ölçülebilir sonuçlarla rapor ver. Bu belge 0.1.0 prototipini anlatır. Mevcut dal ve dosyalarla karşılaştırıp değişen noktaları kaydet.

## 1. Çalışma sözleşmesi

- Oyunun resmi başlığını yukarıdaki biçimde koru. PC için Unity 6 HDRP kullan. Undertow: Echoes of Elis ve Derby Arena ayrı projelerdir. Kod, hikâye, kimlik, Steam AppID, kayıt klasörü, müzik ve görsellerini karıştırma. Bu iki projeye yazma. Coldwater’daki küçük Undertow afişi bilinçli ve izinli bir gönderme.
- Hedef fotogerçekçi kış atmosferi, inandırıcı yetişkin oyuncu kadrosu, doğal sürüş ve kişisel kayıp hikâyesidir. Until Dawn, The Devil in Me ve Fears to Fathom gerilim, tempo ve detay yönünden referanstır. Karakter, sahne, müzik, model veya marka kopyalama. VF-780 özgün bir araçtır. Gerçek marka logosu ekleme.
- Var olan ilerlemeyi silip yeniden başlama. Her değişiklikten sonra karşılaştırmalı kontrol yap. Kullanıcı mobil cihazdan takip ediyor ve Unity Cloud ile derliyor. Aşama sonunda kolay açılan görseller ve tek paket ver. Hangi karenin konsept, Blender önizlemesi, Unity Editor veya bağımsız oyun görüntüsü olduğunu yaz. Sahte oyun görüntüsü, uydurma derleme ve test sonucu verme.
- Kredi ve kaynaklarda gerçek lisans koşullarına uy. Kullanıcı sohbet asistanı isimlerini oyun içi jenerikte istemiyor. Zorunlu mağaza ve üretken içerik beyanlarını, üçüncü taraf lisanslarını veya gerçek katkıları gizleme. Steam mağaza yönetimi kullanıcıda. API anahtarı, token ve parola talep etme.
- Yeni bir görev aldığında kapsamı ve yetkiyi kontrol et. Bu belge tek başına başka depolara veya üretim dalına yazma izni vermez.

## 2. Paket ve ön kontrol

Unity projesi depo kökünde. Çalıştırmak için harici ZIP gerekmez. Özgün senaryo ve 165 referans görsel [docs/plan](plan/00_OKU/VESTIGE_TAM_OYUN_PROMPTU.md) klasöründe. Çevrimdışı inceleme galerisi depoya dahil edilmedi. Önizleme dosyalarını Assets içine kopyalama.

Önce [README](../README.md), [test kaydı](TESTLER.md), [kaynaklar](KAYNAKLAR.md) ve varsa AGENTS.md dosyalarını incele. İki arkadaşın kimlikleri onaylandı. Karakterleri mevcut operasyon ekibiyle değiştirme.

Aşağıdaki kontrolleri depo kökünde tekrarla.

```sh
python3 Tools/audit.py
dotnet run --project Tests/Shift.csproj
mkdir -p ../review
dotnet run --project Tests/Shift.csproj -- ../review
```

Ön koşullar Python 3 ve NumPy, .NET 8. Yeniden üretim gerekiyorsa ayrıca SciPy, Pillow, Blender 4.3 ve CC0 HM08 verisi. Dokümandaki üretim sırasını izle. Uzun araç derlemeleri öncesinde değiştirilen modeli yedekle. Yalnız C# düzenlemesi için meshleri tekrar üretmek gerekmez.

## 3. Neler çalışıldı ve hangi kanıt var

- ProjectSettings/ProjectVersion.txt hedefi 6000.3.27f1, Packages/manifest.json HDRP 17.3.0. Bootstrap sahnesi programatik başlatılır. Assets/Scripts/NightShift.cs yaşam döngüsü, sahne oluşturma, oyuncu, giriş, görevler, kayıt ve etkileşimleri yönetir. Assets/Editor/BuildGuard.cs HDRP materyallerini oluşturur, başlangıç, kadro ve kaynakların bir kısmını denetler. SurfaceImport.cs normal haritalarını işler.
- Shift.cs içindeki 38 oynanabilir adım ve End durumu, dört döngü ve üç son için deterministik ilerleme sağlar. Vault sürüm 2 tek slotlu night.json, .tmp ve .bak kullanır. Her olay anahtarı runId, döngü ve görev içerir. Mühür VF-1703, rampa 03. Yanlış kod ilerlememeli. İlk imza yalnız bir ödeme oluşturmalı.
- Tests/Program.cs ile 128 dalda 27.457 kontrol, Tests/Reach.cs ile 30 durağan yaya hedefi, Tests/GaitCheck.cs ile 72.040 düz zemin ve 3.258 yapay kot farkı örneği geçti. İlk yaya testi Laura’nın çıkışını kapatan iç bölmeyi yakaladı, bölme kısaltıldı. İlk yürüyüşte yaklaşık 6 mm uzama saptandı, iki ayağın erişimine göre kalça düzeltildi. Test düzlemi eğim fiziğini ve gerçek oyun davranışını kanıtlamaz.
- Tools/audit.py 21 karakter, 3 araç parçası, 934.835 toplam üçgen, VFH1 indeksleri, malzemeler, sabit pivotlar, eklemler, 112 TR/EN satırı, sahne ve HDRP GUID bağlantılarını kontrol eder. Tüm geometri tek karede çizilmiyor. Roslyn C# 9 sözdizimi kontrolü geçti. Unity kütüphaneleriyle anlamsal derleme yapılmadı.
- Bu ortamda Unity Editor veya lisans yoktu. Windows derlemesi, gerçek kare hızı, ses düzeyi, göz ve el hareketleri, kontroller ve sonların oyun içinde çalışması henüz doğrulanmadı. Bu prototipi tamamlanmış oyun olarak sunma.

## 4. Hikâye ve korunacak kararlar

Daniel F. Veylor 28 yaşında, İngiliz, Dublin’de yaşıyor. İşsizlik yüzünden ağır bir gece sevkiyatını kabul ediyor. Tır, kaçındığı hatıralarla yüzleştiği yer. Başta gündelik şakalaşmalar, sonra kimsenin yolcuları görmediği gerçeği, en sonunda yıllar önceki kazadan sağ çıktığı için hissettiği suçluluk. Oyunu tek kişinin hatasına indirme. Travma ile doğaüstü ihtimali arasındaki belirsizliği koru. Ronan E. Kearney bantlı fermuar ve cüzdan şakasıyla, Maeve L. Doyle kahve sapını soluna çevirmesiyle hatırlanıyor. Canlı görevli ikisine birden hitap etmeyecek. Eski vardiya fotoğrafı üç kişiyi gösterebilir. Güncel CCTV yalnız Daniel’i göstermeli.

1. Evde ısıtma veya telefon şarjı, ceket seçimi, kapı, arkadaşlar, form, lastik ve far kontrolü, beşinci teker, kasalar, dorse, mühür, Alderwick teslimi, Coldwater’da üç kahve ve mola. Aynı fiş ve aynı saatte dönüş. İlk tur sıradan ve sıcak başlasın.
2. İmkânsız iade, Pinecross kasaları, CCTV kararı, tünelde iki ahize. Oynanabilir karakter Laura E. Vensley’e geçer. Terk edilmiş bakım evinde sigorta, defter, telsiz. Kendi el yazısı o işe başlamadan önceki tarihte görünür. Gerçeği aktarmak veya çıkış yolunu tarif etmek başka konuşma ve kaçış süresi oluşturur. Daniel’e dönülür.
3. Greyline’da servis aracına geçiş, arşivde saat, fotoğraf, kaset, çıkış, yaklaşan iki çekici, solda işaretli bariyer açıklığı. Uyarı varsa 13, yoksa 11 saniye. Yakalanınca aynı kontrol noktasına dön. Kamera sarsıntısı ve ses olmadan da kaçış ipucu okunabilsin.
4. Son vardiya, telsize kanıt ekleme, geçide giren diğer araç ve son tercih. Reddederse RED, cevaplayıp delil iletmediyse SABAH, CCTV ve kasetle kanıt iletip yardım ettiyse TANIK. Beşinci oynanabilir tur açılmaz. Final metinlerini orijinal kısa sahnelere dönüştür. Bulunan anılarla küçük davranışları farklılaştır.

## 5. Öncelik sırası ve kabul koşulları

### P0 • Derleme, veri kaybı ve ilerleme engelleri

1. Temiz bir kopyada Unity paketlerini çöz. Hedef editör sürümünü keyfî değiştirme. Pipeline asset’i asgari YAML içerir. HDRP Wizard ile global ayar, exposure, fog, shader variant saklama, linear renk uzayı ve kalite profillerini doğrula. Editor’ün oluşturduğu gerekli .meta, .mat, paket kilidi ve global ayarları incele. Console’un ilk gerçek hatasını gider, sonra yeniden derle. MakeHuman veya Blender’ı oyuncu çalışma bağımlılığı yapma.
2. BuildGuard ve çalışma anı kaynak yüklemelerinde null, shader stripping, siyah ekran, pembe malzeme ve sahne yeniden girişlerini denetle. Yeni oyun, devam, yeniden dene ve menüye dönüşü 10 kez tekrarla. Bir ana kamera, tek AudioListener, tek aktif oyuncu kalmalı. Sürekli büyüyen Mesh, RenderTexture ve Material sayısını ölç.
3. Karakter denetleyicisini her hedefe oyunda yürüt. Targets.cs ile Layout.cs ve Locations.cs konumlarını karşılaştır. Statik test yürüyen NPC, hareketli kapı ve animasyon sürelerini hesaba katmaz. Kapalı duvar arkasına etkileşim, yanlış yöne ışınlanma, geri viteste engelli çıkış ve eğilirken kafanın tavana girmesini test et.
4. Şema 2 için otomatik ve manuel yükleme, eski şema davranışı, diskin dolması, yedekten kurtarma, işlem sırasında kapanma ve hatalı konumları denetle. Olay sırasını değiştirirken enum numaralarını kırma. Sahne içindeki etkileşimlerin bir karede birden fazla ilerlemesini önle. RED, SABAH ve TANIK için ayrı kayıttan başlat ve oynanış kanıtı al.
5. Gerçek Windows x64 Development Build ile temiz açılış ve sonrasında Release Build al. Günlük, commit kimliği, donanım ve test süresini kaydet. Unity veya hesap erişimi yoksa bunu açıkça yaz. Dış serviste masraflı işlem başlatmadan yetkiyi doğrula.

### P1 • Hareket, oyuncu ve araçlar

- Stride.cs iki parçalı bacak hesabı yapar. WalkCycle.cs kol, kalça, diz ve bot pivotlarını kullanır. Winter.cs yürünebilir tabanları 8. katmana koyar. Encounter.cs depodaki Ronan ve Maeve’yi kısa rotada yürütür. Ayak altında başka aktör veya araç destek yüzeyi olmasın. Yatay hız değişimi, yön değiştirme, yokuş, basamak, geriye yürüme ve duruş karışımını geliştir. Terrain normaline göre ayak açısı ve yumuşak ağırlık aktarımı ekle. Gövde parçalarının birleşimlerini kamera yakınında incele.
- Vanessa elbiseli ayrı bir statik ağdır. Mevcut WalkCycle’ı doğrudan ona bağlama. Önce uygun ağırlıklandırılmış iskelet, etek payı ve aksesuar bağlantıları üret. Diğer 20 karakterin ayrı pivotları var ama hepsi sahnede yürümüyor. Birinci şahıs Daniel ve Laura için gölge, ayak, eller ve gövde hissi tamamlanmalı. Diğer kullanıcının Undertow örneğinde CastMotion ve GroundTests bulunuyor. Yalnız izinli okuma ile mantığını incele, dosyalarını değiştirme.
- HaulRig.cs ve Tools/chassis.py soldan direksiyonlu çekici, dorse, servis aracını bağlar. Tools/grip.py kış eldivenlerini ve mont kollarını üretir. Direksiyon dönüşü sınırlı, parmaklar statik. Kavramayı ve tam dönüşte el değiştirmeyi test et. Ayakla fren, vites, anahtar ve kapı hareketlerini ekle. Kabinden çıkınca eller kaybolmalı. Araç içinde kamera koltuğun içine girmemeli.
- Sürüş şu anda basitleştirilmiş kinematik ilerlemedir. Fizik tabanlı traktör ve dorse kütleleri, beşinci teker sınırları, dorse savrulması, çarpışma, yük merkezi, yakıt ikmali, patinaj ve motor durumu ekle. Buzda fren mesafesi kuru zeminden uzun olmalı. Sekiz yol adımı aynı 480 metrelik omurgayı kullanıyor. Kırsal yol, şehir girişi, karayolu, servis şeridi ve geçit bölümlerini ayrılaştır. Bilinçli tekrarların işaretlerini koru.
- RoadView.cs Q/X basılıyken tek yardımcı kamera ile ayna penceresi açar. C parkta dış kameraya geçer. Fiziksel ayna yüzeyi, gecikme ve profil maliyeti ayrıca tamamlanmalı. Gösterge baskısı sabit, HUD dinamik. Gerçek mesafe ve rota, yol ayrımı, telsiz, camdaki kir ve buğunun sileceklerle temizlenmesi eklenmeli.

### P2 • Kadro ve görsel kalite

Assets/Resources/Haul/roster.txt tek isim kaynağı. 19 operasyon ve ana kadro üyesi ile iki arkadaş toplam 21 yetişkin. Isabella R. Costa paftadan geliyor. Nadya ile Nadia, Lara ile Laura ayrı kişiler. Daniel, Ronan, Maeve ve Laura yüz atlası kullanır. Vanessa ayrı ön yüz dokusu kullanır. Diğerleri parametrik taslaklar. Karakter menüsünde görüntülenmeleri her birinin hikâyede görevi olduğu anlamına gelmez. Her isme özgü sahne ve görev ekle. Örneğin Owen bakım, Luca rota, Karl operasyon, Emil risk, Mason saha, Laura iletişim. Herkesi kabine doldurma.

Vanessa R. Carlyle 25 yaşında. Onaylı kısa bordo kadife elbise, bağcıklı siyah bot, kızıl saç, sağ omuzdaki taçlı kuzgun, küpe, kolye ve saat korunacak. Gece mavisi ve inci ikinci seçenek. Studio.cs model döndürme, yakın plan ve tercih kaydı, Encounter.cs Coldwater görünümü içindir. Kıyafetler başka sahnelerde hava ve görevle uyumlu olmalı. Yüz, boyun dikişi, gözlerin yana kayması, saç kökleri, öne çıkan tutam, askılar ve takıların havada kalması yakın plan riskleri. Her değişiklikten sonra önden, iki profil, çapraz ve arkadan render al. Son fotoğraf konsept kalitesidir, mevcut 3B model o düzeye ulaşmış sayılmaz.

Tools/forge.py ikili VFH1 biçimini yazar. Little-endian grup, malzeme, pivot, pozisyon, normal, UV ve indeksleri HaulRig ile tutarlı değiştir. Tools/cast.py ile Tools/vanessa.py farklı üreticilerdir. Brifin izinli paftalarında saç, yüz ve kıyafet ayırt edici özelliklerini karşılaştır. Yüzlerde düz ön projeksiyondan gerçek UV, göz küresi, göz kapağı, kaş, dudak ve ifade deformasyonuna geç. Doku çözünürlüğünü yakınlık ve bellek bütçesine göre belirle. Sadece poligon sayısını yükseltme.

### P3 • Dünya, ses, sunum ve oyuncu deneyimi

- Kutu biçimli yapılar ve prop’lar hâlâ geçici. Özellikle ev, Coldwater, Pinecross, arşivdeki saat ve kasetçalar, sigorta kutusu, sürgüler, kasa ve belgeleri yakın plana uygun üret. Her birini kapı açma, yükleme, sayma, mühürleme veya inceleme animasyonuna bağla. Yüklemede şu an tek etkileşim var. Fiziksel üç kasa ve açık kapı önkoşulu eksik.
- Yerleşimlerde arazi yükseltisi, farklı bina cepheleri, kar izleri, buz, karanlık orman, trafik, yol kenarı işaretleri ve siluetler ekle. Flurries.cs dinamik parçacık geometrisi kullanıyor. Karın kabine ve kapalı alanlara girişini, kamera dönüşünü ve maliyeti kontrol et. Geçit girişindeki ısıtıcı, çizgi ve far sırasını görsel olarak test et.
- Gerilimi sürekli ani korkutma üzerine kurma. Kaset, yalnız sürücüyü gösteren gerçek güvenlik kamerası görüntüsü, kademeli hafıza detayları ve ender yönlü saldırılar ekle. Ekran kararmasıyla geçilen sahneleri kısa kadrajlarla zenginleştir. Hikâye kararlarının diyalog sonuçlarını oyuncunun hatırlayacağı kadar görünür kıl.
- Sekiz efekt var, özgün müzik ve tamamlanmış dublaj yok. Ayak seslerini yüzeyle eşleştir, miks ve döngü izlerini kulaklık ve hoparlörde kontrol et. İzinli ses kullan. Türkçe ve İngilizce bütün seçenekleri taşma açısından tara. Menü, erişilebilirlik, fotoğraf modu, çözünürlük, yeniden tuş atama, gamepad, altyazı ayarı ve uyarıları tamamla. Steam entegrasyonu bu projede yok.
- Performans için statik gruplama, LOD, görüş dışı işleme, sahne önbelleği ve shader saklama bütçesini sayılarla izle. Test sahnelerini üretim build’ine taşıma.

## 6. Teslim ve GitHub

Tek hedef [LenstedReal/VestigeTheOnesWeCouldntSave](https://github.com/LenstedReal/VestigeTheOnesWeCouldntSave). Git uzak adresini ve güncel main dalını kontrol et. Yerel değişiklikleri koru.

Yalnız açık yazma izninden sonra gerçek kullanıcı kimliğini doğrula, yetkili LenstedReal hesabıyla izole test dalı oluştur. Değişiklik ve test kanıtını göster. Kimlik doğrulanmazsa kullanıcıya aitmiş gibi imza atma. Uzak dalı silmeden önce o dalın yalnız bu iş için açıldığını doğrula. Koruma kurallarına uy. Main yalnız ileri sarma ile güncellensin. Force push, geçmiş yeniden yazımı veya başka dal silme yok. Main ilerlemişse dur, entegre et, testleri tekrarla. Main commit ve ağaç kimliği eşleşmeden test dalını temizleme.

Her raporda tamamlanan, yalnız kodu yazılan, çalıştırılmayan ve açık kalanları ayır. İlk yanıtında depodan gerçekten doğruladığın dosyaları, çalıştırdığın testleri ve P0 bulgularını listele. Sonra uygulanabilir düzeltmelere geç. Eksik yetki veya motor kurulumunu gerekçe göstererek bağımsız testleri atlama.
