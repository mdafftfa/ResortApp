using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using ResortApp.Domain.Entities;

namespace ResortApp.Web.ViewModels;

public class VillaNumberVM
{
    public VillaNumber VillaNumber { get; set; } = new();
    [ValidateNever]
    public IEnumerable<SelectListItem>? VillaList { get; set; }
}