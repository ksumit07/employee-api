using EmployeeApi.Models;

namespace EmployeeApi.Services;

public interface IEmployeeService
{
    IEnumerable<Employee> GetAllEmployees();
    IEnumerable<Employee> GetEmployeesByCity(string city);
    Employee? GetEmployeeById(int id);
    IEnumerable<Employee> GetEmployeesByCountry(string country);
    IEnumerable<Employee> GetEmployeesByCountryAndState(string country, string state);
}
