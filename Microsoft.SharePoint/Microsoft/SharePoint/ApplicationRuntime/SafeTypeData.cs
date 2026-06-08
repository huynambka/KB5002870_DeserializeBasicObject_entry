using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FB2 RID: 4018
	internal class SafeTypeData
	{
		// Token: 0x04005DBC RID: 23996
		internal bool IsSafe;

		// Token: 0x04005DBD RID: 23997
		internal bool SafeForAppWeb;

		// Token: 0x04005DBE RID: 23998
		internal bool AllowRemoteDesigner;

		// Token: 0x04005DBF RID: 23999
		internal bool SafeAgainstScript;

		// Token: 0x04005DC0 RID: 24000
		internal bool AllowPropertiesTraversal;

		// Token: 0x04005DC1 RID: 24001
		internal string UnsafeErrorMessage;

		// Token: 0x04005DC2 RID: 24002
		internal List<SafeControlConfigTypeEntry> SafeControlConfigTypeEntries;
	}
}
