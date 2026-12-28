using System.ComponentModel.DataAnnotations;
using Models.DTO;
using Models.Interfaces;

namespace AppMvc.InputModels;

public class QuoteIM : InputModel
{
    public Guid QuoteId { get; set; }

    [Required(ErrorMessage = "A quote must have an author.")]
    public string Author { get; set; }

    [Required(ErrorMessage = "A quote must have text.")]
    public string QuoteText { get; set; }

    [Required(ErrorMessage = "A quote must have an author.")]
    public string EditedAuthor { get; set; }

    [Required(ErrorMessage = "A quote must have text.")]
    public string EditedQuoteText { get; set; }

    public QuoteIM() { }

    public QuoteIM(IQuote q)
    {
        QuoteId = q.QuoteId;
        Author = EditedAuthor = q.Author;
        QuoteText = EditedQuoteText = q.QuoteText;
    }

    public IQuote UpdateModel(IQuote model)
    {
        model.Author = Author;
        model.QuoteText = QuoteText;
        return model;
    }

    public QuoteCuDto CreateCuDto() =>
        new QuoteCuDto()
        {
            QuoteId = null,
            Author = Author,
            Quote = QuoteText,
        };
}
