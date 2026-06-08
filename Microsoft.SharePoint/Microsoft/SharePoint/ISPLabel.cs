using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020014C8 RID: 5320
	internal interface ISPLabel
	{
		// Token: 0x1700421B RID: 16923
		// (get) Token: 0x0600D7E4 RID: 55268
		string ID { get; }

		// Token: 0x1700421C RID: 16924
		// (get) Token: 0x0600D7E5 RID: 55269
		string Name { get; }

		// Token: 0x1700421D RID: 16925
		// (get) Token: 0x0600D7E6 RID: 55270
		string Title { get; }

		// Token: 0x1700421E RID: 16926
		// (get) Token: 0x0600D7E7 RID: 55271
		string Description { get; }

		// Token: 0x1700421F RID: 16927
		// (get) Token: 0x0600D7E8 RID: 55272
		string RMSTemplateId { get; }
	}
}
