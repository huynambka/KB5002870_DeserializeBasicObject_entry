using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009F2 RID: 2546
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPGroupInfoCollection : IEnumerable<SPGroupInfo>, IEnumerable
	{
		// Token: 0x06006A63 RID: 27235 RVA: 0x00321FE8 File Offset: 0x003201E8
		internal SPGroupInfoCollection(SPGroupQuery query)
		{
			this.m_query = query;
		}

		// Token: 0x06006A64 RID: 27236 RVA: 0x00321FF7 File Offset: 0x003201F7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPGroupInfo> GetEnumerator()
		{
			return new SPGroupInfoEnumerator(this.m_query);
		}

		// Token: 0x06006A65 RID: 27237 RVA: 0x00322004 File Offset: 0x00320204
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04003EF4 RID: 16116
		private SPGroupQuery m_query;
	}
}
