using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace GestionEmployes3
{
    public class EmployeService
    {
        private static readonly HttpClient client = new HttpClient();
        private readonly string baseUrl = "http://localhost:8000/";

        public async Task<List<Employe>> GetAllAsync()
        {
            var response = await client.GetStringAsync(baseUrl + "list.php");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<Employe>>(response, options);
        }

        public async Task<string> CreateAsync(Employe emp)
        {
            var values = new Dictionary<string, string>
            {
                { "nom", emp.Nom },
                { "prenom", emp.Prenom },
                { "poste", emp.Poste },
                { "salaire", emp.Salaire.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { "date_embauche", emp.DateEmbauche.ToString("yyyy-MM-dd") }
            };
            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync(baseUrl + "create.php", content);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> UpdateAsync(Employe emp)
        {
            var values = new Dictionary<string, string>
            {
                { "id", emp.Id.ToString() },
                { "nom", emp.Nom },
                { "prenom", emp.Prenom },
                { "poste", emp.Poste },
                { "salaire", emp.Salaire.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { "date_embauche", emp.DateEmbauche.ToString("yyyy-MM-dd") }
            };
            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync(baseUrl + "update.php", content);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DeleteAsync(int id)
        {
            var values = new Dictionary<string, string>
            {
                { "id", id.ToString() }
            };
            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync(baseUrl + "delete.php", content);
            return await response.Content.ReadAsStringAsync();
        }
    }
}