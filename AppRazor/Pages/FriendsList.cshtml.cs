using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class FriendsListModel : PageModel
    {
        readonly IFriendsService _friendsService;

        public List<IFriend> Friends { get; set; } = new();

        public int NrOfPages { get; set; }
        public int PageSize { get; } = 10;
        public int ThisPageNr { get; set; } = 0;
        public int PrevPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int PresentPages { get; set; } = 0;

        [BindProperty]
        public string SearchFilter { get; set; }

        public async Task<IActionResult> OnGet(string pageNumber, string search)
        {
            ThisPageNr = int.TryParse(pageNumber, out int number) ? number : ThisPageNr;
            SearchFilter = search;

            await LoadFriends();
            return Page();
        }

        public async Task<IActionResult> OnPostSearch()
        {
            ThisPageNr = 0;

            await LoadFriends();
            return Page();
        }

        async Task LoadFriends()
        {
            var response = await _friendsService.ReadFriendsAsync(
                true,
                false,
                SearchFilter?.Trim().ToLower(),
                ThisPageNr,
                PageSize
            );

            Friends = response.PageItems;
            NrOfPages = (int)Math.Ceiling((double)response.DbItemsCount / PageSize);
            PrevPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);
            PresentPages = Math.Min(3, NrOfPages);
        }

        public FriendsListModel(IFriendsService friendsService)
        {
            _friendsService = friendsService;
        }
    }
}
