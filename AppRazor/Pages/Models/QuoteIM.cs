using System.ComponentModel.DataAnnotations;
using Models.Interfaces;

namespace AppRazor.Models;

public class QuoteIM
{
    public Guid QuoteId { get; set; }

    [Required(ErrorMessage = "A quote must have an author.")]
    public string Author { get; set; }

    [Required(ErrorMessage = "A quote must have text.")]
    public string QuoteText { get; set; }

    public QuoteIM() { }

    public QuoteIM(IQuote q)
    {
        QuoteId = q.QuoteId;
        Author = q.Author;
        QuoteText = q.QuoteText;
    }

    public IQuote UpdateModel(IQuote model)
    {
        model.Author = Author;
        model.QuoteText = QuoteText;
        return model;
    }
}
