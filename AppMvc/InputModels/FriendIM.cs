using System.ComponentModel.DataAnnotations;
using Models.DTO;
using Models.Interfaces;

namespace AppMvc.InputModels;

public class FriendIM : InputModel
{
    public Guid FriendId { get; set; }

    [Required(ErrorMessage = "A friend must have a first name.")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "A friend must have a last name.")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "A friend must have an email address.")]
    [EmailAddress(ErrorMessage = "Must be a valid email address.")]
    public string Email { get; set; }

    public DateTime? Birthday { get; set; }

    public AddressIM Address { get; set; } = new();
    public List<PetIM> Pets { get; set; } = new();
    public List<QuoteIM> Quotes { get; set; } = new();

    [Required(ErrorMessage = "A friend must have a first name.")]
    public string EditedFirstName { get; set; }

    [Required(ErrorMessage = "A friend must have a last name.")]
    public string EditedLastName { get; set; }

    [Required(ErrorMessage = "A friend must have an email address.")]
    [EmailAddress]
    public string EditedEmail { get; set; }

    public PetIM NewPet { get; set; } = new();
    public QuoteIM NewQuote { get; set; } = new();

    public FriendIM() { }

    public FriendIM(IFriend f)
    {
        FriendId = f.FriendId;
        FirstName = EditedFirstName = f.FirstName;
        LastName = EditedLastName = f.LastName;
        Email = EditedEmail = f.Email;
        Address = f.Address != null ? new AddressIM(f.Address) : Address;
        Pets = f.Pets.Select(p => new PetIM(p)).ToList();
        Quotes = f.Quotes.Select(q => new QuoteIM(q)).ToList();
    }

    public IFriend UpdateModel(IFriend model)
    {
        model.FirstName = FirstName;
        model.LastName = LastName;
        model.Email = Email;
        return model;
    }

    public FriendCuDto CreateCuDto() =>
        new FriendCuDto()
        {
            FriendId = null,
            FirstName = FirstName,
            LastName = LastName,
            Email = Email,
            Birthday = Birthday,
            AddressId = null,
            PetsId = null,
            QuotesId = null,
        };
}
