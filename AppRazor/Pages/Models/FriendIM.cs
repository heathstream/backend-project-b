using System.ComponentModel.DataAnnotations;
using Models.Interfaces;

namespace AppRazor.Models;

public class FriendIM : InputModel
{
    public Guid FriendId { get; set; }

    [Required(ErrorMessage = "A friend must have a first name.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "A friend must have a last name.")]
    public string LastName { get; set; }

    public AddressIM Address { get; set; }
    public List<PetIM> Pets { get; set; }
    public List<QuoteIM> Quotes { get; set; }

    public FriendIM() { }

    public FriendIM(IFriend f)
    {
        FriendId = f.FriendId;
        FirstName = f.FirstName;
        LastName = f.LastName;
        Address = new AddressIM(f.Address);
        Pets = f.Pets.Select(p => new PetIM(p)).ToList();
        Quotes = f.Quotes.Select(q => new QuoteIM(q)).ToList();
    }

    public IFriend UpdateModel(IFriend model)
    {
        model.FirstName = FirstName;
        model.LastName = LastName;
        return model;
    }
}
