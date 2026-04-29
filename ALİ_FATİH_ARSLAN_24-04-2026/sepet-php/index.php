<?php
include 'db.php';
$stats = $conn->query("SELECT 
    (SELECT COUNT(*) FROM sepet WHERE durum='aktif') as aktif_sepet,
    (SELECT COUNT(*) FROM sepet WHERE durum='tamamlandi') as tamamlanan_sepet,
    (SELECT COUNT(*) FROM sepet_urun) as toplam_urun,
    (SELECT SUM(adet * fiyat) FROM sepet_urun) as toplam_ciro
")->fetch(PDO::FETCH_ASSOC);

$sepetler = $conn->query("SELECT * FROM sepet ORDER BY id DESC")->fetchAll(PDO::FETCH_ASSOC);
$selected_sepet = null;
$urunler = [];
if(isset($_GET['sepet_id'])) {
    $stmt = $conn->prepare("SELECT * FROM sepet WHERE id = ?");
    $stmt->execute([$_GET['sepet_id']]);
    $selected_sepet = $stmt->fetch(PDO::FETCH_ASSOC);
    
    $stmt = $conn->prepare("SELECT * FROM sepet_urun WHERE sepet_id = ?");
    $stmt->execute([$_GET['sepet_id']]);
    $urunler = $stmt->fetchAll(PDO::FETCH_ASSOC);
}
?>
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="UTF-8">
    <title>İstiklal Sepet Yönetimi</title>
    <link href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;600&display=swap" rel="stylesheet">
    <style>
        :root { --primary: #6366f1; --secondary: #8b5cf6; --bg: #000000; --glass: rgba(255, 255, 255, 0.05); --glass-border: rgba(255, 255, 255, 0.1); --accent: #ec4899; }
        * { box-sizing: border-box; margin: 0; padding: 0; }
        body { font-family: 'Outfit', sans-serif; background: #000000; color: #f1f5f9; min-height: 100vh; display: flex; flex-direction: column; align-items: center; padding: 50px 20px; overflow-x: hidden; }
        .stats-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 25px; width: 100%; max-width: 1100px; margin-bottom: 40px; }
        .btn-delete { color: #f87171; text-decoration: none; font-weight: 600; font-size: 0.9rem; padding: 10px 15px; border-radius: 12px; transition: all 0.3s; margin-left: 10px; }
        .btn-delete:hover { background: rgba(239, 68, 68, 0.15); transform: translateY(-2px); }
        .stat-card { background: var(--glass); backdrop-filter: blur(25px); padding: 25px; border-radius: 24px; border: 1px solid var(--glass-border); text-align: center; box-shadow: 0 10px 30px -10px rgba(0,0,0,0.5); }
        .stat-value { font-size: 2.2rem; font-weight: 600; color: #fff; margin: 5px 0; }
        .stat-label { color: #94a3b8; font-size: 0.75rem; text-transform: uppercase; letter-spacing: 2px; }
        .container { display: flex; gap: 40px; width: 100%; max-width: 1100px; justify-content: center; flex-wrap: wrap; }
        .panel { background: var(--glass); backdrop-filter: blur(20px); padding: 35px; border-radius: 32px; border: 1px solid var(--glass-border); flex: 1; min-width: 450px; }
        h2 { font-weight: 600; margin-bottom: 30px; font-size: 1.6rem; }
        .form-group { display: flex; gap: 12px; margin-bottom: 30px; background: rgba(0,0,0,0.3); padding: 20px; border-radius: 20px; border: 1px solid var(--glass-border); }
        input, select, button { padding: 14px 18px; border: 1px solid var(--glass-border); border-radius: 14px; background: rgba(255,255,255,0.03); color: white; font-size: 0.95rem; }
        button { background: linear-gradient(135deg, var(--primary), var(--secondary)); border: none; font-weight: 600; cursor: pointer; }
        table { width: 100%; border-collapse: separate; border-spacing: 0 10px; }
        th { text-align: left; padding: 12px 20px; color: #64748b; font-size: 0.8rem; text-transform: uppercase; }
        td { padding: 18px 20px; background: rgba(255,255,255,0.02); border-top: 1px solid var(--glass-border); border-bottom: 1px solid var(--glass-border); }
        td:first-child { border-left: 1px solid var(--glass-border); border-top-left-radius: 16px; border-bottom-left-radius: 16px; }
        td:last-child { border-right: 1px solid var(--glass-border); border-top-right-radius: 16px; border-bottom-right-radius: 16px; }
        .badge { padding: 5px 12px; border-radius: 10px; font-size: 0.75rem; font-weight: 600; }
        .badge-aktif { background: rgba(34, 197, 94, 0.15); color: #4ade80; }
        .badge-tamamlandi { background: rgba(59, 130, 246, 0.15); color: #60a5fa; }
    </style>
</head>
<body>
    <header style="margin-bottom: 40px; text-align: center;">
        <h1 style="font-size: 2.5rem; font-weight: 600;">🏙️ İstiklal <span style="color: var(--primary)">Manager</span></h1>
    </header>

    <div class="stats-grid">
        <div class="stat-card"><div class="stat-label">Aktif</div><div class="stat-value"><?= $stats['aktif_sepet'] ?></div></div>
        <div class="stat-card"><div class="stat-label">Tamamlanan</div><div class="stat-value" style="color: #4ade80;"><?= $stats['tamamlanan_sepet'] ?></div></div>
        <div class="stat-card"><div class="stat-label">Toplam Ürün</div><div class="stat-value" style="color: var(--accent);"><?= $stats['toplam_urun'] ?></div></div>
        <div class="stat-card"><div class="stat-label">Ciro</div><div class="stat-value" style="color: #fcd34d;"><?= number_format($stats['toplam_ciro'], 0, ',', '.') ?> ₺</div></div>
    </div>

    <div class="container">
        <div class="panel">
            <h2>📁 İstiklal Sepet Yönetimi</h2>
            <form action="islem.php" method="POST" class="form-group">
                <input type="text" name="musteri_adi" placeholder="Müşteri" required>
                <select name="durum"><option value="aktif">Aktif</option><option value="tamamlandi">Tamamlandı</option></select>
                <button type="submit" name="sepet_ekle">Ekle</button>
            </form>
            <table>
                <?php foreach($sepetler as $s): ?>
                <tr>
                    <td><strong><?= htmlspecialchars($s['musteri_adi']) ?></strong></td>
                    <td><span class="badge badge-<?= $s['durum'] ?>"><?= $s['durum'] ?></span></td>
                    <td><a href="?sepet_id=<?= $s['id'] ?>" style="color:var(--primary);text-decoration:none;">🔍 Detay</a></td>
                </tr>
                <?php endforeach; ?>
            </table>
        </div>
        <?php if($selected_sepet): ?>
        <div class="panel">
            <h2>📦 Detay (#<?= $selected_sepet['id'] ?>)</h2>
            <form action="islem.php" method="POST" class="form-group">
                <input type="hidden" name="sepet_id" value="<?= $selected_sepet['id'] ?>">
                <input type="text" name="urun_adi" placeholder="Ürün" required>
                <input type="number" name="fiyat" placeholder="Fiyat" required style="width: 80px;">
                <button type="submit" name="urun_ekle">Ekle</button>
            </form>
            <table>
                <thead><tr><th>Ürün</th><th>Adet</th><th>Fiyat</th><th>İşlem</th></tr></thead>
                <tbody>
                    <?php foreach($urunler as $u): ?>
                    <tr>
                        <td><?= htmlspecialchars($u['urun_adi']) ?></td>
                        <td><?= $u['adet'] ?></td>
                        <td><?= number_format($u['fiyat'], 0) ?> ₺</td>
                        <td><a href="islem.php?urun_sil=<?= $u['id'] ?>&sepet_id=<?= $selected_sepet['id'] ?>" style="color:#f87171;text-decoration:none;" onclick="return confirm('Silinsin mi?')">🗑</a></td>
                    </tr>
                    <?php endforeach; ?>
                </tbody>
            </table>
        </div>
        <?php endif; ?>
    </div>
</body>
</html>