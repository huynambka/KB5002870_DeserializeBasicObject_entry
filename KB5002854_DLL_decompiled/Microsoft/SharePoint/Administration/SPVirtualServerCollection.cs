using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

[Obsolete("The SPVirtualServerCollection class is deprecated.  Use an SPWebApplicationCollection instead.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPVirtualServerCollection : SPBaseCollection
{
	private List<SPVirtualServer> m_Collection;

	public override int Count => m_Collection.Count;

	public SPVirtualServer this[int index] => m_Collection[index];

	internal override bool IsDirty => false;

	internal SPVirtualServerCollection()
	{
		Undirty();
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Dictionary<int, SPVirtualServer> dictionary = new Dictionary<int, SPVirtualServer>();
		ServerManager val = new ServerManager();
		try
		{
			SiteCollection sites = val.Sites;
			foreach (Site item in (ConfigurationElementCollectionBase<Site>)(object)sites)
			{
				int num = (int)item.Id;
				using SPIisWebSite iisInstance = new SPIisWebSite(num);
				dictionary.Add(num, new SPVirtualServer(iisInstance));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPFarm local = SPFarm.Local;
		if (local != null)
		{
			SPWebServiceInstance value = SPServer.Local.ServiceInstances.GetValue<SPWebServiceInstance>();
			if (value != null)
			{
				SPWebService sPWebService = (SPWebService)value.Service;
				foreach (SPWebApplication webApplication in sPWebService.WebApplications)
				{
					if (!(webApplication.GetType() == typeof(SPWebApplication)))
					{
						continue;
					}
					foreach (SPIisWebSite localIisWebSite in webApplication.GetLocalIisWebSites())
					{
						if (!dictionary.TryGetValue(localIisWebSite.InstanceId, out var value2))
						{
							localIisWebSite.Dispose();
							continue;
						}
						value2.InitializeApplicationComponents(webApplication, SPUrlZone.Default);
						localIisWebSite.Dispose();
					}
				}
			}
			SPWebApplication local2 = SPAdministrationWebApplication.Local;
			foreach (SPIisWebSite localIisWebSite2 in local2.GetLocalIisWebSites())
			{
				if (!dictionary.TryGetValue(localIisWebSite2.InstanceId, out var value3))
				{
					localIisWebSite2.Dispose();
					continue;
				}
				value3.InitializeApplicationComponents(local2, SPUrlZone.Default);
				localIisWebSite2.Dispose();
			}
		}
		m_Collection = new List<SPVirtualServer>();
		foreach (SPVirtualServer value4 in dictionary.Values)
		{
			m_Collection.Add(value4);
		}
	}
}
