using System.ComponentModel.DataAnnotations;
using Models.Interfaces;

namespace AppRazor.Models;

public class AddressIM
{
    public Guid AddressId { get; set; }

    [Required(ErrorMessage = "An address must have a street address.")]
    public string StreetAddress { get; set; }

    [Required(ErrorMessage = "An address must have a zip code.")]
    public int ZipCode { get; set; }

    [Required(ErrorMessage = "An address must have a city.")]
    public string City { get; set; }

    [Required(ErrorMessage = "An address must have a country.")]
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
