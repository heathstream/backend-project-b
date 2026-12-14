using AppRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Seido.Utilities.SeedGenerator;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class FriendsListModel : PageModel
    {
        readonly IFriendsService _friendsService;

        [BindProperty]
        public List<FriendIM> FriendIMs { get; set; } = new();

        [BindProperty]
        public int NrOfPages { get; set; }

        public int PageSize { get; } = 10;

        [BindProperty]
        public int ThisPageNr { get; set; } = 0;

        [BindProperty]
        public int PrevPageNr { get; set; } = 0;

        [BindProperty]
        public int NextPageNr { get; set; } = 0;

        [BindProperty]
        public int PresentPages { get; set; } = 0;

        [BindProperty]
        public string SearchFilter { get; set; }

        public Dictionary<string, List<string>> AllCitiesByCountry = new();

        [BindProperty]
        public string CountryFilter { get; set; }

        [BindProperty]
        public string AppliedCountryFilter { get; set; }
        public List<string> ValidCountries = new();

        [BindProperty]
        public string CityFilter { get; set; }

        [BindProperty]
        public string AppliedCityFilter { get; set; }
        public List<string> ValidCities = new();

        public async Task<IActionResult> OnGet(
            string pageNumber,
            string search,
            string country,
            string city
        )
        {
            ThisPageNr = int.TryParse(pageNumber, out int number) ? number : ThisPageNr;
            SearchFilter = search;

            LoadCitiesAndCountries();
            AppliedCountryFilter = CountryFilter = country;
            AppliedCityFilter = CityFilter = city;

            await LoadFriends();
            return Page();
        }

        public async Task<IActionResult> OnPostSearch()
        {
            ModelState.Clear();
            ThisPageNr = 0;

            LoadCitiesAndCountries();
            AppliedCityFilter = CityFilter;
            AppliedCountryFilter = CountryFilter;

            await LoadFriends();
            return Page();
        }

        public IActionResult OnPostCountryChanged()
        {
            CityFilter = null;
            ModelState.Remove(nameof(CityFilter));

            LoadCitiesAndCountries();

            return Page();
        }

        public IActionResult OnPostCityChanged()
        {
            ModelState.Remove(nameof(CountryFilter));

            LoadCitiesAndCountries();

            return Page();
        }

        async Task LoadFriends()
        {
            var response = await _friendsService.ReadFriendsAsync(
                true,
                false,
                SearchFilter?.Trim().ToLower(),
                ThisPageNr,
                PageSize,
                AppliedCountryFilter,
                AppliedCityFilter
            );

            FriendIMs = response.PageItems.Select(f => new FriendIM(f)).ToList();
            NrOfPages = (int)Math.Ceiling((double)response.DbItemsCount / PageSize);
            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);
            PresentPages = Math.Min(3, NrOfPages);
        }

        void LoadCitiesAndCountries()
        {
            ValidCountries = AllCitiesByCountry.Select(c => c.Key).ToList();

            if (!string.IsNullOrEmpty(CountryFilter))
            {
                ValidCities = AllCitiesByCountry[CountryFilter] ?? [];
            }
            else
            {
                ValidCities = AllCitiesByCountry.SelectMany(c => c.Value).ToList();
            }

            if (!string.IsNullOrEmpty(CityFilter))
            {
                ModelState.Remove(nameof(CountryFilter));
                CountryFilter =
                    AllCitiesByCountry.FirstOrDefault(c => c.Value.Contains(CityFilter)).Key
                    ?? null;
            }
            else
            {
                ModelState.Remove(nameof(CityFilter));
            }
        }

        public FriendsListModel(IFriendsService friendsService, SeedGenerator seeder)
        {
            _friendsService = friendsService;
            AllCitiesByCountry = seeder.AllCitiesByCountry;
        }
    }
}

namespace AppRazor.Models
{
    public class FriendIM
    {
        public Guid FriendId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        public FriendIM() { }

        public FriendIM(IFriend f)
        {
            FriendId = f.FriendId;
            FirstName = f.FirstName;
            LastName = f.LastName;
            City = f.Address?.City;
            Country = f.Address?.Country;
        }

        public IFriend UpdateModel(IFriend model)
        {
            model.FirstName = FirstName;
            model.LastName = LastName;
            return model;
        }
    }

    public class AddressIM
    {
        public Guid AddressId { get; set; }
        public string StreetAddress { get; set; }
        public int ZipCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        public AddressIM() { }

        public AddressIM(IAddress a)
        {
            AddressId = a.AddressId;
            StreetAddress = a.StreetAddress;
            ZipCode = a.ZipCode;
            City = a.City;
            Country = a.Country;
        }

        public IAddress UpdateModel(IAddress model)
        {
            model.StreetAddress = StreetAddress;
            model.ZipCode = ZipCode;
            model.City = City;
            model.Country = Country;
            return model;
        }
    }
}
