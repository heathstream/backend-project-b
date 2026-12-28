using System.ComponentModel.DataAnnotations;
using Models.DTO;
using Models.Interfaces;

namespace AppMvc.InputModels;

public class AddressIM : InputModel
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

    [Required(ErrorMessage = "An address must have a street address.")]
    public string EditedStreetAddress { get; set; }

    [Required(ErrorMessage = "An address must have a zip code.")]
    public int EditedZipCode { get; set; }

    [Required(ErrorMessage = "An address must have a city.")]
    public string EditedCity { get; set; }

    [Required(ErrorMessage = "An address must have a country.")]
    public string EditedCountry { get; set; }

    public AddressIM() { }

    public AddressIM(IAddress a)
    {
        AddressId = a.AddressId;
        StreetAddress = EditedStreetAddress = a.StreetAddress;
        ZipCode = EditedZipCode = a.ZipCode;
        City = EditedCity = a.City;
        Country = EditedCountry = a.Country;
    }

    public IAddress UpdateModel(IAddress model)
    {
        model.StreetAddress = StreetAddress;
        model.ZipCode = ZipCode;
        model.City = City;
        model.Country = Country;
        return model;
    }

    public AddressCuDto CreateCuDto() =>
        new AddressCuDto()
        {
            AddressId = null,
            StreetAddress = StreetAddress,
            ZipCode = ZipCode,
            City = City,
            Country = Country,
        };
}
