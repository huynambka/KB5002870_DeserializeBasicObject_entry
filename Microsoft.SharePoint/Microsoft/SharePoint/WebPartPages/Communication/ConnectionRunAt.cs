using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E02 RID: 11778
	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public enum ConnectionRunAt
	{
		// Token: 0x04017C86 RID: 97414
		None,
		// Token: 0x04017C87 RID: 97415
		Server,
		// Token: 0x04017C88 RID: 97416
		Client,
		// Token: 0x04017C89 RID: 97417
		ServerAndClient
	}
}
