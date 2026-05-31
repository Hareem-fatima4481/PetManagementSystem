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
    public partial class DeletePetForm : Form
    {
        public DeletePetForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblOwnerInfo_Click(object sender, EventArgs e)
        {

        }

        private void lblPetNameValue_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtPetID.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter Pet ID.",
                    "Missing ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPetID.Focus();
                return;
            }

            string petID = txtPetID.Text.Trim();

            string query =
                "SELECT * FROM Pets WHERE PetID = " + petID;

            DataTable dt = DatabaseHelper.GetData(query);

            if (dt.Rows.Count > 0)
            {
                lblPetNameValue.Text =
                    dt.Rows[0]["PetName"].ToString();

                lblSpeciesValue.Text =
                    dt.Rows[0]["Species"].ToString();

                lblOwnerValue.Text =
                    dt.Rows[0]["OwnerName"].ToString();

                MessageBox.Show(
                    "Pet found successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "No pet found with this ID.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                ClearData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtPetID.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please search a pet first.",
                    "Missing ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to delete this pet?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string petID = txtPetID.Text.Trim();

                string query =
                    "DELETE FROM Pets WHERE PetID = " + petID;

                bool success =
                    DatabaseHelper.ExecuteQuery(query);

                if (success)
                {
                    MessageBox.Show(
                        "Pet deleted successfully!",
                        "Deleted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearData();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }
        private void ClearData()
        {
            txtPetID.Clear();

            lblPetNameValue.Text = "---";
            lblSpeciesValue.Text = "---";
            lblOwnerValue.Text = "---";

            txtPetID.Focus();
        }
    }
}
