using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using Microsoft.Ceres.Common.Utils.Registry;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class QueryProcessingTopologyHandler : CeresTopologyHandler
{
	public QueryProcessingTopologyHandler(SearchTopologyManager manager, SearchTopology topology)
		: base(manager, typeof(QueryProcessingComponent), topology)
	{
	}

	public static int GetImsAddresses(SearchServiceApplication searchApplication, IList<Uri> imsQueryInternalAddresses)
	{
		return GetImsAddresses(SearchTopologyUtils.GenerateSystemName(searchApplication.ApplicationName), searchApplication.ActiveTopology, imsQueryInternalAddresses, null);
	}

	public static int GetImsAddresses(string systemName, ISearchTopology topology, IList<Uri> imsQueryInternalAddresses, IList<string> imsHostNames)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		bool flag = (int)RegistryUtils.GetProductName() == 1;
		topology.GetComponents();
		IEnumerable<ISearchComponent> enumerable = ((!flag) ? ((IEnumerable<Component>)(from x in topology.GetComponents().OfType<QueryProcessingComponent>()
			orderby x.Name
			select x)) : ((IEnumerable<Component>)(from x in topology.GetComponents().OfType<IndexComponent>()
			orderby x.Name
			select x)));
		foreach (ISearchComponent item in enumerable)
		{
			try
			{
				if (item == null || item.ServerName == null)
				{
					ULS.SendTraceTag(36230690u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "IMS host name or its server name is null due to bad topology state. Skipping this node.");
					continue;
				}
				string text = Dns.GetHostEntry(item.ServerName).HostName;
				int num = text.IndexOf('.');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
				if (imsQueryInternalAddresses != null)
				{
					string uriString = $"net.tcp://{text}/{systemName}/{item.Name}/ImsQueryInternal";
					imsQueryInternalAddresses.Add(new Uri(uriString));
				}
				imsHostNames?.Add(text);
			}
			catch (SocketException)
			{
				ULS.SendTraceTag(19247571u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"Failed to get IMS host name based on server name. Skipping node: {item.ServerName}.");
			}
		}
		return enumerable.Count();
	}

	public override void ActivateTopology(SearchTopology topology)
	{
		try
		{
			List<string> imsHostNames = new List<string>();
			GetImsAddresses(topology.ConstellationName, topology, null, imsHostNames);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(919616u, ULSCat.msoulscat_SEARCH_Admin, ex, "failed to set ImsQueryInternalUri for application {0}", ((SPPersistedObject)Manager.SearchApplication).DisplayName);
		}
	}

	public override void Validate(SearchTopology previousTopology, SearchTopology newTopology)
	{
	}
}
