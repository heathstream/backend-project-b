using AppMvc.InputModels;
using AppMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Seido.Utilities.SeedGenerator;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class FriendsListController : Controller
{
    readonly IFriendsService _friendsService;
    readonly SeedGenerator _seeder;

    // GET: FriendsListController
    public async Task<IActionResult> Index(
        string pageNumber,
        string search,
        string country,
        string city,
        bool useSeeds = true
    )
    {
        var vm = new FriendsListModel();

        vm.ThisPageNr = int.TryParse(pageNumber, out int number) ? number : vm.ThisPageNr;
        vm.SearchFilter = search;
        vm.UseSeeds = useSeeds;

        LoadCitiesAndCountries(vm);
        vm.AppliedCountryFilter = vm.CountryFilter = country;
        vm.AppliedCityFilter = vm.CityFilter = city;

        await LoadFriends(vm);
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Search(FriendsListModel vm)
    {
        ModelState.Clear();
        vm.ThisPageNr = 0;

        LoadCitiesAndCountries(vm);
        vm.AppliedCityFilter = vm.CityFilter;
        vm.AppliedCountryFilter = vm.CountryFilter;

        await LoadFriends(vm);
        return View("Index", vm);
    }

    [HttpPost]
    public IActionResult ChangeCountry(FriendsListModel vm)
    {
        vm.CityFilter = null;
        ModelState.Remove(nameof(vm.CityFilter));

        LoadCitiesAndCountries(vm);

        return View("Index", vm);
    }

    [HttpPost]
    public IActionResult ChangeCity(FriendsListModel vm)
    {
        ModelState.Remove(nameof(vm.CountryFilter));

        LoadCitiesAndCountries(vm);

        return View("Index", vm);
    }

    async Task LoadFriends(FriendsListModel vm)
    {
        var response = await _friendsService.ReadFriendsAsync(
            vm.UseSeeds,
            false,
            vm.SearchFilter?.Trim().ToLower(),
            vm.ThisPageNr,
            vm.PageSize,
            vm.AppliedCountryFilter,
            vm.AppliedCityFilter
        );

        vm.FriendIMs = response.PageItems.Select(f => new FriendIM(f)).ToList();
        vm.NrOfPages = (int)Math.Ceiling((double)response.DbItemsCount / vm.PageSize);
        vm.PrevPageNr = Math.Max(0, vm.ThisPageNr - 1);
        vm.NextPageNr = Math.Min(vm.NrOfPages - 1, vm.ThisPageNr + 1);
        vm.PresentPages = Math.Min(3, vm.NrOfPages);
    }

    void LoadCitiesAndCountries(FriendsListModel vm)
    {
        vm.ValidCountries = _seeder.AllCitiesByCountry.Select(c => c.Key).ToList();

        if (!string.IsNullOrEmpty(vm.CountryFilter))
        {
            vm.ValidCities = _seeder.AllCitiesByCountry[vm.CountryFilter] ?? [];
        }
        else
        {
            vm.ValidCities = _seeder.AllCitiesByCountry.SelectMany(c => c.Value).ToList();
        }

        if (!string.IsNullOrEmpty(vm.CityFilter))
        {
            ModelState.Remove(nameof(vm.CountryFilter));
            vm.CountryFilter =
                _seeder.AllCitiesByCountry.FirstOrDefault(c => c.Value.Contains(vm.CityFilter)).Key
                ?? null!;
        }
        else
        {
            ModelState.Remove(nameof(vm.CityFilter));
        }
    }

    public FriendsListController(IFriendsService friendsService, SeedGenerator seeder)
    {
        _friendsService = friendsService;
        _seeder = seeder;
    }
}
