using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000133 RID: 307
	internal class ActivitySiphonResponseLogNonAudit : BaseSlapiEvent
	{
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000F48 RID: 3912 RVA: 0x00094A88 File Offset: 0x00092C88
		// (set) Token: 0x06000F49 RID: 3913 RVA: 0x00094A90 File Offset: 0x00092C90
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EventId { get; private set; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x00094A99 File Offset: 0x00092C99
		// (set) Token: 0x06000F4B RID: 3915 RVA: 0x00094AA1 File Offset: 0x00092CA1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime EventTimestampUtc { get; private set; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x00094AAA File Offset: 0x00092CAA
		// (set) Token: 0x06000F4D RID: 3917 RVA: 0x00094AB2 File Offset: 0x00092CB2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool Succeeded { get; private set; }

		// Token: 0x06000F4E RID: 3918 RVA: 0x00094ABC File Offset: 0x00092CBC
		public ActivitySiphonResponseLogNonAudit(SPLogEventUsageEntry entry)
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
