using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace omair2025
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("name is required!", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }
            if(!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid Email Address!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("password must be at least 6 characters!", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            if (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                MessageBox.Show("please select a gender", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;


            }
            if (cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("please select a cuntry !", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCountry.Focus();
                return;

            }
            if (lblSelectedColor.Text=="No Color Selected ")
            {
                MessageBox.Show("please select your favorite color !", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }



            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country = cmbCountry.SelectedItem?.ToString() ?? "Not selcted ";
            string color = lblSelectedColor.Text.Replace("selcted color: ", "");
            //دالة الطباعة
            lblResult.Text = $"Name :{name}\n Email:{email}\n Gender:{gender}\n " + $"Birthdate :{birthdate}\n Country : {country}\n Favorite Color :{color}";



        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected Color: {colorDialog.Color.Name} ";
            }
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Text ="";
            txtEmail.Text = "";
            txtPassword.Text = "";
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            rdoOther.Checked = false;

            cmbCountry.SelectedIndex = -1;
            dtpBirthdate.Value = DateTime.Now;
            lblSelectedColor.Text = "No Color Selected";
            lblResult.Text="";
            picStudent.Image = null;
            txtName.Focus();







        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
          
        }
       

        private void btnUpload_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(openFileDialog.FileName);

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("please file in at least name and email before saving !", "validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }
            string data = $"{txtName.Text}\n"+$"{txtEmail.Text}\n"+$"{txtPassword.Text}\n"+$"{(rdoMale.Checked? "Male":rdoFemale.Checked? "Female":"Other")}\n"+$"{dtpBirthdate.Value.ToShortDateString()}\n"+$"{cmbCountry.SelectedItem?.ToString()}\n "+$"{lblSelectedColor.Text.Replace("selected color:", "")}\n "+$"{(picStudent.Image!=null?"student_picture.jpg":"NoImage" )}\n";
            File.WriteAllText("student_data.txt", data);
            if (picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg");

            }
            MessageBox.Show("data saved successfully!", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("student_data.txt"))
            {
                MessageBox.Show("no seaved data found! ", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;


            }
            string[] lines = File.ReadAllLines("student_data.txt");
            if (lines.Length < 8)
            {
                MessageBox.Show("saved data in compolate or corrupdate ", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            txtName.Text = lines[0];
            txtEmail.Text = lines[1];
            txtPassword.Text = lines[2];
            if (lines[3] == "Male") rdoMale.Checked = true;
            else if (lines[3] == "Female") rdoFemale.Checked = true;
            else rdoOther.Checked = true;

            dtpBirthdate.Value = DateTime.Parse(lines[4]);
            cmbCountry.SelectedItem = lines[5];
            lblSelectedColor.Text = "Selected Color:" + lines[6];

            if (File.Exists("student_pitcure.txt") && lines[7] == "student_pitcure.jpg")
            {
                picStudent.Image = Image.FromFile("student_pitcure.jpg");

            }
            else
            {
                picStudent.Image = null;

            }
            MessageBox.Show("Data loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}
