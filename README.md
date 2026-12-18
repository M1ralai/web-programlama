# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- Öğrenci numarası: **b241210046**
- Ad soyad: **Atahan Demirer**
- Ders: **Web Programlama**
- Ders grubu: **1. Öğretim A**
- GitHub: [M1ralai/web-programlama](https://github.com/M1ralai/web-programlama)

Tek bir veteriner kliniğinin hasta kayıtlarını, aşı takvimini ve randevularını yönetmek için geliştirilmiştir. Hasta sahibi randevu alır; ilgili veteriner randevuyu onaylayıp muayene notuyla tamamlar. Yönetici klinik bilgilerini, personeli ve hizmetleri düzenler, gerçekleşen ciroyu rapordan izler.

## Teknolojiler ve yapı

.NET 10, ASP.NET Core MVC, Razor, Entity Framework Core 10.0.15, SQLite, ASP.NET Core Identity, Bootstrap 5.3.3, jQuery ve ModelContextProtocol.AspNetCore 2.4.1 kullanılır. Uygulamanın çalışması için ücretli yapay zekâ servisi veya harici veritabanı gerekmez.

| Dizin | Sorumluluk |
| --- | --- |
| `Controllers/` | MVC sayfaları ve form işlemleri |
| `Controllers/Api/` | DTO döndüren REST API |
| `Models/` | Veritabanı varlıkları ve randevu durumları |
| `ViewModels/` | Form alanları ve doğrulama kuralları |
| `DTOs/` | API ve MCP yanıtları |
| `Data/`, `Migrations/` | EF Core ilişkileri, başlangıç verileri ve migration |
| `Services/` | Yetki, sahiplik, randevu ve raporlama kuralları |
| `Mcp/` | Aynı servisleri çağıran üç MCP aracı |
| `Views/`, `wwwroot/` | Türkçe arayüz, stiller ve JavaScript |

MVC, REST API ve MCP aynı servis katmanına başvurur. Örneğin üç kanaldan gelen randevu oluşturma istekleri de `AppointmentService.Create` metodunu kullanır. Entity nesneleri API yanıtına doğrudan verilmez.

## macOS terminalinden kurulum

.NET 10 SDK kurulu olmalıdır. Node.js yalnızca isteğe bağlı MCP Inspector için gerekir.

```sh
dotnet --info
dotnet tool restore
dotnet restore
dotnet user-secrets set "Seed:AdminEmail" "b241210046@sakarya.edu.tr"
dotnet user-secrets set "Seed:AdminPassword" "sau"
dotnet ef database update
dotnet build
dotnet run --launch-profile http
```

Uygulama adresi: <http://localhost:5080>. İlk açılışta migration uygulanır, `Admin`, `Veterinarian`, `Member` rolleri ve tek klinik kaydı oluşturulur. Başlangıç çalışma saatleri pazartesi–cumartesi 09.00–18.00; pazar kapalıdır. Admin parolası yapılandırılmışsa yönetici hesabı da oluşturulur. Diğer kullanıcılar, hizmetler ve hastalar otomatik eklenmez.

Admin girişi: `b241210046@sakarya.edu.tr`. Ödevin istediği kısa parola yalnızca ilk admin kaydında kabul edilir. Normal üye ve veteriner parolaları en az 8 karakter, büyük harf, küçük harf ve rakam içermelidir. Admin parolası proje dosyalarına kaydedilmez; user-secrets yerel geliştirme içindir. Kurulumdan sonra secret değiştirmek mevcut hesabın parolasını değiştirmez.

Alternatif yapılandırma için `Seed__AdminEmail`, `Seed__AdminPassword` ve `ConnectionStrings__Clinic` ortam değişkenleri kullanılabilir. `appsettings.Local.json` da yerel yapılandırma için okunur ve Git'e eklenmez. Varsayılan veritabanı proje dizinindeki `clinic.db` dosyasıdır.

HTTPS ile yerel çalıştırma:

```sh
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Yerel HTTP adresi geliştirme içindir. Ağ üzerinden yayın yapılacaksa HTTPS, izin verilen hostname'ler ve kalıcı Data Protection anahtarları ayrıca yapılandırılmalıdır.

### Veritabanı işlemleri

```sh
dotnet ef migrations list
dotnet ef database update
# Model değişikliği yapıldıktan sonra:
dotnet ef migrations add DegisiklikAdi
```

Migration dosyaları depodadır. SQLite dosyası, `bin/`, `obj/`, tokenlar ve yerel parolalar depoya dahil edilmez. Mevcut veritabanını silmeden önce yedek alınmalıdır.

## Kullanım ve yetkiler

| Rol | İşlemler |
| --- | --- |
| Üye | Kayıt/giriş, birden fazla hayvan kaydı, kendi aşı geçmişi, uygun saat sorgusu, randevu oluşturma ve gelecekteki bekleyen randevuyu düzenleme/silme |
| Veteriner | Kendisine atanmış randevular, onay/ret, muayeneyi tamamlama, onaylı veya tamamlanmış randevusundaki hastanın aşı kayıtları |
| Admin | Klinik ve çalışma saatleri, hizmetler, veteriner hesapları, uzmanlıklar, müsaitlikler, hasta/aşı/randevu yönetimi ve ciro raporu |

İlk kullanım sırası:

1. Admin olarak **Yönetim** ekranından klinik bilgilerini düzenleyin.
2. Hizmet ve uzmanlık ekleyin; veteriner hesabı oluşturup verebildiği hizmetleri seçin.
3. Veterinere klinik saatleri içinde haftalık müsaitlik tanımlayın.
4. Üye kaydı oluşturup hayvan ekleyin. **Randevu oluştur** ekranında hizmet, tarih, veteriner ve uygun saati seçin.
5. Veteriner hesabıyla randevuyu onaylayın. Randevu başladıktan sonra muayene notu girerek tamamlayın.

Hizmet veya veterinerin geçmiş kaydı korunur; pasife alınan kayıt yeni rezervasyonlarda kullanılamaz. Randevu/aşı geçmişi bulunan hayvan silinemez. Tamamlanan randevular üyeler tarafından değiştirilemez. Başka bir kullanıcının ID'sini URL'ye yazmak, o kayda erişim sağlamaz.

## Randevu kuralları

Başlangıçlar 15 dakikalık aralıklarla sunulur. Hizmetin tüm süresi hem kliniğin hem veterinerin çalışma saatlerine sığmalıdır. Geçmişe veya bir yıldan ileriye rezervasyon yapılamaz. Zamanlar `Europe/Istanbul` saat diliminde değerlendirilir; API'ye Türkiye yerel saati, saat dilimi eki olmadan gönderilir.

Çakışma koşulu:

```text
newStart < existingEnd && newEnd > existingStart
```

`Pending` ve `Approved` kayıtlar saati kapatır. `Rejected` kayıtlar uygunluk hesabına katılmaz. Güncellemede kaydın kendisi hariç tutulur. Aynı hizmet korunuyorsa eski fiyat ve süre değişmez; başka hizmet seçilirse yeni hizmetin o andaki fiyatı ve süresi alınır.

```mermaid
stateDiagram-v2
    [*] --> Pending: Randevu oluştur
    Pending --> Approved: Onayla
    Pending --> Rejected: Reddet
    Approved --> Completed: Muayene notuyla tamamla
```

Eşzamanlı yazımlar `WriteGate` içindeki tek `SemaphoreSlim` ile sıralanır. Çakışma kontrolü ile kayıt aynı kilit içinde yapılır; çalışma saatlerini ve müsaitlikleri değiştiren işlemler de bu kilidi kullanır. Bu çözüm **tek uygulama süreci** içindir. Aynı SQLite dosyasına yazan ikinci uygulama instance'ı veya uygulama dışı yazımlar bu korumaya dahil değildir.

Parasal alanlar C# tarafında `decimal`, SQLite tarafında tam sayı kuruş olarak tutulur. Ciro yalnızca tamamlanmış randevuların kendi fiyatlarından hesaplanır. SQLite'ın `decimal` toplama kısıtlaması nedeniyle rapordaki parasal toplam, seçilen veriler üzerinde LINQ ile alınır.

## Veritabanı ilişkileri

```mermaid
erDiagram
    ApplicationUser ||--o{ Pet : owns
    ApplicationUser ||--o| Veterinarian : account
    Clinic ||--o{ ClinicWorkingHour : hours
    Veterinarian ||--o{ VeterinarianAvailability : availability
    Veterinarian }o--o{ Service : provides
    Veterinarian }o--o{ Specialty : specializes
    Pet ||--o{ VaccinationRecord : vaccination
    Pet ||--o{ Appointment : appointments
    Veterinarian ||--o{ Appointment : examines
    Service ||--o{ Appointment : booked_service
    ApplicationUser {
        string Id PK
        string FullName
        string Email
    }
    Clinic {
        int Id PK
        string Name
        string Address
        string Phone
    }
    ClinicWorkingHour {
        int Id PK
        int ClinicId FK
        int DayOfWeek
        time StartTime
        time EndTime
    }
    Veterinarian {
        int Id PK
        string UserId FK
        string Description
        bool IsActive
    }
    VeterinarianAvailability {
        int Id PK
        int VeterinarianId FK
        int DayOfWeek
        time StartTime
        time EndTime
    }
    Service {
        int Id PK
        string Name
        string Description
        int DurationMinutes
        decimal Price
        bool IsActive
    }
    Specialty {
        int Id PK
        string Name
    }
    Pet {
        int Id PK
        string OwnerId FK
        string Name
        string Species
        string Breed
        date BirthDate
        decimal Weight
    }
    VaccinationRecord {
        int Id PK
        int PetId FK
        string VaccineName
        date VaccinationDate
        date NextDoseDate
    }
    Appointment {
        int Id PK
        int PetId FK
        int VeterinarianId FK
        int ServiceId FK
        datetime StartTime
        int DurationMinutes
        decimal Price
        int Status
        string ExaminationNote
        datetime CreatedAt
    }
```

Veteriner–hizmet ve veteriner–uzmanlık ilişkileri EF Core ara tablolarıyla kurulur. Identity kullanıcı/rol tabloları bu şemaya ek olarak bulunur. Veteriner hesabı ve gün bazlı saat kayıtlarında benzersiz index vardır. Randevu sorguları veteriner, başlangıç ve durum index'ini kullanır. İlişkilerde `Restrict` silme davranışı geçmiş kayıtların dolaylı olarak silinmesini engeller.

## REST API

| Metot | Adres | Erişim |
| --- | --- | --- |
| POST | `/api/auth/token` | E-posta/parola ile kullanıcıya bağlı token |
| GET | `/api/veterinarians?serviceId=1` | Herkes; `serviceId` isteğe bağlı |
| GET | `/api/appointments/available?serviceId=1&date=2026-12-18` | Giriş yapan kullanıcı |
| POST | `/api/appointments` | Üye veya admin |
| GET | `/api/appointments/{id}` | Sahibi, atanmış veteriner veya admin |
| GET | `/api/pets/{id}/vaccinations` | Sahibi, yetkili veteriner veya admin |
| GET | `/api/reports/services` | Admin |

Randevu formu uygun veterinerleri ve saatleri JavaScript ile API'den yükler. Rapor ekranı da `/api/reports/services` yanıtını kullanır. Başarılı oluşturma `201 Created` ve `Location` başlığı döndürür. Geçersiz veri `400`, giriş eksikliği `401`, rol engeli `403`, bulunamayan/başkasına ait kayıt `404`, çakışma `409` döndürür.

MVC formlarında antiforgery zorunludur. Cookie ile API'ye yazarken `X-CSRF-TOKEN` başlığı gerekir. Bearer ile yapılan isteklerde token doğrulanır; cookie CSRF muafiyeti yalnızca geçerli bearer kimliği için uygulanır. Yeni kayıtların rolü sunucuda `Member` olarak belirlenir; formdan rol veya sahiplik yükseltilemez.

### Örnek istek ve yanıt

Aşağıdaki randevu oluşturma isteği ve yanıtı 17 Aralık 2026 tarihindeki yerel çalıştırmadan alınmıştır. Yeni kurulumda kendi kayıt numaralarınızı, erişim token'ınızı ve gelecekteki bir tarihi kullanın.

```http
POST /api/appointments
Authorization: Bearer <TOKEN>
Content-Type: application/json

{"petId":1,"serviceId":1,"veterinarianId":1,"startTime":"2026-12-18T10:00:00"}
```

Başarılı yanıt: `201 Created`.

```json
{
  "id": 1,
  "petId": 1,
  "petName": "Pamuk",
  "veterinarianId": 1,
  "veterinarianName": "Deniz Yılmaz",
  "serviceName": "Genel Muayene",
  "startTime": "2026-12-18T10:00:00",
  "durationMinutes": 30,
  "price": 500,
  "status": "Pending",
  "examinationNote": ""
}
```

Diğer istek/yanıt örnekleri: [REST API örnekleri](docs/api-ornekleri.md).

## MCP bağlantısı

MCP adresi: `http://localhost:5080/mcp`. Streamable HTTP ve stateless çalışma kullanılır. Endpoint yalnızca Identity bearer token kabul eder; tarayıcıda giriş yapmış olmak tek başına MCP erişimi sağlamaz.

| Araç | Parametreler | Sonuç |
| --- | --- | --- |
| `uygun_saatler` | `hizmetId`, `tarih` (`yyyy-MM-dd`) | Hizmeti sunan veterinerlerin uygun saatleri |
| `asi_takvimi` | `hayvanAdi`, isteğe bağlı `hayvanId` | Kendi hayvanının geçmiş, yaklaşan ve geciken aşıları |
| `randevu_olustur` | `hayvanId`, `hizmetId`, `veterinerId`, `tarihSaat` (`yyyy-MM-ddTHH:mm`) | Veritabanına kaydedilen `Pending` randevu |

Aynı isimde birden fazla hayvan varsa araç adayları döndürür; `hayvanId` ile tekrar çağrılabilir. Başka kullanıcının hayvanı seçilemez. İş kuralı hataları `isError: true` ve anlaşılır bir mesajla döner.

Token almak için bir üye hesabının e-posta ve parolasını JSON gövdesiyle gönderin:

```http
POST /api/auth/token
Content-Type: application/json

{"email":"KENDI_UYE_EPOSTANIZ","password":"KENDI_PAROLANIZ"}
```

Yanıttaki `accessToken`, `Authorization: Bearer <accessToken>` başlığına konur. Erişim token'ı 30 dakika geçerlidir. Süresi dolunca yeniden giriş yapılır; bu projede refresh endpoint'i sunulmaz. Kullanıcının varlığı, security stamp'i ve veteriner hesabının aktifliği isteklerde kontrol edilir.

Inspector kurulumu ve gerçek araç çağrıları: [MCP kullanım örnekleri](docs/mcp-ornekleri.md).

## Ekran görüntüleri

Görseller çalışan uygulamadan, örnek kullanıcı ve hasta kayıtlarıyla alınmıştır. Bu örnek veriler depoya dahil değildir.

| Ana sayfa | Yönetim |
| --- | --- |
| ![Ana sayfa](docs/screenshots/ana-sayfa.jpg) | ![Admin paneli](docs/screenshots/admin-paneli.jpg) |

| Randevu formu | Aşı takibi |
| --- | --- |
| ![Randevu formu](docs/screenshots/randevu-formu.jpg) | ![Aşı takibi](docs/screenshots/asi-takibi.jpg) |

![Randevular](docs/screenshots/randevular.jpg)
![Ciro raporu](docs/screenshots/raporlar.jpg)
![MCP Inspector](docs/screenshots/mcp-inspector.jpg)

## Doğrulama

17 Aralık 2026 tarihinde boş SQLite veritabanına migration, üyelik/giriş, rol ve sahiplik kontrolleri, CRUD, geçersiz veri, randevu çakışmaları, çalışma saati sınırları, fiyat/süre korunması, REST API ve MCP akışları Bruno CLI ile kontrol edildi. İlk kapsamlı çalıştırmada 113 isteğin, 147 assertion'ın ve 9 MCP kontrolünün tamamı geçti. Ek kontrolde aynı saate gelen iki eşzamanlı isteğin yalnızca biri kaydedildi; diğeri `409` aldı. Geçmiş tarihli örnek randevuyla muayene tamamlama ve 500 TL ciro doğrulandı. Tarayıcıda randevu oluşturma, raporlama ve mobil/masaüstü görünüm incelendi.

Projeye test projesi, test dosyası, Bruno koleksiyonu veya çalışma notu eklenmemiştir. Bu kontrollerin kayıtları geliştirme ortamında depo dışında tutulur.

## Kaynaklar

- [ASP.NET Core Identity ve bearer token](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-api-authorization?view=aspnetcore-10.0)
- [MCP C# SDK 2.4.1: HTTP bağlamı ve kullanıcı kimliği](https://github.com/modelcontextprotocol/csharp-sdk/blob/v2.4.1/docs/concepts/httpcontext/httpcontext.md)
- [MCP Inspector](https://github.com/modelcontextprotocol/inspector)
