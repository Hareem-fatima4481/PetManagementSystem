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
    public partial class UpdatePetForm : Form
    {
        public UpdatePetForm()
        {
            InitializeComponent();
        }

        private void lblPetID_Click(object sender, EventArgs e)
        {

        }

        private void UpdatePetForm_Load(object sender, EventArgs e)
        {
            cmbSpecies.Items.Clear();
            cmbSpecies.Items.Add("Dog");
            cmbSpecies.Items.Add("Cat");
            cmbSpecies.Items.Add("Bird");
            cmbSpecies.Items.Add("Fish");
            cmbSpecies.Items.Add("Rabbit");
            cmbSpecies.Items.Add("Hamster");
            cmbSpecies.Items.Add("Turtle");
            cmbSpecies.Items.Add("Other");
            cmbSpecies.SelectedIndex = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string petID = txtPetID.Text.Trim();

            if (petID == "")
            {
                MessageBox.Show(
                    "Please enter Pet ID!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPetID.Focus();
                return;
            }

            string query = "SELECT * FROM Pets WHERE PetID = " + petID;
            DataTable dt = DatabaseHelper.GetData(query);

            if (dt.Rows.Count > 0)
            {
                // Data form mein fill karo
                txtPetName.Text = dt.Rows[0]["PetName"].ToString();
                cmbSpecies.Text = dt.Rows[0]["Species"].ToString();
                txtBreed.Text = dt.Rows[0]["Breed"].ToString();
                txtAge.Text = dt.Rows[0]["Age"].ToString();
                txtOwnerName.Text = dt.Rows[0]["OwnerName"].ToString();
                txtOwnerPhone.Text = dt.Rows[0]["OwnerPhone"].ToString();

                // Gender set karo
                if (dt.Rows[0]["Gender"].ToString() == "Male")
                    rbMale.Checked = true;
                else
                    rbFemale.Checked = true;

                MessageBox.Show(
                    "Pet found! You can now update the details.",
                    "Pet Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "No pet found with ID: " + petID,
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                ClearForm();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            txtPetID.Clear();
            txtPetName.Clear();
            txtBreed.Clear();
            txtAge.Clear();
            txtOwnerName.Clear();
            txtOwnerPhone.Clear();
            cmbSpecies.SelectedIndex = 0;
            rbMale.Checked = true;
            txtPetID.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string petID = txtPetID.Text.Trim();
            string petName = txtPetName.Text.Trim();
            string species = cmbSpecies.SelectedItem.ToString();
            string breed = txtBreed.Text.Trim();
            string ageText = txtAge.Text.Trim();
            string ownerName = txtOwnerName.Text.Trim();
            string ownerPhone = txtOwnerPhone.Text.Trim();
            string gender = rbMale.Checked ? "Male" : "Female";

            // Validation
            if (petID == "")
            {
                MessageBox.Show(
                    "Please search a pet first!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (petName == "")
            {
                MessageBox.Show(
                    "Please enter Pet Name!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPetName.Focus();
                return;
            }

            if (ownerName == "")
            {
                MessageBox.Show(
                    "Please enter Owner Name!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtOwnerName.Focus();
                return;
            }

            // Age Validation
            int age = 0;
            if (ageText != "")
            {
                if (!int.TryParse(ageText, out age))
                {
                    MessageBox.Show(
                        "Age must be a number!",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtAge.Focus();
                    return;
                }
            }

            // Confirm Update
            DialogResult result = MessageBox.Show(
                "Are you sure you want to update\n" +
                "Pet: " + petName + " (ID: " + petID + ")?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query =
                    "UPDATE Pets SET " +
                    "PetName = '" + petName + "', " +
                    "Species = '" + species + "', " +
                    "Breed = '" + breed + "', " +
                    "Age = " + age + ", " +
                    "Gender = '" + gender + "', " +
                    "OwnerName = '" + ownerName + "', " +
                    "OwnerPhone = '" + ownerPhone + "' " +
                    "WHERE PetID = " + petID;

                bool success = DatabaseHelper.ExecuteQuery(query);

                if (success)
                {
                    MessageBox.Show(
                        "✅ Pet Updated Successfully!\n" +
                        "Pet: " + petName,
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    ClearForm();
                }
            }
        }
    }
}
