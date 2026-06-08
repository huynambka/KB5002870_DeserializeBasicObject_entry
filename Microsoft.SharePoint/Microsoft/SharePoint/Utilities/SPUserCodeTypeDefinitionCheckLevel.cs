using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200213D RID: 8509
	[SubsetCallableType]
	public enum SPUserCodeTypeDefinitionCheckLevel
	{
		// Token: 0x0400D90F RID: 55567
		Off,
		// Token: 0x0400D910 RID: 55568
		DiagnoseType,
		// Token: 0x0400D911 RID: 55569
		DiagnoseAll,
		// Token: 0x0400D912 RID: 55570
		Block
	}
}
