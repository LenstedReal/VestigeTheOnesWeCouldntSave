# VESTIGE: THE ONES WE COULDN'T SAVE
## LenstedReal Studio — Master development brief (TR)

Bu belge mevcut sohbetten geri getirilebilen kararlar ve görsel arşiv üzerinden yeniden oluşturulmuştur; eski promptun birebir kopyası değildir. Kesin olmayan ayrıntılar öneridir. Görsel taslaklarda görülen alternatif karakterleri otomatik olarak hikâye kanonu kabul etme.

## Kesin çekirdek
Daniel F. Veylor, ekonomik çaresizlik nedeniyle kışın şehirlerarası TIR sevkiyatına çıkan bir sürücüdür. İki arkadaşının yanında olduğunu düşünür. Gerçekte ikisini geçmişte bir trafik kazasında kaybetmiştir. Yol, yük teslimleri ve bozulan gerçeklik tekrar eden bir döngüye dönüşür. Route 17, VF-780, Veylor Freight ve Greyline adları görsel referanslarda yer alır. Bunların kesin kurumsal ilişkisini doğrulamadan değiştirme. Tür: psikolojik hayatta kalma korkusu ve doğaüstü gizem. Undertow'dan ayrı bir oyun ve evren olarak ele al.

## Hikâye ve dramatik yapı — geliştirme önerisi
Daniel'in evinde işsizlik, faturalar, boş mutfak ve iş teklifiyle başla. Oyuncu ekonomik zorunluluğu oynanışla hissetsin. Sevkiyat başlangıçta normal görünmeli: araç kontrolü, evrak, yükleme, yolculuk, mola ve teslimat. İki arkadaşın konuşmaları gündelik ve doğal olsun; ilk dakikada hayalet oldukları belli olmasın. Bir arkadaş Daniel'i korumaya çalışırken diğeri geçmişle yüzleşmesini zorlaştırabilir; kesin rolleri onaylı senaryodan al. İlk turda küçük tutarsızlıklar: tek kişilik fiş, farklı saatler, kamerada tek sürücü, değişen evrak. İkinci turda aynı tesisler farklı düzen ve diyaloglarla geri gelir. Üçüncü turda yükün ve yolun geçmiş kazayla ilişkisi ortaya çıkar. Her tekrar yeni kanıt ve oynanış kararı içermeli; aynı sürüşü boş yere tekrar ettirme. Daniel'in hatırladığı kaza ile belgelerdeki gerçek arasında çatışma kur. Arkadaşların ölümü kesin çekirdektir; doğaüstü varlık mı, travmatik algı mı olduğu açık kalabilir. Finalde kaybı kabullenme, gerçeği reddederek döngüyü sürdürme ve alternatif yüzleşme olasılıklarını değerlendir; bunlar onaylanmış final isimleri değildir. Kolay affedilme, ucuz rüya açıklaması ve sürekli jumpscare kullanma.

## Görsel arşivin kullanımı
01_Paftalar: P1 binalar, P2 iç mekân, P3 sevkiyat, P4 döngü/finaller, P5 arayüz, P6 tanıtım. Her pafta dokuz kare, toplam 54 görsel referans. Bunları 54 kesin oynanabilir bölüm olarak yorumlama. Her kareyi P1-01...P6-09 şeklinde sol üstten sağ alta indeksle; görülen öğeleri çıkar, okunmayan yazıyı uydurma. 02_Ek_Referanslar: kaza yeri, Daniel evi, tesis, Greyline, VF780, kabin, 4x4. 03_Dunya: lokanta, tünel, dağ geçidi, lojistik merkezi, kış, kovalamaca, menü ve araç konseptleri. 04/05 karakter tasarımları, 06 ilk tasarımlar, 07 kadro, 08 sohbet referansları, 09 eski 8K büyütmeler, 10 eski JPEG. 8K dosyalar gerçek yeni detay değil, ölçeklendirilmiş varyantlardır. Karakter dosyalarında Daniel, Alex, Emil, Owen, Mason, Luca, Karl; Laura, Vanessa, Elis, Zoey, Defne, Elara, Selene, Valeria, Aurora, Nadia/Nadya, Sofia, Isabella, Lara, Ayla, Luna, Lilith, Raven, Evelyn, Maya, Nora gibi isimler bulunur. Bu liste tasarım envanteridir, kesin kadro değildir. Elis ve Zoey ayrı tasarımlardır. Aynı isimli revizyonları yüz, kıyafet, saç ve silüet tutarlılığı açısından karşılaştır. Türkçe olmayan veya uluslararası kullanılan karakter isimleri tercih edilir.

## Üretim talimatı / AI master prompt
Sen kıdemli oyun yönetmeni, anlatı tasarımcısı, teknik sanatçı, ses tasarımcısı, gameplay ve grafik programcısı olarak çalış. Üç ZIP'in tamamını aç, klasör yapısını birleştir, manifestleri oku. Önce mevcut repo ve motor sürümünü tespit et; bu oyun için motor seçimi burada doğrulanmamıştır, Undertow'un Unity HDRP ayarlarını otomatik aktarma. Kaynak dosyaları silme, yeniden adlandırma veya kesin hikâye kararlarını değiştirme. Çelişki tablosu ve eksik veri listesi çıkar. Görseller konsepttir, hazır 3D mesh veya gerçek ekran görüntüsü değildir. Uygulanabilir bir dikey dilim üret; ardından tüm sistemleri aşamalı tamamla. Sahte tamamlanma raporu verme.

### Oynanış
- Yürüyüş, bakış, etkileşim, araç giriş/çıkış, sürüş, yükleme/boşaltma, evrak kontrolü, telsiz ve görev sistemi. Kontroller yeniden atanabilir; klavye/fare ve gamepad desteği hedefle.
- TIR fiziği: çekici/dorse bağlantısı, kütle, çekiş, fren, karlı ve buzlu zemin, görüş, far, silecek, kabin göstergeleri. Oyun eğlencesi ile simülasyon arasında test edilebilir denge kur. 4x4 için ayrı fizik profili.
- Döngü durum makinesi: routeId, loopIndex, checkpointId, evidenceFlags, dialogueFlags, cargoState, worldVariant, endingFlags. Checkpoint geçişleri idempotent olsun. Kaydet/yükle sırasında kanıt, araç konumu ve döngü tutarlı geri gelsin. Her tekrarın farklarını veri tablosundan yönet; rastgele olaylar ana hikâyeyi bozmasın.
- Gerilim: ses kesilmesi, çevresel değişim, yansımalar, izler, telsiz, mekânsal tutarsızlık. Kovalamacalar okunabilir, kaçış yolları adil ve erişilebilir olsun. Korkuyu sürekli yüksek sesle üretme.

### Dünya ve sanat
Kış gecesi, kar, yağmur, buz, ıslak asfalt, sis, endüstriyel tesisler, dağ yolları, tüneller, lokanta, kabin ve ev. Fotoğraf gerçekçiliği, doğal ışık, fiziksel malzeme, tutarlı ölçek. Karakterler için ön/yan/arka referans, yüz ve el anatomisi, rig, LOD, PBR materyal ve kıyafet varyantları. GLB/FBX dışa aktarımı motor gereksinimine göre doğrula. Araçlarda iç/dış model, teker pivotları, ışıklar, dorse bağlantısı ve çarpışma meshleri. Binalarda modüler kit, kapılar, iç mekân, navigasyon, collision. Referans paftalarından texture atlası gibi doğrudan kırpılmış yapay yüzler üretme. Telifli logoları ve gerçek markaları izinsiz kullanma.

### Teknik plan
Sahne akışı: bootstrap, ana menü, ev, sevkiyat tesisi, Route 17 segmentleri, mola/teslim alanları, döngü varyantları, final. Bu isimler öneridir. Streaming ve asenkron yükleme, object pooling, LOD, occlusion, shader bütçesi, hava efektleri ve ses bölgeleri. Ayrı modüller: input, vehicle, interaction, narrative, quest, loop, save, audio, weather, UI, localization. Veri güdümlü görevler ve diyaloglar; sürüm numaralı kayıt şeması, atomik kayıt, bozuk kayıt kurtarma. Performans hedefleri donanım profilleriyle ölçülsün; doğrulanmamış FPS iddiası yazma. PC için 16:9 temel arayüz, çözünürlük ölçekleme, altyazı, ses seviyeleri, parlaklık, hareket bulanıklığı ve kamera sarsıntısı ayarları. Türkçe/İngilizce yerelleştirme önerilir; metinleri kod içine gömme.

### Test ve teslim
1. Kaynak envanteri ve kanon/öneri ayrımı.
2. Oynanabilir dikey dilim: ev → yükleme → sürüş → mola → ilk anomali → döngü.
3. Döngü, kayıt, araç, etkileşim ve diyalog testleri; yanlış sıra, tekrar tetikleme, araçtan inme, kayıt sonrası yükleme, checkpoint geri dönüşü.
4. Tüm rota varyantları, erişilebilirlik, performans ve görsel tutarlılık.
5. Build, hata listesi, test sonuçları, lisans envanteri, Steam materyalleri. Steam tanıtım konseptlerini gerçek gameplay ekran görüntüsü diye sunma.

Her aşamada hangi dosyaları değiştirdiğini, neyi gerçekten test ettiğini, eksikleri ve varsayımları raporla. Belirsiz karakter rolleri, kesin kaza tarihi, final metinleri ve motor seçimi için mevcut onaylı belgeleri önceliklendir. Bu brief eksik eski sohbetin yerine kesin kanon icat etmek için kullanılmamalıdır.
