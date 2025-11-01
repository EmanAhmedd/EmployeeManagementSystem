using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThreeTier.BLL.ModelVM;
using ThreeTier.BLL.ModelVM.ResponseResult;
using ThreeTier.BLL.Service.Abstraction;
using ThreeTier.DAL.Entities;
using ThreeTier.DAL.Repo.Abstraction;
using ThreeTier.DAL.Repo.Implementation;

namespace ThreeTier.BLL.Service.Implementation
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepo _departmentRepo;
        private readonly IMapper _mapper;

        public DepartmentService(IDepartmentRepo departmentRepo,IMapper mapper)
        {
            _departmentRepo = departmentRepo;
            _mapper = mapper;
        }
        public Response<Department> AddDepartment(Department department)
        {
            try
            {
                var result = _departmentRepo.Add(department);
                return new Response<Department>(department, null, false);
            }
            catch (Exception ex)
            {
                return new Response<Department>(null, ex.Message, true);

            }

        }

        public Response<Department> EditDepartment(DepartmentVM department)
        {
            try
            {
                var mappedDept = _mapper.Map<DepartmentVM, Department>(department);
                var result = _departmentRepo.Edit(mappedDept);
                return new Response<Department>(mappedDept, null, false);
            }
            catch (Exception ex)
            {
                return new Response<Department>(null, ex.Message, true);

            }
        }

        public Response<List<DepartmentVM>> GetAllDepartments()
        {
            try
            {
                var result = _departmentRepo.GetAllDepartments(/*emp => emp.IsDeleted==false*/);
                var map = _mapper.Map<List<Department>, List<DepartmentVM>>(result);
                return new Response<List<DepartmentVM>>(map, null, false);

            }
            catch (Exception ex)
            {
                return new Response<List<DepartmentVM>>(null, ex.Message, true);

            }
        }

        public Response<DepartmentVM> GetDepartmentById(int id)
        {
            try
            {
                var result = _departmentRepo.GetDepartmentById(id);
                if (result != null)
                {
                    var mappedDepartment = _mapper.Map<Department, DepartmentVM>(result);
                    return new Response<DepartmentVM>(mappedDepartment, null, false);


                }
                else
                {
                    return new Response<DepartmentVM>(null, "there is no Employee with this Id", true);
                }





            }
            catch (Exception ex)
            {
                return new Response<DepartmentVM>(null, ex.Message, true);

            }
        }
        public Response<bool> DeleteDepartment(int id)
        {

            try
            {
                var result = _departmentRepo.Delete(id);
                if (result)
                {
                    
                    return new Response<bool>(true,null,false);

                }
                else
                {
                    
                    return new Response<bool>(false, "Department not found.", true);

                }
            }
            catch (Exception ex)
            {
                
                return new Response<bool>(false, ex.Message, true);

            }

        }

    }
}
