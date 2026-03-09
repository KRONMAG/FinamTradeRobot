using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace FinamTradeRobot;

public sealed class XmlDateTime : IXmlSerializable
{
    public DateTime Value { get; set; }

    public static implicit operator DateTime(XmlDateTime converter)
        => converter.Value;

    public static implicit operator XmlDateTime(DateTime value)
        => new XmlDateTime { Value = value };

    public XmlSchema GetSchema() => null!;

    public void ReadXml(XmlReader reader)
    {
        var dateStr = reader.ReadElementContentAsString();

        Value = DateTime.ParseExact(dateStr, "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture);
    }

    public void WriteXml(XmlWriter writer) =>
        writer.WriteString(Value.ToString("dd.MM.yyyy HH:mm:ss"));
}