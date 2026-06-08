using System;
using System.Net;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal class PublishingServiceImpl : PublishingService
{
	private string crawlTarget;

	private bool useSslWithCT;

	private bool useCTForIntranet;

	public PublishingServiceImpl(string url, string crawlTarget, bool useSslWithCT, bool useCTForIntranet)
		: base(url)
	{
		this.crawlTarget = crawlTarget;
		this.useSslWithCT = useSslWithCT;
		this.useCTForIntranet = useCTForIntranet;
	}

	protected sealed override WebRequest GetWebRequest(Uri webUri)
	{
		bool flag = webUri.Scheme == Uri.UriSchemeHttps;
		bool flag2 = false;
		string authority = webUri.Authority;
		if (!string.IsNullOrEmpty(SearchRegistryConfig.Instance.DefaultCrawlTarget))
		{
			crawlTarget = SearchRegistryConfig.Instance.DefaultCrawlTarget;
			useSslWithCT = SearchRegistryConfig.Instance.UseSslWithDct;
			useCTForIntranet = SearchRegistryConfig.Instance.UseDctForIntranet;
		}
		if (!string.IsNullOrEmpty(crawlTarget) && (useCTForIntranet || authority.IndexOf('.') != -1))
		{
			if (useSslWithCT)
			{
				int port = webUri.Port;
				string uriString = string.Format(arg2: (port != 80) ? ((SearchRegistryConfig.Instance.PortForSSL == 0) ? port : SearchRegistryConfig.Instance.PortForSSL) : ((SearchRegistryConfig.Instance.PortForHTTP == 0) ? port : SearchRegistryConfig.Instance.PortForHTTP), format: "{0}://{1}:{2}", arg0: webUri.Scheme, arg1: crawlTarget);
				Uri baseUri = new Uri(uriString);
				webUri = new Uri(baseUri, webUri.AbsolutePath);
				flag = false;
			}
			else
			{
				string uriString2 = $"http://{crawlTarget}";
				Uri baseUri2 = new Uri(uriString2);
				webUri = new Uri(baseUri2, webUri.AbsolutePath);
			}
			flag2 = true;
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)base.GetWebRequest(webUri);
		if (flag2)
		{
			httpWebRequest.Host = authority;
			if (flag)
			{
				httpWebRequest.Headers.Add("FRONT-END-HTTPS", "on");
			}
		}
		Guid guid = ULS.CorrelationGetVisibleID();
		if (!guid.Equals(Guid.Empty))
		{
			httpWebRequest.Headers.Add("SPResponseGuid", guid.ToString("D"));
		}
		return httpWebRequest;
	}
}
