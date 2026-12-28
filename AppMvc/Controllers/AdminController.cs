using AppMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class AdminController : Controller
{
    readonly IAdminService _adminService;

    [HttpGet]
    public async Task<IActionResult> Seed()
    {
        var vm = new SeedModel();
        await LoadGuestInfoAsync(vm);
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Seed(SeedModel vm)
    {
        if (ModelState.IsValid)
        {
            if (vm.RemoveSeeds)
            {
                await _adminService.RemoveSeedAsync(true);
                await _adminService.RemoveSeedAsync(false);
            }
            await _adminService.SeedAsync(vm.NrOfItemsToSeed);

            return RedirectToAction("Overview");
        }

        await LoadGuestInfoAsync(vm);
        return View(vm);
    }

    private async Task LoadGuestInfoAsync(SeedModel vm)
    {
        var info = await _adminService.GuestInfoAsync();
        vm.AddressCount = info.Item.Db.NrSeededAddresses + info.Item.Db.NrUnseededAddresses;
        vm.FriendCount = info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends;
        vm.PetCount = info.Item.Db.NrSeededPets + info.Item.Db.NrUnseededPets;
        vm.QuoteCount = info.Item.Db.NrSeededQuotes + info.Item.Db.NrUnseededQuotes;
    }

    [HttpGet]
    public async Task<IActionResult> Overview()
    {
        var vm = new OverviewModel();
        vm.Info = (await _adminService.GuestInfoAsync()).Item;
        return View(vm);
    }

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }
}
