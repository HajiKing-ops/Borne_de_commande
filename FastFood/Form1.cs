using FastFood.Config;
using MySql.Data.MySqlClient;
namespace FastFood
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTesterConnexion_Click(object sender, EventArgs e)
        {
            try
            {
               
                using (var connexion = Database.GetConnection())
                {
                    connexion.Open();
                    MessageBox.Show("Connexion ressie");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed" + ex.Message);

            }
        }
    }
}
