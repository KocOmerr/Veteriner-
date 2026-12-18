# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## Öğrenci Bilgileri

- **Ad Soyad:** Ömer Koç
- **Öğrenci Numarası:** g201210030
- **Ders Grubu:** Birinci Öğretim
- **Ders:** Web Programlama
- **Üniversite:** Sakarya Üniversitesi
- **Bölüm:** Bilgisayar Mühendisliği
- **GitHub:** https://github.com/KocOmerr/Veteriner-

## 1. Projenin Amacı

Bu proje, veteriner kliniklerinin randevu, evcil hayvan, veteriner hekim, hizmet ve aşı kayıtlarının dijital ortamda yönetilmesi amacıyla geliştirilmiştir.

Hayvan sahipleri sisteme kayıt olarak evcil hayvanlarını tanımlayabilir, veterinerlerin uygun çalışma saatlerini görüntüleyebilir, randevu oluşturabilir ve aşı kayıtlarını takip edebilir.

Projede REST API ve Model Context Protocol (MCP) teknolojileri kullanılarak uygulamanın verilerine ve işlevlerine farklı istemciler üzerinden erişim sağlanmaktadır.

## 2. Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 10)
- C#
- SQLite
- Entity Framework Core
- LINQ
- ASP.NET Core Identity
- Model Context Protocol (MCP)
- REST API
- HTML5
- CSS3
- JavaScript
- Bootstrap 5

## 3. Kullanıcı Rolleri

### Admin

- Klinik yönetimi
- Hizmet yönetimi
- Veteriner hekim yönetimi
- Veterinerlere hizmet atanması
- Veteriner çalışma saatlerinin belirlenmesi
- Randevu yönetimi
- Aşı kayıtlarının yönetilmesi

### Veteriner

- Kendisine ait randevuların görüntülenmesi
- Randevuların onaylanması veya reddedilmesi
- Muayene bilgilerinin yönetilmesi

### Üye

- Sisteme kayıt olma ve giriş yapma
- Evcil hayvanlarını yönetme
- Veterinerlerin uygun saatlerini görüntüleme
- Randevu oluşturma
- Randevularını görüntüleme
- Evcil hayvanlarının aşı kayıtlarını takip etme

## 4. Randevu Sistemi

Randevu oluşturulurken veterinerin çalışma saatleri, sunduğu hizmetler, hizmet süresi ve mevcut randevular dikkate alınmaktadır.

Aynı zaman aralığında çakışan randevuların oluşturulması engellenmektedir. Yeni randevular Bekliyor durumunda oluşturulmaktadır.

## 5. Veritabanı Modeli (ER Diyagramı)

Projede ilişkisel veritabanı olarak SQLite kullanılmaktadır. Veritabanı işlemleri Entity Framework Core aracılığıyla gerçekleştirilmektedir.

```mermaid
erDiagram
    KLINIK ||--o{ HIZMET : sunar
    KLINIK ||--o{ VETERINER : calistirir
    VETERINER ||--o{ VETERINER_HIZMET : verir
    HIZMET ||--o{ VETERINER_HIZMET : atanir
    VETERINER ||--o{ MUSAITLIK : calisir
    KULLANICI ||--o{ EVCIL_HAYVAN : sahip
    EVCIL_HAYVAN ||--o{ ASI_KAYDI : alir
    VETERINER ||--o{ ASI_KAYDI : uygular
    EVCIL_HAYVAN ||--o{ RANDEVU : alir
    VETERINER ||--o{ RANDEVU : bakar
    HIZMET ||--o{ RANDEVU : secilir
```

## 6. REST API

REST API aracılığıyla uygulamadaki verilere HTTP istekleri üzerinden erişim sağlanmaktadır. Veriler JSON formatında döndürülmektedir.

| HTTP Metodu | Endpoint | Açıklama |
|---|---|---|
| GET | /api/veterinerler | Aktif veterinerleri listeler. |
| GET | /api/uygun-saatler | Veterinerin uygun saatlerini getirir. |
| GET | /api/asilar/{id} | Üyenin evcil hayvanına ait aşı kayıtlarını getirir. |

### Örnek API İsteği

```text
https://localhost:7230/api/veterinerler
```

### Örnek JSON Yanıtı

```json
[
  {
    "id": 1,
    "adSoyad": "Ahmet Yılmaz",
    "uzmanlikAlani": "Cerrahi"
  },
  {
    "id": 2,
    "adSoyad": "Ömer Koç",
    "uzmanlikAlani": "Dahiliye"
  }
]
```

API işlemlerinde LINQ sorguları ve rol bazlı yetkilendirme kullanılmaktadır. İsteklere uygun olarak HTTP 200, 400 ve 404 durum kodları döndürülmektedir.

## 7. Yapay Zekâ Entegrasyonu (MCP)

Projede, yapay zekâ asistanlarının uygulamanın işlevlerine erişebilmesini sağlayan bir MCP sunucusu geliştirilmiştir.

MCP sunucusu Streamable HTTP protokolü üzerinden çalışmaktadır.

**MCP adresi:**

```text
https://localhost:7230/mcp
```

### MCP Araçları

| Araç | Açıklama |
|---|---|
| uygun_saatler | Belirtilen hizmet ve tarihte uygun veterinerleri ve saatleri listeler. |
| asi_takvimi | Üyenin evcil hayvanına ait aşı kayıtlarını getirir. |
| randevu_olustur | Evcil hayvan için yeni randevu oluşturur. |

MCP sunucusu Basic Authentication ile korunmaktadır. MCP araçlarına üye rolüne sahip kullanıcılar erişebilmektedir.

MVC, REST API ve MCP işlemlerinde ortak servis katmanı kullanılmaktadır.

MCP Inspector aracılığıyla üç aracın temel işlevleri test edilmiştir. Randevu oluşturma, randevunun web sitesinde görüntülenmesi ve çakışan randevuların engellenmesi doğrulanmıştır.

## 8. Güvenlik ve Yetkilendirme

Projede ASP.NET Core Identity kullanılarak kimlik doğrulama ve rol bazlı yetkilendirme uygulanmaktadır.

Admin, Veteriner ve Üye olmak üzere üç farklı kullanıcı rolü bulunmaktadır.

Üyelerin kendilerine ait olmayan evcil hayvanların aşı kayıtlarına erişmesini engellemek için kullanıcı kimliği kontrol edilmektedir.

## 9. Projenin Kurulumu

Projenin çalıştırılabilmesi için .NET 10 SDK gerekmektedir.

GitHub deposunu bilgisayarınıza indirdikten sonra proje klasöründe aşağıdaki komutları çalıştırabilirsiniz.

```bash
dotnet restore
dotnet run
```

Proje Visual Studio üzerinden de çalıştırılabilir.

Uygulama çalıştırıldıktan sonra yönetici hesabıyla klinik, hizmet, veteriner ve çalışma saatleri tanımlanabilir.

## 10. Proje Ekran Görüntüleri

### Ana Sayfa

<!-- Ana sayfa ekran görüntüsü eklenecek. -->

### Admin Paneli

<!-- Admin paneli ekran görüntüsü eklenecek. -->

### Randevu Sistemi

<!-- Randevu ekran görüntüsü eklenecek. -->

### REST API

<!-- REST API ekran görüntüsü eklenecek. -->

### MCP Inspector

<!-- MCP Inspector ekran görüntüsü eklenecek. -->

## 11. Sonuç

Bu proje kapsamında veteriner kliniklerinin yönetim süreçlerini dijital ortama taşıyan bir web uygulaması geliştirilmiştir.

ASP.NET Core MVC, Entity Framework Core, REST API, Identity ve MCP teknolojileri kullanılarak katmanlı, genişletilebilir ve rol bazlı yetkilendirmeye sahip bir uygulama oluşturulması hedeflenmiştir.

---

Sakarya Üniversitesi – Bilgisayar Mühendisliği

2026-2027 Güz Dönemi Web Programlama Projesi
