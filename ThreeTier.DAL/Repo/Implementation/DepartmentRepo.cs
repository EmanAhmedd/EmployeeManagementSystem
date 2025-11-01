using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ThreeTier.DAL.Database;
using ThreeTier.DAL.Entities;

namespace ThreeTier.DAL.Repo.Implementation
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly AppDbContext _context;

        public DepartmentRepo(AppDbContext context)
        {
            _context = context;
        }
      
        public bool Add(Department department)
        {
            try
            {
                var result = _context.Department.Add(department);
                _context.SaveChanges();

                if (result.Entity.Id > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                throw;

            }
        }

        public bool Edit(Department department)
        {
            try
            {
                var existDept = _context.Department.Where(dept => dept.Id == department.Id).
                    FirstOrDefault();
                if (existDept != null)
                {
                    var result = existDept.Update(department.Name, department.Area, "Eman");
                    if (result)
                    {
                        _context.SaveChanges();
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                return false;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        

        public List<Department> GetAllDepartments(Expression<Func<Department, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                {
                    var result = _context.Department.Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = _context.Department.ToList();
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw;

            }

        }

        public Department GetDepartmentById(int id)
        {
            try
            {

                var result = _context.Department.Where(dept => dept.Id == id).FirstOrDefault();
                return result;

            }
            catch (Exception ex)
            {
                throw;

            }
        }


        public bool Delete(int id)
        {
            var department = _context.Department.FirstOrDefault(d => d.Id == id);
            if (department == null)
                return false;

            _context.Department.Remove(department);
            _context.SaveChanges();
            return true;
        }




    }
}
