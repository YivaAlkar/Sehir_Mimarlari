# 🛡️ Afet Kalkanı

Afet Kalkanı, Unity 6 ile geliştirilmiş, deprem öncesi hazırlık ve afet sırası doğru davranışları eğlenceli bir şekilde öğreten 3D bir simülasyon oyunudur. Oyuncu, bir mahallede dolaşarak riskli binaları tespit eder, depreme karşı güçlendirir ve afet sonrası mahalle sakinlerini güvenli alana tahliye eder.

## 🎥 Oynanış Videosu

[Afet Kalkanı - Oynanış Videosu](https://www.youtube.com/watch?v=QEsSuGMWXCA)

## 🎮 Oyun Hakkında

Oyuncu, sınırlı bir süre ve bütçeyle mahalledeki riskli binaları radar yardımıyla tespit eder ve bina boyutuna göre değişen malzemelerle (sismik izolatör, çelik gergi, beton destek) güçlendirir. Süre dolduğunda deprem başlar; oyuncu **Çök-Kapan-Tutun** hareketini doğru sırayla uygulamak zorundadır. Deprem sonrası **112'yi arayarak** yardım çağırır ve mahalledeki NPC'leri güvenli alana tahliye eder. Çocuk, yaşlı ve engelli bireylerin önceliklendirilmesi ekstra puan kazandırır.

## ✨ Özellikler

- **Radar Sistemi** — Belirli aralıklarla kullanılabilen radar, riskli binaları haritada vurgular.
- **Bina Güçlendirme** — Küçük, orta ve büyük binalar farklı malzeme gereksinimlerine sahiptir; oyuncu güçlendirme sırasını kendisi belirler.
- **Mağaza (Shop) Sistemi** — Sismik izolatör, çelik gergi, beton destek, zemin civisi, acil tamir kiti, bariyer ve uyarı levhası gibi ürünler satın alınabilir.
- **Çök-Kapan-Tutun Mekaniği** — Deprem anında doğru sırayla uygulanması gereken etkileşimli buton sistemi.
- **112 Arama Simülasyonu** — Tuş tuş numara çevirme mekaniğiyle acil servis arama deneyimi.
- **NPC Tahliye Sistemi** — Normal, çocuk, yaşlı ve engelli olmak üzere farklı NPC tipleri; öncelikli grupların kurtarılması ekstra puan ve başarım kazandırır.
- **Karakter Seçimi** — Alki ve Segu karakterleri arasında seçim yapılabilir; her karakterin kendine özgü avantajları (hız, market indirimi, radar bonusu, ekstra bütçe/süre) vardır.
- **Başarım Sistemi** — Kaşif, Mühendis, Refleks Ustası, Kurtarıcı, Gerçek Kahraman ve Kahraman gibi başarımlar kazanılabilir.
- **Skor Sistemi** — Her doğru eylem (güçlendirme, kurtarma, 112 arama, engel kaldırma) skor kazandırır.

## 🕹️ Kontroller

| Tuş | Eylem |
|---|---|
| `W A S D` | Hareket |
| `Boşluk` | Zıplama |
| `Mouse` | Kamera kontrolü |
| `R` | Radar kullan |
| `G` | Yakındaki riskli binayı güçlendir |
| `Q` | Bina durumunu kontrol et (çatlak tespiti) |
| `F` | Yakındaki NPC'yi takip ettir |
| `B` | Mağazayı aç/kapat |
| `E` | Engel kaldır |
| `1-9, 0` | 112 arama panelinde numara tuşlama |
| `Esc` | Açık paneli kapat |
| `Shift` | Sprint (Şegü Karakterinde) |

## 🛠️ Kullanılan Teknolojiler

- **Unity 6**
- **C#**
- **TextMeshPro** — Kullanıcı arayüzü metinleri
- **Unity NavMesh & NavMeshAgent** — NPC hareket ve yapay zeka sistemi
- **Unity AI Navigation** — Yol bulma sistemi

## 📂 Proje Yapısı
...
Assets/

└── _Project/

    └── Scripts/
    
        ├── Building/       → Bina, güçlendirme ve çatlak tespit sistemleri
        
        ├── Player/         → Karakter kontrolü, kamera ve karakter seçimi
        
        ├── NPC/            → NPC davranışları ve tahliye mantığı
        
        ├── Managers/        → Oyun, mağaza, skor, başarım ve afet yönetimi
        
        └── UI/             → Arayüz bileşenleri
...
## 🎯 Eğitim Amacı

Bu oyun, deprem öncesi hazırlık (bina güçlendirme, malzeme tedariki), afet anı doğru davranışlar (Çök-Kapan-Tutun, 112 arama) ve afet sonrası dayanışma (mahalle sakinlerinin, özellikle çocuk, yaşlı ve engelli bireylerin tahliyesi) konularında oyuncuyu bilgilendirmeyi ve bu davranışları içselleştirmesini hedefler.

## 👤 Geliştirici

**Muhammed Akay**

Bu proje, afet farkındalığını artırmak amacıyla eğitim teknolojileri kapsamında geliştirilmiştir.

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.
