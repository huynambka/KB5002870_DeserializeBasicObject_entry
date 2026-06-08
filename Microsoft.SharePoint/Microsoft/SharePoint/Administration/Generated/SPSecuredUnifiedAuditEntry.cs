using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000110 RID: 272
	internal class SPSecuredUnifiedAuditEntry : BaseSlapiEvent
	{
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0009027C File Offset: 0x0008E47C
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x00090284 File Offset: 0x0008E484
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string OrgId { get; private set; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0009028D File Offset: 0x0008E48D
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x00090295 File Offset: 0x0008E495
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Workload { get; private set; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0009029E File Offset: 0x0008E49E
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x000902A6 File Offset: 0x0008E4A6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Operation { get; private set; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x000902AF File Offset: 0x0008E4AF
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x000902B7 File Offset: 0x0008E4B7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserKey { get; private set; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x000902C0 File Offset: 0x0008E4C0
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x000902C8 File Offset: 0x0008E4C8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SerializedData { get; private set; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x000902D1 File Offset: 0x0008E4D1
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x000902D9 File Offset: 0x0008E4D9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EventId { get; private set; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x000902E2 File Offset: 0x0008E4E2
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x000902EA File Offset: 0x0008E4EA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime EventTimestampUtc { get; private set; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x000902F3 File Offset: 0x0008E4F3
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x000902FB File Offset: 0x0008E4FB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventType { get; private set; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00090304 File Offset: 0x0008E504
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x0009030C File Offset: 0x0008E50C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EventVersion { get; private set; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x00090315 File Offset: 0x0008E515
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x0009031D File Offset: 0x0008E51D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EventSerializer { get; private set; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x00090326 File Offset: 0x0008E526
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x0009032E File Offset: 0x0008E52E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string EventData { get; private set; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00090337 File Offset: 0x0008E537
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x0009033F File Offset: 0x0008E53F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string EventProperties { get; private set; }

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00090348 File Offset: 0x0008E548
		public SPSecuredUnifiedAuditEntry(SPLogEventUsageEntry entry)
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
