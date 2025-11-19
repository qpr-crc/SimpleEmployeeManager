using SimpleEmployeeManager.Core.Data;
using SimpleEmployeeManager.Core.Models;
using System;

namespace SimpleEmployeeManager.Core.Services
{
  public class MenuService
  {
    private readonly EmployeeRepository _dataService;

    public MenuService(EmployeeRepository dataService)
    {
      _dataService = dataService;
    }

    /// <summary>
    /// Запуск основного цикла приложения.
    /// </summary>
    public void Run()
    {
      while (true)
      {
        Console.WriteLine("\n===================   МЕНЮ   ===================");
        Console.WriteLine("1. Добавить сотрудника");
        Console.WriteLine("2. Показать всех сотрудников");
        Console.WriteLine("3. Обновить информацию о сотруднике");
        Console.WriteLine("4. Удалить сотрудника");
        Console.WriteLine("5. Показать сотрудников с зарплатой выше средней");
        Console.WriteLine("6. Выход");
        Console.WriteLine("================================================\n");

        Console.Write("Выберите пункт: ");
        var choice = Console.ReadLine();

        try
        {
          switch (choice)
          {
            case "1":
              AddEmployee();
              break;
            case "2":
              ShowAllEmployees();
              break;
            case "3":
              UpdateEmployeeField();
              break;
            case "4":
              DeleteEmployee();
              break;
            case "5":
              ShowAboveAverageSalary();
              break;
            case "6":
              Console.WriteLine("Выход.");
              return;
            default:
              Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
              break;
          }
        }
        catch (Exception ex)
        {
          Console.WriteLine($"Ошибка: {ex.Message}");
        }
      }
    }

    private void AddEmployee()
    {
      Console.WriteLine("\n================================================================================================");
      Console.WriteLine("                                 Добавление нового сотрудника");
      Console.WriteLine("================================================================================================");

      Console.Write("Имя: ");
      var firstName = Console.ReadLine();
      Console.Write("Фамилия: ");
      var lastName = Console.ReadLine();
      Console.Write("Email: ");
      var email = Console.ReadLine();
      Console.Write("Дата рождения (дд.мм.гггг): ");
      DateTime dateOfBirth;
      while (true)
      {
        Console.Write("Дата рождения (например, 20.08.2006): ");
        var input = Console.ReadLine();
        if (DateTime.TryParse(input, System.Globalization.CultureInfo.GetCultureInfo("ru-RU"), System.Globalization.DateTimeStyles.None, out dateOfBirth))
          break;
        Console.WriteLine("Ошибка. Попробуйте снова.");
      }
      Console.Write("Зарплата: ");
      decimal salary = decimal.Parse(Console.ReadLine());

      var employee = new Employee
      {
        FirstName = firstName,
        LastName = lastName,
        Email = email,
        DateOfBirth = dateOfBirth,
        Salary = salary
      };

      try
      {
        _dataService.AddEmployee(employee);
        Console.WriteLine("\n------------------------------------------------------------------------------------------------");
        Console.WriteLine("Сотрудник успешно добавлен.");
        Console.WriteLine("================================================================================================\n");
      }
      catch (Exception ex)
      {
        Console.WriteLine("\n------------------------------------------------------------------------------------------------");
        Console.WriteLine($"Ошибка при добавлении: {ex.Message}");
        Console.WriteLine("================================================================================================\n");
      }
    }

    private void ShowAllEmployees()
    {
      try
      {
        var employees = _dataService.GetAllEmployees();

        Console.WriteLine("\n================================================================================================");
        Console.WriteLine("                                       Список сотрудников");
        Console.WriteLine("================================================================================================");

        Console.WriteLine("{0,-4} {1,-10} {2,-15} {3,-35} {4,-12} {5,-10}",
          "ID", "Имя", "Фамилия", "Email", "Дата", "Зарплата");

        Console.WriteLine("------------------------------------------------------------------------------------------------");

        foreach (var employee in employees)
        {
          Console.WriteLine("{0,-4} {1,-10} {2,-15} {3,-35} {4,-12:dd.MM.yyyy} {5,-10:N2} руб.",
            employee.EmployeeID, employee.FirstName, employee.LastName, employee.Email, employee.DateOfBirth, employee.Salary);
        }
        Console.WriteLine("================================================================================================\n");
      }
      catch (Exception ex)
      {
        Console.WriteLine("\n------------------------------------------------------------------------------------------------");
        Console.WriteLine($"Ошибка при получении информации о сотрудниках: {ex.Message}");
        Console.WriteLine("================================================================================================\n");
      }
    }

    private void UpdateEmployeeField()
    {
      Console.WriteLine("\n================================================================================================");
      Console.WriteLine("                                Изменение информации о сотруднике");
      Console.WriteLine("================================================================================================");
      Console.Write("ID сотрудника: ");
      int id = int.Parse(Console.ReadLine());

      Console.WriteLine("Выберите поле для обновления:");
      Console.WriteLine("1. Имя (FirstName)");
      Console.WriteLine("2. Фамилия (LastName)");
      Console.WriteLine("3. Email");
      Console.WriteLine("4. Дата рождения (DateOfBirth)");
      Console.WriteLine("5. Зарплата (Salary)");
      Console.Write("Ваш выбор (1-5): ");

      string field = "";
      object newValue = null;
      string choice = Console.ReadLine();

      switch (choice)
      {
        case "1":
          field = "FirstName";
          Console.Write("Новое имя: ");
          newValue = Console.ReadLine();
          break;
        case "2":
          field = "LastName";
          Console.Write("Новая фамилия: ");
          newValue = Console.ReadLine();
          break;
        case "3":
          field = "Email";
          Console.Write("Новый Email: ");
          newValue = Console.ReadLine();
          break;
        case "4":
          field = "DateOfBirth";
          while (true)
          {
            Console.Write("Новая дата рождения (формат даты: дд.мм.гггг): ");
            var input = Console.ReadLine();
            if (DateTime.TryParseExact(input, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
            {
              newValue = date;
              break;
            }
            Console.WriteLine("Ошибка. Введите дату в формате: дд.мм.гггг (например, 01.01.2001).");
          }
          break;
        case "5":
          field = "Salary";
          while (true)
          {
            Console.Write("Новая зарплата: ");
            var input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal salary))
            {
              newValue = salary;
              break;
            }
            Console.WriteLine("Ошибка. Введите число, например: 30000.50");
          }
          break;
        default:
          Console.WriteLine("Некорректный выбор.");
          return;
      }

      try
      {
        if (_dataService.UpdateEmployee(id, field, newValue))
        {
          Console.WriteLine("\n------------------------------------------------------------------------------------------------");
          Console.WriteLine("Информация о сотруднике успешно обновлена.");
          Console.WriteLine("================================================================================================\n");
        }
        else
        {
          Console.WriteLine("\n------------------------------------------------------------------------------------------------");
          Console.WriteLine("Сотрудник с указанным ID не найден.");
          Console.WriteLine("================================================================================================\n");
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine("\n------------------------------------------------------------------------------------------------");
        Console.WriteLine($"Ошибка при обновлении информации о сотруднике: {ex.Message}");
        Console.WriteLine("================================================================================================\n");
      }
    }

    private void DeleteEmployee()
    {
      Console.WriteLine("\n================================================================================================");
      Console.WriteLine("                                  Удаление сотрудника");
      Console.WriteLine("================================================================================================");
      Console.Write("Введите ID сотрудника для удаления: ");
      int id = int.Parse(Console.ReadLine());

      try
      {
        if (_dataService.DeleteEmployee(id))
        {
          Console.WriteLine("\n------------------------------------------------------------------------------------------------");
          Console.WriteLine("Сотрудник успешно удалён!");
          Console.WriteLine("================================================================================================\n");
        }
        else 
        {
          Console.WriteLine("\n------------------------------------------------------------------------------------------------");
          Console.WriteLine("Сотрудник с указанным ID не найден.");
          Console.WriteLine("================================================================================================\n");
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine("\n------------------------------------------------------------------------------------------------");
        Console.WriteLine($"Ошибка при удалении информации о сотруднике: {ex.Message}");
        Console.WriteLine("================================================================================================\n");
      }
    }

    private void ShowAboveAverageSalary()
    {
      try
      {
        var employees = _dataService.GetEmployeesWithSalaryAboveAverage();

        Console.WriteLine("\n================================================================================================");
        Console.WriteLine("                           Список сотрудников с зарплатой выше средней");
        Console.WriteLine("================================================================================================");

        Console.WriteLine("{0,-4} {1,-10} {2,-15} {3,-35} {4,-12} {5,-10}",
          "ID", "Имя", "Фамилия", "Email", "Дата", "Зарплата");

        Console.WriteLine("------------------------------------------------------------------------------------------------");

        foreach (var employee in employees)
        {
          Console.WriteLine("{0,-4} {1,-10} {2,-15} {3,-35} {4,-12:dd.MM.yyyy} {5,-10:N2} руб.",
            employee.EmployeeID, employee.FirstName, employee.LastName, employee.Email, employee.DateOfBirth, employee.Salary);
        }
        Console.WriteLine("================================================================================================\n");
      }
      catch (Exception ex)
      {
        Console.WriteLine("\n------------------------------------------------------------------------------------------------");
        Console.WriteLine($"Ошибка при получении информации о сотрудниках: {ex.Message}");
        Console.WriteLine("================================================================================================\n");
      }
    }
  }
}
