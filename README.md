# 📦 Pharmaceutical Tracking & Aggregation System (L3/L4)

Bu proje, ilaç endüstrisinde kullanılan **L3 (Birim Serileştirme)** ve **L4 (Hiyerarşik Agregasyon)** süreçlerini yöneten bir **.NET Web API** uygulamasıdır. GS1 standartlarına uygun veri üretimi ve lojistik paketleme süreçlerini **uçtan uca simüle eder**.

---

## 🛠️ Kullanılan Teknolojiler

<p align="left">
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/csharp/csharp-original.svg" width="40" alt="csharp"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/dot-net/dot-net-original.svg" width="40" alt="dotnet"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/microsoftsqlserver/microsoftsqlserver-plain.svg" width="40" alt="mssql"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/swagger/swagger-original.svg" width="40" alt="swagger"/>
</p>

---

## 🏗️ Mimari Açıklama (Architectural Description)

Proje, **N-Tier (Katmanlı) Mimari** prensiplerine uygun olarak geliştirilmiştir:

* **Web API (Presentation):** RESTful endpoint'ler üzerinden dış dünya ile iletişim sağlar (Swagger destekli).
* **Business Logic (Service):** İş kurallarının, GS1 kod üretim algoritmalarının ve agregasyon mantığının yönetildiği katmandır.
* **Data Access (Repository/EF Core):** Veritabanı işlemlerinin yürütüldüğü, Entity Framework Core kullanılan katmandır.
* **Entities/DTOs:** Veritabanı modelleri ve veri transfer nesneleri arasındaki ayrımı sağlayarak güvenli veri aktarımı sunar.

---

## 🚀 Kurulum Adımları (Setup Instructions)

1.  **Repo'yu Clone Edin:**
    ```bash
    git clone [https://github.com/alpercvkk/CodeMag.L3.TrackingSystem.git](https://github.com/alpercvkk/CodeMag.L3.TrackingSystem.git)
    ```
2.  **Veritabanı Ayarı:** `appsettings.json` dosyasındaki `DefaultConnection` dizgesini kendi yerel SQL Server adresinize göre güncelleyin.
3.  **Migration Uygulayın:** Package Manager Console üzerinden `update-database` komutunu çalıştırarak tablo yapısını oluşturun.
4.  **Çalıştırın:** Projeyi başlatın. Swagger arayüzü otomatik olarak açılacaktır.

---

## 💡 Varsayımlar (Assumptions)

* **GS1 Uyumu:** Üretilen barkodların 14 haneli GTIN, 6 haneli son kullanma tarihi ve benzersiz seri numarası içerdiği varsayılmıştır.
* **Agregasyon:** Her iş emri için koli boyutunun (Box Size) kullanıcı tarafından belirlendiği ve sistemin bu sayıya göre otomatik SSCC atadığı varsayılmaktadır.
* **Veri Tutarlılığı:** EF Core Change Tracker mekanizması nedeniyle, agregasyon sonrası anlık veri görüntüleme için sayfa yenileme veya taze sorgu (Refetch) gerektiği teknik bir not olarak kabul edilmiştir.

---

## 🛠️ Teknik Yetkinlikler

* **Circular Reference Handling:** Derin hiyerarşilerde sonsuz döngüyü önlemek için JSON serileştirme optimizasyonu yapılmıştır.
* **Traceability:** Birim bazlı (L3) üretimden palet bazlı (L4) sevkiyat hazırlığına kadar tam izlenebilirlik sağlanmıştır.

## ⚙️ Case Spesifik Çözüm Notları

- **Hata Yönetimi & JSON:** `ReferenceHandler.IgnoreCycles` kullanımı ile döngüsel referanslar yönetilmiş, API'nin büyük veri setlerinde (Palet > Koli > Ürün) stabil çalışması sağlanmıştır.
- **Veri Tutarlılığı:** Tüm ilişkiler EF Core üzerinden Foreign Key ve Navigation Property'ler ile kurgulanmış, veri bütünlüğü veritabanı seviyesinde korunmuştur.

---
