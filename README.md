![Game Screenshot](Screenshots/preview.png)
# Idle Tycoon Architecture (Data-Driven)

Unity ve C# kullanılarak geliştirilmiş, ölçeklenebilir bir Idle/Tycoon oyun mimarisi. Bu proje, **Spagetti Kod** yapısından kaçınarak, veriyi ve arayüzü birbirinden ayıran **ScriptableObject Architecture** ve **Observer Pattern** üzerine kurulmuştur.

##  Projenin Amacı
Tycoon oyunlarında sıkça karşılaşılan "GameManager Bağımlılığı" ve "UI Güncelleme Maliyeti" sorunlarını çözmek. Ayrıca büyük sayıların (Big Numbers) yönetimi ve kalıcı veri (Persistence) sistemlerini profesyonelce uygulamak.

##  Mimari Özellikler

### 1. ScriptableObject Architecture (Veri Odaklı)
* **Model:** Altın vb. kaynaklar sahnede değil, proje dosyası olarak (`ResourceData`) yaşar.
* **Avantaj:** Sahneler arası veri kaybı olmaz, modülerlik artar.

### 2. Observer Pattern (Event-Driven UI)
* **Mekanik:** UI elemanları `Update()` döngüsünde sürekli veri kontrolü yapmaz.
* **Verimlilik:** Sadece veri değiştiğinde (`OnAmountChanged`) tetiklenirler. Sıfır gereksiz CPU kullanımı.

### 3. Custom JSON Persistence (Kayıt Sistemi)
* `PlayerPrefs` yerine, genişletilebilir JSON formatı kullanıldı.
* Oyun kapatıldığında (veya mobil arka plana atıldığında) Altın miktarı ve Jeneratör seviyeleri otomatik kaydedilir.

### 4. Mathematical Generators
* Jeneratörler Coroutine kullanmaz. `DeltaTime` tabanlı matematiksel hesaplama ile FPS'den bağımsız üretim yapar.
* **Exponential Cost:** Seviye arttıkça maliyet üstel olarak artar.

### 5. Number Formatting
* `1.52K`, `5.00M`, `12.4B` gibi dinamik sayı kısaltma algoritması içerir.

##  Kurulum
1. Projeyi klonlayın.
2. Unity (2022+ veya Unity 6) ile açın.
3. `Scenes/MainGame` sahnesini başlatın.

---
*Developed by Muhammet*