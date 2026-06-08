using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001D8A RID: 7562
	[ClientCallableType(Name = "AppInstanceErrorType", ServerTypeId = "{D9AF9943-B4F3-45C0-8471-5368C1C72E7E}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
	public enum SPAppInstanceErrorType
	{
		// Token: 0x0400C517 RID: 50455
		Transient,
		// Token: 0x0400C518 RID: 50456
		Configuration,
		// Token: 0x0400C519 RID: 50457
		App
	}
}
