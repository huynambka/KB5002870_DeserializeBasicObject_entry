using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001650 RID: 5712
	[ClientCallableType(Name = "OpenWebOptions")]
	[Flags]
	[SubsetCallableType]
	public enum SPSiteOpenWebOptions
	{
		// Token: 0x0400921E RID: 37406
		None = 0,
		// Token: 0x0400921F RID: 37407
		InitNavigationCache = 1
	}
}
