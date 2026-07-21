using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace GestionEmployes3
{
    public partial class MainWindow : Window
    {
        private readonly EmployeService service = new EmployeService();
        private Employe employeSelectionne = null;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += async (s, e) => await ChargerEmployes();
        }

        private async Task ChargerEmployes()
        {
            try
            {
                var liste = await service.GetAllAsync();
                dgEmployes.ItemsSource = liste;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void ViderFormulaire()
        {
            txtNom.Text = "";
            txtPrenom.Text = "";
            txtPoste.Text = "";
            txtSalaire.Text = "";
            dpDateEmbauche.SelectedDate = null;
            employeSelectionne = null;
        }

        private bool ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtPoste.Text) ||
                string.IsNullOrWhiteSpace(txtSalaire.Text) ||
                dpDateEmbauche.SelectedDate == null)
            {
                MessageBox.Show("Merci de remplir tous les champs.");
                return false;
            }

            if (!decimal.TryParse(txtSalaire.Text, out _))
            {
                MessageBox.Show("Le salaire doit être un nombre valide (ex: 450000.00).");
                return false;
            }

            return true;
        }

        // AJOUTER
        private async void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ValiderFormulaire()) return;

            var emp = new Employe
            {
                Nom = txtNom.Text,
                Prenom = txtPrenom.Text,
                Poste = txtPoste.Text,
                Salaire = decimal.Parse(txtSalaire.Text, System.Globalization.CultureInfo.InvariantCulture),
                DateEmbauche = dpDateEmbauche.SelectedDate.Value
            };

            try
            {
                await service.CreateAsync(emp);
                await ChargerEmployes();
                ViderFormulaire();
                MessageBox.Show("Employé ajouté !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // MODIFIER
        private async void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (employeSelectionne == null)
            {
                MessageBox.Show("Sélectionne d'abord un employé dans le tableau.");
                return;
            }

            if (!ValiderFormulaire()) return;

            employeSelectionne.Nom = txtNom.Text;
            employeSelectionne.Prenom = txtPrenom.Text;
            employeSelectionne.Poste = txtPoste.Text;
            employeSelectionne.Salaire = decimal.Parse(txtSalaire.Text, System.Globalization.CultureInfo.InvariantCulture);
            employeSelectionne.DateEmbauche = dpDateEmbauche.SelectedDate.Value;

            try
            {
                await service.UpdateAsync(employeSelectionne);
                await ChargerEmployes();
                ViderFormulaire();
                MessageBox.Show("Employé modifié !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // SUPPRIMER
        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (employeSelectionne == null)
            {
                MessageBox.Show("Sélectionne d'abord un employé dans le tableau.");
                return;
            }

            var confirmation = MessageBox.Show(
                $"Supprimer {employeSelectionne.Nom} {employeSelectionne.Prenom} ?",
                "Confirmation", MessageBoxButton.YesNo);

            if (confirmation != MessageBoxResult.Yes) return;

            try
            {
                await service.DeleteAsync(employeSelectionne.Id);
                await ChargerEmployes();
                ViderFormulaire();
                MessageBox.Show("Employé supprimé !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // ACTUALISER
        private async void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            await ChargerEmployes();
            ViderFormulaire();
        }

        // Quand on clique une ligne du tableau, remplir le formulaire
        private void dgEmployes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgEmployes.SelectedItem is Employe emp)
            {
                employeSelectionne = emp;
                txtNom.Text = emp.Nom;
                txtPrenom.Text = emp.Prenom;
                txtPoste.Text = emp.Poste;
                txtSalaire.Text = emp.Salaire.ToString(System.Globalization.CultureInfo.InvariantCulture);
                dpDateEmbauche.SelectedDate = emp.DateEmbauche;
            }
        }
    }
}