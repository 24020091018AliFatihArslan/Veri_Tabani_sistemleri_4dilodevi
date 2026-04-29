<?php
error_reporting(E_ALL);
ini_set('display_errors', 1);

$server = "localhost\\FATIH";
$database = "SepetDB";
$user = "sa";
$pass = "";

// 1. Aşama: Eklenti yüklü mü?
if (!extension_loaded('pdo_sqlsrv')) {
    die("HATA: pdo_sqlsrv eklentisi hala aktif değil. php.ini ve ext klasörünü kontrol edin.");
}

try {
    // 2. Aşama: Bağlantı kurulabiliyor mu?
    $conn = new PDO("sqlsrv:server=$server;database=$database;TrustServerCertificate=1;Encrypt=0", null, null);
    $conn->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
    // echo "Tebrikler! Veritabanı bağlantısı başarılı.";
} catch (PDOException $e) {
    die("Bağlantı Hatası: " . $e->getMessage());
}
?>