using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PetManagementSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome Admin!";
        }

        private void btnAddPet_Click(object sender, EventArgs e)
        {
            AddPetForm addPet = new AddPetForm();
            addPet.Show();
        }

        private void btnViewPets_Click(object sender, EventArgs e)
        {
            ViewpetsForm viewPets = new ViewpetsForm();
            viewPets.Show();

        }

        private void btnSearchPet_Click(object sender, EventArgs e)
        {
            SearchPetForm searchPet = new SearchPetForm();
            searchPet.Show();
            
        }

        private void btnUpdatePet_Click(object sender, EventArgs e)
        {
            UpdatePetForm updatePet = new UpdatePetForm();
            updatePet.Show();
           
        }

        private void btnDeletePet_Click(object sender, EventArgs e)
        {
            DeletePetForm deletePet = new DeletePetForm();
            deletePet.Show();
           
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Login form wapas dikhao
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }
    }
}
