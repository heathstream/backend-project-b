namespace AppMvc.InputModels;

public class InputModel
{
    public InputModelStatus InputModelStatus { get; set; }
}

public enum InputModelStatus
{
    Unknown,
    Unchanged,
    Modified,
    Inserted,
    Deleted,
}
