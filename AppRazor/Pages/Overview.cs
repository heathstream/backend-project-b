using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class OverviewModel : PageModel
    {
        public GstUsrInfoAllDto Info { get; set; }

        readonly ILogger<OverviewModel> _logger;
        readonly IAdminService _service;

        public OverviewModel(ILogger<OverviewModel> logger, IAdminService service)
        {
            _logger = logger;
            _service = service;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Info = (await _service.GuestInfoAsync()).Item;
            return Page();
        }
    }
}
