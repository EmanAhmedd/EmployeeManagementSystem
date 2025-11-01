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
    public interface IDepartmentService
    {
        public Response<Department> AddDepartment(Department department);

        public Response<Department> EditDepartment(DepartmentVM department);
        public Response<DepartmentVM> GetDepartmentById(int id);
        public Response<List<DepartmentVM>> GetAllDepartments();
        public Response<bool> DeleteDepartment(int id);
    }
}
