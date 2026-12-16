using System.ComponentModel.DataAnnotations;
using Models.Interfaces;

namespace AppRazor.Models;

public class PetIM : InputModel
{
    public Guid PetId { get; set; }

    [Required(ErrorMessage = "A pet must have a name.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "A pet must have a mood.")]
    public AnimalMood? Mood { get; set; }

    [Required(ErrorMessage = "A pet must be a kind of animal.")]
    public AnimalKind? Kind { get; set; }

    public PetIM() { }

    public PetIM(IPet p)
    {
        PetId = p.PetId;
        Name = p.Name;
        Mood = p.Mood;
        Kind = p.Kind;
    }

    public IPet UpdateModel(IPet model)
    {
        model.Name = Name;
        model.Mood = Mood.Value;
        model.Kind = Kind.Value;
        return model;
    }
}
