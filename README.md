# 🚀 TechShop API

Bu proje, modern yazılım geliştirme standartlarına uygun olarak geliştirilmiş, ölçeklenebilir ve modüler bir **.NET 8 Web API** projesidir. **N-Tier Architecture** (Katmanlı Mimari) prensipleri benimsenmiş olup, **Docker** üzerinde çalışmaya tam uyumludur.

## 🛠 Kullanılan Teknolojiler ve Mimari

Bu projede sektör standartlarına uygun aşağıdaki teknolojiler ve desenler kullanılmıştır:

* **Backend:** .NET 8 (Core)
* **Veritabanı:** PostgreSQL 16
* **ORM:** Entity Framework Core (Code-First yaklaşımı)
* **Mimari:** N-Tier Architecture (Controller - Service - Repository - DTO)
* **Güvenlik:** JWT (JSON Web Token) Authentication & Authorization
* **Validasyon:** FluentValidation
* **Nesne Eşleme:** AutoMapper
* **Loglama:** Log4Net (XML Config & Rolling File - Console & File Logging)
* **Hata Yönetimi:** Global Exception Handling (`IExceptionHandler` ile merkezi hata yakalama)
* **Deployment:** Docker & Docker Compose

## 🐳 Kurulum ve Çalıştırma (Docker ile)

Projeyi bilgisayarınızda çalıştırmak için **Docker Desktop** uygulamasının yüklü olması yeterlidir.

### 1. Projeyi Ayağa Kaldırın
Terminali proje dizininde açın ve aşağıdaki komutu çalıştırın. Bu komut hem API'yi hem de PostgreSQL veritabanını hazırlar:

```bash
docker-compose up --build