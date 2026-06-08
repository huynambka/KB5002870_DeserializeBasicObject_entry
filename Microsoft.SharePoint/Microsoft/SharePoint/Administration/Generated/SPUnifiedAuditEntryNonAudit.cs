using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000111 RID: 273
	internal class SPUnifiedAuditEntryNonAudit : BaseSlapiEvent
	{
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x000904F4 File Offset: 0x0008E6F4
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x000904FC File Offset: 0x0008E6FC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string OrgId { get; private set; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00090505 File Offset: 0x0008E705
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x0009050D File Offset: 0x0008E70D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Workload { get; private set; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00090516 File Offset: 0x0008E716
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x0009051E File Offset: 0x0008E71E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Operation { get; private set; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x00090527 File Offset: 0x0008E727
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x0009052F File Offset: 0x0008E72F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserKey { get; private set; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00090538 File Offset: 0x0008E738
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x00090540 File Offset: 0x0008E740
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string SerializedData { get; private set; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x00090549 File Offset: 0x0008E749
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x00090551 File Offset: 0x0008E751
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EventId { get; private set; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0009055A File Offset: 0x0008E75A
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x00090562 File Offset: 0x0008E762
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime EventTimestampUtc { get; private set; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0009056B File Offset: 0x0008E76B
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x00090573 File Offset: 0x0008E773
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventType { get; private set; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0009057C File Offset: 0x0008E77C
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x00090584 File Offset: 0x0008E784
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventVersion { get; private set; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0009058D File Offset: 0x0008E78D
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x00090595 File Offset: 0x0008E795
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EventSerializer { get; private set; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0009059E File Offset: 0x0008E79E
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x000905A6 File Offset: 0x0008E7A6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string EventData { get; private set; }

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x000905AF File Offset: 0x0008E7AF
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x000905B7 File Offset: 0x0008E7B7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string EventProperties { get; private set; }

		// Token: 0x06000CCC RID: 3276 RVA: 0x000905C0 File Offset: 0x0008E7C0
		public SPUnifiedAuditEntryNonAudit(SPLogEventUsageEntry entry)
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
		}
	}
}
