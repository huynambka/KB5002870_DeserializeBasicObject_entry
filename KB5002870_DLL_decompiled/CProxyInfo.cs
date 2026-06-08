using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Connector;

public class CProxyInfo : IProxyInfo
{
	private string proxyServer;

	private string proxyBypassList;

	private bool bypassProxyForLocalAddress;

	private string proxyUserName;

	private string proxyPassword;

	public virtual string ProxyPassword => proxyPassword;

	public virtual string ProxyUserName => proxyUserName;

	public virtual bool BypassProxyForLocalAddress
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return bypassProxyForLocalAddress;
		}
	}

	public virtual string ProxyBypassList => proxyBypassList;

	public virtual string ProxyServer => proxyServer;

	public CProxyInfo(string proxyServer, string ProxyBypassList, [MarshalAs(UnmanagedType.U1)] bool bypassProxyForLocalAddress, string proxyUserName, string proxyPassword)
	{
		this.proxyServer = proxyServer;
		proxyBypassList = ProxyBypassList;
		this.bypassProxyForLocalAddress = bypassProxyForLocalAddress;
		this.proxyUserName = proxyUserName;
		this.proxyPassword = proxyPassword;
	}
}
