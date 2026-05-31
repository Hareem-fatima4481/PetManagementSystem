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
    public partial class ViewpetsForm : Form
    {
        public ViewpetsForm()
        {
            InitializeComponent();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void ViewpetsForm_Load(object sender, EventArgs e)
        {
            LoadAllPets();
        }
        private void LoadAllPets()
        {
            string query = "SELECT " +
                "PetID AS 'ID', " +
                "PetName AS 'Pet Name', " +
                "Species AS 'Species', " +
                "Breed AS 'Breed', " +
                "Age AS 'Age', " +
                "Gender AS 'Gender', " +
                "OwnerName AS 'Owner Name', " +
                "OwnerPhone AS 'Owner Phone', " +
                "AddedDate AS 'Added Date' " +
                "FROM Pets " +
                "ORDER BY PetID DESC";

            DataTable dt = DatabaseHelper.GetData(query);
            dgvPets.DataSource = dt;

            // Total Count Dikhao
            lblTotal.Text = "Total Pets: " + dt.Rows.Count;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (searchText == "")
            {
                MessageBox.Show(
                    "Please enter search text!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtSearch.Focus();
                return;
            }

            string query = "SELECT " +
                "PetID AS 'ID', " +
                "PetName AS 'Pet Name', " +
                "Species AS 'Species', " +
                "Breed AS 'Breed', " +
                "Age AS 'Age', " +
                "Gender AS 'Gender', " +
                "OwnerName AS 'Owner Name', " +
                "OwnerPhone AS 'Owner Phone' " +
                "FROM Pets WHERE " +
                "PetName LIKE '%" + searchText + "%' OR " +
                "Species LIKE '%" + searchText + "%' OR " +
                "OwnerName LIKE '%" + searchText + "%' OR " +
                "Breed LIKE '%" + searchText + "%'";

            DataTable dt = DatabaseHelper.GetData(query);
            dgvPets.DataSource = dt;

            lblTotal.Text = "Search Results: " + dt.Rows.Count;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No pets found!\n" +
                    "Try different search text.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAllPets();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }

