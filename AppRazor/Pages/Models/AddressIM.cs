using Models.Interfaces;

namespace AppRazor.Models;

public class AddressIM
{
    public StatusIM StatusIM { get; set; }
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
