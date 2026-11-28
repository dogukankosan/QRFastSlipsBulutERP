# 📱 QRFastSlips

![License](https://img.shields.io/github/license/dogukankosan/QRFastSlipsBulutERP)
![Stars](https://img.shields.io/github/stars/dogukankosan/QRFastSlipsBulutERP)
![Issues](https://img.shields.io/github/issues/dogukankosan/QRFastSlipsBulutERP)
![Last Commit](https://img.shields.io/github/last-commit/dogukankosan/QRFastSlipsBulutERP)

<img width="1919" height="803" alt="qr" src="https://github.com/user-attachments/assets/98121cc6-6a53-40c9-8d6f-46c3076d4af0" />

> **QRFastSlips**, QR kod okutarak hızlı üretim fişi oluşturmayı ve bu fişleri **Logo Bulut ERP (BulutErp)** sistemine anlık olarak aktarmayı sağlayan bir ASP.NET Core MVC web uygulamasıdır.

---

## 🚀 Özellikler

- 📷 Tarayıcı üzerinden kamera ile QR kod okuma (jsQR)
- 📝 Okutulan QR içeriğinden malzeme kodu, ambar, miktar ve tarih bilgilerini otomatik doldurma
- ⚡ Tek tıkla üretim fişini Logo Bulut ERP'ye gönderme
- 🔐 Logo ERP bağlantı bilgilerinin (client id/secret, kullanıcı adı/şifre vb.) şifrelenmiş olarak saklanması
- 🔄 OAuth access token'ın otomatik yenilenmesi (eşzamanlı isteklerde kilitleme mekanizması ile)
- 👤 Kullanıcı girişi, başarısız deneme sayacı ve hesap kilitleme
- 🚫 Pasife alınan/silinen kullanıcıların oturumunun otomatik sonlandırılması
- 🗄 Data Protection anahtarlarının veritabanında saklanması (uygulama yeniden başlatıldığında cookie/token geçerliliğinin korunması)
- 📜 Her fiş denemesinin (başarılı/başarısız) loglanması

---

## 🗂 Proje Yapısı

```
QRFastSlipsUI/
├── Controllers/
│   ├── AccountController.cs        # Giriş/çıkış, hesap kilitleme
│   ├── QrSlipController.cs         # QR ile fiş oluşturma isteği
│   └── LogoSettingsController.cs   # Logo ERP bağlantı ayarları (Admin)
├── Services/
│   ├── FastProdSlipService.cs      # Logo ERP'ye fiş gönderme, token yönetimi
│   ├── EncryptionService.cs        # Hassas verilerin şifrelenmesi/çözülmesi
│   ├── PasswordHasherService.cs    # Kullanıcı şifrelerinin hash'lenmesi
│   └── DapperXmlKeyRepository.cs   # Data Protection anahtarları (SQL)
├── Middleware/
│   └── ActiveUserCheckMiddleware.cs # Pasif kullanıcı kontrolü
├── Data/                           # Repository arayüzleri ve implementasyonları
├── Models/                         # View model ve DTO'lar
├── Views/                          # Razor view'lar
└── ...
```

---

## 🛠️ Kurulum & Çalıştırma

1. **Projeyi Klonla:**
   ```bash
   git clone https://github.com/dogukankosan/QRFastSlipsBulutERP.git
   cd QRFastSlipsBulutERP
   ```

2. **Bağlantıları Ayarla:**
   - `appsettings.json` içine SQL Server bağlantı cümlenizi ekleyin.

3. **Veritabanını Hazırla:**
   - SSMS ile `Database/QRFastSlipsDB_Setup.sql` dosyasını çalıştırın (veritabanı, tablolar ve varsayılan admin oluşturulur).
   - Varsayılan giriş: `admin` / `Admin123!` — **ilk girişten sonra şifreyi değiştirin.**

4. **Projeyi Visual Studio ile aç ve çalıştır (`F5`):**
   - `admin` kullanıcısı ile giriş yapın.
   - **Ayarlar** ekranından Logo Bulut ERP bağlantı bilgilerinizi girip **Test Et** ile doğrulayın.
   - Bağlantı başarılıysa ayarlar şifrelenerek kaydedilir ve access token alınır.

---

## ⚡ Kullanım Senaryosu

1. Kullanıcı adı/şifre ile sisteme giriş yapılır.
2. **QR Fiş** ekranına gidilir, kamera açılır.
3. Üretimle ilgili QR kod okutulur (`malzemekodu|tarih|ambar|miktar` formatında).
4. Okunan bilgiler forma otomatik doldurulur, kullanıcı kontrol edip gerekirse düzeltir.
5. **Gönder** butonuna basılınca fiş Logo Bulut ERP'ye iletilir.
6. Access token süresi dolmuşsa sistem otomatik olarak yeniler ve isteği tekrar dener.
7. İşlem sonucu (başarılı/başarısız) ekranda gösterilir ve arka planda loglanır.

---

## ⚠️ Notlar

- Bu proje Logo Bulut ERP'nin REST servislerine bağımlıdır; kendi Logo firma/sunucu bilgilerinizle çalışacak şekilde ayarlanmalıdır.
- Hassas alanlar (client secret, şifre vb.) veritabanında şifrelenmiş olarak tutulur; üretim ortamında şifreleme anahtarınızı güvenli bir şekilde yönetin (örn. Azure Key Vault, sertifika tabanlı koruma).
- Admin ayarlar ekranı yalnızca `Admin` rolüne sahip kullanıcılara açıktır.

---

## 🤝 Katkı

Katkı sağlamak için projeyi forklayabilir ve pull request gönderebilirsiniz.

---

## 📄 Lisans

MIT License

---

## 📬 İletişim

- 👨‍💻 Geliştirici: [Doğukan Koşan](https://github.com/dogukankosan)
- 🐞 Öneri/sorun bildirimi: [Issues sekmesi](https://github.com/dogukankosan/QRFastSlipsBulutERP/issues)

---

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-blue?logo=dotnet" alt="dotnet" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC-lightgrey" alt="aspnetcore" />
  <img src="https://img.shields.io/badge/Logo-Bulut%20ERP-orange" alt="logo-erp" />
</p>
