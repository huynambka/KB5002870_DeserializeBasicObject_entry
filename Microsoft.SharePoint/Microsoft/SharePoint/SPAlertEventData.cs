using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A3 RID: 5795
	public struct SPAlertEventData
	{
		// Token: 0x0400940B RID: 37899
		public string eventXml;

		// Token: 0x0400940C RID: 37900
		public string formattedEvent;

		// Token: 0x0400940D RID: 37901
		public int eventType;

		// Token: 0x0400940E RID: 37902
		public DateTime eventTime;

		// Token: 0x0400940F RID: 37903
		public int itemId;

		// Token: 0x04009410 RID: 37904
		public string itemFullUrl;

		// Token: 0x04009411 RID: 37905
		public string modifiedBy;
	}
}
