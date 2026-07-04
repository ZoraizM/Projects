using Mapster;
using PrimePlatform.Application.DTOs.Employee;
using PrimePlatform.Application.Interfaces;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimePlatform.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var employees = await employeeRepository.GetAllAsync();

            return employees.Adapt<List<EmployeeDto>>();
        }

        public async Task<EmployeeDto?> GetByIdAsync(Guid id)
        {
            var employee = await employeeRepository.GetByIdAsync(id);

            return employee?.Adapt<EmployeeDto>();
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
        {
            var employee = dto.Adapt<Employee>();

            var createdEmployee = await employeeRepository.CreateAsync(employee);

            return createdEmployee.Adapt<EmployeeDto>();
        }

        public async Task<EmployeeDto?> UpdateAsync(Guid id, UpdateEmployeeDto dto)
        {
            var employee = dto.Adapt<Employee>();

            employee.Id = id;

            var updatedEmployee = await employeeRepository.UpdateAsync(employee);

            return updatedEmployee?.Adapt<EmployeeDto>();

        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await employeeRepository.DeleteAsync(id);
        }

        
    }
}

