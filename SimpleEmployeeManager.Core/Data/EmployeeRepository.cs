using SimpleEmployeeManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SimpleEmployeeManager.Core.Data
{
  /// <summary>
  /// Класс для работы с данными сотрудников.
  /// </summary>
  public class EmployeeRepository
  {
    private readonly string _connectionString;

    private static HashSet<string> _editableFields = new HashSet<string>
    {
        "FirstName", "LastName", "Email", "DateOfBirth", "Salary"
    };


    public EmployeeRepository(string connectionString)
    {
      _connectionString = connectionString;
    }

    /// <summary>
    /// Получение всех сотрудников.
    /// </summary>
    /// <returns>Список сотрудников.</returns>
    public List<Employee> GetAllEmployees()
    {
      var employees = new List<Employee>();
      const string query = "SELECT * FROM Employees";

      using (var conn = new SqlConnection(_connectionString))
      using (var cmd = new SqlCommand(query, conn))
      {
        conn.Open();
        using (var reader = cmd.ExecuteReader())
        {
          while (reader.Read())
          {
            var emp = new Employee
            {
              EmployeeID = (int)reader["EmployeeID"],
              FirstName = reader["FirstName"].ToString(),
              LastName = reader["LastName"].ToString(),
              Email = reader["Email"].ToString(),
              DateOfBirth = (DateTime)reader["DateOfBirth"],
              Salary = (decimal)reader["Salary"]
            };
            employees.Add(emp);
          }
        }
      }
      return employees;
    }

    /// <summary>
    /// Добавление нового сотрудника.
    /// </summary>
    /// <param name="employee">Новый сотрудник для добавления.</param>
    public void AddEmployee(Employee employee)
    {
      const string query = @"
            INSERT INTO Employees (FirstName, LastName, Email, DateOfBirth, Salary)
            VALUES (@FirstName, @LastName, @Email, @DateOfBirth, @Salary)";

      using (var conn = new SqlConnection(_connectionString))
      using (var cmd = new SqlCommand(query, conn))
      {
        cmd.Parameters.AddWithValue("@FirstName", employee.FirstName);
        cmd.Parameters.AddWithValue("@LastName", employee.LastName);
        cmd.Parameters.AddWithValue("@Email", employee.Email);
        cmd.Parameters.AddWithValue("@DateOfBirth", employee.DateOfBirth);
        cmd.Parameters.AddWithValue("@Salary", employee.Salary);
        conn.Open();
        cmd.ExecuteNonQuery();
      }
    }

    /// <summary>
    /// Обновление данных сотрудника.
    /// </summary>
    /// <param name="employeeId">Идентификатор сотрудника.</param>
    /// <param name="fieldName">Имя поля, подлежащего обновлению.</param>
    /// <param name="newValue">Новое значение поля.</param>
    public bool UpdateEmployee(int employeeId, string fieldName, object newValue)
    {
      if (!_editableFields.Contains(fieldName))
        throw new ArgumentException("Недопустимое поле для обновления.");

      string query = $"UPDATE Employees SET {fieldName} = @value WHERE EmployeeID = @id";

      using (var conn = new SqlConnection(_connectionString))
      using (var cmd = new SqlCommand(query, conn))
      {
        cmd.Parameters.AddWithValue("@value", newValue ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", employeeId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
      }
    }

    /// <summary>
    /// Удаление сотрудника.
    /// </summary>
    /// <param name="employeeId">Идентификатор сотрудника.</param>
    public bool DeleteEmployee(int employeeId)
    {
      const string query = "DELETE FROM Employees WHERE EmployeeID = @id";

      using (var conn = new SqlConnection(_connectionString))
      using (var cmd = new SqlCommand(query, conn))
      {
        cmd.Parameters.AddWithValue("@id", employeeId);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
      }
    }

    /// <summary>
    /// Получение всех сотрудников с зарплатой выше средней.
    /// </summary>
    /// <returns>Список сотрудников.</returns>
    public List<Employee> GetEmployeesWithSalaryAboveAverage()
    {
      var employees = new List<Employee>();
      const string query = @"
            SELECT * FROM Employees 
            WHERE Salary > (SELECT AVG(Salary) FROM Employees)";

      using (var conn = new SqlConnection(_connectionString))
      using (var cmd = new SqlCommand(query, conn))
      {
        conn.Open();
        using (var reader = cmd.ExecuteReader())
        {
          while (reader.Read())
          {
            var emp = new Employee
            {
              EmployeeID = (int)reader["EmployeeID"],
              FirstName = reader["FirstName"].ToString(),
              LastName = reader["LastName"].ToString(),
              Email = reader["Email"].ToString(),
              DateOfBirth = (DateTime)reader["DateOfBirth"],
              Salary = (decimal)reader["Salary"]
            };
            employees.Add(emp);
          }
        }
      }
      return employees;
    }

  }
}
