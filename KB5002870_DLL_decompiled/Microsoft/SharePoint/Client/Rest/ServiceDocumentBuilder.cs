using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.Client.Rest;

internal class ServiceDocumentBuilder
{
	private ODataWorkspace m_serviceDocument;

	internal ODataWorkspace ServiceDocument => m_serviceDocument;

	internal ServiceDocumentBuilder(ProxyContext proxyContext)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		IDictionary<string, UrlSegmentAliasInfo> urlSegmentAliasMap = ProxyMap.GetUrlSegmentAliasMap(proxyContext.ServiceHost);
		IEnumerable<EdmModelProvider> enumerable = ProxyMap.CreateEdmModelProviders(proxyContext.ServiceHost);
		ODataWorkspace val = new ODataWorkspace();
		List<ODataResourceCollectionInfo> list = new List<ODataResourceCollectionInfo>();
		foreach (KeyValuePair<string, UrlSegmentAliasInfo> item in urlSegmentAliasMap)
		{
			string key = item.Key;
			Type resourceType = item.Value.ResourceType;
			if (resourceType == null || item.Value.ExcludedFromServiceDocument)
			{
				proxyContext.ServiceHost.SendTraceTag(6604119u, TraceLevel.Info, "Skip '{0}' in the service document as the ResourceType is unknown or ExcludedFromServiceDocument={1}", key, item.Value.ExcludedFromServiceDocument);
				continue;
			}
			ServerStub serverStub = ProxyMap.GetServerStub(resourceType, proxyContext.ServiceHost);
			if (serverStub != null && serverStub.IsFeed)
			{
				ODataResourceCollectionInfo val2 = new ODataResourceCollectionInfo();
				val2.Name = key;
				val2.Url = new Uri(key, UriKind.Relative);
				list.Add(val2);
			}
		}
		foreach (EdmModelProvider item2 in enumerable)
		{
			RESTfulODataServiceDocument serviceDocument = item2.GetServiceDocument(proxyContext);
			if (serviceDocument == null || serviceDocument.EntitySets == null)
			{
				continue;
			}
			foreach (RESTfulODataResourceInfo entitySet in serviceDocument.EntitySets)
			{
				ODataResourceCollectionInfo val3 = new ODataResourceCollectionInfo();
				val3.Name = entitySet.Name;
				val3.Url = entitySet.Url;
				list.Add(val3);
			}
		}
		val.Collections = list;
		m_serviceDocument = val;
	}
}
