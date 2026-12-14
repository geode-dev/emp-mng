using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.DTOs;
using EmployeeManagement.Api.Interfaces;
using EmployeeManagement.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        private EmployeeResponseDto MapToResponse(Employee employee)
        {
            return new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department
            };
        }

        // GET api/employee
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>> GetEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            var response = employees.Select(MapToResponse).ToList();
            return Ok(response);
        }

        // GET api/employee/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeResponseDto>> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound();

            var response = MapToResponse(employee);

            return Ok(response);
        }

        // POST api/employee
        [HttpPost]
        public async Task<ActionResult> PostEmployee([FromBody] CreateEmployeeDto employeeDto)
        {
            var employee = new Employee
            {
                Name = employeeDto.Name,
                Email = employeeDto.Email,
                Department = employeeDto.Department
            };

            var createdEmployee = await _employeeService.CreateEmployeeAsync(employee);
            var response = MapToResponse(createdEmployee);

            // 201 Created
            return CreatedAtAction(
                nameof(GetEmployeeById),  // Action to gen. Location of created Obj. [uses the Action's Route]
                new {id = employee.Id},   // param(s) as Anym. Obj.
                response                  // response body — it gets serialized as JSON in the 201 response.
            );
        }

        // PUT api/employee/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> PutEmployeeById([FromRoute] int id, [FromBody] UpdateEmployeeDto updatedEmployee)
        {
            var employee = new Employee
            {
                Name = updatedEmployee.Name,
                Email = updatedEmployee.Email,
                Department = updatedEmployee.Department
            };

            var success = await _employeeService.UpdateEmployeeAsync(
                id, employee);

            if (!success)
                return NotFound();

            return NoContent();

        }


        [HttpDelete("{id}")]    
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            var success = await _employeeService.DeleteEmployeeAsync(id);

            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            throw new Exception("[TEST]: Something Went Wrong!");
        }
    }
}
