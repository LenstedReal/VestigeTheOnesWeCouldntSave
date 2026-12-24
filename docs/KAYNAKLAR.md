# Üretim ve hak kayıtları

- MakeHuman Community HM08 temel ağı, göz yardımcıları ve yüz hedefleri [bu sürümden](https://github.com/makehumancommunity/makehuman/tree/a8bc2d54ff0ac92e78ff71431b1023eda42bf482) alındı. İndirilen varlıkların CC0 bildirimleri ve [lisans metni](MakeHuman-CC0.md) esas alındı. MakeHuman uygulama kodu oyuna dahil edilmedi.
- Blender 4.3.2 ve Cycles model inceleme amaçlı kullanıldı. Araçların ve kostümlerin Python üreticileri Tools altında. Blender yazılımı dağıtılmıyor. Blender lisansı üretilen renderların veya içe aktarılan başka varlıkların haklarını kendiliğinden belirlemez.
- Araçlar için NumPy, tabela ve sayaç dokuları için Pillow ile DejaVu yazı tipinin raster çıktıları, yüzey türetme için SciPy kullanıldı. Yazı tipi dosyaları dağıtılmıyor. Üretim ortamında DejaVu Sans, Serif ve Sans Bold yollarını Tools/finishes.py üzerinden kontrol edin.
- Sekiz üretilmiş ses efekti FFmpeg ile mono 44,1 kHz Ogg Vorbis biçimine dönüştürüldü. Yazılım ikilileri projeye eklenmedi. Orijinal müzik ve kayıtlı oyuncu dublajı yok.
- Karakter yüz atlası, Vanessa yüz dokusu ve eski vardiya fotoğrafı üretim görselleridir. Kullanıcı referans paftaları Assets içine taşınmadı. Yayın öncesi referans hakları, marka ve üretken içerik beyanı ayrıca gözden geçirilmelidir. Unity ve HDRP kullanım koşulları ilgili Unity sürümü ile paket lisanslarına bağlıdır. Bu metin bir yayın izni veya hukuk görüşü değildir.

## Tekrar üretme

Python 3, NumPy, SciPy ve Pillow bulunan Linux ortamında proje kökünde çalışın. Boş bir dış dizin kullanın.

```sh
python3 Tools/fetch_cast.py ../hm08
python3 Tools/finishes.py
python3 Tools/chassis.py
python3 Tools/cast.py ../hm08
python3 Tools/vanessa.py ../hm08
python3 Tools/relief.py
python3 Tools/audit.py
mkdir -p ../shots
dotnet run --project Tests/Shift.csproj -- ../shots
blender -b -t 3 -P Tools/preview.py -- ../shots truck cab service rear hands left turn
blender -b -t 3 -P Tools/fitting.py -- ../shots front angle side back night face
blender -b -t 3 -P Tools/portraits.py -- ../shots Daniel Ronan Maeve Laura Mason
blender -b -t 3 -P Tools/locations.py -- ../shots ../shots home depot road cups archive house passage
blender -b -t 3 -P Tools/walk_preview.py -- ../shots ../shots/walk.json
```

Önceden üretilen model dosyaları projede hazır. Görsel atlaslar, dört temel JPG ve Ogg dosyaları kaynak girdilerdir. Python üreticileri bu girdileri sıfırdan oluşturmaz. Önizleme ışıkları ve materyalleri Unity ile aynı değildir.
