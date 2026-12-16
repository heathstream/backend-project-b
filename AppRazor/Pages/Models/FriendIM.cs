using Models.Interfaces;

namespace AppRazor.Models;

public class FriendIM
{
    public StatusIM StatusIM { get; set; }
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
