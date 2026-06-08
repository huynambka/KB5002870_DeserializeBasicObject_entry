using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000EB RID: 235
	internal class PulseWeb : BaseSlapiEvent
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x000896A8 File Offset: 0x000878A8
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x000896B0 File Offset: 0x000878B0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventType { get; private set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x000896B9 File Offset: 0x000878B9
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x000896C1 File Offset: 0x000878C1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Message { get; private set; }

		// Token: 0x0600089E RID: 2206 RVA: 0x000896CC File Offset: 0x000878CC
		public PulseWeb(SPLogEventUsageEntry entry)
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
