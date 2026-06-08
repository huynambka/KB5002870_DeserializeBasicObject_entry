using System;

namespace Microsoft.SharePoint.Session
{
	// Token: 0x02001EF5 RID: 7925
	internal interface ISiteSessionMeta
	{
		// Token: 0x17005F11 RID: 24337
		// (get) Token: 0x06013A64 RID: 80484
		Guid SiteId { get; }

		// Token: 0x17005F12 RID: 24338
		// (get) Token: 0x06013A65 RID: 80485
		string SessionId { get; }

		// Token: 0x17005F13 RID: 24339
		// (get) Token: 0x06013A66 RID: 80486
		// (set) Token: 0x06013A67 RID: 80487
		DateTime Expiration { get; set; }
	}
}
