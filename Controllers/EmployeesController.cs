using Microsoft.AspNetCore.Mvc;
using CompanyApi.Models;
using CompanyApi.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace CompanyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class EmployeesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // We access the specific repository via the UnitOfWork property
            return Ok(await _unitOfWork.Employees.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(employee.DepartmentId);
            if (department == null)
            {
                return BadRequest("Invalid Department ID. This department does not exist.");
            }
            await _unitOfWork.Employees.AddAsync(employee);
            department.CurrentHeadCount += 1; 
            await _unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetAll), new { id = employee.Id }, employee);
        }
    }
}