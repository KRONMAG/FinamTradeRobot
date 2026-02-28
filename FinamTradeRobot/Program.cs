using FinamTradeRobot;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

var logger = NullLoggerFactory.Instance.CreateLogger<TXmlConnector>();
using var connector = new TXmlConnector(logger);

await connector.TryInitializeAsync("C:/TXmlConnector", TXmlConnectorLogLevel.Standard);

connector.DataReceived += (_, data) => Console.WriteLine(data);

var command = CreateConnectCommand("login", "password", "tr1-demo5.finam.ru", "3939");

Console.WriteLine(await connector.SendCommandAsync(command));

Console.ReadLine();

static string CreateConnectCommand(string login, string password, string host, string port)
{
    return
        "<command id=\"connect\">" +
        $"<login>{login}</login>" +
        $"<password>{password}</password>" +
        $"<host>{host}</host>" +
        $"<port>{port}</port>" +
        "<rqdelay>10</rqdelay>" +
        "<session_timeout>1000</session_timeout> " +
        "<request_timeout>1000</request_timeout>" +
        "</command>";
}