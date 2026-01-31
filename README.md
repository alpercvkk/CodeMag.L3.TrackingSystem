# 📦 Pharmaceutical Tracking & Aggregation System (L3 / L4)

Bu proje, ilaç endüstrisinde kullanılan **L3 (Birim Serileştirme)** ve  
**L4 (Hiyerarşik Agregasyon)** süreçlerini yöneten bir **.NET Web API** uygulamasıdır.

GS1 standartlarına uygun veri üretimi ve lojistik paketleme süreçlerini  
**uçtan uca simüle eder**.

---

## 🛠️ Kullanılan Teknolojiler

<p align="left">
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/csharp/csharp-original.svg" width="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/dot-net/dot-net-original.svg" width="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/microsoftsqlserver/microsoftsqlserver-plain.svg" width="40"/>
  <img src="https://cdn.jsdelivr.net/gh/devicons/devicon/icons/swagger/swagger-original.svg" width="40"/>
</p>

---

## 🏗️ Mimari Açıklama (Architectural Description)

Proje, **N-Tier (Katmanlı) Mimari** prensiplerine uygun olarak geliştirilmiştir:

- **Web API (Presentation Layer)**  
  RESTful endpoint’ler üzerinden dış dünya ile iletişim sağlar (Swagger desteklidir).

- **Business Logic (Service Layer)**  
  İş kuralları, GS1 kod üretim algoritmaları ve agregasyon mantığı bu katmanda yönetilir.

- **Data Access (Repository / EF Core)**  
  Veritabanı işlemleri Entity Framework Core kullanılarak gerçekleştirilir.

- **Entities / DTOs**  
  Veritabanı modelleri ile veri transfer nesneleri ayrılarak güvenli ve kontrollü veri akışı sağlanır.

---

## 🚀 Kurulum Adımları (Setup Instructions)

1. **Repository’yi Klonlayın**
   ```bash
   git clone https://github.com/alpercvkk/CodeMag.L3.TrackingSystem.git
