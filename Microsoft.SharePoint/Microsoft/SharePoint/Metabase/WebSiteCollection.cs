using System;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C34 RID: 11316
	internal sealed class WebSiteCollection
	{
		// Token: 0x0601B472 RID: 111730 RVA: 0x0095FA5C File Offset: 0x0095DC5C
		internal WebSiteCollection(ServerManager serverManager)
		{
			this.m_ServerManager = serverManager;
			this.m_Sites = this.m_ServerManager.Sites;
		}

		// Token: 0x0601B473 RID: 111731 RVA: 0x0095FA7C File Offset: 0x0095DC7C
		public WebSite Add(string name, string path, int port)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			Site site = this.m_Sites.Add(name, path, port);
			WebSite webSite = new WebSite(site);
			this.m_ServerManager.CommitChanges();
			return webSite;
		}

		// Token: 0x0601B474 RID: 111732 RVA: 0x0095FAC8 File Offset: 0x0095DCC8
		public void Remove(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			Site site = this.m_Sites[name];
			this.m_Sites.Remove(site);
			this.m_ServerManager.CommitChanges();
		}

		// Token: 0x0601B475 RID: 111733 RVA: 0x0095FB07 File Offset: 0x0095DD07
		public bool Contains(string name)
		{
			return this.m_Sites[name] != null;
		}

		// Token: 0x17008A88 RID: 35464
		public WebSite this[string name]
		{
			get
			{
				return this.Find(name);
			}
		}

		// Token: 0x0601B477 RID: 111735 RVA: 0x0095FB24 File Offset: 0x0095DD24
		public WebSite Find(string name)
		{
			WebSite webSite = null;
			Site site = this.m_Sites[name];
			if (site != null)
			{
				webSite = new WebSite(site);
			}
			return webSite;
		}

		// Token: 0x04011F4C RID: 73548
		private ServerManager m_ServerManager;

		// Token: 0x04011F4D RID: 73549
		private SiteCollection m_Sites;
	}
}
