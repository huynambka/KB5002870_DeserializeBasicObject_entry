using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013A8 RID: 5032
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public enum SPFileCheckOutExceptionType
	{
		// Token: 0x04008201 RID: 33281
		BadCheckOutArguments,
		// Token: 0x04008202 RID: 33282
		OnlineCheckOutExists,
		// Token: 0x04008203 RID: 33283
		OfflineCheckOutExists,
		// Token: 0x04008204 RID: 33284
		NoCheckOutExists
	}
}
