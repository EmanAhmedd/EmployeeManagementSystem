using Microsoft.AspNetCore.Mvc;
using ThreeTier.BLL.ModelVM;
using ThreeTier.BLL.Service.Abstraction;
using ThreeTier.DAL.Entities;

namespace ThreeTier.PL.Controllers
{
    public class DepartmentController :Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        public IActionResult GetAllDepartments()
        {
            var result = _departmentService.GetAllDepartments();
            if (result == null)
                return Content("Service returned null");
            if (result.result == null)
                return Content("Department list is null");

            return View(result);
        }
        [HttpGet]
        public IActionResult AddDepartment()
        {

            return View();
        }

        [HttpPost]
        public IActionResult AddDepartment(Department dept)
        {
            if (!ModelState.IsValid)
                return View(dept);

            var result = _departmentService.AddDepartment(dept);
            if (result.HasErrorOrNot)
            {
                ModelState.AddModelError("", result.errorMessage);
                return View(dept);
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var department = _departmentService.GetDepartmentById(id);
            if (department == null || department.result == null)
                return NotFound();

            return View(department.result);
        }

        [HttpPost]
        public IActionResult Edit(DepartmentVM department)
        {
            if (!ModelState.IsValid)
            {
                foreach (var err in ModelState.Values.SelectMany(v => v.Errors))
                    Console.WriteLine(err.ErrorMessage);

                return View(department);
            }


            var result = _departmentService.EditDepartment(department);
            if (!result.HasErrorOrNot)
                return RedirectToAction("Details", new { id = department.Id });
            else
            {

                ViewBag.Error = result.errorMessage;
                return View(department);

            }
        }


        public IActionResult Details(int id)
        {
            try
            {
                var result = _departmentService.GetDepartmentById(id);
                return View(result);


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _departmentService.DeleteDepartment(id);

            if (!result.HasErrorOrNot)
            {
                return RedirectToAction("GetAllDepartments");
            }

            ViewBag.Error = result.errorMessage;
            return View("Error");
        }



    }
}
