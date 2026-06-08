using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002401 RID: 9217
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public enum FilterOperator
	{
		// Token: 0x0400E7E1 RID: 59361
		Equals,
		// Token: 0x0400E7E2 RID: 59362
		StartsWith,
		// Token: 0x0400E7E3 RID: 59363
		Contains,
		// Token: 0x0400E7E4 RID: 59364
		EndsWith,
		// Token: 0x0400E7E5 RID: 59365
		NotEquals,
		// Token: 0x0400E7E6 RID: 59366
		Less,
		// Token: 0x0400E7E7 RID: 59367
		LessEq,
		// Token: 0x0400E7E8 RID: 59368
		Greater,
		// Token: 0x0400E7E9 RID: 59369
		GreaterEq
	}
}
