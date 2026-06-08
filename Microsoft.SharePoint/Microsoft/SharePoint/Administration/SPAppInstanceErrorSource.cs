using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001D88 RID: 7560
	[ClientCallableType(Name = "AppInstanceErrorSource", ServerTypeId = "{6A9108C5-4387-45C6-916A-37531883CA00}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
	public enum SPAppInstanceErrorSource
	{
		// Token: 0x0400C50D RID: 50445
		Common,
		// Token: 0x0400C50E RID: 50446
		AppWeb,
		// Token: 0x0400C50F RID: 50447
		ParentWeb,
		// Token: 0x0400C510 RID: 50448
		RemoteWebSite,
		// Token: 0x0400C511 RID: 50449
		Database,
		// Token: 0x0400C512 RID: 50450
		OfficeExtension,
		// Token: 0x0400C513 RID: 50451
		EventCallouts,
		// Token: 0x0400C514 RID: 50452
		Finalization
	}
}
