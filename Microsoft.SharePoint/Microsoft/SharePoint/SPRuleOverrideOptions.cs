using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200134C RID: 4940
	[SubsetCallableType]
	[ClientCallableType(Name = "RuleOverrideOptions")]
	internal enum SPRuleOverrideOptions
	{
		// Token: 0x0400745B RID: 29787
		None,
		// Token: 0x0400745C RID: 29788
		Allow,
		// Token: 0x0400745D RID: 29789
		AllowWithJustification
	}
}
