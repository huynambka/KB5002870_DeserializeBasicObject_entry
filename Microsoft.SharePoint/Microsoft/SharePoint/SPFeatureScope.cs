using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020013C2 RID: 5058
	[SubsetCallableType]
	public enum SPFeatureScope
	{
		// Token: 0x0400825A RID: 33370
		ScopeInvalid = -1,
		// Token: 0x0400825B RID: 33371
		Farm,
		// Token: 0x0400825C RID: 33372
		WebApplication,
		// Token: 0x0400825D RID: 33373
		Site,
		// Token: 0x0400825E RID: 33374
		Web
	}
}
