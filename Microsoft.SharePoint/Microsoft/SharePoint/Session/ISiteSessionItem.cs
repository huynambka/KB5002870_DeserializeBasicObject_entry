using System;

namespace Microsoft.SharePoint.Session
{
	// Token: 0x02001EF4 RID: 7924
	internal interface ISiteSessionItem
	{
		// Token: 0x17005F0D RID: 24333
		// (get) Token: 0x06013A5C RID: 80476
		// (set) Token: 0x06013A5D RID: 80477
		SiteSessionItemCategory Category { get; set; }

		// Token: 0x17005F0E RID: 24334
		// (get) Token: 0x06013A5E RID: 80478
		// (set) Token: 0x06013A5F RID: 80479
		Guid Key { get; set; }

		// Token: 0x17005F0F RID: 24335
		// (get) Token: 0x06013A60 RID: 80480
		// (set) Token: 0x06013A61 RID: 80481
		int IntValue { get; set; }

		// Token: 0x17005F10 RID: 24336
		// (get) Token: 0x06013A62 RID: 80482
		// (set) Token: 0x06013A63 RID: 80483
		DateTime? Expiration { get; set; }
	}
}
