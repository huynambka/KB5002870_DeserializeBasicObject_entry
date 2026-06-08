using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AF6 RID: 2806
	[Serializable]
	public enum SPRequestManagementRuleMatchType
	{
		// Token: 0x0400449E RID: 17566
		Equals,
		// Token: 0x0400449F RID: 17567
		Regex,
		// Token: 0x040044A0 RID: 17568
		StartsWith,
		// Token: 0x040044A1 RID: 17569
		EndsWith,
		// Token: 0x040044A2 RID: 17570
		Contains,
		// Token: 0x040044A3 RID: 17571
		NotContains
	}
}
