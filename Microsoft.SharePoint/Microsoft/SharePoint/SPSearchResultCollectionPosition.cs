using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001623 RID: 5667
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSearchResultCollectionPosition
	{
		// Token: 0x0600E6F4 RID: 59124 RVA: 0x005A9B28 File Offset: 0x005A7D28
		public SPSearchResultCollectionPosition(string PagingPosition)
		{
			this.m_strPagingArgs = PagingPosition;
		}

		// Token: 0x0600E6F5 RID: 59125 RVA: 0x005A9B37 File Offset: 0x005A7D37
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.m_strPagingArgs;
		}

		// Token: 0x04009130 RID: 37168
		private string m_strPagingArgs;
	}
}
