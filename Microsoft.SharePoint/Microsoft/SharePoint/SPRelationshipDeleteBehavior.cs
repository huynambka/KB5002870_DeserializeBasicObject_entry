using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020013F7 RID: 5111
	[SubsetCallableType]
	[ClientCallableType(Name = "RelationshipDeleteBehaviorType")]
	public enum SPRelationshipDeleteBehavior
	{
		// Token: 0x0400835D RID: 33629
		None,
		// Token: 0x0400835E RID: 33630
		Cascade,
		// Token: 0x0400835F RID: 33631
		Restrict
	}
}
