using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000132 RID: 306
	internal class ActivitySiphonResponseLog : BaseSlapiEvent
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x000949C8 File Offset: 0x00092BC8
		// (set) Token: 0x06000F42 RID: 3906 RVA: 0x000949D0 File Offset: 0x00092BD0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EventId { get; private set; }

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x000949D9 File Offset: 0x00092BD9
		// (set) Token: 0x06000F44 RID: 3908 RVA: 0x000949E1 File Offset: 0x00092BE1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime EventTimestampUtc { get; private set; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x000949EA File Offset: 0x00092BEA
		// (set) Token: 0x06000F46 RID: 3910 RVA: 0x000949F2 File Offset: 0x00092BF2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Succeeded { get; private set; }

		// Token: 0x06000F47 RID: 3911 RVA: 0x000949FC File Offset: 0x00092BFC
		public ActivitySiphonResponseLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("EventId", out obj) && obj is Guid)
			{
				this.EventId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("EventTimestampUtc", out obj) && obj is DateTime)
			{
				this.EventTimestampUtc = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("Succeeded", out obj) && obj is bool)
			{
				this.Succeeded = (bool)obj;
			}
		}
	}
}
