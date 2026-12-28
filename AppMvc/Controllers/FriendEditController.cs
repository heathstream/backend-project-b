using AppMvc.InputModels;
using AppMvc.Models;
using AppMvc.SeidoHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models.DTO;
using Models.Interfaces;
using Seido.Utilities.SeedGenerator;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class FriendEditController : Controller
{
    readonly IFriendsService _friendsService;
    readonly IPetsService _petsService;
    readonly IQuotesService _quotesService;
    readonly IAddressesService _addressesService;

    readonly ILogger<FriendEditModel> _logger;
    readonly SeedGenerator _seeder;

    // GET: FriendEditController
    public async Task<ActionResult> Index(Guid? id)
    {
        var vm = new FriendEditModel(new SeedGenerator());

        if (id.HasValue)
        {
            vm.PageHeader = "Edit friend details";
            var friend = (await _friendsService.ReadFriendAsync(id.Value, false)).Item;
            vm.FriendIM = new FriendIM(friend);
            PopulateCitiesAndCountries(vm);
            return View(vm);
        }

        vm.PageHeader = "Create a new friend";
        vm.FriendIM = new FriendIM { InputModelStatus = InputModelStatus.Inserted };
        PopulateCitiesAndCountries(vm);
        return View(vm);
    }

    [HttpPost]
    public IActionResult AddPet(FriendEditModel vm)
    {
        string[] keys = { "FriendIM.NewPet.Name", "FriendIM.NewPet.Mood", "FriendIM.NewPet.Kind" };

        if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
        {
            vm.ValidationResult = validationResult;
            PopulateCitiesAndCountries(vm);
            return View("Index", vm);
        }

        vm.FriendIM.NewPet.InputModelStatus = InputModelStatus.Inserted;
        vm.FriendIM.NewPet.PetId = Guid.NewGuid();
        vm.FriendIM.Pets.Add(vm.FriendIM.NewPet);
        vm.FriendIM.NewPet = new PetIM();
        PopulateCitiesAndCountries(vm);
        return View("Index", vm);
    }

    [HttpPost]
    public IActionResult EditPet(Guid petId, FriendEditModel vm)
    {
        int idx = vm.FriendIM.Pets.FindIndex(a => a.PetId == petId);

        string[] keys =
        {
            $"FriendIM.Pets[{idx}].EditedName",
            $"FriendIM.Pets[{idx}].EditedMood",
            $"FriendIM.Pets[{idx}].EditedKind",
        };

        if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
        {
            vm.ValidationResult = validationResult;
            PopulateCitiesAndCountries(vm);
            return View("Index", vm);
        }

        var pet = vm.FriendIM.Pets[idx];
        if (pet.InputModelStatus != InputModelStatus.Inserted)
        {
            pet.InputModelStatus = InputModelStatus.Modified;
        }

        pet.Name = pet.EditedName;
        pet.Mood = pet.EditedMood;
        pet.Kind = pet.EditedKind;
        PopulateCitiesAndCountries(vm);
        return View("Index", vm);
    }

    [HttpPost]
    public IActionResult DeletePet(Guid petId, FriendEditModel vm)
    {
        var pet = vm.FriendIM.Pets.First(p => p.PetId == petId);

        if (pet.InputModelStatus == InputModelStatus.Inserted)
        {
            vm.FriendIM.Pets.Remove(pet);
        }
        else
        {
            pet.InputModelStatus = InputModelStatus.Deleted;
        }

        PopulateCitiesAndCountries(vm);
        return View("Index", vm);
    }

    [HttpPost]
    public IActionResult AddQuote(FriendEditModel vm)
    {
        string[] keys = { "FriendIM.NewQuote.Author", "FriendIM.NewQuote.QuoteText" };

        if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
        {
            vm.ValidationResult = validationResult;
            PopulateCitiesAndCountries(vm);
            return View("Index", vm);
        }

        vm.FriendIM.NewQuote.InputModelStatus = InputModelStatus.Inserted;
        vm.FriendIM.NewQuote.QuoteId = Guid.NewGuid();
        vm.FriendIM.Quotes.Add(vm.FriendIM.NewQuote);
        vm.FriendIM.NewQuote = new QuoteIM();
        PopulateCitiesAndCountries(vm);
        return View("Index", vm);
    }

    [HttpPost]
    public IActionResult EditQuote(Guid quoteId, FriendEditModel vm)
    {
        int idx = vm.FriendIM.Quotes.FindIndex(a => a.QuoteId == quoteId);
        string[] keys =
        {
            $"FriendIM.Quotes[{idx}].EditedAuthor",
            $"FriendIM.Quotes[{idx}].EditedQuoteText",
        };

        if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
        {
            vm.ValidationResult = validationResult;
            PopulateCitiesAndCountries(vm);
            return View("Index", vm);
        }

        var quotes = vm.FriendIM.Quotes[idx];
        if (quotes.InputModelStatus != InputModelStatus.Inserted)
        {
            quotes.InputModelStatus = InputModelStatus.Modified;
        }

        quotes.Author = quotes.EditedAuthor;
        quotes.QuoteText = quotes.EditedQuoteText;
        PopulateCitiesAndCountries(vm);
        return View("Index", vm);
    }

    [HttpPost]
    public IActionResult DeleteQuote(Guid quoteId, FriendEditModel vm)
    {
        var quote = vm.FriendIM.Quotes.First(p => p.QuoteId == quoteId);

        if (quote.InputModelStatus == InputModelStatus.Inserted)
        {
            vm.FriendIM.Quotes.Remove(quote);
        }
        else
        {
            quote.InputModelStatus = InputModelStatus.Deleted;
        }
        PopulateCitiesAndCountries(vm);
        return View("Index", vm);
    }

    [HttpPost]
    public async Task<IActionResult> SaveFriendAsync(FriendEditModel vm)
    {
        string[] keys =
        {
            "FriendIM.FirstName",
            "FriendIM.LastName",
            "FriendIM.Birthday",
            "FriendIM.Email",
            "FriendIM.Address.StreetAddress",
            "FriendIM.Address.ZipCode",
            "FriendIM.Address.City",
            "FriendIM.Address.Country",
        };

        if (!ModelState.IsValidPartially(out var validationResult, keys))
        {
            vm.ValidationResult = validationResult;
            PopulateCitiesAndCountries(vm);
            return View("Index", vm);
        }

        bool isNew = vm.FriendIM.InputModelStatus == InputModelStatus.Inserted;

        IFriend friend = isNew
            ? (await _friendsService.CreateFriendAsync(vm.FriendIM.CreateCuDto())).Item
            : (await _friendsService.ReadFriendAsync(vm.FriendIM.FriendId, false)).Item;

        vm.FriendIM.FriendId = friend.FriendId;
        friend = vm.FriendIM.UpdateModel(friend);
        await _friendsService.UpdateFriendAsync(new FriendCuDto(friend));

        await SaveAddress(friend);
        await SavePets(friend);
        await SaveQuotes(friend);

        return isNew
            ? RedirectToAction("Index", "FriendsList")
            : RedirectToAction("Index", "FriendDetails", new { id = vm.FriendIM.FriendId });

        async Task SaveAddress(IFriend friend)
        {
            var address = vm.FriendIM.Address;
            var model = friend.Address;

            if (model != null)
            {
                model = address.UpdateModel(model);

                if (!model.Friends.Any(f => f.FriendId == friend.FriendId))
                {
                    model.Friends.Add(friend);
                }

                await _addressesService.UpdateAddressAsync(new AddressCuDto(model));
            }
            else
            {
                var cuDto = address.CreateCuDto();
                cuDto.FriendsId = [friend.FriendId];
                model = (await _addressesService.CreateAddressAsync(cuDto)).Item;
            }
        }

        async Task SavePets(IFriend friend)
        {
            foreach (var pet in vm.FriendIM.Pets)
            {
                switch (pet.InputModelStatus)
                {
                    case InputModelStatus.Deleted:
                        await _petsService.DeletePetAsync(pet.PetId);
                        break;
                    case InputModelStatus.Inserted:
                        var dto = pet.CreateCuDto();
                        dto.FriendId = friend.FriendId;
                        await _petsService.CreatePetAsync(dto);
                        break;
                    case InputModelStatus.Modified:
                        var model = friend.Pets.First(p => p.PetId == pet.PetId);
                        model = pet.UpdateModel(model);
                        model.Friend = friend;
                        await _petsService.UpdatePetAsync(new PetCuDto(model));
                        break;
                }
            }
        }

        async Task SaveQuotes(IFriend friend)
        {
            foreach (var quote in vm.FriendIM.Quotes)
            {
                switch (quote.InputModelStatus)
                {
                    case InputModelStatus.Deleted:
                        await _quotesService.DeleteQuoteAsync(quote.QuoteId);
                        break;
                    case InputModelStatus.Inserted:
                        var dto = quote.CreateCuDto();
                        dto.FriendsId = new List<Guid>() { friend.FriendId };
                        await _quotesService.CreateQuoteAsync(dto);
                        break;
                    case InputModelStatus.Modified:
                        var model = friend.Quotes.First(p => p.QuoteId == quote.QuoteId);
                        model = quote.UpdateModel(model);
                        if (!model.Friends.Any(f => f.FriendId == friend.FriendId))
                            model.Friends.Add(friend);
                        await _quotesService.UpdateQuoteAsync(new QuoteCuDto(model));
                        break;
                }
            }
        }
    }

    [HttpPost]
    public async Task<IActionResult> UndoAsync(FriendEditModel vm)
    {
        var friend = (await _friendsService.ReadFriendAsync(vm.FriendIM.FriendId, false)).Item;
        vm.FriendIM = new FriendIM(friend);
        ModelState.Clear();
        PopulateCitiesAndCountries(vm);
        return View("Index", vm);
    }

    void PopulateCitiesAndCountries(FriendEditModel vm)
    {
        vm.CityItems = _seeder
            .AllCitiesByCountry.SelectMany(c => c.Value)
            .Select(c => new SelectListItem(c, c))
            .ToList();

        vm.CountryItems = _seeder
            .AllCitiesByCountry.Select(c => new SelectListItem(c.Key, c.Key))
            .ToList();
    }

    public FriendEditController(
        IFriendsService friendsService,
        IPetsService petsService,
        IQuotesService quotesService,
        IAddressesService addressesService,
        ILogger<FriendEditModel> logger,
        SeedGenerator seeder
    )
    {
        _friendsService = friendsService;
        _petsService = petsService;
        _quotesService = quotesService;
        _addressesService = addressesService;
        _logger = logger;
        _seeder = seeder;
    }
}
