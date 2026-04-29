<?php
$database = "SepetDB";
$user = "sa";
$pass = "";

$tests = [
    "127.0.0.1,56644 (Standard)" => "sqlsrv:server=127.0.0.1,56644;database=$database;TrustServerCertificate=1;Encrypt=0",
    "localhost,56644 (Local)" => "sqlsrv:server=localhost,56644;database=$database;TrustServerCertificate=1;Encrypt=0",
    "localhost\\FATIH (Instance)" => "sqlsrv:server=localhost\\FATIH;database=$database;TrustServerCertificate=1;Encrypt=0",
    "127.0.0.1,56644 (Encrypted)" => "sqlsrv:server=127.0.0.1,56644;database=$database;TrustServerCertificate=1;Encrypt=1",
];

foreach ($tests as $name => $dsn) {
    try {
        echo "Testing $name... ";
        $conn = new PDO($dsn, $user, $pass);
        echo "SUCCESS!\n";
        exit(0);
    } catch (PDOException $e) {
        echo "FAILED: " . $e->getMessage() . "\n";
    }
}
exit(1);
?>
