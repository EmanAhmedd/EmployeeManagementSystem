using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ThreeTier.DAL.Entities;

namespace ThreeTier.DAL.Repo.Abstraction
{
    public interface IEmployeeRepo
    {
        bool Add(Employee employee);
        bool Edit(Employee employee);

        bool ToggleButton(Employee employee);

        Employee GetEmployeeById(int id);

        public bool Delete(int id);

        List<Employee> GetAllEmployees(Expression<Func<Employee, bool>>? Filter = null);

    }
}
