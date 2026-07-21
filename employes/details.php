<?php
require 'db.php';

if (!isset($_GET['id'])) {
    echo json_encode(["error" => "Id manquant"]);
    exit;
}

$id = $_GET['id'];

try {
    $stmt = $pdo->prepare("SELECT id, nom, prenom, poste, salaire, date_embauche FROM employe WHERE id = ?");
    $stmt->execute([$id]);
    $employe = $stmt->fetch(PDO::FETCH_ASSOC);

    if ($employe) {
        echo json_encode($employe);
    } else {
        echo json_encode(["error" => "Employé introuvable"]);
    }
} catch (PDOException $e) {
    echo json_encode(["error" => $e->getMessage()]);
}
?>