using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015F9 RID: 5625
	[ClientCallableType(Name = "UserResourceType", ServerTypeId = "{2D547585-ED67-4CB5-836F-E860F2B283CA}")]
	[SubsetCallableType]
	public enum SPResourceType
	{
		// Token: 0x04009034 RID: 36916
		SingleLine,
		// Token: 0x04009035 RID: 36917
		MultiLine
	}
}
