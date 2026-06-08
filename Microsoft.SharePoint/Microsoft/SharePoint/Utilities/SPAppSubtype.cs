using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC6 RID: 8134
	[Flags]
	internal enum SPAppSubtype
	{
		// Token: 0x0400D226 RID: 53798
		None = 0,
		// Token: 0x0400D227 RID: 53799
		[Description("1")]
		Taskpane = 1,
		// Token: 0x0400D228 RID: 53800
		[Description("2")]
		Content = 2,
		// Token: 0x0400D229 RID: 53801
		[Description("3")]
		Contextual = 4,
		// Token: 0x0400D22A RID: 53802
		[Description("4")]
		Dictionary = 8,
		// Token: 0x0400D22B RID: 53803
		[Description("5")]
		SPApp = 16,
		// Token: 0x0400D22C RID: 53804
		[Description("6")]
		SPTheme = 32,
		// Token: 0x0400D22D RID: 53805
		All = 63
	}
}
