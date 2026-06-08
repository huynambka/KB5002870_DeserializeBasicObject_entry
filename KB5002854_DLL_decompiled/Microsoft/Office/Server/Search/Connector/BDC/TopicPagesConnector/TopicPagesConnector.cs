using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

public class TopicPagesConnector : StructuredRepositorySystemUtility<TopicPagesProxy>
{
	protected override TopicPagesProxy CreateProxy()
	{
		return new TopicPagesProxy(ConnectionContext);
	}

	protected override void DisposeProxy(TopicPagesProxy proxy)
	{
		proxy.Dispose();
	}

	protected override void SetConnectionString(TopicPagesProxy proxy, string connectionString)
	{
		proxy.connect(connectionString);
	}

	protected override void SetCrawlTarget(TopicPagesProxy proxy, string crawlTarget, bool useSslWithCT, bool useCTForIntranet)
	{
		proxy.SetCrawlTarget(crawlTarget, useSslWithCT, useCTForIntranet);
	}

	protected override void SetCertificates(TopicPagesProxy proxy, X509CertificateCollection certifcates)
	{
		throw new NotImplementedException();
	}

	protected override void SetCookies(TopicPagesProxy proxy, CookieContainer cookies)
	{
		throw new NotImplementedException();
	}

	protected override void SetCredentials(TopicPagesProxy proxy, string userName, string passWord)
	{
		throw new NotImplementedException();
	}

	protected override void SetProxyServerInfo(TopicPagesProxy proxy, string proxyServerName, string bypassList, bool bypassProxyForLocalAddress)
	{
		proxy.SetProxyServerInfo(proxyServerName, bypassList, bypassProxyForLocalAddress);
	}
}
