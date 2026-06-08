using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020014DA RID: 5338
	[Flags]
	public enum SPListGetDataTableOptions
	{
		// Token: 0x040088BD RID: 35005
		None = 0,
		// Token: 0x040088BE RID: 35006
		UseBooleanDataType = 1,
		// Token: 0x040088BF RID: 35007
		RetrieveLookupIdsOnly = 2,
		// Token: 0x040088C0 RID: 35008
		UseCalculatedDataType = 4
	}
}
