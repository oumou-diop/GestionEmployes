using System;
using System.Text.Json.Serialization;

namespace GestionEmployes3
{
    public class Employe
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nom")]
        public string Nom { get; set; }

        [JsonPropertyName("prenom")]
        public string Prenom { get; set; }

        [JsonPropertyName("poste")]
        public string Poste { get; set; }

        [JsonPropertyName("salaire")]
        [JsonConverter(typeof(DecimalStringConverter))]
        public decimal Salaire { get; set; }

        [JsonPropertyName("date_embauche")]
        public DateTime DateEmbauche { get; set; }
    }
}