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

        public List<IFriend> Friends { get; set; } = new();

        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;
        public int ThisPageNr { get; set; } = 0;
        public int PrevPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int PresentPages { get; set; } = 0;

        [BindProperty]
        public string SearchFilter { get; set; }

        public Dictionary<string, List<string>> AllCitiesByCountry = new();

        [BindProperty]
        public string CountryFilter { get; set; }
        public List<string> ValidCountries = new();

        [BindProperty]
        public string CityFilter { get; set; }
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
            CountryFilter = country;
            CityFilter = city;

            LoadCitiesAndCountries();
            await LoadFriends();
            return Page();
        }

        public async Task<IActionResult> OnPostSearch()
        {
            ThisPageNr = 0;

            LoadCitiesAndCountries();
            await LoadFriends();
            return Page();
        }

        public async Task<IActionResult> OnPostCountryChanged()
        {
            CityFilter = null;
            ModelState.Remove(nameof(CountryFilter));

            LoadCitiesAndCountries();
            await LoadFriends();
            return Page();
        }

        public async Task<IActionResult> OnPostCityChanged()
        {
            ModelState.Remove(nameof(CountryFilter));

            LoadCitiesAndCountries();
            await LoadFriends();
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
                CountryFilter,
                CityFilter
            );

            Friends = response.PageItems;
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
