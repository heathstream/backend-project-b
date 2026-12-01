using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class SeedModel : PageModel
    {
        readonly IAdminService _adminService;
        readonly ILogger<SeedModel> _logger;

        public int AddressCount { get; set; }
        public int FriendCount { get; set; }
        public int PetCount { get; set; }
        public int QuoteCount { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "You must enter nr of items to seed")]
        public int NrOfItemsToSeed { get; set; } = 100;

        [BindProperty]
        public bool RemoveSeeds { get; set; } = true;

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadGuestInfoAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                if (RemoveSeeds)
                {
                    await _adminService.RemoveSeedAsync(true);
                    await _adminService.RemoveSeedAsync(false);
                }
                await _adminService.SeedAsync(NrOfItemsToSeed);

                return RedirectToPage("/DataSourceInfo");
            }

            await LoadGuestInfoAsync();
            return Page();
        }

        private async Task LoadGuestInfoAsync()
        {
            var info = await _adminService.GuestInfoAsync();
            AddressCount = info.Item.Db.NrSeededAddresses + info.Item.Db.NrUnseededAddresses;
            FriendCount = info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends;
            PetCount = info.Item.Db.NrSeededPets + info.Item.Db.NrUnseededPets;
            QuoteCount = info.Item.Db.NrSeededQuotes + info.Item.Db.NrUnseededQuotes;
        }

        public SeedModel(IAdminService adminService, ILogger<SeedModel> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }
    }
}
