using Company02DAL.models;
using CompanyG02BLL.interfaces;
using CompanyG02BLL.repositrios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CompanyG02PL.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private IDepartmentRepository DepartmentRepository;
        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            DepartmentRepository = departmentRepository;
        }
        public async Task<IActionResult> Index()
        {
            var department = await DepartmentRepository.GetAll();

            return View(department);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            if (ModelState.IsValid)
            {
               await DepartmentRepository.Add(department);

                return RedirectToAction("Index");
            }
            return View(department);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)

                return BadRequest();


            var department =await DepartmentRepository.GetById(id.Value);
            if (department is null)

                return NotFound();


            return View(department);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)

                return BadRequest();


            var department =await DepartmentRepository.GetById(id.Value);
            if (department is null)

                return NotFound();


            return View(department);
        }
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    DepartmentRepository.Update(department);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {

                    ModelState.AddModelError(string.Empty, "An error occurred while updating the department: " + ex.Message);
                }


            }
            return View(department);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)

                return BadRequest();
            var department =await DepartmentRepository.GetById(id.Value);
            if (department is null)
                return NotFound();
            return View(department);

        }

        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                DepartmentRepository.Delete(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while deleting the department: " + ex.Message);
                var department =await DepartmentRepository.GetById(id);
                if (department is null)
                    return NotFound();
                return View(department);
            }
        }
    }
}
