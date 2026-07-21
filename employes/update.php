<?php
require 'db.php';

$id = $_POST['id'] ?? '';
$nom = $_POST['nom'] ?? '';
$prenom = $_POST['prenom'] ?? '';
$poste = $_POST['poste'] ?? '';
$salaire = $_POST['salaire'] ?? 0;
$date_embauche = $_POST['date_embauche'] ?? '';

if ($id === '' || $nom === '' || $prenom === '' || $poste === '' || $date_embauche === '') {
    echo json_encode(["error" => "Champs manquants"]);
    exit;
}

try {
    $stmt = $pdo->prepare(
        "UPDATE employe SET nom = ?, prenom = ?, poste = ?, salaire = ?, date_embauche = ? WHERE id = ?"
    );
    $stmt->execute([$nom, $prenom, $poste, $salaire, $date_embauche, $id]);

    echo json_encode(["status" => "success"]);
} catch (PDOException $e) {
    echo json_encode(["error" => $e->getMessage()]);
}
?>
