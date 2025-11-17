using MySql.Data.MySqlClient;
using Payroll.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Payroll
{
    public partial class Form1 : Form


    {
        MySqlConnection conn = new MySqlConnection("server=localhost;user id=root;password=luffy;database=payroll_db;");

        EmployeeService service = new EmployeeService();
        public Form1()
        {
            InitializeComponent();

        }
        private void LoadEmployees()
        {
            var list = service.GetAllEmployees();
            dataGridEmployees.DataSource = list;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO employees (first_name, last_name, department, salary) VALUES (@first, @last, @dept, @salary)";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@first", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@last", txtLastName.Text);
                cmd.Parameters.AddWithValue("@dept", txtDepartment.Text);
                cmd.Parameters.AddWithValue("@salary", txtSalary.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                LoadData(); 
                MessageBox.Show("Employee Added!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtEmployeeID.Text == "")
            {
                MessageBox.Show("Select an employee to update.");
                return;
            }

            Employee emp = new Employee
            {
                EmployeeID = int.Parse(txtEmployeeID.Text),
                FirstName = txtFirst.Text,
                LastName = txtLast.Text,
                Department = txtDept.Text,
                Salary = decimal.Parse(txtSala.Text)
            };

            service.UpdateEmployee(emp);
            MessageBox.Show("Employee updated.");

            btnLoad.PerformClick();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtEmployeeID.Text == "")
            {
                MessageBox.Show("Select an employee to delete.");
                return;
            }

            int id = int.Parse(txtEmployeeID.Text);
            service.DeleteEmployee(id);

            MessageBox.Show("Employee deleted.");
            btnLoad.PerformClick();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtEmployeeID.Text == "")
            {
                MessageBox.Show("Enter Employee ID.");
                return;
            }

            int id = int.Parse(txtEmployeeID.Text);
            List<Employee> employees = service.GetAllEmployees();
            var result = employees.Find(emp => emp.EmployeeID == id);

            if (result != null)
            {
                dataGridEmployees.DataSource = new List<Employee> { result };
            }
            else
            {
                MessageBox.Show("Employee not found!");
            }
        }

        private void dataGridEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridEmployees.Rows[e.RowIndex];

                txtEmployeeID.Text = row.Cells["employee_id"].Value.ToString();
                txtFirstName.Text = row.Cells["first_name"].Value.ToString();
                txtLastName.Text = row.Cells["last_name"].Value.ToString();
                txtDepartment.Text = row.Cells["department"].Value.ToString();
                txtSalary.Text = row.Cells["salary"].Value.ToString();
            }
        }


        private void dataGridEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            var list = service.GetAllEmployees();
            dataGridEmployees.DataSource = list;
        }
        private void ExportToCSV()
        {
            if (dataGridEmployees.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV File|*.csv";
            saveDialog.Title = "Save Employee Data";
            saveDialog.FileName = "employees.csv";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveDialog.FileName))
                {
                    // Write Header
                    for (int i = 0; i < dataGridEmployees.Columns.Count; i++)
                    {
                        writer.Write(dataGridEmployees.Columns[i].HeaderText);
                        if (i < dataGridEmployees.Columns.Count - 1)
                            writer.Write(",");
                    }
                    writer.WriteLine();

                    // Write Data
                    foreach (DataGridViewRow row in dataGridEmployees.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dataGridEmployees.Columns.Count; i++)
                            {
                                writer.Write(row.Cells[i].Value?.ToString());
                                if (i < dataGridEmployees.Columns.Count - 1)
                                    writer.Write(",");
                            }
                            writer.WriteLine();
                        }
                    }
                }

                MessageBox.Show("CSV Exported Successfully!");
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToCSV();
        }
        private void LoadData()
        {
            try
            {
                string query = "SELECT employee_id, first_name, last_name, department, salary FROM employees";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridEmployees.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}