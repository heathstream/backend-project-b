using AppMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class FriendDetailsController : Controller
{
    readonly IFriendsService _friendsService;

    // GET: FriendDetailsController
    public async Task<ActionResult> Index(Guid id)
    {
        var vm = new FriendDetailsModel()
        {
            Friend = (await _friendsService.ReadFriendAsync(id, false)).Item,
        };

        return View(vm);
    }

    public FriendDetailsController(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }
}
