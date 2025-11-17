using MySql.Data.MySqlClient;
using Payroll.Models;
using System.Collections.Generic;

public class EmployeeService
{
    private string connectionString =
        "Server=localhost;Database=payroll_db;Uid=root;Pwd=luffy;";

    // Get all employees
    public List<Employee> GetAllEmployees()
    {
        var employees = new List<Employee>();

        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "SELECT * FROM employees";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(new Employee
                {
                    EmployeeID = reader.GetInt32("employee_id"),
                    FirstName = reader.GetString("first_name"),
                    LastName = reader.GetString("last_name"),
                    Department = reader.GetString("department"),
                    Salary = reader.GetDecimal("salary")
                });
            }
        }

        return employees;
    }

    // Insert employee
    public void AddEmployee(Employee emp)
    {
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "INSERT INTO employees (first_name, last_name, department, salary) " +
                           "VALUES (@first, @last, @dept, @salary)";

            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@first", emp.FirstName);
            cmd.Parameters.AddWithValue("@last", emp.LastName);
            cmd.Parameters.AddWithValue("@dept", emp.Department);
            cmd.Parameters.AddWithValue("@salary", emp.Salary);

            cmd.ExecuteNonQuery();
        }
    }

    // Update employee
    public void UpdateEmployee(Employee emp)
    {
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "UPDATE employees SET first_name=@first, last_name=@last, " +
                           "department=@dept, salary=@salary WHERE employee_id=@id";

            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", emp.EmployeeID);
            cmd.Parameters.AddWithValue("@first", emp.FirstName);
            cmd.Parameters.AddWithValue("@last", emp.LastName);
            cmd.Parameters.AddWithValue("@dept", emp.Department);
            cmd.Parameters.AddWithValue("@salary", emp.Salary);

            cmd.ExecuteNonQuery();
        }
    }

    // Delete employee
    public void DeleteEmployee(int id)
    {
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "DELETE FROM employees WHERE employee_id=@id";

            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
