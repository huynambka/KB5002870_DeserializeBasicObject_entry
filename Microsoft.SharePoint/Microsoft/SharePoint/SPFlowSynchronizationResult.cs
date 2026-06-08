using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011DA RID: 4570
	[ClientCallableType(ServerTypeId = "D9F77691-3136-41E7-8AAC-0BFC7736D842", IsBeta = true, Name = "FlowSynchronizationResult")]
	internal class SPFlowSynchronizationResult
	{
		// Token: 0x170036F7 RID: 14071
		// (get) Token: 0x0600B68B RID: 46731 RVA: 0x004950E2 File Offset: 0x004932E2
		// (set) Token: 0x0600B68C RID: 46732 RVA: 0x004950EA File Offset: 0x004932EA
		[ClientCallableProperty(SetProperty = false)]
		public SPFlowSynchronizationStatus SynchronizationStatus { get; set; }

		// Token: 0x170036F8 RID: 14072
		// (get) Token: 0x0600B68D RID: 46733 RVA: 0x004950F3 File Offset: 0x004932F3
		// (set) Token: 0x0600B68E RID: 46734 RVA: 0x004950FB File Offset: 0x004932FB
		[ClientCallableProperty(SetProperty = false)]
		public string SynchronizationData { get; set; }
	}
}
