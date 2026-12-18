# VetKlinik - Veteriner Kliniği Randevu ve Hasta Takip Sistemi

Öğrenci No: B231210581
Ad Soyad: Ayman Shibeika Abdin Mohamed
Ders Grubu: 1.B
GitHub: https://github.com/AymanShibeika/VetKlinikProjesi

Bu proje Web Programlama dersi için hazırlandı. Bir veteriner kliniğinin hizmetlerini, veterinerlerini, hayvan sahiplerini, evcil hayvanlarını ve randevularını yönetir.

Projede ASP.NET Core MVC (.NET 10), Entity Framework Core (SQLite, Code First), ASP.NET Core Identity, Bootstrap 5 ve jQuery kullanıldı. REST API ve MCP sunucusu aynı projenin içindedir.

## 1. Proje Tanıtımı

Sistemde üç rol vardır.

**Admin:** Klinik adını ve çalışma saatlerini düzenler. Hizmetleri (süre ve ücretiyle) ve veterinerleri ekler, düzenler, siler. Veteriner eklerken veterinerin giriş hesabı da açılır, verdiği hizmetler seçilir ve haftalık müsaitlik saatleri girilir. Tüm randevuları görür, onaylar veya reddeder. Hizmet bazında ciro raporunu görür.

**Veteriner:** Sadece kendi randevularını görür. Onay bekleyen randevuyu onaylar veya reddeder, onaylı randevuyu tamamlandı olarak işaretler ve tamamlanan randevuya muayene notu yazar.

**Üye (hayvan sahibi):** Kayıt sayfasından kendisi kayıt olur. Birden fazla evcil hayvan ve bu hayvanların aşı kayıtlarını tutar. Hayvan, hizmet ve veteriner seçerek randevu alır. Seçilen saat dolu ise (hizmet süresi dahil) uyarı görür. Onay bekleyen randevusunu değiştirebilir veya iptal edebilir. Profil sayfasından MCP token üretip bir yapay zeka istemcisini kendi verilerine bağlayabilir.

Randevu kuralları `Services/RandevuServisi.cs` içinde tek yerde yazıldı. MVC sayfaları, REST API ve MCP araçları aynı servisi çağırır.

## 2. Veritabanı (ER Diyagramı)

```mermaid
erDiagram
    Kullanici ||--o{ EvcilHayvan : "sahibi"
    Kullanici ||--o| Veteriner : "giriş hesabı"
    Veteriner }o--o{ Hizmet : "verdiği hizmetler"
    Veteriner ||--o{ Musaitlik : "müsaitlik"
    EvcilHayvan ||--o{ AsiKaydi : "aşılar"
    EvcilHayvan ||--o{ Randevu : ""
    Veteriner ||--o{ Randevu : ""
    Hizmet ||--o{ Randevu : ""

    Kullanici {
        string Id PK
        string AdSoyad
        string Email
        string McpToken
    }
    Klinik {
        int Id PK
        string Ad
        TimeOnly AcilisSaati
        TimeOnly KapanisSaati
    }
    Hizmet {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
    }
    Veteriner {
        int Id PK
        string AdSoyad
        string Uzmanlik
        string KullaniciId FK
    }
    Musaitlik {
        int Id PK
        int VeterinerId FK
        DayOfWeek Gun
        TimeOnly Baslangic
        TimeOnly Bitis
    }
    EvcilHayvan {
        int Id PK
        string Ad
        string Tur
        string Irk
        DateOnly DogumTarihi
        decimal Kilo
        string SahipId FK
    }
    AsiKaydi {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        DateOnly YapildigiTarih
        DateOnly SonrakiDozTarihi
    }
    Randevu {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        DateTime Baslangic
        DateTime Bitis
        decimal Ucret
        RandevuDurumu Durum
        string MuayeneNotu
    }
```

`Kullanici` sınıfı Identity'nin `IdentityUser` sınıfından türetildi; üyeler, veterinerler ve admin aynı tabloda tutulur, rolleri Identity rol tablolarındadır. Bir üyenin birden fazla evcil hayvanı, her hayvanın birden fazla aşı kaydı ve randevusu olabilir. Veteriner ile Hizmet arasında çoka çok ilişki vardır; ara tabloyu (HizmetVeteriner) EF Core kendisi oluşturur. Randevuda `Bitis` alanı `Baslangic + hizmet süresi` olarak kaydedilir ve ücret randevu anındaki hizmet fiyatından kopyalanır. Klinik tablosunda tek satır vardır (ödev tek kliniğe izin veriyor).

## 3. Ekran Görüntüleri

Ana sayfa (klinik bilgisi, hizmetler, veterinerler):

![Ana sayfa](docs/ekran/01-ana-sayfa.png)

Kayıt sayfası (istemci tarafı doğrulama):

![Kayıt](docs/ekran/02-kayit.png)

Admin paneli:

![Admin paneli](docs/ekran/03-admin-panel.png)

Hizmet listesi ve hizmet formunda doğrulama hataları:

![Hizmet listesi](docs/ekran/04-hizmet-listesi.png)
![Hizmet doğrulama](docs/ekran/05-hizmet-dogrulama.png)

Veterinerler ve veteriner formu (hizmet seçimi ve müsaitlik saatleri):

![Veterinerler](docs/ekran/06-veteriner-listesi.png)
![Veteriner formu](docs/ekran/07-veteriner-form-musaitlik.png)

Üyenin hayvanları ve aşı kayıtları:

![Hayvanlarım](docs/ekran/08-hayvanlarim.png)
![Aşı kayıtları](docs/ekran/09-asi-kayitlari.png)

Randevu alma: dolu saat seçilince çakışma uyarısı, sağda API'den jQuery ile gelen uygun saatler:

![Randevu çakışma](docs/ekran/10-randevu-cakisma.png)

Üyenin randevuları ve randevu detayı (muayene notu):

![Randevularım](docs/ekran/11-randevularim.png)
![Randevu detayı](docs/ekran/11b-randevu-detay.png)

Veterinerin onay sayfası:

![Veteriner onay](docs/ekran/13-veteriner-onay.png)

Admin hizmet ciro raporu (sayfa veriyi REST API'den jQuery ile alır):

![Rapor](docs/ekran/12-rapor.png)

## 4. REST API

API controller'ları `Controllers/Api/` klasöründedir. Hepsi entity yerine `Dtos/` klasöründeki sınıfları döner. Giriş gerektiren adreslere giriş yapmadan istek atılırsa giriş sayfasına yönlendirme yerine 401, yetkisi olmayan rol ile istek atılırsa 403 döner.

| Metot ve adres | Yetki | Açıklama | Durum kodları |
|---|---|---|---|
| `GET /api/veterinerler` | herkes | Veterinerler, uzmanlıkları ve verdikleri hizmetler | 200 |
| `GET /api/veterinerler/uygun?hizmetId=&tarih=` | herkes | Seçilen gün için boş saatler (müsaitlik + çakışma LINQ ile filtrelenir) | 200, 400 (eksik parametre veya geçmiş tarih), 404 (hizmet yok) |
| `GET /api/hayvanlar/{id}/asilar` | giriş yapmış kullanıcı | Hayvanın yapılan ve yaklaşan aşıları, sadece kendi hayvanı | 200, 401, 404 (yok veya başkasının) |
| `POST /api/randevular` | Üye | Randevu oluşturur, randevu onay bekler durumunda kaydedilir | 201, 400 (çakışma vb. sebebiyle), 401, 403 |
| `GET /api/randevular/{id}` | Üye | Kendi randevusunun detayı (201 cevabındaki Location adresi) | 200, 401, 404 |
| `GET /api/raporlar/hizmet-ciro?baslangic=&bitis=` | Admin | Hizmet bazında randevu sayısı ve toplam ciro (GroupBy + Sum) | 200, 401, 403 |

Örnek istek:

```
GET /api/veterinerler/uygun?hizmetId=1&tarih=2026-12-09
```

Cevap (200, ilk üç kayıt):

```json
[
  {
    "veterinerId": 1,
    "veterinerAdi": "Dr. Ayşe Yılmaz",
    "baslangic": "2026-12-09T09:00:00"
  },
  {
    "veterinerId": 1,
    "veterinerAdi": "Dr. Ayşe Yılmaz",
    "baslangic": "2026-12-09T09:30:00"
  },
  {
    "veterinerId": 1,
    "veterinerAdi": "Dr. Ayşe Yılmaz",
    "baslangic": "2026-12-09T10:30:00"
  }
]
```

10:00 saati listede yok, çünkü o saatte Dr. Ayşe Yılmaz'ın 30 dakikalık bir randevusu var.

## 5. MCP Sunucusu

Proje `/mcp` adresinde bir MCP sunucusu çalıştırır (ModelContextProtocol.AspNetCore paketi, Streamable HTTP). Her kullanıcı Profil sayfasından kendi token'ını üretir. `Mcp/McpTokenHandler.cs` gelen `Authorization: Bearer <token>` başlığından kullanıcıyı bulur ve araçlar o kullanıcının kimliğiyle çalışır. Bu yüzden bir üye yalnızca kendi hayvanlarını ve randevularını görebilir. Token yoksa veya yanlışsa 401 döner.

| Araç | Yazar mı? | Açıklama |
|---|---|---|
| `hizmetler()` | hayır | Hizmetleri id, süre ve ücretiyle listeler |
| `uygun_saatler(hizmetId, tarih)` | hayır | `RandevuServisi.UygunSaatler` ile boş saatler |
| `asi_takvimi(hayvanAdi)` | hayır | `AsiServisi.AsiTakvimi` ile yapılan ve yaklaşan aşılar, sadece kendi hayvanı |
| `randevularim()` | hayır | Kullanıcının randevuları ve durumları |
| `randevu_olustur(hayvanAdi, hizmetId, veterinerId, baslangic)` | evet | `RandevuServisi.Olustur` ile randevu oluşturur, çakışma varsa sebebini yazar |

Bağlanma adımları (MCP Inspector):

1. Uygulamayı `dotnet run --launch-profile http` ile başlatın.
2. `uye@vetklinik.com` / `sau` ile giriş yapıp sağ üstteki e-posta adresine tıklayın, Profil sayfasında "Yeni token üret" butonuna basın.
3. `npx @modelcontextprotocol/inspector` komutunu çalıştırın.
4. Transport olarak "Streamable HTTP", adres olarak `http://localhost:5132/mcp` girin. Header kısmına `Authorization` ve değer olarak `Bearer <token>` yazıp bağlanın.
5. Tools sekmesinde araçları çalıştırın. Örneğin `asi_takvimi` aracına `Pamuk` yazınca Pamuk'un bir sonraki aşısı görünür.

![Profil sayfası ve MCP token](docs/ekran/14-profil-mcp-token.png)

![MCP Inspector](docs/ekran/16-mcp-inspector.png)

## 6. Çalıştırma

Gerekenler: .NET 10 SDK.

```
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run --launch-profile http
```

Tarayıcıda `http://localhost:5132` adresini açın. Veritabanı SQLite dosyasıdır (`vetklinik.db`), uygulama ilk açılışta eksik migration'ları uygular ve örnek verileri ekler.

Hazır hesaplar (hepsinin şifresi `sau`):

| Rol | E-posta |
|---|---|
| Admin | OGRENCINUMARASI@sakarya.edu.tr |
| Veteriner | ayse@vetklinik.com |
| Veteriner | mehmet@vetklinik.com |
| Üye | uye@vetklinik.com (kedisi Pamuk ve iki aşı kaydı var) |

## 7. Gereksinimlerin Karşılanması

Koddaki her gereksinimin yanında `// Ödev ...` yorumu vardır. Numaralar: Klinik (1), Veteriner (2), Hayvan sahibi ve evcil hayvan (3), Randevu (4), REST API (5), MCP (6), Projeden beklenenler (B).

| Gereksinim | Dosya ve sınıf/metot | Uygulamada nerede görülür |
|---|---|---|
| 1. Klinik çalışma saatleri, hizmet türleri, süre ve ücret | `Models/Klinik.cs`, `Models/Hizmet.cs`, `AdminController.KlinikAyarlari`, `HizmetController` | Admin > Yönetim > Klinik Ayarları ve Hizmetler |
| 1. Tek klinik yeterli | `Data/SeedData.cs` (tek Klinik satırı) | Ana sayfa |
| 2. Veterinerler, uzmanlık alanları ve verdikleri hizmetler | `Models/Veteriner.cs` (Uzmanlik, Hizmetler çoka çok), `VeterinerController` | Admin > Yönetim > Veterinerler |
| 2. Veterinerin müsaitliği, randevu sadece bu saatlerde | `Models/Musaitlik.cs`, `VeterinerController.MusaitlikEkle`, `RandevuServisi.UygunSaatler` ve `Kontrol` | Veteriner Düzenle sayfası; üye Randevu Al sayfasında müsait olmayan saati seçince uyarı |
| 3. Hayvan sahibi kayıt olur, birden fazla hayvanı olur | `HesapController.Kayit`, `EvcilHayvan.SahipId`, `EvcilHayvanController` | Kayıt Ol, Hayvanlarım |
| 3. Hayvanın türü, ırkı, doğum tarihi, kilosu | `Models/EvcilHayvan.cs` | Hayvanlarım > Yeni Hayvan |
| 3. Aşı adı, tarihi, sonraki doz | `Models/AsiKaydi.cs`, `AsiKaydiController` | Hayvanlarım > aşı kaydı bağlantısı |
| 3. Tamamlanan randevu için veteriner notu | `Randevu.MuayeneNotu`, `YonetimRandevuController.NotGir`, `RandevuServisi.NotGir` | Veteriner hesabı > Randevu Yönetimi > Muayene Notu; üye Randevu Detayı |
| 4. Hayvan, hizmet ve veteriner seçerek randevu | `RandevuController.Al`, `ViewModels/RandevuAlVM.cs` | Üye > Randevularım > Randevu Al |
| 4. Çakışmada uyarı (hizmet süresi dahil) | `RandevuServisi.Kontrol` (`Bitis = Baslangic + SureDakika`, çakışma sorgusu), `ModelState.AddModelError` | Randevu Al'da dolu saat seçilince kırmızı uyarı |
| 4. Randevu detayları saklanır | `Models/Randevu.cs` (hizmet, bitiş, ücret, veteriner, hayvan, başlangıç) | Randevu Detayı |
| 4. Onay süreci: önce bekler, admin/veteriner onaylar veya reddeder | `RandevuDurumu` enum, `YonetimRandevuController.Onayla/Reddet/Tamamla`, `RandevuServisi.DurumDegistir` | Randevu Yönetimi (veteriner kendi, admin tümü) |
| 5. REST API ile veritabanı iletişimi | `Controllers/Api/*`, `Views/Admin/Rapor.cshtml` (jQuery) | Admin > Hizmet Ciro Raporu, Randevu Al > Uygun saatleri göster |
| 5. LINQ ile filtreleme | `RandevuServisi.UygunSaatler` (Where + çakışma), `RaporServisi.HizmetCiroRaporu` (GroupBy + Sum) | `/api/veterinerler/uygun`, `/api/raporlar/hizmet-ciro` |
| 5. DTO ve doğru durum kodları | `Dtos/*`, 200/201/400/401/403/404 (bkz. bölüm 4), `Program.cs` cookie olayları | Tarayıcı veya Postman ile API adresleri |
| 6. MCP sunucusu, en az 3 araç, en az biri yazar | `Mcp/VetKlinikAraclari.cs` (5 araç, `randevu_olustur` yazar) | MCP Inspector |
| 6. MCP aynı servis katmanını kullanır | Araçlar `RandevuServisi` ve `AsiServisi`'ni çağırır | Aynı çakışma mesajı MCP'de de gelir |
| 6. MCP korumalı, kullanıcı sadece kendi verisini görür | `Mcp/McpTokenHandler.cs`, `MapMcp("/mcp").RequireAuthorization("Mcp")`, araçlarda `ClaimsPrincipal` | Yanlış token ile 401; başka üyenin token'ı ile Pamuk bulunamaz |
| B. Bootstrap 5, HTML, CSS, JavaScript, jQuery | `Views/Shared/_Layout.cshtml` ve tüm view'lar; jQuery: `Rapor.cshtml`, `Randevu/Al.cshtml` | Tüm sayfalar |
| B. Hizmet, Veteriner, EvcilHayvan, AsiKaydi, Randevu CRUD | `HizmetController`, `VeterinerController`, `EvcilHayvanController`, `AsiKaydiController`, `RandevuController` + `YonetimRandevuController` | Üye randevuyu oluşturur, görür, onaydan önce değiştirir/iptal eder; durumu admin/veteriner günceller |
| B. İstemci ve sunucu tarafı doğrulama | `ViewModels/*` (DataAnnotations), `GecmisTarihOlamazAttribute`, `_ValidationScriptsPartial` + `wwwroot/js/dogrulama-tr.js`, her POST'ta `ModelState.IsValid` | Formlar boş veya hatalı gönderilince |
| B. Admin paneli | `AdminController`, `/Admin` | Admin girişinden sonra Yönetim > Panel |
| B. Kayıt sayfası | `HesapController.Kayit` | Kayıt Ol |
| B. Üç rol; admin öğrencino@sakarya.edu.tr / sau | `Data/SeedData.cs`, `Program.cs` (şifre kuralları gevşetildi) | Bölüm 6'daki hesaplar |
| B. Adres çubuğunda id değiştirerek erişilemez | Üye ve veteriner action'larında sahip filtresi (`SahipId == userId`, `Veteriner.KullaniciId == userId`), API ve MCP'de de aynı | Başka üyenin hayvan id'si yazılınca 404 |
| B. EF Core Code First ve migration | `Data/AppDbContext.cs`, `Migrations/` | `dotnet ef database update` |
| B. ASP.NET Core Identity | `Models/Kullanici.cs` (`IdentityUser`), `Program.cs` (`AddIdentity`) | Giriş, kayıt, roller |
| G. Repoda gizli bilgi yok | Şifresiz SQLite bağlantısı, `.gitignore` (`*.db`, `bin/`, `obj/`), MCP token'ları sadece veritabanında | `appsettings.json` |
| G. En az 10 farklı günde commit | Git geçmişi | GitHub commit listesi |
| T. Rapor | Bu README dosyası | |
