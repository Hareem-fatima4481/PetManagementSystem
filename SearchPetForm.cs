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
    public partial class SearchPetForm : Form
    {
        public SearchPetForm()
        {
            InitializeComponent();
        }

        private void SearchPetForm_Load(object sender, EventArgs e)
        {
            cmbSearchBy.Items.Add("PetID");
            cmbSearchBy.Items.Add("PetName");
            cmbSearchBy.Items.Add("Species");
            cmbSearchBy.Items.Add("OwnerName");

            cmbSearchBy.SelectedIndex = 0;

            LoadAllPets();
        }
        private void LoadAllPets()
        {
            string query = "SELECT * FROM Pets";

            DataTable dt =
                DatabaseHelper.GetData(query);

            dgvSearch.DataSource = dt;

            lblResults.Text =
                "Results: " + dt.Rows.Count;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter search value.",
                    "Missing Search",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtSearch.Focus();
                return;
            }

            string column =
                cmbSearchBy.SelectedItem.ToString();

            string value =
                txtSearch.Text.Trim();

            string query =
                "SELECT * FROM Pets WHERE " +
                column +
                " LIKE '%" + value + "%'";

            DataTable dt =
                DatabaseHelper.GetData(query);

            dgvSearch.DataSource = dt;

            lblResults.Text =
                "Results: " + dt.Rows.Count;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No matching pets found.",
                    "No Results",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            cmbSearchBy.SelectedIndex = 0;

            LoadAllPets();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
