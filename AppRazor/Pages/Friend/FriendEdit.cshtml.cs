using AppRazor.Models;
using AppRazor.SeidoHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models.DTO;
using Models.Interfaces;
using Seido.Utilities.SeedGenerator;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class FriendEditModel : PageModel
    {
        readonly IFriendsService _friendsService;
        readonly IPetsService _petsService;
        readonly IQuotesService _quotesService;
        readonly IAddressesService _addressesService;

        readonly ILogger<FriendEditModel> _logger = null;

        [BindProperty]
        public FriendIM FriendIM { get; set; }

        [BindProperty]
        public string PageHeader { get; set; }

        public ModelValidationResult ValidationResult { get; set; } =
            new ModelValidationResult(false, null, null);

        public List<SelectListItem> CityItems { get; set; }

        public List<SelectListItem> CountryItems { get; set; }

        public List<SelectListItem> PetMoodItems { get; set; } =
            new List<SelectListItem>().PopulateSelectList<AnimalMood>();

        public List<SelectListItem> PetKindItems { get; set; } =
            new List<SelectListItem>().PopulateSelectList<AnimalKind>();

        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id.HasValue)
            {
                PageHeader = "Edit friend details";
                var friend = (await _friendsService.ReadFriendAsync(id.Value, false)).Item;
                FriendIM = new FriendIM(friend);
                return Page();
            }

            PageHeader = "Create a new friend";
            FriendIM = new FriendIM { InputModelStatus = InputModelStatus.Inserted };
            return Page();
        }

        public IActionResult OnPostAddPet()
        {
            string[] keys =
            {
                "FriendIM.NewPet.Name",
                "FriendIM.NewPet.Mood",
                "FriendIM.NewPet.Kind",
            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            FriendIM.NewPet.InputModelStatus = InputModelStatus.Inserted;
            FriendIM.NewPet.PetId = Guid.NewGuid();
            FriendIM.Pets.Add(FriendIM.NewPet);
            FriendIM.NewPet = new PetIM();

            return Page();
        }

        public IActionResult OnPostEditPet(Guid petId)
        {
            int idx = FriendIM.Pets.FindIndex(a => a.PetId == petId);
            string[] keys =
            {
                $"FriendIM.Pets[{idx}].EditedName",
                $"FriendIM.Pets[{idx}].EditedMood",
                $"FriendIM.Pets[{idx}].EditedKind",
            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            var pet = FriendIM.Pets[idx];
            if (pet.InputModelStatus != InputModelStatus.Inserted)
            {
                pet.InputModelStatus = InputModelStatus.Modified;
            }

            pet.Name = pet.EditedName;
            pet.Mood = pet.EditedMood;
            pet.Kind = pet.EditedKind;

            return Page();
        }

        public IActionResult OnPostDeletePet(Guid petId)
        {
            var pet = FriendIM.Pets.First(p => p.PetId == petId);

            if (pet.InputModelStatus == InputModelStatus.Inserted)
            {
                FriendIM.Pets.Remove(pet);
            }
            else
            {
                pet.InputModelStatus = InputModelStatus.Deleted;
            }

            return Page();
        }

        public IActionResult OnPostAddQuote()
        {
            string[] keys = { "FriendIM.NewQuote.Author", "FriendIM.NewQuote.QuoteText" };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            FriendIM.NewQuote.InputModelStatus = InputModelStatus.Inserted;
            FriendIM.NewQuote.QuoteId = Guid.NewGuid();
            FriendIM.Quotes.Add(FriendIM.NewQuote);
            FriendIM.NewQuote = new QuoteIM();

            return Page();
        }

        public IActionResult OnPostEditQuote(Guid quoteId)
        {
            int idx = FriendIM.Quotes.FindIndex(a => a.QuoteId == quoteId);
            string[] keys =
            {
                $"FriendIM.Quotes[{idx}].EditedAuthor",
                $"FriendIM.Quotes[{idx}].EditedQuoteText",
            };

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            var quotes = FriendIM.Quotes[idx];
            if (quotes.InputModelStatus != InputModelStatus.Inserted)
            {
                quotes.InputModelStatus = InputModelStatus.Modified;
            }

            quotes.Author = quotes.EditedAuthor;
            quotes.QuoteText = quotes.EditedQuoteText;

            return Page();
        }

        public IActionResult OnPostDeleteQuote(Guid quoteId)
        {
            var quote = FriendIM.Quotes.First(p => p.QuoteId == quoteId);

            if (quote.InputModelStatus == InputModelStatus.Inserted)
            {
                FriendIM.Quotes.Remove(quote);
            }
            else
            {
                quote.InputModelStatus = InputModelStatus.Deleted;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            string[] keys =
            {
                "FriendIM.FirstName",
                "FriendIM.LastName",
                "FriendIM.Birthday",
                "FriendIM.Email",
            };

            if (!ModelState.IsValidPartially(out var validationResult, keys))
            {
                ValidationResult = validationResult;
                return Page();
            }

            bool isNew = FriendIM.InputModelStatus == InputModelStatus.Inserted;

            IFriend friend = isNew
                ? (await _friendsService.CreateFriendAsync(FriendIM.CreateCuDto())).Item
                : (await _friendsService.ReadFriendAsync(FriendIM.FriendId, false)).Item;

            FriendIM.FriendId = friend.FriendId;
            friend = FriendIM.UpdateModel(friend);
            await _friendsService.UpdateFriendAsync(new FriendCuDto(friend));

            await SaveAddress(friend);
            await SavePets(friend);
            await SaveQuotes(friend);

            return isNew
                ? RedirectToPage("/Friend/FriendsList")
                : RedirectToPage("/Friend/FriendDetails", new { id = FriendIM.FriendId });
        }

        public async Task SaveAddress(IFriend friend)
        {
            var address = FriendIM.Address;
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

                await _addressesService.CreateAddressAsync(cuDto);
            }
        }

        public async Task SavePets(IFriend friend)
        {
            foreach (var pet in FriendIM.Pets)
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

        public async Task SaveQuotes(IFriend friend)
        {
            foreach (var quote in FriendIM.Quotes)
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

        public async Task<IActionResult> OnPostUndoAsync()
        {
            var friend = (await _friendsService.ReadFriendAsync(FriendIM.FriendId, false)).Item;
            FriendIM = new FriendIM(friend);
            ModelState.Clear();
            return Page();
        }

        public FriendEditModel(
            IFriendsService friendsService,
            IPetsService petsService,
            IQuotesService quotesService,
            IAddressesService addressesService,
            SeedGenerator seeder,
            ILogger<FriendEditModel> logger
        )
        {
            _friendsService = friendsService;
            _petsService = petsService;
            _quotesService = quotesService;
            _addressesService = addressesService;
            _logger = logger;

            CityItems = seeder
                .AllCitiesByCountry.SelectMany(c => c.Value)
                .Select(c => new SelectListItem(c, c))
                .ToList();

            CountryItems = seeder
                .AllCitiesByCountry.Select(c => new SelectListItem(c.Key, c.Key))
                .ToList();
        }
    }
}
