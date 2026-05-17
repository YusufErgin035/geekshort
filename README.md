# GeekShort URL Kısaltma Servisi

Bu proje, ASP.NET Core MVC kullanılarak geliştirilmiş bir URL kısaltma servisidir. Kullanıcıların uzun URL'leri daha kısa ve yönetilebilir bağlantılara dönüştürmesini sağlar. Bu uygulama 2025 Eylül ayında sonlandırılmıştır

## Teknolojiler

- **Backend:** C#, ASP.NET Core MVC (.NET 9)
- **Veritabanı:** Entity Framework Core (In-Memory Database)
- **Frontend:** HTML, CSS, Bootstrap 5
- **Kimlik Doğrulama:** ASP.NET Core Identity

## Özellikler

- Kullanıcı kaydı ve girişi
- URL kısaltma
- Kısaltılmış URL'leri listeleme

## Kurulum ve Çalıştırma

1.  **Projeyi Klonlayın:**

    ```bash
    git clone <repository-url>
    ```

2.  **Gerekli Paketleri Yükleyin:**
    Proje kök dizinindeyken aşağıdaki komutu çalıştırarak .NET bağımlılıklarını yükleyin:

    ```bash
    dotnet restore
    ```

3.  **Projeyi Çalıştırın:**
    Uygulamayı başlatmak için aşağıdaki komutu kullanın:
    ```bash
    dotnet run
    ```
    Uygulama varsayılan olarak `http://localhost:5135` adresinde çalışacaktır.

## Proje Yapısı

- `/Controllers`: Gelen isteklere yanıt veren ve görünümleri oluşturan denetleyici sınıflarını içerir.
- `/Data`: `DbContext` sınıfını ve veritabanı yapılandırmasını içerir.
- `/Models`: Uygulamanın veri modellerini ve view modellerini içerir.
- `/Views`: Kullanıcı arayüzünü oluşturan Razor görünümlerini içerir.
- `/wwwroot`: CSS, JavaScript ve diğer statik dosyaları içerir.
- `Program.cs`: Uygulamanın başlangıç noktasıdır ve servislerin yapılandırıldığı yerdir.
