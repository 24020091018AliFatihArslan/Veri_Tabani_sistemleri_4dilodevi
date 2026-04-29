# 🚀 Sepet Yönetim Sistemleri: Adım Adım Kurulum Rehberi (Sıfırdan Başlayanlar İçin)

Bu proje; Java, C# WinForms, PHP ve ASP.NET dillerinde yazılmış 4 farklı uygulamanın tek bir SQL Server veritabanı üzerinden nasıl çalıştırılacağını anlatır. Bu rehber, bilgisayarında hiçbir şey kurulu olmayan birinin bile uygulamaları ayağa kaldırabilmesi için hazırlanmıştır.

---

## 🛠 1. Ön Hazırlık: Neler Kurulu Olmalı?

Uygulamaları çalıştırmadan önce bilgisayarınızda şu araçların olduğundan emin olun:
1.  **SQL Server:** Verilerin saklanacağı yer (Örn: SQL Server 2022 Express).
2.  **JDK (Java Development Kit):** Java kodlarını çalıştırmak için (Sürüm 17 veya üzeri).
3.  ** .NET SDK:** C# ve ASP.NET kodlarını çalıştırmak için (Sürüm 6.0, 9.0 veya 10.0).
4.  **PHP:** PHP sayfalarını görüntülemek için (Sürüm 8.0 veya üzeri).
5.  **IIS Express:** ASP.NET uygulamasını bir web sitesi gibi yayınlamak için (Genellikle Visual Studio ile gelir).

---

## 🗄 2. Adım: Veritabanını Hazırlama (SQL Server)

Uygulamalar çalışmadan önce "beyin" olan veritabanını oluşturmalıyız.

1.  **SQL Server Management Studio (SSMS)** açın ve sunucuya bağlanın.
2.  **New Query** butonuna basın ve aşağıdaki kodu yapıştırıp **Execute** deyin:

```sql
-- 1. Veritabanını oluştur
CREATE DATABASE SepetDB;
GO

-- 2. Veritabanını kullan
USE SepetDB;
GO

-- 3. Sepetlerin tutulacağı tabloyu oluştur
CREATE TABLE sepet (
    id INT PRIMARY KEY IDENTITY(1,1),
    musteri_adi NVARCHAR(100),
    olusturma_tarihi DATETIME DEFAULT GETDATE(),
    durum NVARCHAR(50)
);

-- 4. Sepet içindeki ürünlerin tutulacağı tabloyu oluştur
CREATE TABLE sepet_urun (
    id INT PRIMARY KEY IDENTITY(1,1),
    sepet_id INT FOREIGN KEY REFERENCES sepet(id) ON DELETE CASCADE,
    urun_adi NVARCHAR(100),
    adet INT,
    fiyat DECIMAL(18,2)
);
```

> **ÖNEMLİ:** Uygulamalar veritabanına `sa` kullanıcısı ve boş şifreyle bağlanacak şekilde ayarlanmıştır. SQL Server'da bu kullanıcıyı aktif etmeyi unutmayın.

---

## 💻 3. Adım: Uygulamaları Çalıştırma

Her klasör farklı bir dili temsil eder. Sırayla ayağa kaldıralım:

### ☕ A. Java Uygulaması
1.  Terminali (CMD veya PowerShell) açın ve `SepetUygulamasi-java` klasörüne girin.
2.  Kodları derlemek için şu komutu yazın:
    ```bash
    javac -cp ".;mssql-jdbc-13.4.0.jre11.jar" src/sepetuygulamasi/*.java -d build/classes
    ```
3.  Uygulamayı başlatmak için:
    ```bash
    java -cp "build/classes;mssql-jdbc-13.4.0.jre11.jar" sepetuygulamasi.SepetYonetimi
    ```
*Uygulama bir pencere olarak açılacaktır.*

### 🖥 B. C# WinForms Uygulaması
1.  Terminalde `WinFormsApp1-csharp\WinFormsApp1` klasörüne gidin.
2.  Bağımlılıkları yüklemek ve uygulamayı başlatmak için sadece şunu yazın:
    ```bash
    dotnet run
    ```
*Eğer .NET sürüm hatası alırsanız, bilgisayarınızda yüklü olan en güncel .NET sürümünü kullanacak şekilde ayarlanmıştır.*

### 🐘 C. PHP Uygulaması
1.  `sepet-php` klasörüne gidin.
2.  PHP'nin SQL Server'a bağlanabilmesi için `php.ini` dosyasının klasörde olduğundan emin olun.
3.  Sunucuyu başlatmak için:
    ```bash
    php -S localhost:8000 -c php.ini
    ```
4.  Tarayıcınızdan (Chrome/Edge) şu adrese girin: `http://localhost:8000`

### 🌐 D. ASP.NET Web Uygulaması
1.  `WebApplication3-asp\WebApplication3` klasörüne gidin.
2.  IIS Express aracılığıyla yayına almak için:
    ```bash
    iisexpress /path:"%CD%" /port:8081
    ```
3.  Tarayıcınızdan şu adrese girin: `http://localhost:8081/SepetYonetimi.aspx`

---

## 🗄️ Veritabanı Bağlantı Haritası (Nerede, Nasıl Bağlandık?)

Projedeki her uygulama farklı bir yöntemle veritabanına bağlanır. İşte bağlantı noktaları:

### ☕ Java (JDBC)
- **Dosya:** `SepetUygulamasi-java/src/sepetuygulamasi/SepetYonetimi.java`
- **Satır:** 10 (`connStr` değişkeni)
- **Yöntem:** `DriverManager.getConnection(connStr)`
- **Ayar:** `jdbc:sqlserver://localhost\FATIH;databaseName=SepetDB;user=sa;password=;`

### 🖥️ C# WinForms (SqlClient)
- **Dosya:** `WinFormsApp1-csharp/WinFormsApp1/Form1.cs`
- **Satır:** 10 (`connStr` değişkeni)
- **Yöntem:** Windows Authentication (`Trusted_Connection=True`)
- **Ayar:** `Server=localhost\FATIH;Database=SepetDB;Trusted_Connection=True;`

### 🐘 PHP (PDO)
- **Dosya:** `sepet-php/db.php`
- **Satır:** 5-17
- **Yöntem:** PDO sqlsrv sürücüsü (Windows Auth için `null, null` user/pass)
- **Ayar:** `sqlsrv:server=localhost\FATIH;database=SepetDB;TrustServerCertificate=1;`

### 🌐 ASP.NET (WebForms)
- **Dosya 1:** `Web.config` (Satır 4 - `<connectionStrings>`)
- **Dosya 2:** `VeriTabani.cs` (ConfigurationManager ile Web.config'den çeker)
- **Dosya 3:** `SepetYonetimi.aspx` (Satır 6 - Sayfa içi inline kod)
- **Dosya 4:** `SepetYonetimi.aspx.cs` (Satır 12 - Code-behind bağlantısı)
- **Ayar:** `Server=localhost\FATIH;Database=SepetDB;Trusted_Connection=True;`

---
*Keyifli kodlamalar! Bu proje veritabanı yönetim sistemleri dersi için bir tam set örneğidir.*

