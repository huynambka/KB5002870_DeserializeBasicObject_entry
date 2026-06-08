using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000107 RID: 263
	internal class PSCacheLog : BaseSlapiEvent
	{
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0008D31C File Offset: 0x0008B51C
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x0008D324 File Offset: 0x0008B524
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LoggingKey { get; private set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x0008D32D File Offset: 0x0008B52D
		// (set) Token: 0x06000ADB RID: 2779 RVA: 0x0008D335 File Offset: 0x0008B535
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CacheContainer { get; private set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x0008D33E File Offset: 0x0008B53E
		// (set) Token: 0x06000ADD RID: 2781 RVA: 0x0008D346 File Offset: 0x0008B546
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsCacheHit { get; private set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x0008D34F File Offset: 0x0008B54F
		// (set) Token: 0x06000ADF RID: 2783 RVA: 0x0008D357 File Offset: 0x0008B557
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DurationMilliseconds { get; private set; }

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0008D360 File Offset: 0x0008B560
		public PSCacheLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("LoggingKey", out obj))
			{
				this.LoggingKey = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CacheContainer", out obj))
			{
				this.CacheContainer = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsCacheHit", out obj) && obj is bool)
			{
				this.IsCacheHit = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("DurationMilliseconds", out obj) && obj is int)
			{
				this.DurationMilliseconds = (int)obj;
			}
		}
	}
}
