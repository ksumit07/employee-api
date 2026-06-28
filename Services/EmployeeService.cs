using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Employee> GetAllEmployees() =>
        _context.Employees.AsNoTracking().OrderBy(e => e.Id).ToList();

    public IEnumerable<Employee> GetEmployeesByCity(string city) =>
        _context.Employees.AsNoTracking()
            .Where(e => EF.Functions.Like(e.City, city))
            .OrderBy(e => e.Id)
            .ToList();

    public Employee? GetEmployeeById(int id) =>
        _context.Employees.AsNoTracking().FirstOrDefault(e => e.Id == id);

    public IEnumerable<Employee> GetEmployeesByCountry(string country) =>
        _context.Employees.AsNoTracking()
            .Where(e => EF.Functions.Like(e.Country, country))
            .OrderBy(e => e.Id)
            .ToList();

    public IEnumerable<Employee> GetEmployeesByCountryAndState(string country, string state) =>
        _context.Employees.AsNoTracking()
            .Where(e => EF.Functions.Like(e.Country, country) && EF.Functions.Like(e.State, state))
            .OrderBy(e => e.Id)
            .ToList();
}
