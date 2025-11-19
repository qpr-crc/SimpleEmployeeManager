using System;

namespace SimpleEmployeeManager.Core.Models
{
  /// <summary>
  /// Модель сотрудника.
  /// </summary>
  public class Employee
  {
    public int EmployeeID { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime DateOfBirth { get; set; }
    public decimal Salary { get; set; }

    public override string ToString() => $"{EmployeeID}: {FirstName} {LastName}, Email: {Email}, Дата рождения: {DateOfBirth:dd.MM.yyyy}, Зарплата: {Salary} руб.";
  }
}
