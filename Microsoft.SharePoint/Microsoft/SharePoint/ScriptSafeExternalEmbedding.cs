using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015C9 RID: 5577
	[SubsetCallableType]
	[ClientCallableType(IsBeta = true, ValueObject = true)]
	public enum ScriptSafeExternalEmbedding
	{
		// Token: 0x04008F4F RID: 36687
		None,
		// Token: 0x04008F50 RID: 36688
		AllowedDomains,
		// Token: 0x04008F51 RID: 36689
		All
	}
}
