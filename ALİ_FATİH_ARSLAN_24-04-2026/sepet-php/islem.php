<?php
include 'db.php';
error_reporting(E_ALL);
ini_set('display_errors', 1);

// Sepet Ekleme
if (isset($_POST['sepet_ekle'])) {
    try {
        $stmt = $conn->prepare("INSERT INTO sepet (musteri_adi, durum) VALUES (?, ?)");
        $stmt->execute([$_POST['musteri_adi'], $_POST['durum']]);
        header("Location: index.php");
    } catch (Exception $e) {
        die("Sepet Ekleme Hatası: " . $e->getMessage());
    }
}

// Ürün Ekleme
if (isset($_POST['urun_ekle'])) {
    try {
        $adet = isset($_POST['adet']) ? $_POST['adet'] : 1;
        $stmt = $conn->prepare("INSERT INTO sepet_urun (sepet_id, urun_adi, adet, fiyat) VALUES (?, ?, ?, ?)");
        $stmt->execute([$_POST['sepet_id'], $_POST['urun_adi'], $adet, $_POST['fiyat']]);
        header("Location: index.php?sepet_id=" . $_POST['sepet_id']);
    } catch (Exception $e) {
        die("Ürün Ekleme Hatası: " . $e->getMessage());
    }
}

// Sepet Silme
if (isset($_GET['sepet_sil'])) {
    $stmt = $conn->prepare("DELETE FROM sepet WHERE id = ?");
    $stmt->execute([$_GET['sepet_sil']]);
    header("Location: index.php");
}

// Ürün Silme
if (isset($_GET['urun_sil'])) {
    $stmt = $conn->prepare("DELETE FROM sepet_urun WHERE id = ?");
    $stmt->execute([$_GET['urun_sil']]);
    header("Location: index.php?sepet_id=" . $_GET['sepet_id']);
}
?>