using EmployeeApi.Models;
using EmployeeApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    /// <summary>
    /// 1. Get all employees
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<Employee>> GetAllEmployees()
    {
        var employees = _employeeService.GetAllEmployees();
        return Ok(employees);
    }

    /// <summary>
    /// 2. Get employees city-wise
    /// Route constraint: city must be alphabetic, 2-50 characters
    /// </summary>
    [HttpGet("city/{city:alpha:minlength(2):maxlength(50)}")]
    public ActionResult<IEnumerable<Employee>> GetEmployeesByCity(string city)
    {
        var employees = _employeeService.GetEmployeesByCity(city).ToList();

        if (employees.Count == 0)
            return NotFound($"No employees found in city '{city}'.");

        return Ok(employees);
    }

    /// <summary>
    /// 3. Get single employee by primary key (Id)
    /// Route constraint: id must be integer between 1 and 9999
    /// </summary>
    [HttpGet("{id:int:range(1,9999)}")]
    public ActionResult<Employee> GetEmployeeById(int id)
    {
        var employee = _employeeService.GetEmployeeById(id);

        if (employee is null)
            return NotFound($"Employee with Id {id} not found.");

        return Ok(employee);
    }

    /// <summary>
    /// 4. Get employees by country
    /// Route constraint: country must be alphabetic, 2-50 characters
    /// </summary>
    [HttpGet("country/{country:alpha:minlength(2):maxlength(50)}")]
    public ActionResult<IEnumerable<Employee>> GetEmployeesByCountry(string country)
    {
        var employees = _employeeService.GetEmployeesByCountry(country).ToList();

        if (employees.Count == 0)
            return NotFound($"No employees found in country '{country}'.");

        return Ok(employees);
    }

    /// <summary>
    /// 5. Get employees by country and state
    /// Route constraints: country and state must be alphabetic, 2-50 characters each
    /// </summary>
    [HttpGet("country/{country:alpha:minlength(2):maxlength(50)}/state/{state:alpha:minlength(2):maxlength(50)}")]
    public ActionResult<IEnumerable<Employee>> GetEmployeesByCountryAndState(string country, string state)
    {
        var employees = _employeeService.GetEmployeesByCountryAndState(country, state).ToList();

        if (employees.Count == 0)
            return NotFound($"No employees found in country '{country}' and state '{state}'.");

        return Ok(employees);
    }
}
