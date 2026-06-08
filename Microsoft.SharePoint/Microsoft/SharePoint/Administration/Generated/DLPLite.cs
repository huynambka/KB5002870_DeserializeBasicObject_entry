using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F8 RID: 248
	internal class DLPLite : BaseSlapiEvent
	{
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0008A55C File Offset: 0x0008875C
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x0008A564 File Offset: 0x00088764
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventType { get; private set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0008A56D File Offset: 0x0008876D
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0008A575 File Offset: 0x00088775
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Message { get; private set; }

		// Token: 0x0600092D RID: 2349 RVA: 0x0008A580 File Offset: 0x00088780
		public DLPLite(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("EventType", out obj))
			{
				this.EventType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Message", out obj))
			{
				this.Message = obj as string;
			}
		}
	}
}
