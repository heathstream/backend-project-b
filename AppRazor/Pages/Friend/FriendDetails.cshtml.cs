using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class FriendDetailsModel : PageModel
    {
        readonly IFriendsService _service = null;
        readonly ILogger<FriendDetailsModel> _logger = null;

        public IFriend Friend { get; set; }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Friend = (await _service.ReadFriendAsync(id, false)).Item;

            return Page();
        }

        public FriendDetailsModel(IFriendsService service, ILogger<FriendDetailsModel> logger)
        {
            _service = service;
            _logger = logger;
        }
    }
}
