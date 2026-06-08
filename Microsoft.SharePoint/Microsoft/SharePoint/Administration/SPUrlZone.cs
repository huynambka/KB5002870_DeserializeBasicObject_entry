using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000721 RID: 1825
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "{7C07DC97-A102-4e36-BE68-C8CB9D250E40}", Name = "UrlZone", ManagedClientNamespace = "Microsoft.SharePoint.Client", ScriptClientNamespace = "SP")]
	public enum SPUrlZone
	{
		// Token: 0x04002CB9 RID: 11449
		[ClientCallable(Name = "DefaultZone")]
		Default,
		// Token: 0x04002CBA RID: 11450
		Intranet,
		// Token: 0x04002CBB RID: 11451
		Internet,
		// Token: 0x04002CBC RID: 11452
		Custom,
		// Token: 0x04002CBD RID: 11453
		Extranet
	}
}
