using System.Xml.Serialization;

namespace FinamTradeRobot;

[XmlRoot("securities")]
public record SecurityCallback(
    [property: XmlElement("security")]
    List<SecurityCallback> Securities)
{
    public SecurityCallback() : this([]) { }
}

public record Security(
    [property: XmlElement("seccode")] string SecCode,
    [property: XmlElement("board")] string Board)
{
    public Security() : this(string.Empty, string.Empty) { }
}