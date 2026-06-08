namespace Microsoft.Office.Server.Search.Connector;

public interface IProxyInfo
{
	string ProxyServer { get; }

	string ProxyBypassList { get; }

	bool BypassProxyForLocalAddress { get; }

	string ProxyUserName { get; }

	string ProxyPassword { get; }
}
