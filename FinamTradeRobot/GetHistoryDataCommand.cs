using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace FinamTradeRobot;

[XmlRoot("command")]
public record GetHistoryDataCommand(
    [property: XmlElement("security")] Security Security,
    [property: XmlElement("period")] int PeriodId,
    [property: XmlElement("count")] int Count,
    [property: XmlElement("reset")] bool Reset)
{
    private static readonly XmlSerializer Serializer = new(typeof(GetHistoryDataCommand));
    private static readonly XmlWriterSettings Settings = new() { OmitXmlDeclaration = true, Indent = true, Encoding = Encoding.UTF8, };
    private static readonly XmlSerializerNamespaces NoNamespaces = new XmlSerializerNamespaces([XmlQualifiedName.Empty]);

    [XmlAttribute("id")]
    public string Id = "gethistorydata";

    private GetHistoryDataCommand() : this(new(), 0, 0, false)
    {

    }

    public static implicit operator string(GetHistoryDataCommand value)
    {
        using var stringWriter = new StringWriter();
        using var xmlWriter = XmlWriter.Create(stringWriter, Settings);

        Serializer.Serialize(xmlWriter, value, NoNamespaces);

        return stringWriter.ToString();
    }
}
