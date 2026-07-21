<?php
require 'db.php';

$nom = $_POST['nom'] ?? '';
$prenom = $_POST['prenom'] ?? '';
$poste = $_POST['poste'] ?? '';
$salaire = $_POST['salaire'] ?? 0;
$date_embauche = $_POST['date_embauche'] ?? '';

if ($nom === '' || $prenom === '' || $poste === '' || $date_embauche === '') {
    echo json_encode(["error" => "Champs manquants"]);
    exit;
}

try {
    $stmt = $pdo->prepare(
        "INSERT INTO employe (nom, prenom, poste, salaire, date_embauche) VALUES (?, ?, ?, ?, ?)"
    );
    $stmt->execute([$nom, $prenom, $poste, $salaire, $date_embauche]);

    echo json_encode(["status" => "success", "id" => $pdo->lastInsertId()]);
} catch (PDOException $e) {
    echo json_encode(["error" => $e->getMessage()]);
}
?>