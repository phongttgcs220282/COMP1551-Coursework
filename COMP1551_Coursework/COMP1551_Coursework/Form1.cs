using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace COMP1551_Coursework
{
    public partial class Form1 : Form
    {
        private List<Person> peopleList = new List<Person>();
        public Form1()
        {
            InitializeComponent();
            cbRoleInput.Items.AddRange(new string[] { "Teacher", "Admin", "Student" });
            cbFilter.Items.AddRange(new string[] { "All", "Teacher", "Admin", "Student" });
            cbFilter.SelectedIndex = 0;
            cbFilter.SelectedIndexChanged += cbFilter_SelectedIndexChanged;
        }

        private void lblExtra2_Click(object sender, EventArgs e)
        {

        }

        private void cbRoleInput_SelectedIndexChanged(object sender, EventArgs e)
        {
            string role = cbRoleInput.SelectedItem.ToString();

            if (role == "Teacher")
            {
                lblExtra1.Text = "Salary:";
                lblExtra2.Text = "Subject 1:";
                lblExtra3.Text = "Subject 2:";
                lblExtra1.Visible = lblExtra2.Visible = lblExtra3.Visible = true;
                txtExtra1.Visible = txtExtra2.Visible = txtExtra3.Visible = true;
            }
            else if (role == "Admin")
            {
                lblExtra1.Text = "Salary:";
                lblExtra2.Text = "Job Type:";
                lblExtra3.Text = "Working Hours:";
                lblExtra1.Visible = lblExtra2.Visible = lblExtra3.Visible = true;
                txtExtra1.Visible = txtExtra2.Visible = txtExtra3.Visible = true;
            }
            else if (role == "Student")
            {
                lblExtra1.Text = "Subject 1:";
                lblExtra2.Text = "Subject 2:";
                lblExtra3.Text = "Subject 3:";
                lblExtra1.Visible = lblExtra2.Visible = lblExtra3.Visible = true;
                txtExtra1.Visible = txtExtra2.Visible = txtExtra3.Visible = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbRoleInput.SelectedItem == null) return;

                string role = cbRoleInput.SelectedItem.ToString();
                string name = txtName.Text;
                string tel = txtTel.Text;
                string email = txtEmail.Text;

                if (role == "Teacher")
                    peopleList.Add(new Teacher(name, tel, email,
                        double.Parse(txtExtra1.Text), txtExtra2.Text, txtExtra3.Text));
                else if (role == "Admin")
                    peopleList.Add(new Admin(name, tel, email,
                        double.Parse(txtExtra1.Text), txtExtra2.Text, int.Parse(txtExtra3.Text)));
                else
                    peopleList.Add(new Student(name, tel, email,
                        txtExtra1.Text, txtExtra2.Text, txtExtra3.Text));

            }
            catch
            {
                MessageBox.Show
                    ("Please check input format (Salary/Hours must be numbers)");
            }

            UpdateGrid();
            ClearAll();
        }

        private void UpdateGrid()
        {
            if (cbFilter.SelectedItem == null) return;
            string filter = cbFilter.SelectedItem.ToString();

            DataTable dt = new DataTable();
            dt.Columns.Add("Name");
            dt.Columns.Add("Role");
            dt.Columns.Add("Telephone");
            dt.Columns.Add("Email");
            dt.Columns.Add("Salary");
            dt.Columns.Add("Subject1");
            dt.Columns.Add("Subject2");
            dt.Columns.Add("Subject3");
            dt.Columns.Add("JobType");
            dt.Columns.Add("Hours");

            foreach (var p in peopleList)
            {
                if (filter != "All" && p.Role != filter) continue;

                DataRow row = dt.NewRow();
                row["Name"] = p.Name;
                row["Role"] = p.Role;
                row["Telephone"] = p.Telephone;
                row["Email"] = p.Email;

                if (p is Teacher t)
                {
                    row["Salary"] = t.Salary;
                    row["Subject1"] = t.Subject1;
                    row["Subject2"] = t.Subject2;
                }
                else if (p is Admin a)
                {
                    row["Salary"] = a.Salary;
                    row["JobType"] = a.JobType;
                    row["Hours"] = a.WorkingHours;
                }
                else if (p is Student s)
                {
                    row["Subject1"] = s.Subject1;
                    row["Subject2"] = s.Subject2;
                    row["Subject3"] = s.Subject3;
                }
                dt.Rows.Add(row);
            }
            dgvDisplay.DataSource = dt;

            dgvDisplay.ReadOnly = false;
            dgvDisplay.SelectionMode = DataGridViewSelectionMode.CellSelect;
        }

        private void ClearAll()
        {
            txtName.Clear(); txtTel.Clear(); txtEmail.Clear();
            txtExtra1.Clear(); txtExtra2.Clear(); txtExtra3.Clear();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGrid();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Text Files|*.txt" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    foreach (var p in peopleList)
                    {
                        sw.WriteLine
                            ($"{p.Role}|{p.Name}|{p.Telephone}|{p.Email}|{p.GetDetails()}");
                    }
                }
                MessageBox.Show("Data saved successfully!");
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDisplay.CurrentRow == null)
            {
                MessageBox.Show("Choose a line to delete!");
                return;
            }

            System.Windows.Forms.DialogResult confirm = MessageBox.Show(
                "Are you sure you want to remove this person?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == System.Windows.Forms.DialogResult.Yes)
            {
                try
                {
                    int index = dgvDisplay.CurrentRow.Index;

                    if (index >= 0 && index < peopleList.Count)
                    {
                        peopleList.RemoveAt(index);

                        UpdateGrid();

                        MessageBox.Show("Deleted successfully!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error when deleting: " + ex.Message);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDisplay.CurrentRow == null) return;

            int index = dgvDisplay.CurrentRow.Index;
            if (index < 0 || index >= peopleList.Count) return;

            try
            {
                var person = peopleList[index];
                var row = dgvDisplay.CurrentRow;

                person.Name = row.Cells["Name"].Value.ToString();
                person.Telephone = row.Cells["Telephone"].Value.ToString();
                person.Email = row.Cells["Email"].Value.ToString();

                if (person is Teacher t)
                {
                    t.Salary = double.Parse(row.Cells["Salary"].Value.ToString());
                    string salStr = row.Cells["Salary"].Value?.ToString();
                    if (double.TryParse(salStr, out double sal)) t.Salary = sal;
                    t.Subject1 = row.Cells["Subject1"].Value.ToString();
                    t.Subject2 = row.Cells["Subject2"].Value.ToString();
                }
                else if (person is Admin a)
                {
                    string salStr = row.Cells["Salary"].Value?.ToString();
                    string hrStr = row.Cells["Hours"].Value?.ToString();
                    if (double.TryParse(salStr, out double sal)) a.Salary = sal;
                    if (int.TryParse(hrStr, out int hr)) a.WorkingHours = hr;
                    a.Salary = double.Parse(row.Cells["Salary"].Value.ToString());
                    a.JobType = row.Cells["JobType"].Value.ToString();
                    a.WorkingHours = int.Parse(row.Cells["Hours"].Value.ToString());
                }
                else if (person is Student s)
                {
                    s.Subject1 = row.Cells["Subject1"].Value.ToString();
                    s.Subject2 = row.Cells["Subject2"].Value.ToString();
                    s.Subject3 = row.Cells["Subject3"].Value.ToString();
                }

                MessageBox.Show("Update successful!");
                UpdateGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during editing: " + ex.Message);
            }
        }
    }
}
