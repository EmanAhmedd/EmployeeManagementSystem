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
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly AppDbContext _context;
        public EmployeeRepo(AppDbContext context)
        {
            _context = context;
        }
        
        // dy 3'leban sah bs check 3liha bardo
        public bool Add(Employee employee)
        {
            try
            {
                var result = _context.Employees.Add(employee);
                _context.SaveChanges();

                if ( result.Entity.Id >0){
                    return true;
                }else
                {
                    return false;
                }
                
            }
            catch (Exception ex)
            {
                throw;

            }
        }


        public bool Edit(Employee employee)
        {
            try
            {
                var existEmployee = _context.Employees.Where(emp=> emp.Id ==employee.Id).
                    FirstOrDefault();
                if (existEmployee != null)
                {
                    var result = existEmployee.Update(employee.Name,employee.Salary,"Eman");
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

        public List<Employee> GetAllEmployees(Expression<Func<Employee, bool>>? Filter = null) // Filter : emp => emp.Name =="Ahmed"
        {
            
              
            
            try
            {
                if (Filter != null)
                {
                    var result = _context.Employees.Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = _context.Employees.ToList();
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw;

            }
            
        }

        public Employee GetEmployeeById(int id)
        {
            try
            {
                
                    var result = _context.Employees.Where(emp => emp.Id ==  id).FirstOrDefault();
                    return result;
              
            }
            catch (Exception ex)
            {
                throw;

            }
        }


        // da m3lmltsh byh haga  msh 3arfa hwa 3yzo leh (delete ta2reban)
        public bool ToggleButton(Employee employee)
        {
            try
            {
                var existEmployee = _context.Employees.Where(emp => emp.Id == employee.Id).
                    FirstOrDefault();
                if (existEmployee != null)
                {
                    var result = existEmployee.ToggleStatus("Eman");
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
        public bool Delete(int id)
        {
            var employee = _context.Employees.FirstOrDefault(d => d.Id == id);
            if (employee == null)
                return false;

            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return true;
        }
    }
}
