using System.Collections.Specialized;
using Microsoft.SharePoint.Search.Extended.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class ConnectionConfig
{
	internal string EndpointString { get; set; }

	internal ConnectionConfig(string endpointString)
	{
		EndpointString = endpointString;
	}

	internal NameValueCollection GetWcfSearchfactoryConfig()
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("Com.FastSearch.Esp.Search.Wcf.Hosts", EndpointString);
		return nameValueCollection;
	}

	internal NameValueCollection GetHttpSearchfactoryConfig()
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("Com.FastSearch.Esp.Search.Engine.Type", "http");
		nameValueCollection.Add(HttpSearchFactory.QRSERVERS_PROPERTY, EndpointString);
		return nameValueCollection;
	}
}
