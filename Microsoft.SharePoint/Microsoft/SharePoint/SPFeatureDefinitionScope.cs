using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020013C3 RID: 5059
	[SubsetCallableType]
	[ClientCallableType(Name = "FeatureDefinitionScope")]
	public enum SPFeatureDefinitionScope
	{
		// Token: 0x04008260 RID: 33376
		None,
		// Token: 0x04008261 RID: 33377
		Farm,
		// Token: 0x04008262 RID: 33378
		Site,
		// Token: 0x04008263 RID: 33379
		Web
	}
}
