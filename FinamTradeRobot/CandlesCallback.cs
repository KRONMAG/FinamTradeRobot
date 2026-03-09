using System.Globalization;
using System.Xml.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinamTradeRobot;

[XmlRoot("candles")]
public record CandlesCallback(
    [property: XmlAttribute("seccode")] string SecCode,
    [property: XmlAttribute("board")] string Board,
    [property: XmlElement("candle")]
    List<Candle> Candles)
{
    private CandlesCallback() : this(string.Empty, string.Empty, []) { }
}

public record Candle(
    [property: XmlAttribute("open")] decimal Open,
    [property: XmlAttribute("close")] decimal Close,
    [property: XmlAttribute("high")] decimal High,
    [property: XmlAttribute("low")] decimal Low,
    [property: XmlAttribute("volume")] int Volume)
{
    private const string DateFormat = "dd.MM.yyyy HH:mm:ss";

    [XmlAttribute("date")]
    public required string DateString
    {
        get;
        init
        {
            Date = DateTime.ParseExact(value, DateFormat, CultureInfo.InvariantCulture);

            field = value;
        }
    }

    [XmlIgnore]
    public DateTime Date { get; private init; }

    private Candle() : this(0, 0, 0, 0, 0)
    {

    }
}