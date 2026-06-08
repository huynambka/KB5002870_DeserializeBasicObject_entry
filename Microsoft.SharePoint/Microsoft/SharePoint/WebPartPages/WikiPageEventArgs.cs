using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FDC RID: 12252
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class WikiPageEventArgs : EventArgs
	{
	}
}
