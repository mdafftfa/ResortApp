using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ResortApp.Application.Common.Interfaces;
using ResortApp.Application.Common.Utility;
using ResortApp.Application.Services.Interface;
using ResortApp.Domain.Entities;
using ResortApp.Web.ViewModels;

namespace ResortApp.Web.Controllers;

[Authorize(Roles = SD.Role_Admin)]
public class AmenityController : Controller
{

    private readonly IAmenityService _amenityService;
    private readonly IVillaService _villaService;

    public AmenityController(IAmenityService amenityService, IVillaService villaService)
    {
        _amenityService = amenityService;
        _villaService = villaService;
    }

    public IActionResult Index()
    {
        var amenities = _amenityService.GetAllAmenities();
        return View(amenities);
    }

    public IActionResult Create()
    {
        AmenityVM amenityVm = new()
        {
            Amenity = new Amenity { Name = string.Empty },
            VillaList = _villaService.GetAllVillas().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            })
        };
        return View(amenityVm);
    }

    [HttpPost]
    public IActionResult Create(AmenityVM obj)
    {
        // ModelState.Remove("Villa");
        if (ModelState.IsValid && obj.Amenity is not null)
        {
            _amenityService.CreateAmenity(obj.Amenity);
            TempData["success"] = "The amenity has been created successfully!";
            return RedirectToAction(nameof(Index));
        }

        obj.VillaList = _villaService.GetAllVillas().Select(u => new SelectListItem
        {
            Text = u.Name,
            Value = u.Id.ToString()
        });

        return View(obj);
    }

    public IActionResult Update(int amenityId)
    {
        var amenity = _amenityService.GetAmenityById(amenityId);
        if (amenity is null)
        {
            return RedirectToAction("Error", "Home");
        }

        AmenityVM amenityVm = new()
        {
            VillaList = _villaService.GetAllVillas().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            }),
            Amenity = amenity
        };

        return View(amenityVm);
    }

    [HttpPost]
    public IActionResult Update(AmenityVM amenityVm)
    {
        if (ModelState.IsValid && amenityVm.Amenity is not null)
        {
            _amenityService.UpdateAmenity(amenityVm.Amenity);
            TempData["success"] = "The amenity has been updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        amenityVm.VillaList = _villaService.GetAllVillas().Select(u => new SelectListItem
        {
            Text = u.Name,
            Value = u.Id.ToString()
        });

        return View(amenityVm);
    }


    public IActionResult Delete(int amenityId)
    {
        var amenity = _amenityService.GetAmenityById(amenityId);
        if (amenity is null)
        {
            return RedirectToAction("Error", "Home");
        }

        AmenityVM amenityVm = new()
        {
            VillaList = _villaService.GetAllVillas().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            }),
            Amenity = amenity
        };

        return View(amenityVm);
    }

    [HttpPost]
    public IActionResult Delete(AmenityVM amenityVm)
    {
        if (amenityVm.Amenity is null)
        {
            return BadRequest();
        }

        Amenity? objFromDb = _amenityService.GetAmenityById(amenityVm.Amenity.Id);
        if (objFromDb is not null)
        {
            _amenityService.DeleteAmenity(objFromDb.Id);
            TempData["success"] = "The amenity has been deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        TempData["error"] = "The amenity could not be deleted!";
        return View();
    }

}