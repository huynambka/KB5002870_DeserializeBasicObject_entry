using System;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities.Geneva
{
	// Token: 0x020020BA RID: 8378
	internal interface IGenevaTag
	{
		// Token: 0x1700627A RID: 25210
		// (get) Token: 0x0601491A RID: 84250
		SPComponentId Component { get; }

		// Token: 0x1700627B RID: 25211
		// (get) Token: 0x0601491B RID: 84251
		SPFeatureId Feature { get; }

		// Token: 0x1700627C RID: 25212
		// (get) Token: 0x0601491C RID: 84252
		SPOperationId Operation { get; }
	}
}
