using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200010F RID: 271
	internal class SPUnifiedAuditEntry : BaseSlapiEvent
	{
		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x0008FF98 File Offset: 0x0008E198
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x0008FFA0 File Offset: 0x0008E1A0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string OrgId { get; private set; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x0008FFA9 File Offset: 0x0008E1A9
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x0008FFB1 File Offset: 0x0008E1B1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Workload { get; private set; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0008FFBA File Offset: 0x0008E1BA
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x0008FFC2 File Offset: 0x0008E1C2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Operation { get; private set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0008FFCB File Offset: 0x0008E1CB
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x0008FFD3 File Offset: 0x0008E1D3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserKey { get; private set; }

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0008FFDC File Offset: 0x0008E1DC
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0008FFE4 File Offset: 0x0008E1E4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string SerializedData { get; private set; }

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0008FFED File Offset: 0x0008E1ED
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x0008FFF5 File Offset: 0x0008E1F5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EventId { get; private set; }

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0008FFFE File Offset: 0x0008E1FE
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x00090006 File Offset: 0x0008E206
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime EventTimestampUtc { get; private set; }

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0009000F File Offset: 0x0008E20F
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x00090017 File Offset: 0x0008E217
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventType { get; private set; }

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00090020 File Offset: 0x0008E220
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x00090028 File Offset: 0x0008E228
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventVersion { get; private set; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x00090031 File Offset: 0x0008E231
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x00090039 File Offset: 0x0008E239
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EventSerializer { get; private set; }

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00090042 File Offset: 0x0008E242
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x0009004A File Offset: 0x0008E24A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string EventData { get; private set; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00090053 File Offset: 0x0008E253
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x0009005B File Offset: 0x0008E25B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string EventProperties { get; private set; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00090064 File Offset: 0x0008E264
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x0009006C File Offset: 0x0008E26C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long SequenceNumber { get; private set; }

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00090075 File Offset: 0x0008E275
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x0009007D File Offset: 0x0008E27D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProcessAuditingIdentity { get; private set; }

		// Token: 0x06000C9A RID: 3226 RVA: 0x00090088 File Offset: 0x0008E288
		public SPUnifiedAuditEntry(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("OrgId", out obj))
			{
				this.OrgId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Workload", out obj))
			{
				this.Workload = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Operation", out obj))
			{
				this.Operation = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserKey", out obj))
			{
				this.UserKey = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SerializedData", out obj))
			{
				this.SerializedData = obj as string;
			}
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
			if (entry.CustomProperties.TryGetValue("EventData", out obj))
			{
				this.EventData = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EventProperties", out obj))
			{
				this.EventProperties = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SequenceNumber", out obj) && obj is long)
			{
				this.SequenceNumber = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProcessAuditingIdentity", out obj))
			{
				this.ProcessAuditingIdentity = obj as string;
			}
		}
	}
}
