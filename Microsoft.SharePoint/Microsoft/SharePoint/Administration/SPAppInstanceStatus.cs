using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000676 RID: 1654
	[ClientCallableType(Name = "AppInstanceStatus", ServerTypeId = "{587A34B9-8227-472E-9821-074AA2E53B60}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
	public enum SPAppInstanceStatus
	{
		// Token: 0x040029FC RID: 10748
		InvalidStatus,
		// Token: 0x040029FD RID: 10749
		Installing,
		// Token: 0x040029FE RID: 10750
		Canceling = 7,
		// Token: 0x040029FF RID: 10751
		Uninstalling = 4,
		// Token: 0x04002A00 RID: 10752
		Installed,
		// Token: 0x04002A01 RID: 10753
		Upgrading = 8,
		// Token: 0x04002A02 RID: 10754
		Initialized,
		// Token: 0x04002A03 RID: 10755
		UpgradeCanceling,
		// Token: 0x04002A04 RID: 10756
		Disabling,
		// Token: 0x04002A05 RID: 10757
		Disabled,
		// Token: 0x04002A06 RID: 10758
		SecretRolling,
		// Token: 0x04002A07 RID: 10759
		Recycling,
		// Token: 0x04002A08 RID: 10760
		Recycled,
		// Token: 0x04002A09 RID: 10761
		Restoring,
		// Token: 0x04002A0A RID: 10762
		RestoreCanceling
	}
}
