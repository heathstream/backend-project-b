using AppMvc.InputModels;
using Models.Interfaces;
using Seido.Utilities.SeedGenerator;

namespace AppMvc.Models;

public class FriendsListModel
{
    public List<FriendIM> FriendIMs { get; set; } = new();

    public int NrOfPages { get; set; }

    public int PageSize { get; } = 10;

    public int ThisPageNr { get; set; } = 0;

    public int PrevPageNr { get; set; } = 0;

    public int NextPageNr { get; set; } = 0;

    public int PresentPages { get; set; } = 0;

    public string SearchFilter { get; set; }

    public Dictionary<string, List<string>> AllCitiesByCountry = new();

    public string CountryFilter { get; set; }

    public string AppliedCountryFilter { get; set; }
    public List<string> ValidCountries = new();

    public string CityFilter { get; set; }

    public string AppliedCityFilter { get; set; }
    public List<string> ValidCities = new();

    public bool UseSeeds { get; set; }

    public FriendsListModel() { }
}
