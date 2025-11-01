using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ThreeTier.BLL.ModelVM;
using ThreeTier.BLL.Service.Abstraction;
using ThreeTier.BLL.Service.Implementation;
using ThreeTier.DAL.Entities;

namespace ThreeTier.PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        public IActionResult Index()
        {
          
            return View();
        }
        public IActionResult GetActiveEmlpoyee()
        {
            var result = _employeeService.GetActiveEmployee();
            if (result == null)
                return Content("Service returned null");
            if (result.result == null)
                return Content("Employee list is null");

            return View(result);
        }

        [HttpGet]
        public IActionResult AddEmployee()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                foreach (var err in ModelState.Values.SelectMany(v => v.Errors))
                    Console.WriteLine(err.ErrorMessage);

                return View(employee);
            }

            var result = _employeeService.AddEmployee(employee);

            if (result.HasErrorOrNot)
            {
                ViewBag.Error = result.errorMessage;
                return View(employee);
            }

            TempData["Success"] = "Employee added successfully.";
            return RedirectToAction("GetActiveEmlpoyee");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null || employee.result == null)
                return NotFound();


            return View(employee.result);
        }

        [HttpPost]
        public IActionResult Edit(EmployeeVM employee)
        {
            if (!ModelState.IsValid)
            {
                foreach (var err in ModelState.Values.SelectMany(v => v.Errors))
                    Console.WriteLine(err.ErrorMessage);

                return View(employee);
            }


            var result = _employeeService.EditEmployee(employee);
            if (!result.HasErrorOrNot)
                return RedirectToAction("Details", new { id = employee.Id });
            else
            {

                ViewBag.Error = result.errorMessage;
                return View(employee);

            }
        }

        public IActionResult Details(int id)
        {
            try
            {
                var result = _employeeService.GetEmployeeById(id);
                if (result == null)
                    return NotFound();
                return View(result);


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public IActionResult Delete(int id)
        {
            var result = _employeeService.DeleteEmployee(id);

            if (!result.HasErrorOrNot)
            {
                return RedirectToAction("GetActiveEmlpoyee");
            }

            ViewBag.Error = result.errorMessage;
            return View("Error");
        }

    }
}
