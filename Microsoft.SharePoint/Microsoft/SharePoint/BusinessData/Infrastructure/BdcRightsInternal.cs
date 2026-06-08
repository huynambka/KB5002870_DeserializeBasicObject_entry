using System;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020035F3 RID: 13811
	[Flags]
	[Serializable]
	internal enum BdcRightsInternal : ulong
	{
		// Token: 0x0401A476 RID: 107638
		None = 0UL,
		// Token: 0x0401A477 RID: 107639
		Execute = 1UL,
		// Token: 0x0401A478 RID: 107640
		Edit = 2UL,
		// Token: 0x0401A479 RID: 107641
		SetPermissions = 4UL,
		// Token: 0x0401A47A RID: 107642
		UseInBusinessDataInLists = 8UL,
		// Token: 0x0401A47B RID: 107643
		SelectableInClients = 16UL
	}
}
