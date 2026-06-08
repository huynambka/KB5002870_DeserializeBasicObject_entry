using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009E8 RID: 2536
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteInfoCollection : IEnumerable<SPSiteInfo>, IEnumerable
	{
		// Token: 0x06006A0C RID: 27148 RVA: 0x003216B2 File Offset: 0x0031F8B2
		internal SPSiteInfoCollection(SPSiteQuery query)
		{
			this.m_query = query;
		}

		// Token: 0x06006A0D RID: 27149 RVA: 0x003216C1 File Offset: 0x0031F8C1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPSiteInfo> GetEnumerator()
		{
			return new SPSiteInfoEnumerator(this.m_query);
		}

		// Token: 0x06006A0E RID: 27150 RVA: 0x003216CE File Offset: 0x0031F8CE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04003EAA RID: 16042
		private SPSiteQuery m_query;
	}
}
