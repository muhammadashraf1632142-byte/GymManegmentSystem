<<<<<<< HEAD
﻿using GymProject.Services.Interfaces;
using GymProject.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;

namespace GymProject.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            return View(await _planService.GetAllAsync(ct));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planService.GetForEditAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited because it is missing, inactive, or has active memberships.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            if (!await _planService.UpdateAsync(id, plan, ct))
            {
                ModelState.AddModelError(string.Empty, "This plan cannot be updated because it is missing, inactive, has active memberships, or the save failed.");
                return View(plan);
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            if (await _planService.ToggleActivationAsync(id, ct))
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "This plan could not be activated or deactivated because it is missing, has an active membership, or the save failed.";
=======
﻿using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Classes;
using GymProject.Repositories.Interfaces;
using GymProject.Services.Interfaces;
using GymProject.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymProject.Controllers
{
    
    public class PlanController : Controller
    {

        
        private readonly IPlanServices planService;

        //Dependency Injection Container
        public PlanController(IPlanServices planService)
        {
            this.planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
          var  PlanVm = await planService.GetAllPlanAsync(ct);
            return View(PlanVm);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            

            var PlanVm = await planService.GetPlanToUpdateAsync(id, ct);

            if (PlanVm is null)
            {
                TempData["ErrorMessage"] = "Plan Cannot Be Updated";
                return RedirectToAction(nameof(Index));
            }

            return View(PlanVm);

        }

        [HttpPost]
        public async Task<IActionResult> Edit( int id , EditPlanViewModel plan , CancellationToken ct)
        {
            // check if the inputs are valid or not
            if (!ModelState.IsValid) return View(plan);

            var result = await planService.UpdatePlanAsync(id, plan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else {

                // Modal Error 
                ModelState.AddModelError(string.Empty, "Failed to Update Plan , Try Again Later...");
                return View(plan);

            }



           

        }


        #region Active & Deactive Plan

        [HttpPost]
        public async Task<IActionResult> ToggleStatus( int id ,CancellationToken ct = default)
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessfullMessage"] = " Plan Status Changed Successfully ";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Change Plan Status , Try Again Later...";
>>>>>>> friend/Gym05
            }

            return RedirectToAction(nameof(Index));
        }
<<<<<<< HEAD
    }
}
=======

        #endregion
    }
}


//ModelState.AddModelError(String.Empty, "Message") -> asp-Validation-summary="modelonly"
//asp-validation-for="PropertyName"

//controller -> service -> Repository -> DbContext -> Database

//service layer -> business logic -> validation -> mapping -> repository layer -> data access logic -> DbContext -> database
>>>>>>> friend/Gym05
