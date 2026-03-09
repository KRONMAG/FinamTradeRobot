using System.Xml;
using System.Xml.Serialization;
using System.Text;

namespace FinamTradeRobot;

[XmlRoot("command")]
public record ConnectCommand(
    [property: XmlElement("login")] string Login,
    [property: XmlElement("password")] string Password,
    [property: XmlElement("host")] string Host,
    [property: XmlElement("port")] int Port,
    [property: XmlElement("rqdelay")] int RqDelay,
    [property: XmlElement("session_timeout")] int SessionTimeout,
    [property: XmlElement("request_timeout")] int RequestTimeout)
{
    private static readonly XmlSerializer Serializer = new(typeof(ConnectCommand));
    private static readonly XmlWriterSettings Settings = new() { OmitXmlDeclaration = true, Indent = true, Encoding = Encoding.UTF8, };
    private static readonly XmlSerializerNamespaces NoNamespaces = new XmlSerializerNamespaces([XmlQualifiedName.Empty]);

    [XmlAttribute("id")]
    public string Id = "connect";

    private ConnectCommand() : this(string.Empty, string.Empty, string.Empty, 0, 0, 0, 0)
    {

    }

    public static implicit operator string(ConnectCommand value)
    {
        using var stringWriter = new StringWriter();
        using var xmlWriter = XmlWriter.Create(stringWriter, Settings);

        Serializer.Serialize(xmlWriter, value, NoNamespaces);

        return stringWriter.ToString();
    }
}
