using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void StudentRegistration_Load(object sender, EventArgs e)
        {
            cmbday.Items.Add("-Day-");
            cmbmonth.Items.Add("-Month-");
            cmbyear.Items.Add("-Year-");
            cmbProgram.Items.Add("-Program-");

            ArrayList programsList = new ArrayList();
            programsList.Add("Bachelor of Computer Engineering");
            programsList.Add("Bachelor of Computer Science");
            programsList.Add("Bachelor of Information System");
            programsList.Add("Bachelor of Information Technology");

            ArrayList monthList = new ArrayList();
            monthList.AddRange(new string[] {
                "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"});

            for (int day = 1; day <= 31; day++) { cmbday.Items.Add(day); }
            foreach (String m in monthList) { cmbmonth.Items.Add(m); }

            int currentYear = DateTime.Now.Year;
            for (int year = 1950; year <= currentYear; year++) { cmbyear.Items.Add(year); }

            foreach (string p in programsList) { cmbProgram.Items.Add(p); }

            cmbday.SelectedIndex = 0;
            cmbmonth.SelectedIndex = 0;
            cmbyear.SelectedIndex = 0;
            cmbProgram.SelectedIndex = 0;
        }

        // --- NEW CODE FOR BROWSE BUTTON ---
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files(*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Assuming your PictureBox is named pictureBox1
                pictureBoxStudent.Image = Image.FromFile(openFileDialog.FileName);
                pictureBoxStudent.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        // --- NEW OVERLOADED METHODS (Step 3) ---
        public void DisplayStudentInfo(string first, string middle, string last, string gender, string bday, string program)
        {
            MessageBox.Show($"Student name: {first} {middle} {last}\nGender: {gender}\nDate of birth: {bday}\nProgram: {program}");
        }

        public void DisplayStudentInfo(string first, string middle, string last, string program)
        {
            MessageBox.Show($"Student name: {first} {middle} {last}\nProgram: {program}");
        }

        public void DisplayStudentInfo(string first, string last, string program)
        {
            MessageBox.Show($"Student name: {first} {last}\nProgram: {program}");
        }

        private void Register_Click(object sender, EventArgs e)
        {
            // Validation (Keeping your existing logic)
            if (string.IsNullOrWhiteSpace(lnamebox.Text) || string.IsNullOrWhiteSpace(fnamebox.Text) ||
                string.IsNullOrWhiteSpace(mnamebox.Text) || cmbProgram.SelectedIndex == 0)
            {
                MessageBox.Show("Please fill out all required fields.");
                return;
            }

            string gender = rbmale.Checked ? "Male" : "Female";
            string birthday = $"{cmbday.SelectedItem}/{cmbmonth.SelectedItem}/{cmbyear.SelectedItem}";
            string program = cmbProgram.SelectedItem.ToString();

            // --- INVOKING OVERLOADED METHODS ---
         
            DisplayStudentInfo(fnamebox.Text, mnamebox.Text, lnamebox.Text, gender, birthday, program);

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
