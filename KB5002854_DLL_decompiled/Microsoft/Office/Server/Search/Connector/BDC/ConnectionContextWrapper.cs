using System;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class ConnectionContextWrapper : IConnectionContext
{
	private IConnectionContext connectionContext;

	private Uri sourceUri;

	public Uri Path => sourceUri;

	public string CrawlTarget => connectionContext.CrawlTarget;

	public bool UseSslWithCT => connectionContext.UseSslWithCT;

	public bool UseCTForIntranet => connectionContext.UseCTForIntranet;

	public AuthType AuthenticationType => connectionContext.AuthenticationType;

	public IntPtr ImpersonationToken => connectionContext.ImpersonationToken;

	public string UserName => connectionContext.UserName;

	public string Password => connectionContext.Password;

	public CookieContainer Cookies => connectionContext.Cookies;

	public X509CertificateCollection Certificates => connectionContext.Certificates;

	public CrawlType CrawlType => connectionContext.CrawlType;

	public IProxyInfo ProxyInfo => connectionContext.ProxyInfo;

	public uint CrawlId => connectionContext.CrawlId;

	public string UserAgent => connectionContext.UserAgent;

	public ConnectionContextWrapper(IConnectionContext context, Uri sourceUri)
	{
		connectionContext = context;
		if (sourceUri != null)
		{
			this.sourceUri = sourceUri;
		}
		else
		{
			this.sourceUri = connectionContext.Path;
		}
	}

	public Stream GetCachedContent()
	{
		return connectionContext.GetCachedContent();
	}
}
