using System.ComponentModel.DataAnnotations;
using Models.DTO;
using Models.Interfaces;

namespace AppMvc.InputModels;

public class PetIM : InputModel
{
    public Guid PetId { get; set; }

    [Required(ErrorMessage = "A pet must have a name.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "A pet must have a mood.")]
    public AnimalMood? Mood { get; set; }

    [Required(ErrorMessage = "A pet must be a kind of animal.")]
    public AnimalKind? Kind { get; set; }

    [Required(ErrorMessage = "A pet must have a name.")]
    public string EditedName { get; set; }

    [Required(ErrorMessage = "A pet must have a mood.")]
    public AnimalMood? EditedMood { get; set; }

    [Required(ErrorMessage = "A pet must be a kind of animal.")]
    public AnimalKind? EditedKind { get; set; }

    public PetIM() { }

    public PetIM(IPet p)
    {
        PetId = p.PetId;
        Name = EditedName = p.Name;
        Mood = EditedMood = p.Mood;
        Kind = EditedKind = p.Kind;
    }

    public IPet UpdateModel(IPet model)
    {
        model.Name = Name;
        model.Mood = Mood.Value;
        model.Kind = Kind.Value;
        return model;
    }

    public PetCuDto CreateCuDto() =>
        new PetCuDto()
        {
            PetId = null,
            Name = Name,
            Mood = Mood.Value,
            Kind = Kind.Value,
        };
}
