using System;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Administration.CrossFarm
{
	// Token: 0x020006B7 RID: 1719
	internal interface ICrossFarmMessageHandler
	{
		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x0600436A RID: 17258
		string MessageType { get; }

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x0600436B RID: 17259
		SPOperationId MessageOperationId { get; }

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x0600436C RID: 17260
		SPOperationId MessageLatencyOperationId { get; }

		// Token: 0x0600436D RID: 17261
		bool ProcessMessage(string messageId, byte[] messageBody);
	}
}
