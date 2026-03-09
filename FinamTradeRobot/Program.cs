using FinamTradeRobot;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Xml.Serialization;

var serialzier = new XmlSerializer(typeof(CandlesCallback));
var candleKinds = serialzier.Deserialize(new StringReader("<candles secid=\"1\" period=\"1\"\r\nstatus=\"1\" board=\"TQBR\" seccode=\"AFLT\">\r\n<candle date=\"09.03.2026 23:47:00\" open=\"1.5\" high=\"1.5\" low=\"1.5\" close=\"1.5\" volume=\"1\" oi=\"1\"/>\r\n</candles>"));

var logger = NullLoggerFactory.Instance.CreateLogger<TXmlConnector>();
using var connector = new TXmlConnector(logger);

await connector.TryInitializeAsync("C:/TXmlConnector", TXmlConnectorLogLevel.Standard);

connector.DataReceived += (_, data) =>
{
    try
    {
        if (data.StartsWith("<securities"))
        {
            var serialzier = new XmlSerializer(typeof(SecurityCallback));
            var securities = serialzier.Deserialize(new StringReader(data));
        }

        if (data.StartsWith("<candlekinds"))
        {
            var serialzier = new XmlSerializer(typeof(CandleKindsCallback));
            var candleKinds = serialzier.Deserialize(new StringReader(data));
        }

        if (data.StartsWith("<candles"))
        {
            var serialzier = new XmlSerializer(typeof(CandlesCallback));
            var candleKinds = serialzier.Deserialize(new StringReader("<candles secid=\"1\" period=\"1\"\r\nstatus=\"1\" board=\"TQBR\" seccode=\"AFLT\">\r\n<candle date=\"09.03.2026 23:47\" open=\"1.5\" high=\"1.5\"\r\nlow=\"1.5\" close=\"1.5\" volume=\"1\"\r\noi=\"1\"/>\r\n<candles/>"));
        }
    }
    catch (Exception e)
    {

    }
};

var login = Environment.GetEnvironmentVariable("LOGIN");
var password = Environment.GetEnvironmentVariable("PASSWORD");

var connectCommand = new ConnectCommand(login, password, "tr1-demo5.finam.ru", 3939, 10, 1000, 1000);

await Task.Delay(1000);

var getHistoryDataCommand = new GetHistoryDataCommand(new("AFLT", "TQBR"), 1, 10, true);

Console.WriteLine(await connector.SendCommandAsync(connectCommand));
Console.WriteLine(await connector.SendCommandAsync(getHistoryDataCommand));

Console.ReadLine();