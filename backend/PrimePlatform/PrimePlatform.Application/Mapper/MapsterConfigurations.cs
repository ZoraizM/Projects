using Mapster;
using PrimePlatform.Application.DTOs;
using PrimePlatform.Application.DTOs.Attendance;
using PrimePlatform.Application.DTOs.Department;
using PrimePlatform.Application.DTOs.Employee;
using PrimePlatform.Application.DTOs.JobPosition;
using PrimePlatform.Application.DTOs.Payroll;
using PrimePlatform.Domain.Entities;


namespace PrimePlatform.Application.Mapper
{
    public class MapsterConfigurations
    {
        public static void RegisterMappings()
        {
            DepartmentMappings();
            EmployeeMappings();
            EmployeeTimeLogMappings();
            LeaveRequestMappings();
            DesignationMappings();
            AttendanceMappings();
            PayrollMappings();
        }

        private static void DepartmentMappings()
        {
            TypeAdapterConfig<Department, DepartmentDto>
                .NewConfig()
                .Map(dest => dest.EmployeeCount,
                     src => src.Employees.Count);

            TypeAdapterConfig<CreateDepartmentDto, Department>
                .NewConfig();

            TypeAdapterConfig<UpdateDepartmentDto, Department>
                .NewConfig();
        }

        private static void EmployeeMappings()
        {
            TypeAdapterConfig<Employee, EmployeeDto>
                .NewConfig()
                .Map(dest => dest.DepartmentName,
                     src => src.Department.Name);

            TypeAdapterConfig<CreateEmployeeDto, Employee>
                .NewConfig();

            TypeAdapterConfig<UpdateEmployeeDto, Employee>
                .NewConfig();
        }

        private static void EmployeeTimeLogMappings()
        {
            TypeAdapterConfig<EmployeeTimeLog, EmployeeTimeLogDto>
                .NewConfig()
                .Map(dest => dest.EmployeeName,
                     src => src.Employee.FirstName + " " + src.Employee.LastName);

            TypeAdapterConfig<CreateEmployeeTimeLogDto, EmployeeTimeLog>
                .NewConfig();

            TypeAdapterConfig<UpdateEmployeeTimeLogDto, EmployeeTimeLog>
                .NewConfig();
        }

        private static void LeaveRequestMappings()
        {
            TypeAdapterConfig<LeaveRequest, LeaveRequestDto>
                .NewConfig()
                .Map(dest => dest.EmployeeName,
                     src => src.Employee.FirstName + " " + src.Employee.LastName);

            TypeAdapterConfig<CreateLeaveRequestDto, LeaveRequest>
                .NewConfig();

            TypeAdapterConfig<UpdateLeaveRequestStatusDto, LeaveRequest>
                .NewConfig();
        }

        private static void DesignationMappings()
        {
            TypeAdapterConfig<Designation, DesignationDto>
                .NewConfig()
                .Map(dest => dest.EmployeeCount,
                     src => src.Employees.Count);

            TypeAdapterConfig<CreateDesignationDto, Designation>
                .NewConfig();

            TypeAdapterConfig<UpdateDesignationDto, Designation>
                .NewConfig();
        }

        private static void AttendanceMappings()
        {
            TypeAdapterConfig<Attendance, AttendanceDto>
                .NewConfig()
                .Map(dest => dest.EmployeeName,
                     src => src.Employee.FirstName + " " + src.Employee.LastName);

            TypeAdapterConfig<ClockInDto, Attendance>
                .NewConfig();

            TypeAdapterConfig<ClockOutDto, Attendance>
                .NewConfig();
        }

        private static void PayrollMappings()
        {
            TypeAdapterConfig<Payroll, PayrollDto>
                .NewConfig()
                .Map(dest => dest.EmployeeName,
                     src => src.Employee.FirstName + " " + src.Employee.LastName);

            TypeAdapterConfig<GeneratePayrollDto, Payroll>
                .NewConfig();
        }
    }
}
