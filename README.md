# 🌟 YTH - Yıldız Teknik Hizmet (Armut.com Arketipi)
### 🎓 T.C. Osmaniye Korkut Ata Üniversitesi - Yönetim Bilişim Sistemleri (YBS) Dönem Projesi
**Geliştirici:** Ahmet Hakan Yıldız  
**Akademik Statü:** Eğitim ve Simulasyon Amaçlı Geliştirilmiş Uçtan Uca Otomasyon Sistemi (*Ticari bir amaç barındırmamaktadır.*)

---

## 🎯 1. Projenin Temel Misyonu ve İş Modeli (Neyi, Neden Yaptık?)
Bu proje; Türkiye'nin en büyük hizmet pazaryeri modellerinden biri olan **Armut.com** mimarisi örnek alınarak, hizmet sunan profesyoneller ile hizmete ihtiyaç duyan son kullanıcıları (müşterileri) tek bir çatı altında güvenli ve dinamik olarak buluşturmak amacıyla sıfırdan geliştirilmiştir.

* **Neden Yaptık?:** Sadece teorik kod yazmak yerine; modern veri tabanı ilişkilerini, asenkron API tünellerini, dinamik arama algoritmalarını ve rol bazlı güvenlik protokollerini kurumsal bir iş modeline (Pazaryeri Otomasyonu) dökerek Yönetim Bilişim Sistemleri vizyonunu sahaya yansıtmak için yaptık.

---

## 🏗️ 2. Teknoloji Stack'i (Hangi Teknolojileri, Neden Kullandık?)

Sistemimiz kurumsal standartlara uygun olarak **3 Katmanlı Mimari (3-Tier Architecture)** ile kurulmuştur:

* **Veri Tabanı Katmanı (SQL Server):** Verilerin güvenli, ilişkisel ve tutarlı saklanması için `Microsoft SQL Server` kullanıldı. Veri tabanı ile kod arasındaki bağı kurmak için sektörel standart olan `Entity Framework Core (ORM)` mimarisinden yararlanıldı.
* **Arka Plan Katmanı (ASP.NET Core Web API):** Ön yüz ile veri tabanını birbirinden tamamen bağımsızlaştırmak (Decoupling), veri güvenliğini en üst düzeye çıkarmak ve sistem performansını optimize etmek amacıyla RESTful Web API mimarisi inşa edildi. API uçlarının dokümantasyonu için `Swagger UI` entegre edildi.
* **Ön Yüz Katmanı (Blazor Web App - Interactive Server Mode):** Kullanıcı deneyimini (UX) zirveye taşımak için anlık sayfa yenilemelerine ihtiyaç duymadan, real-time (gerçek zamanlı) çalışan modern C# tabanlı `Blazor` teknolojisi kullanıldı. Tasarım tarafında ise Dark Mode odaklı kurumsal bir `Bootstrap` teması uygulandı.

---

## ⚙️ 3. Projenin Fonksiyonel Özellikleri ve Çarkları

1. **Özgün ve Kurumsal Kimlik (UI/UX):** Klasik ikon yapısı yıkılarak; *Ev Temizliği, Nakliyat, Tadilat, Özel Ders, Organizasyon ve Tamirat* kategorileri için modern CSS zoom-in animasyonlu, yüksek çözünürlüklü 6 trend hizmet kartı tasarlandı.
2. **Akıllı Tahminli Arama Motoru:** Kullanıcı kelime girerken, API üzerinden SQL veritabanına anlık `Contains(OrdinalIgnoreCase)` sorguları atılarak, büyük-küçük harf duyarsız dinamik arama havuzu oluşturuldu.
3. **Uçtan Uca Dinamik Hizmet Talebi:** Müşterinin form üzerinden açtığı talepler (Ad, Telefon, Detay) anlık tarih ve milisaniye zaman damgasıyla SQL `dbo.Talepler` tablosuna işlenmektedir.
4. **YBS Özel: Yönetici Karar Destek Sistemi (Admin DSS):** Sisteme Yönetici (Admin) yetkilerine sahip hesap bilgileriyle girildiğinde; sistem rol bazlı yetkilendirmeyi tetikler. Ana sayfanın altında sadece yöneticiye özel **Aktif Hizmet Havuzu** ve **Toplam Alınan Talep** sayaçlarını canlı SQL verileriyle analiz eden grafik arayüz paneli açılır.
5. **Gelen Talep Yönetim Masası:** Admin, müşterilerden gelen iş isteklerini canlı tabloda listeler, iş süreçlerine göre asenkron HTTP PUT/DELETE tetiklemeleriyle talepleri tek tıkla onaylayabilir veya silebilir.
