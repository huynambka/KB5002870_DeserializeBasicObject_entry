using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A61 RID: 2657
	[Obsolete("The SPVirtualServerCollection class is deprecated.  Use an SPWebApplicationCollection instead.", false)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SPVirtualServerCollection : SPBaseCollection
	{
		// Token: 0x06006EB2 RID: 28338 RVA: 0x0033A7AE File Offset: 0x003389AE
		internal SPVirtualServerCollection()
		{
			this.Undirty();
		}

		// Token: 0x17001F70 RID: 8048
		// (get) Token: 0x06006EB3 RID: 28339 RVA: 0x0033A7BC File Offset: 0x003389BC
		public override int Count
		{
			get
			{
				return this.m_Collection.Count;
			}
		}

		// Token: 0x17001F71 RID: 8049
		public SPVirtualServer this[int index]
		{
			get
			{
				return this.m_Collection[index];
			}
		}

		// Token: 0x06006EB5 RID: 28341 RVA: 0x0033A7D7 File Offset: 0x003389D7
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x06006EB6 RID: 28342 RVA: 0x0033A7E0 File Offset: 0x003389E0
		internal override void Undirty()
		{
			Dictionary<int, SPVirtualServer> dictionary = new Dictionary<int, SPVirtualServer>();
			using (ServerManager serverManager = new ServerManager())
			{
				SiteCollection sites = serverManager.Sites;
				foreach (Site site in sites)
				{
					int num = (int)site.Id;
					using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
					{
						dictionary.Add(num, new SPVirtualServer(spiisWebSite));
					}
				}
			}
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPWebServiceInstance value = SPServer.Local.ServiceInstances.GetValue<SPWebServiceInstance>();
				if (value != null)
				{
					SPWebService spwebService = (SPWebService)value.Service;
					foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
					{
						if (spwebApplication.GetType() == typeof(SPWebApplication))
						{
							foreach (SPIisWebSite spiisWebSite2 in spwebApplication.GetLocalIisWebSites())
							{
								SPVirtualServer spvirtualServer;
								if (!dictionary.TryGetValue(spiisWebSite2.InstanceId, out spvirtualServer))
								{
									spiisWebSite2.Dispose();
								}
								else
								{
									spvirtualServer.InitializeApplicationComponents(spwebApplication, SPUrlZone.Default);
									spiisWebSite2.Dispose();
								}
							}
						}
					}
				}
				SPWebApplication local2 = SPAdministrationWebApplication.Local;
				foreach (SPIisWebSite spiisWebSite3 in local2.GetLocalIisWebSites())
				{
					SPVirtualServer spvirtualServer2;
					if (!dictionary.TryGetValue(spiisWebSite3.InstanceId, out spvirtualServer2))
					{
						spiisWebSite3.Dispose();
					}
					else
					{
						spvirtualServer2.InitializeApplicationComponents(local2, SPUrlZone.Default);
						spiisWebSite3.Dispose();
					}
				}
			}
			this.m_Collection = new List<SPVirtualServer>();
			foreach (SPVirtualServer spvirtualServer3 in dictionary.Values)
			{
				this.m_Collection.Add(spvirtualServer3);
			}
		}

		// Token: 0x17001F72 RID: 8050
		// (get) Token: 0x06006EB7 RID: 28343 RVA: 0x0033AA54 File Offset: 0x00338C54
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04004099 RID: 16537
		private List<SPVirtualServer> m_Collection;
	}
}
