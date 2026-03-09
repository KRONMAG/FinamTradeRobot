using System.Xml.Serialization;

namespace FinamTradeRobot;

[XmlRoot("candlekinds")]
public record CandleKindsCallback(
    [property: XmlElement("kind")]
    List<CandleKind> Kinds)
{
    public CandleKindsCallback() : this([]) { }
}

public record CandleKind(
    [property: XmlElement("id")] int Id,
    [property: XmlElement("period")] int Period)
{
    public CandleKind() : this(0, 0) { }
}
