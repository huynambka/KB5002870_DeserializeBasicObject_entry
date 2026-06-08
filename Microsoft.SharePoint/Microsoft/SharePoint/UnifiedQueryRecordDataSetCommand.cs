using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200175E RID: 5982
	internal class UnifiedQueryRecordDataSetCommand
	{
		// Token: 0x0600F7DA RID: 63450 RVA: 0x0060BD9C File Offset: 0x00609F9C
		internal UnifiedQueryRecordDataSetCommand(bool useLargeDataSetCommand)
		{
			if (useLargeDataSetCommand)
			{
				this.SessionCommand = "ReturnLargeSet";
			}
			else
			{
				this.SessionCommand = "ReturnNextPreviewPage";
			}
			this.OptimalQueryPageSize = 1000U;
		}

		// Token: 0x17004C93 RID: 19603
		// (get) Token: 0x0600F7DB RID: 63451 RVA: 0x0060BDCA File Offset: 0x00609FCA
		// (set) Token: 0x0600F7DC RID: 63452 RVA: 0x0060BDD2 File Offset: 0x00609FD2
		internal uint OptimalQueryPageSize { get; private set; }

		// Token: 0x17004C94 RID: 19604
		// (get) Token: 0x0600F7DD RID: 63453 RVA: 0x0060BDDB File Offset: 0x00609FDB
		// (set) Token: 0x0600F7DE RID: 63454 RVA: 0x0060BDE3 File Offset: 0x00609FE3
		internal string SessionCommand { get; private set; }

		// Token: 0x040099EE RID: 39406
		private const uint OptimalQueryPageSizeDefault = 1000U;
	}
}
