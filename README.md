# JWT Authentication API

Bu proje, C# ve ASP.NET Core kullanarak JWT (JSON Web Token) kimlik doğrulama sistemi örneğidir.

## Özellikler

- ✅ Kullanıcı kayıt sistemi
- ✅ Kullanıcı giriş sistemi
- ✅ JWT token oluşturma
- ✅ JWT token doğrulama
- ✅ Şifre hashleme (BCrypt)
- ✅ Entity Framework ile veritabanı yönetimi
- ✅ Swagger UI entegrasyonu

## Kurulum

1. Proje dizininde terminali açın
2. Aşağıdaki komutu çalıştırın:

```bash
dotnet run
```

3. Tarayıcınızda `https://localhost:7000/swagger` adresini açarak Swagger UI'ye erişin

## API Endpoints

### 1. Kullanıcı Kayıt
- **POST** `/api/auth/register`
- **Body:**
```json
{
  "email": "user@example.com",
  "password": "123456"
}
```

### 2. Kullanıcı Giriş
- **POST** `/api/auth/login`
- **Body:**
```json
{
  "email": "user@example.com",
  "password": "123456"
}
```

### 3. Korumalı Endpoint (JWT gerekli)
- **GET** `/api/user/profile`
- **Header:** `Authorization: Bearer {your-jwt-token}`

## JWT Token Kullanımı

1. `/api/auth/register` veya `/api/auth/login` endpoint'lerinden JWT token alın
2. Bu token'ı `Authorization` header'ında `Bearer {token}` formatında kullanın
3. Korumalı endpoint'lere erişim sağlayın

## Güvenlik

- Şifreler BCrypt ile hashlenmiştir
- JWT token'lar 7 gün geçerlidir
- Email adresleri benzersiz olmalıdır
- Minimum şifre uzunluğu 6 karakterdir

## Teknik Detaylar

- **Framework:** ASP.NET Core 8.0
- **Database:** In-Memory (Entity Framework)
- **Authentication:** JWT Bearer
- **Password Hashing:** BCrypt
- **API Documentation:** Swagger/OpenAPI
