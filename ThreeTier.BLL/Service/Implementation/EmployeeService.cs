using ThreeTier.BLL.ModelVM;
using ThreeTier.BLL.ModelVM.ResponseResult;
using ThreeTier.BLL.Service.Abstraction;
using ThreeTier.DAL.Repo.Implementation;
using ThreeTier.DAL.Repo.Abstraction;
using AutoMapper;
using ThreeTier.DAL.Entities;

namespace ThreeTier.BLL.Service.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo _employeeRepo;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepo employeeRepo,IMapper mapper) {
            _employeeRepo = employeeRepo;
            _mapper = mapper;
        }
        public Response<List<EmployeeVM>> GetActiveEmployee()
        {
            try
            {
                var result = _employeeRepo.GetAllEmployees(emp => emp.IsDeleted == false);
                var map = _mapper.Map<List<Employee>, List<EmployeeVM>>(result);
                return new Response<List<EmployeeVM>>(map, null, false);

            }
            catch (Exception ex)
            {
                return new Response<List<EmployeeVM>>(null, ex.Message, true);

            }
        }

        public Response<List<EmployeeVM>> GetNotActiveEmployee()
        {
            try
            {
                var result = _employeeRepo.GetAllEmployees(emp => emp.IsDeleted == true);
                var map = _mapper.Map<List<Employee>, List<EmployeeVM>>(result);
                return new Response<List<EmployeeVM>>(map, null, false);
            }
            catch (Exception ex)
            {
                return new Response<List<EmployeeVM>>(null, ex.Message, true);

            }
        }
        
        public Response<Employee> AddEmployee(Employee employee)
        {
            try
            {
                var result = _employeeRepo.Add(employee);
                return new Response<Employee>(employee, null, false);
            }
            catch (Exception ex)
            {
                return new Response<Employee>(null, ex.Message, true);

            }
        }
        
        public Response<Employee> EditEmployee(EmployeeVM employee)
        {
            try
            {
                var mappedEmployee = _mapper.Map<EmployeeVM, Employee>(employee);
                var result = _employeeRepo.Edit(mappedEmployee);
                return new Response<Employee>(mappedEmployee, null, false);
            }
            catch (Exception ex)
            {
                return new Response<Employee>(null, ex.Message, true);

            }
        }

        public Response<EmployeeVM> GetEmployeeById(int id)
        {
            try
            {
                var result = _employeeRepo.GetEmployeeById(id);
                if (result != null)
                {
                    var mappedEmployee = _mapper.Map<Employee, EmployeeVM>(result);
                    return new Response<EmployeeVM>(mappedEmployee, null, false);


                }
                else
                {
                    return new Response<EmployeeVM>(null, "there is no Employee with this Id", true);
                }





            }catch(Exception ex)
            {
                return new Response<EmployeeVM>(null, ex.Message, true);

            }
        }
        public Response<bool> DeleteEmployee(int id)
        {

            try
            {
                var result = _employeeRepo.Delete(id);
                if (result)
                {

                    return new Response<bool>(true, null, false);

                }
                else
                {

                    return new Response<bool>(false, "Employee not found.", true);

                }
            }
            catch (Exception ex)
            {

                return new Response<bool>(false, ex.Message, true);

            }

        }
    }
}
