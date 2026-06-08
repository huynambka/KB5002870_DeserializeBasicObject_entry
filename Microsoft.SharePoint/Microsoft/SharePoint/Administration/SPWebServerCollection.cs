using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A74 RID: 2676
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWebServerCollection : SPBaseCollection
	{
		// Token: 0x060071A3 RID: 29091 RVA: 0x00349A84 File Offset: 0x00347C84
		internal SPWebServerCollection()
		{
			this.m_FrontEndServers = new List<SPWebServer>();
			SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>(string.Empty);
			foreach (SPServiceInstance spserviceInstance in value.Instances)
			{
				this.m_FrontEndServers.Add(new SPWebServer(spserviceInstance.Server.Id));
			}
		}

		// Token: 0x170020AD RID: 8365
		public SPWebServer this[int index]
		{
			get
			{
				return this.m_FrontEndServers[index];
			}
		}

		// Token: 0x060071A5 RID: 29093 RVA: 0x00349B1C File Offset: 0x00347D1C
		public void Delete(string strName)
		{
			SPServer spserver = SPFarm.Local.Servers[strName];
			if (spserver != null)
			{
				spserver.Delete();
			}
		}

		// Token: 0x060071A6 RID: 29094 RVA: 0x00349B49 File Offset: 0x00347D49
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x060071A7 RID: 29095 RVA: 0x00349B52 File Offset: 0x00347D52
		internal override void Undirty()
		{
		}

		// Token: 0x170020AE RID: 8366
		// (get) Token: 0x060071A8 RID: 29096 RVA: 0x00349B54 File Offset: 0x00347D54
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170020AF RID: 8367
		// (get) Token: 0x060071A9 RID: 29097 RVA: 0x00349B57 File Offset: 0x00347D57
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_FrontEndServers.Count;
			}
		}

		// Token: 0x040041EF RID: 16879
		private List<SPWebServer> m_FrontEndServers;
	}
}
