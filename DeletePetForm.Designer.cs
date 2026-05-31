namespace PetManagementSystem
{
    partial class DeletePetForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblOwnerValue = new System.Windows.Forms.Label();
            this.lblOwnerInfo = new System.Windows.Forms.Label();
            this.lblSpeciesValue = new System.Windows.Forms.Label();
            this.lblSpeciesInfo = new System.Windows.Forms.Label();
            this.lblPetNameValue = new System.Windows.Forms.Label();
            this.lblPetInfo = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtPetID = new System.Windows.Forms.TextBox();
            this.lblPetID = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.DarkBlue;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(534, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(155, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(173, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Delete Pet";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.btnBack);
            this.pnlMain.Controls.Add(this.btnClear);
            this.pnlMain.Controls.Add(this.btnDelete);
            this.pnlMain.Controls.Add(this.lblOwnerValue);
            this.pnlMain.Controls.Add(this.lblOwnerInfo);
            this.pnlMain.Controls.Add(this.lblSpeciesValue);
            this.pnlMain.Controls.Add(this.lblSpeciesInfo);
            this.pnlMain.Controls.Add(this.lblPetNameValue);
            this.pnlMain.Controls.Add(this.lblPetInfo);
            this.pnlMain.Controls.Add(this.btnSearch);
            this.pnlMain.Controls.Add(this.txtPetID);
            this.pnlMain.Controls.Add(this.lblPetID);
            this.pnlMain.Location = new System.Drawing.Point(25, 66);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(481, 330);
            this.pnlMain.TabIndex = 1;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.DarkBlue;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(319, 264);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(150, 40);
            this.btnBack.TabIndex = 12;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Goldenrod;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(164, 264);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Crimson;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(8, 264);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 40);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblOwnerValue
            // 
            this.lblOwnerValue.AutoSize = true;
            this.lblOwnerValue.BackColor = System.Drawing.Color.Transparent;
            this.lblOwnerValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOwnerValue.ForeColor = System.Drawing.Color.Crimson;
            this.lblOwnerValue.Location = new System.Drawing.Point(229, 168);
            this.lblOwnerValue.Name = "lblOwnerValue";
            this.lblOwnerValue.Size = new System.Drawing.Size(36, 25);
            this.lblOwnerValue.TabIndex = 9;
            this.lblOwnerValue.Text = "---";
            // 
            // lblOwnerInfo
            // 
            this.lblOwnerInfo.AutoSize = true;
            this.lblOwnerInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblOwnerInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOwnerInfo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblOwnerInfo.Location = new System.Drawing.Point(39, 168);
            this.lblOwnerInfo.Name = "lblOwnerInfo";
            this.lblOwnerInfo.Size = new System.Drawing.Size(130, 25);
            this.lblOwnerInfo.TabIndex = 8;
            this.lblOwnerInfo.Text = "Owner Info :";
            this.lblOwnerInfo.Click += new System.EventHandler(this.lblOwnerInfo_Click);
            // 
            // lblSpeciesValue
            // 
            this.lblSpeciesValue.AutoSize = true;
            this.lblSpeciesValue.BackColor = System.Drawing.Color.Transparent;
            this.lblSpeciesValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpeciesValue.ForeColor = System.Drawing.Color.Crimson;
            this.lblSpeciesValue.Location = new System.Drawing.Point(229, 125);
            this.lblSpeciesValue.Name = "lblSpeciesValue";
            this.lblSpeciesValue.Size = new System.Drawing.Size(36, 25);
            this.lblSpeciesValue.TabIndex = 7;
            this.lblSpeciesValue.Text = "---";
            // 
            // lblSpeciesInfo
            // 
            this.lblSpeciesInfo.AutoSize = true;
            this.lblSpeciesInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblSpeciesInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpeciesInfo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSpeciesInfo.Location = new System.Drawing.Point(39, 125);
            this.lblSpeciesInfo.Name = "lblSpeciesInfo";
            this.lblSpeciesInfo.Size = new System.Drawing.Size(127, 25);
            this.lblSpeciesInfo.TabIndex = 6;
            this.lblSpeciesInfo.Text = "Species     :";
            // 
            // lblPetNameValue
            // 
            this.lblPetNameValue.AutoSize = true;
            this.lblPetNameValue.BackColor = System.Drawing.Color.Transparent;
            this.lblPetNameValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPetNameValue.ForeColor = System.Drawing.Color.Crimson;
            this.lblPetNameValue.Location = new System.Drawing.Point(229, 83);
            this.lblPetNameValue.Name = "lblPetNameValue";
            this.lblPetNameValue.Size = new System.Drawing.Size(36, 25);
            this.lblPetNameValue.TabIndex = 5;
            this.lblPetNameValue.Text = "---";
            this.lblPetNameValue.Click += new System.EventHandler(this.lblPetNameValue_Click);
            // 
            // lblPetInfo
            // 
            this.lblPetInfo.AutoSize = true;
            this.lblPetInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblPetInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPetInfo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPetInfo.Location = new System.Drawing.Point(39, 83);
            this.lblPetInfo.Name = "lblPetInfo";
            this.lblPetInfo.Size = new System.Drawing.Size(125, 25);
            this.lblPetInfo.TabIndex = 4;
            this.lblPetInfo.Text = "Pet Name  :";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(325, 18);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 37);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtPetID
            // 
            this.txtPetID.BackColor = System.Drawing.Color.White;
            this.txtPetID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPetID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPetID.Location = new System.Drawing.Point(162, 18);
            this.txtPetID.Multiline = true;
            this.txtPetID.Name = "txtPetID";
            this.txtPetID.Size = new System.Drawing.Size(150, 37);
            this.txtPetID.TabIndex = 2;
            // 
            // lblPetID
            // 
            this.lblPetID.AutoSize = true;
            this.lblPetID.BackColor = System.Drawing.Color.Transparent;
            this.lblPetID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPetID.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPetID.Location = new System.Drawing.Point(15, 23);
            this.lblPetID.Name = "lblPetID";
            this.lblPetID.Size = new System.Drawing.Size(141, 25);
            this.lblPetID.TabIndex = 1;
            this.lblPetID.Text = "Enter Pet ID :";
            // 
            // DeletePetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(534, 422);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DeletePetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pet Management System - DeletePet";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblPetID;
        private System.Windows.Forms.TextBox txtPetID;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblPetNameValue;
        private System.Windows.Forms.Label lblPetInfo;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblOwnerValue;
        private System.Windows.Forms.Label lblOwnerInfo;
        private System.Windows.Forms.Label lblSpeciesValue;
        private System.Windows.Forms.Label lblSpeciesInfo;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnClear;
    }
}