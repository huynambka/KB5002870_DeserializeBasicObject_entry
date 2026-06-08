using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000106 RID: 262
	internal class NTEventLogEntry : BaseSlapiEvent
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x0008D190 File Offset: 0x0008B390
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x0008D198 File Offset: 0x0008B398
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime EventLogTimestamp { get; private set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x0008D1A1 File Offset: 0x0008B3A1
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x0008D1A9 File Offset: 0x0008B3A9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool LogType { get; private set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0008D1B2 File Offset: 0x0008B3B2
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x0008D1BA File Offset: 0x0008B3BA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Severity { get; private set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x0008D1C3 File Offset: 0x0008B3C3
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x0008D1CB File Offset: 0x0008B3CB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Source { get; private set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0008D1D4 File Offset: 0x0008B3D4
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x0008D1DC File Offset: 0x0008B3DC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long Event { get; private set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x0008D1E5 File Offset: 0x0008B3E5
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x0008D1ED File Offset: 0x0008B3ED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Category { get; private set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0008D1F6 File Offset: 0x0008B3F6
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0008D1FE File Offset: 0x0008B3FE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string Description { get; private set; }

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0008D208 File Offset: 0x0008B408
		public NTEventLogEntry(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("EventLogTimestamp", out obj) && obj is DateTime)
			{
				this.EventLogTimestamp = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("LogType", out obj) && obj is bool)
			{
				this.LogType = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("Severity", out obj) && obj is int)
			{
				this.Severity = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Source", out obj))
			{
				this.Source = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Event", out obj) && obj is long)
			{
				this.Event = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("Category", out obj))
			{
				this.Category = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Description", out obj))
			{
				this.Description = obj as string;
			}
		}
	}
}
