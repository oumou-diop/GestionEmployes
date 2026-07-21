<?php
require 'db.php';

try {
    $stmt = $pdo->query("SELECT id, nom, prenom, poste, salaire, date_embauche FROM employe");
    $employes = $stmt->fetchAll(PDO::FETCH_ASSOC);
    echo json_encode($employes);
} catch (PDOException $e) {
    echo json_encode(["error" => $e->getMessage()]);
}
?>