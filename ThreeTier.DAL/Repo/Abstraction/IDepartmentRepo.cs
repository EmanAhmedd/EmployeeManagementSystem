using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ThreeTier.DAL.Entities;

namespace ThreeTier.DAL.Repo.Abstraction
{
    public interface IDepartmentRepo
    {
        bool Add(Department department);
        bool Edit(Department department);
        public bool Delete(int id);


        Department GetDepartmentById(int id);

        List<Department> GetAllDepartments(Expression<Func<Department, bool>>? Filter = null);
    }
}
