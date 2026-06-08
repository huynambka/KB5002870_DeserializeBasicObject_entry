using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPObjectFactory
{
	ProxyContext CurrentProxyContext { get; }

	RESTfulQuery CurrentQuery { get; }

	RESTfulQuery CurrentRelativeQuery { get; }

	IRestRequestProcessor CurrentRestRequestProcessor { get; }

	ISPSiteWrapper CurrentSite { get; }

	ISPWebWrapper CurrentWeb { get; }

	IAzureTelemetryMonitoredScope GetAzureTelemetryMonitoredScope(string stage);

	ISPReliabilityMonitorWrapper GetReliabilityMonitor(string scenario, uint startTag, uint successTag, uint unexpectedFailureTag);

	ISPSiteWrapper GetSite(Guid id);

	ISPSiteWrapper GetSite(string url);
}
