using System.ComponentModel.DataAnnotations;

namespace AppMvc.Models;

public class SeedModel
{
    readonly ILogger<SeedModel> _logger;

    public int AddressCount { get; set; }
    public int FriendCount { get; set; }
    public int PetCount { get; set; }
    public int QuoteCount { get; set; }

    [Required(ErrorMessage = "You must enter nr of items to seed")]
    public int NrOfItemsToSeed { get; set; } = 100;

    public bool RemoveSeeds { get; set; } = true;
}
