using AutoMapper;
using Company02DAL.models;
using CompanyG02BLL.interfaces;
using CompanyG02BLL.repositrios;
using CompanyG02DAL.models;
using CompanyG02PL.Helpers;
using CompanyG02PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CompanyG02PL.Controllers
{
    [Authorize]
    public class EmpolyeeController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public EmpolyeeController(IUnitOfWork unit,IMapper mapper)
        { 
            this.unitOfWork = unit;
            this.mapper = mapper;
        }
        public async Task<IActionResult> Index(String Name)
        {
            

            if(!string.IsNullOrEmpty(Name))
            {
                var searchResult =  unitOfWork.empolyeeRepository.SearchByName(Name);
                var searchResultVms = mapper.Map<IEnumerable<EmpolyeeViewModel>>(searchResult);
                return View(searchResultVms);
            }
            var empolyess =await unitOfWork.empolyeeRepository.GetAll();
            var empolyeevms = mapper.Map<IEnumerable<EmpolyeeViewModel>>(empolyess);
            return View(empolyeevms);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmpolyeeViewModel empolyeevm)
        {
            if (ModelState.IsValid)
            {
                var empolyee = mapper.Map<Empolyee>(empolyeevm);
                empolyee.ImageName = DocumentSetting.UploadImage(empolyeevm.Image, "Images");
                int restult =await unitOfWork.empolyeeRepository.Add(empolyee);
                if(restult>0)
                {
                    TempData["SuccessMessage"] = "Empolyee created successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to create empolyee.";
                }

                return RedirectToAction("Index");
            }
            return View(empolyeevm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = unitOfWork.departmentRepository.GetAll();
            return View();
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
                return BadRequest();
            var empolyee = await unitOfWork.empolyeeRepository.GetById(id.Value);

            if (empolyee is null)
                return NotFound();
            var empolyeevm = mapper.Map<EmpolyeeViewModel>(empolyee);
            return View(empolyeevm);

        }


        [AutoValidateAntiforgeryToken]
        [HttpPost]
        public  IActionResult Edit([FromRoute] int id,EmpolyeeViewModel empolyeevm)
        {
               if (id != empolyeevm.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                var empolyee = mapper.Map<Empolyee>(empolyeevm);
                 unitOfWork.empolyeeRepository.Update(empolyee);
                return RedirectToAction("Index");
            }
            return View(empolyeevm);
        }
        [HttpGet]

        public IActionResult Edit(int? id)
        {
            if (id is null)
                return BadRequest();
            var empolyee = unitOfWork.empolyeeRepository.GetById(id.Value);
            var empolyeevm = mapper.Map<EmpolyeeViewModel>(empolyee);
             ViewBag.Departments = unitOfWork.departmentRepository.GetAll();
            if (empolyee is null)
                return NotFound();
            return View(empolyeevm);
        }


        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id is null)
                return BadRequest();

            var empolyee = unitOfWork.empolyeeRepository.GetById(id.Value);
            var empolyeevm = mapper.Map<EmpolyeeViewModel>(empolyee);
           
            if (empolyee is null)
                return NotFound();
            return View(empolyeevm);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var empolyee = await unitOfWork.empolyeeRepository.GetById(id);
            try
            {

                unitOfWork.empolyeeRepository.Delete(id);

                DocumentSetting.DeleteFile(empolyee.ImageName, "Images"); 

            }
            catch(Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while deleting the empolyee: " + ex.Message);

                if (empolyee is null)
                    return NotFound();
                return View(empolyee);
            }


            return RedirectToAction("Index");
         }
          



    }
}
