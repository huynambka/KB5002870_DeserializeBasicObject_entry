using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014DC RID: 5340
	[Flags]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public enum SPCalculationOptions
	{
		// Token: 0x040088C5 RID: 35013
		None = 0,
		// Token: 0x040088C6 RID: 35014
		PreserveEmptyValues = 1,
		// Token: 0x040088C7 RID: 35015
		StrictTypeCoercion = 2
	}
}
