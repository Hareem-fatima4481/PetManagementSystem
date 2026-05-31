using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PetManagementSystem
{
    public partial class AddPetForm : Form
    {
        public AddPetForm()
        {
            InitializeComponent();
        }

        //private void AddPetForm_Load(object sender, EventArgs e)
        //{
           
            
        //}

        //private void btnSave_Click(object sender, EventArgs e)
        //{

           
        //}
        //private void btnBack_Click(object sender, EventArgs e)
        //{
           
        //}
        
        
       

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            string petName = txtPetName.Text.Trim();
            string species = cmbSpecies.SelectedItem.ToString();
            string breed = txtBreed.Text.Trim();
            string ageText = txtAge.Text.Trim();
            string ownerName = txtOwnerName.Text.Trim();
            string ownerPhone = txtOwnerPhone.Text.Trim();

            // Step 2: Gender Check Karo
            string gender = "";
            if (rbMale.Checked)
                gender = "Male";
            else if (rbFemale.Checked)
                gender = "Female";
            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Select Gender");
                return;
            }

            // Step 3: Validation — Khali Fields Check Karo
            if (petName == "")
            {
                MessageBox.Show(
                    "Please enter Pet Name!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtPetName.Focus();
                return;
            }

            if (ownerName == "")
            {
                MessageBox.Show(
                    "Please enter Owner Name!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtOwnerName.Focus();
                return;
            }

            // Step 4: Age Validation
            int age = 0;
            if (ageText != "")
            {
                if (!int.TryParse(ageText, out age))
                {
                    MessageBox.Show(
                        "Age must be a number!\n" +
                        "Example: 2 or 5",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtAge.Focus();
                    return;
                }

                if (age < 0 || age > 100)
                {
                    MessageBox.Show(
                        "Please enter valid Age!\n" +
                        "Age must be between 0 and 100",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtAge.Focus();
                    return;
                }
               
            }
            if (string.IsNullOrWhiteSpace(ageText))
            {
                MessageBox.Show("Enter Age");
                txtAge.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(breed))
            {
                MessageBox.Show("Enter Breed");
                txtBreed.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(ownerPhone))
            {
                MessageBox.Show("Enter Owner Phone");
                txtOwnerPhone.Focus();
                return;
            }

            // Step 5: Database Mein Save Karo
            try
            {
                string query = "INSERT INTO Pets " +
                    "(PetName, Species, Breed, Age, " +
                    "Gender, OwnerName, OwnerPhone) " +
                    "VALUES ('" + petName + "', " +
                    "'" + species + "', " +
                    "'" + breed + "', " +
                    age + ", " +
                    "'" + gender + "', " +
                    "'" + ownerName + "', " +
                    "'" + ownerPhone + "')";

                bool result = DatabaseHelper.ExecuteQuery(query);

                if (result)
                {
                    MessageBox.Show(
                        "🎉 Pet Added Successfully!\n" +
                        "Pet Name: " + petName,
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Form Clear Karo
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            txtPetName.Clear();
            txtBreed.Clear();
            txtAge.Clear();
            txtOwnerName.Clear();
            txtOwnerPhone.Clear();
            cmbSpecies.SelectedIndex = 0;
            rbMale.Checked = true;
            txtPetName.Focus();

        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddPetForm_Load_1(object sender, EventArgs e)
        {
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
    }
}

        

       

        

       
    
