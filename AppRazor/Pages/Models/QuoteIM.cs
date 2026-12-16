using Models.Interfaces;

namespace AppRazor.Models;

public class QuoteIM
{
    public StatusIM StatusIM { get; set; }
    public Guid QuoteId { get; set; }
    public string Author { get; set; }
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
