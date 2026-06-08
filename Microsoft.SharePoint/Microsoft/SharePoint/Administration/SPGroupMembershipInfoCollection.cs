using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009F7 RID: 2551
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPGroupMembershipInfoCollection : IEnumerable<SPGroupMembershipInfo>, IEnumerable
	{
		// Token: 0x06006A78 RID: 27256 RVA: 0x003222D0 File Offset: 0x003204D0
		internal SPGroupMembershipInfoCollection(SPGroupMembershipQuery query)
		{
			this.m_query = query;
		}

		// Token: 0x06006A79 RID: 27257 RVA: 0x003222DF File Offset: 0x003204DF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPGroupMembershipInfo> GetEnumerator()
		{
			return new SPGroupMembershipInfoEnumerator(this.m_query);
		}

		// Token: 0x06006A7A RID: 27258 RVA: 0x003222EC File Offset: 0x003204EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04003F13 RID: 16147
		private SPGroupMembershipQuery m_query;
	}
}
