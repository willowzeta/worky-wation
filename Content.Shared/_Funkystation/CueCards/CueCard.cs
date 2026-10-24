namespace Content.Shared._Funkystation.CueCards;

[Serializable]
[DataDefinition]
public sealed partial class CueCard
{
    [ViewVariables]
    public string CardCategory = "???";

    [ViewVariables]
    public string CardName = "Default";

    [ViewVariables]
    public string CardContents = "If you're seeing this, something broke.";

    [ViewVariables]
    public Color HeaderColor = Color.Gray;

    [ViewVariables]
    public Color BodyColor = Color.White;

    [ViewVariables]
    public Color HeaderTextColor = Color.Black;

    [ViewVariables]
    public Color BodyTextColor = Color.Black;
}
