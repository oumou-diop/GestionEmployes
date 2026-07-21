<?php
require 'db.php';

$id = $_POST['id'] ?? '';

if ($id === '') {
    echo json_encode(["error" => "Id manquant"]);
    exit;
}

try {
    $stmt = $pdo->prepare("DELETE FROM employe WHERE id = ?");
    $stmt->execute([$id]);

    echo json_encode(["status" => "success"]);
} catch (PDOException $e) {
    echo json_encode(["error" => $e->getMessage()]);
}
?>