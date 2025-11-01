using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThreeTier.BLL.ModelVM;
using ThreeTier.BLL.ModelVM.ResponseResult;
using ThreeTier.DAL.Entities;

namespace ThreeTier.BLL.Service.Abstraction
{
    public interface IEmployeeService
    {
        //(List<EmployeeVM>, string?, bool) GetActiveEmployee();

        Response<List<EmployeeVM>> GetActiveEmployee();
        Response<List<EmployeeVM>> GetNotActiveEmployee();
        Response<Employee> AddEmployee(Employee employee);
        Response<Employee> EditEmployee(EmployeeVM employee);
        Response<EmployeeVM> GetEmployeeById(int id);
        public Response<bool> DeleteEmployee(int id);



    }
}
