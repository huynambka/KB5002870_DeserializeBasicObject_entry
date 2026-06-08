using System;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Connector;

public interface IConnectionContext
{
	Uri Path { get; }

	string CrawlTarget { get; }

	bool UseSslWithCT { get; }

	bool UseCTForIntranet { get; }

	AuthType AuthenticationType { get; }

	IntPtr ImpersonationToken { get; }

	string UserName { get; }

	string Password { get; }

	CookieContainer Cookies { get; }

	X509CertificateCollection Certificates { get; }

	CrawlType CrawlType { get; }

	IProxyInfo ProxyInfo { get; }

	uint CrawlId { get; }

	string UserAgent { get; }

	Stream GetCachedContent();
}
