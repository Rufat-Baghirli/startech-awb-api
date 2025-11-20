\# StarTech AWB Management API



\## 📋 Layihə Haqqında



StarTech AWB Management API - cargolar üçün paket və manifest idarəetmə sistemidir. Layihə \*\*Client Credentials Flow\*\* autentifikasiya mexanizmi ilə təmin olunmuş RESTful API xidmətidir.



\### 🎯 Əsas Xüsusiyyətlər



\- ✅ \*\*JWT Authentication\*\* - Client Credentials Flow

\- ✅ \*\*Package Management\*\* - Paket yaratma və izləmə

\- ✅ \*\*AWB Manifest\*\* - Uçuş manifestlərinin yaradılması

\- ✅ \*\*FluentValidation\*\* - Məlumat validasiyası

\- ✅ \*\*Swagger/OpenAPI\*\* - İnteraktiv API sənədləşməsi

\- ✅ \*\*Docker Support\*\* - Konteynerləşdirilmiş deployment

\- ✅ \*\*Unit Tests\*\* - Xunit ilə test edilmiş

\- ✅ \*\*Serilog Logging\*\* - Strukturlaşdırılmış log sistemi

\- ✅ \*\*Clean Architecture\*\* - Layered kod strukturu



\## 🏗️ Texnologiyalar



\- \*\*.NET 8.0\*\* - Framework

\- \*\*ASP.NET Core Web API\*\* - REST API

\- \*\*Entity Framework Core\*\* - ORM

\- \*\*PostgreSQL 16\*\* - Production database

\- \*\*InMemory Database\*\* - Testing və development üçün

\- \*\*JWT Bearer Authentication\*\* - Təhlükəsizlik

\- \*\*FluentValidation\*\* - Validasiya

\- \*\*BCrypt.Net\*\* - Password hashing

\- \*\*Serilog\*\* - Logging

\- \*\*Swagger/OpenAPI\*\* - API dokumentasiyası

\- \*\*Docker \& Docker Compose\*\* - Konteynerləşdirmə

\- \*\*xUnit\*\* - Unit testing



\## 📁 Layihə Strukturu



```

StarTechTask/

├── src/

│   ├── Api/                    # Web API layer

│   │   ├── Controllers/        # API kontrollerləri

│   │   ├── Program.cs          # Əsas konfiqurasiya

│   │   └── Dockerfile          # Docker image

│   ├── Application/            # Business logic layer

│   │   ├── Configs/            # Konfiqurasiya sinifləri

│   │   ├── Dtos/               # Data Transfer Objects

│   │   ├── Interfaces/         # Servis interfeyisləri

│   │   └── Validators/         # FluentValidation qaydaları

│   ├── Domain/                 # Domain layer

│   │   └── Entities/           # Database entity-ləri

│   └── Infrastructure/         # Data access layer

│       ├── Data/               # DbContext və migration

│       ├── Security/           # Password hashing

│       ├── Services/           # Servis implementasiyaları

│       └── Seed/               # Database seed data

├── tests/

│   └── StarTechTask.Tests/     # Unit testlər

├── docker-compose.yml          # Docker orchestration

└── README.md                   # Bu fayl

```



\## 🚀 Quraşdırma və İşə Salma



\### Variant 1: Docker ilə (Tövsiyə olunur)



\#### Tələblər

\- Docker Desktop

\- Docker Compose



\#### Addımlar



```bash

\# Repository-ni klonlayın

git clone <repository-url>

cd StarTechTask



\# Docker container-ləri işə salın

docker compose up --build



\# API hazır olduqda:

\# http://localhost:8080/swagger

```



\*\*İlk işə salma zamanı:\*\*

\- PostgreSQL database avtomatik yaradılır

\- Test client credentials avtomatik seed olunur

\- API port 8080-də işə düşür



\### Variant 2: Local Development



\#### Tələblər

\- .NET 8 SDK

\- PostgreSQL 16



\#### Addımlar



```bash

\# Repository-ni klonlayın

git clone <repository-url>

cd StarTechTask



\# PostgreSQL-də database yaradın

createdb startech



\# Connection string-i yeniləyin (appsettings.Development.json)

\# Sonra layihəni işə salın

cd src/Api

dotnet run



\# API hazır: http://localhost:5000/swagger

```



\## 🔐 Test Credentials



Layihə ilə birlikdə test üçün aşağıdaki client credentials seed olunur:



```json

{

&nbsp; "clientId": "test-client",

&nbsp; "clientSecret": "secret123!"

}

```



\## 📚 API İstifadəsi



\### 1. Token Əldə Etmə



\*\*Endpoint:\*\* `POST /connect/token`



\*\*Request:\*\*

```json

{

&nbsp; "clientId": "test-client",

&nbsp; "clientSecret": "secret123!"

}

```



\*\*Response:\*\*

```json

{

&nbsp; "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",

&nbsp; "tokenType": "Bearer",

&nbsp; "expiresIn": 3600

}

```



\### 2. Paket Yaratma



\*\*Endpoint:\*\* `POST /api/packages`



\*\*Headers:\*\*

```

Authorization: Bearer {token}

```



\*\*Request:\*\*

```json

{

&nbsp; "weight": 2.5,

&nbsp; "length": 30,

&nbsp; "width": 20,

&nbsp; "height": 15,

&nbsp; "senderName": "Ali Məmmədov",

&nbsp; "receiverName": "Vəli İsmayılov",

&nbsp; "receiverAddress": "Bakı şəhəri, Yasamal rayonu"

}

```



\*\*Response:\*\*

```json

{

&nbsp; "id": 1,

&nbsp; "weight": 2.5,

&nbsp; "length": 30,

&nbsp; "width": 20,

&nbsp; "height": 15,

&nbsp; "senderName": "Ali Məmmədov",

&nbsp; "receiverName": "Vəli İsmayılov",

&nbsp; "receiverAddress": "Bakı şəhəri, Yasamal rayonu",

&nbsp; "trackingNumber": "UR12345678",

&nbsp; "createdAt": "2025-11-20T10:30:00Z",

&nbsp; "createdByClientId": "guid-here"

}

```



\### 3. Paketləri Siyahıya Alma



\*\*Endpoint:\*\* `GET /api/packages`



\*\*Query Parameters (optional):\*\*

\- `tracking` - Tracking number-a görə filter

\- `sender` - Göndərən adına görə filter

\- `from` - Başlanğıc tarixi

\- `to` - Bitmə tarixi



\*\*Nümunə:\*\*

```

GET /api/packages?sender=Ali\&from=2025-01-01

```



\### 4. Manifest Yaratma



\*\*Endpoint:\*\* `POST /api/manifest/create`



\*\*Headers:\*\*

```

Authorization: Bearer {token}

```



\*\*Request:\*\*

```json

{

&nbsp; "flightNumber": "J2001",

&nbsp; "departureAirport": "GYD",

&nbsp; "arrivalAirport": "IST",

&nbsp; "departureDate": "2025-01-12",

&nbsp; "packageIds": \[1, 2, 3]

}

```



\*\*Response:\*\*

```json

{

&nbsp; "manifestNumber": "AWB-20250112-0001",

&nbsp; "flightNumber": "J2001",

&nbsp; "departureAirport": "GYD",

&nbsp; "arrivalAirport": "IST",

&nbsp; "departureDate": "2025-01-12",

&nbsp; "totalWeight": 7.5,

&nbsp; "packages": \[...],

&nbsp; "createdAt": "2025-11-20T10:30:00Z",

&nbsp; "createdByClientId": "guid-here"

}

```



\### 5. Bütün Manifestləri Əldə Etmə



\*\*Endpoint:\*\* `GET /api/manifest`



\### 6. Manifest Detallı Məlumat



\*\*Endpoint:\*\* `GET /api/manifest/{manifestNumber}`



\## 🧪 Test Etmə



\### Unit Testləri İşə Salma



```bash

cd tests/StarTechTask.Tests

dotnet test

```



\### Test Coverage



Layihə aşağıdakı testləri əhatə edir:

\- ✅ Package Service testləri

\- ✅ Manifest Service testləri

\- ✅ Manifest idempotency testləri



\### Swagger ilə Test



1\. Brauzerdə açın: `http://localhost:8080/swagger`

2\. \*\*Authorize\*\* düyməsini klikləyin

3\. Token əldə edin (`/connect/token`)

4\. Token-i `Bearer {token}` formatında daxil edin

5\. API endpoint-lərini test edin



\## 🔒 Təhlükəsizlik Xüsusiyyətləri



\- ✅ \*\*JWT Authentication\*\* - Bütün endpoint-lər qorumalıdır

\- ✅ \*\*BCrypt Password Hashing\*\* - Client secret-lər hash edilir

\- ✅ \*\*CORS Policy\*\* - Konfiqurasiya olunmuş CORS

\- ✅ \*\*Input Validation\*\* - FluentValidation ilə

\- ✅ \*\*Error Handling\*\* - Strukturlaşdırılmış xəta mesajları



\## 📊 Logging



Layihə \*\*Serilog\*\* ilə strukturlaşdırılmış log sistemi istifadə edir:



\- Console output - Development üçün

\- JSON file output - `logs/` qovluğunda

\- Structured logging - Query və analiz üçün



\## 🐳 Docker Konfiqurasiyası



\### Services



1\. \*\*startech\_db\*\* - PostgreSQL 16 database

2\. \*\*startech\_api\*\* - .NET 8 Web API



\### Health Checks



PostgreSQL health check konfiqurasiya olunub - API database hazır olana qədər gözləyir.



\### Volumes



`startechtask\_pgdata` - Database data persistency üçün



\## 📈 API Status Kodları



| Kod | Məna | İstifadə |

|-----|------|----------|

| 200 | OK | Uğurlu GET sorğuları |

| 201 | Created | Yeni resurs yaradılıb |

| 400 | Bad Request | Validasiya xətası |

| 401 | Unauthorized | Token yoxdur və ya yanlışdır |

| 403 | Forbidden | İcazə yoxdur |

| 404 | Not Found | Resurs tapılmadı |

| 500 | Internal Server Error | Server xətası |



\## 🛠️ Development



\### Yeni Migration Əlavə Etmə



```bash

cd src/Infrastructure

dotnet ef migrations add MigrationName -s ../Api/Api.csproj

```



\### Database Yeniləmə



```bash

cd src/Api

dotnet ef database update --project ../Infrastructure

```



\## 📝 Qeydlər



1\. \*\*Environment Variables\*\*: Docker Compose avtomatik konfiqurasiya edir

2\. \*\*Database Seed\*\*: İlk işə salma zamanı test client avtomatik yaradılır

3\. \*\*Tracking Number\*\*: Format `UR` + 8 rəqəm (məs: UR12345678)

4\. \*\*Manifest Number\*\*: Format `AWB-YYYYMMDD-XXXX`

