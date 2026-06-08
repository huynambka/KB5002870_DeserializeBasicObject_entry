using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200010D RID: 269
	internal class FlightingEvent : BaseSlapiEvent
	{
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x0008F718 File Offset: 0x0008D918
		// (set) Token: 0x06000C27 RID: 3111 RVA: 0x0008F720 File Offset: 0x0008D920
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EventId { get; private set; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x0008F729 File Offset: 0x0008D929
		// (set) Token: 0x06000C29 RID: 3113 RVA: 0x0008F731 File Offset: 0x0008D931
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime EventTimestampUtc { get; private set; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x0008F73A File Offset: 0x0008D93A
		// (set) Token: 0x06000C2B RID: 3115 RVA: 0x0008F742 File Offset: 0x0008D942
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventType { get; private set; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x0008F74B File Offset: 0x0008D94B
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x0008F753 File Offset: 0x0008D953
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventVersion { get; private set; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x0008F75C File Offset: 0x0008D95C
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x0008F764 File Offset: 0x0008D964
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EventSerializer { get; private set; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x0008F76D File Offset: 0x0008D96D
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x0008F775 File Offset: 0x0008D975
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FeatureId { get; private set; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x0008F77E File Offset: 0x0008D97E
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x0008F786 File Offset: 0x0008D986
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FlightId { get; private set; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x0008F78F File Offset: 0x0008D98F
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x0008F797 File Offset: 0x0008D997
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string EventData { get; private set; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x0008F7A0 File Offset: 0x0008D9A0
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x0008F7A8 File Offset: 0x0008D9A8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string EventProperties { get; private set; }

		// Token: 0x06000C38 RID: 3128 RVA: 0x0008F7B4 File Offset: 0x0008D9B4
		public FlightingEvent(SPLogEventUsageEntry entry)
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
			if (entry.CustomProperties.TryGetValue("EventType", out obj))
			{
				this.EventType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EventVersion", out obj))
			{
				this.EventVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EventSerializer", out obj) && obj is int)
			{
				this.EventSerializer = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("FeatureId", out obj))
			{
				this.FeatureId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FlightId", out obj))
			{
				this.FlightId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EventData", out obj))
			{
				this.EventData = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EventProperties", out obj))
			{
				this.EventProperties = obj as string;
			}
		}
	}
}
