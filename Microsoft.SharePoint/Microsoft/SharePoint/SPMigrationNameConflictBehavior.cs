using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001662 RID: 5730
	[SubsetCallableType]
	[ClientCallableType(IsBeta = true, Name = "MigrationNameConflictBehavior", ServerTypeId = "{7f6dd339-858e-4899-ab15-a2a03014b2ae}")]
	public enum SPMigrationNameConflictBehavior
	{
		// Token: 0x04009264 RID: 37476
		Fail,
		// Token: 0x04009265 RID: 37477
		Replace,
		// Token: 0x04009266 RID: 37478
		Rename
	}
}
