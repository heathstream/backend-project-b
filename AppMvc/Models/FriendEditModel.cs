using AppMvc.InputModels;
using AppMvc.SeidoHelpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models.Interfaces;
using Seido.Utilities.SeedGenerator;

namespace AppMvc.Models;

public class FriendEditModel
{
    public FriendIM FriendIM { get; set; }

    public string PageHeader { get; set; }

    public ModelValidationResult ValidationResult { get; set; } =
        new ModelValidationResult(false, null, null);

    public List<SelectListItem> CityItems { get; set; }

    public List<SelectListItem> CountryItems { get; set; }

    public List<SelectListItem> PetMoodItems { get; set; } =
        new List<SelectListItem>().PopulateSelectList<AnimalMood>();

    public List<SelectListItem> PetKindItems { get; set; } =
        new List<SelectListItem>().PopulateSelectList<AnimalKind>();

    public FriendEditModel() { }

    public FriendEditModel(SeedGenerator seeder)
    {
        CityItems = seeder
            .AllCitiesByCountry.SelectMany(c => c.Value)
            .Select(c => new SelectListItem(c, c))
            .ToList();

        CountryItems = seeder
            .AllCitiesByCountry.Select(c => new SelectListItem(c.Key, c.Key))
            .ToList();
    }
}
