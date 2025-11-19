using SimpleEmployeeManager.Core.Data;
using SimpleEmployeeManager.Core.Services;
using System;
using System.Configuration;

namespace SimpleEmployeeManager.Console
{
  internal class Program
  {
    static void Main(string[] args)
    {
      string dbName = "EmployeeDB";
      string serverConnectionString = ConfigurationManager.ConnectionStrings["EmployeeDBServer"].ConnectionString;
      string dbConnectionString = ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString;

      try
      {
        // Инициализация базы данных, если она не существует
        var dbInitializer = new DatabaseInitializer(serverConnectionString, dbName, dbConnectionString);
        dbInitializer.InitializeDatabase();
      }
      catch (Exception ex)
      {
        System.Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
        return;
      }

      var menuService = new MenuService(new EmployeeRepository(dbConnectionString));
      menuService.Run();
    }
  }
}
