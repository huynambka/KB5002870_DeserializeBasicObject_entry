using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027DC RID: 10204
	internal enum SqlserverPageClass
	{
		// Token: 0x0400FE55 RID: 65109
		CLASSCOUNT = 6,
		// Token: 0x0400FE56 RID: 65110
		DATAPAGE = 0,
		// Token: 0x0400FE57 RID: 65111
		INDEXPAGE,
		// Token: 0x0400FE58 RID: 65112
		MAPPAGE = 3,
		// Token: 0x0400FE59 RID: 65113
		OTHERPAGE = 5,
		// Token: 0x0400FE5A RID: 65114
		QEPAGE = 2,
		// Token: 0x0400FE5B RID: 65115
		TEXTPAGE = 4
	}
}
