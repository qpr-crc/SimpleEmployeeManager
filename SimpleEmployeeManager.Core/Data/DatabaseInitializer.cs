using System.Data.SqlClient;

namespace SimpleEmployeeManager.Core.Data
{
  /// <summary>
  /// Класс для инициализации базы данных EmployeeDB.
  /// </summary>
  public class DatabaseInitializer
  {
    private readonly string _serverConnectionString;
    private readonly string _dbName;
    private readonly string _dbConnectionString;

    public DatabaseInitializer(string serverConnectionString, string dbName, string dbConnectionString)
    {
      _serverConnectionString = serverConnectionString;
      _dbName = dbName;
      _dbConnectionString = dbConnectionString;
    }

    /// <summary>
    /// Проверка наличия базы данных и таблицы, создание при отсутствии.
    /// </summary>
    public void InitializeDatabase()
    {
      CreateDatabaseIfNotExists();
      CreateTableIfNotExists();
    }

    private void CreateDatabaseIfNotExists()
    {
      var query = $"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'{_dbName}') CREATE DATABASE [{_dbName}]";
      using (var conn = new SqlConnection(_serverConnectionString))
      using (var cmd = new SqlCommand(query, conn))
      {
        conn.Open();
        cmd.ExecuteNonQuery();
      }
    }

    private void CreateTableIfNotExists()
    {
      var query = $@"
        USE [{_dbName}];

        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employees')
        CREATE TABLE Employees (
            EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
            FirstName NVARCHAR(50) NOT NULL,
            LastName NVARCHAR(50) NOT NULL,
            Email NVARCHAR(100) NOT NULL,
            DateOfBirth DATE NOT NULL,
            Salary DECIMAL(9,2) NOT NULL
        )";
      using (var conn = new SqlConnection(_dbConnectionString))
      using (var cmd = new SqlCommand(query, conn))
      {
        conn.Open();
        cmd.ExecuteNonQuery();
      }
    }
  }
}
