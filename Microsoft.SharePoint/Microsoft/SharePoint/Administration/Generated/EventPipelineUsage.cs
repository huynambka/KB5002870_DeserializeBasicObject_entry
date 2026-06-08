using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F3 RID: 243
	internal class EventPipelineUsage : BaseSlapiEvent
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00089E7C File Offset: 0x0008807C
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x00089E84 File Offset: 0x00088084
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UsageReceiverName { get; private set; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00089E8D File Offset: 0x0008808D
		// (set) Token: 0x060008EB RID: 2283 RVA: 0x00089E95 File Offset: 0x00088095
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfEntriesReceived { get; private set; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x00089E9E File Offset: 0x0008809E
		// (set) Token: 0x060008ED RID: 2285 RVA: 0x00089EA6 File Offset: 0x000880A6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfEntriesFilteredOut { get; private set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x00089EAF File Offset: 0x000880AF
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x00089EB7 File Offset: 0x000880B7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfEntriesToSend { get; private set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00089EC0 File Offset: 0x000880C0
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x00089EC8 File Offset: 0x000880C8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NumberOfAnonEntries { get; private set; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00089ED1 File Offset: 0x000880D1
		// (set) Token: 0x060008F3 RID: 2291 RVA: 0x00089ED9 File Offset: 0x000880D9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ExceptionType { get; private set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00089EE2 File Offset: 0x000880E2
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x00089EEA File Offset: 0x000880EA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalMilliseconds { get; private set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00089EF3 File Offset: 0x000880F3
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x00089EFB File Offset: 0x000880FB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int MaxEntryLatencySeconds { get; private set; }

		// Token: 0x060008F8 RID: 2296 RVA: 0x00089F04 File Offset: 0x00088104
		public EventPipelineUsage(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("UsageReceiverName", out obj))
			{
				this.UsageReceiverName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfEntriesReceived", out obj) && obj is int)
			{
				this.NumberOfEntriesReceived = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfEntriesFilteredOut", out obj) && obj is int)
			{
				this.NumberOfEntriesFilteredOut = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfEntriesToSend", out obj) && obj is int)
			{
				this.NumberOfEntriesToSend = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NumberOfAnonEntries", out obj) && obj is int)
			{
				this.NumberOfAnonEntries = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ExceptionType", out obj))
			{
				this.ExceptionType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TotalMilliseconds", out obj) && obj is long)
			{
				this.TotalMilliseconds = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxEntryLatencySeconds", out obj) && obj is int)
			{
				this.MaxEntryLatencySeconds = (int)obj;
			}
		}
	}
}
