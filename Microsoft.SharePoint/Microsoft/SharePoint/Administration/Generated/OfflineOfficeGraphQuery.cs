using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000113 RID: 275
	internal class OfflineOfficeGraphQuery : BaseSlapiEvent
	{
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x000908C0 File Offset: 0x0008EAC0
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x000908C8 File Offset: 0x0008EAC8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public long UserId { get; private set; }

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x000908D1 File Offset: 0x0008EAD1
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x000908D9 File Offset: 0x0008EAD9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime QueryTime { get; private set; }

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x000908E2 File Offset: 0x0008EAE2
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x000908EA File Offset: 0x0008EAEA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryId { get; private set; }

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x000908F3 File Offset: 0x0008EAF3
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x000908FB File Offset: 0x0008EAFB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid TenantId { get; private set; }

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00090904 File Offset: 0x0008EB04
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x0009090C File Offset: 0x0008EB0C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryString { get; private set; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x00090915 File Offset: 0x0008EB15
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x0009091D File Offset: 0x0008EB1D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClientType { get; private set; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x00090926 File Offset: 0x0008EB26
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x0009092E File Offset: 0x0008EB2E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SourcePageName { get; private set; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x00090937 File Offset: 0x0008EB37
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x0009093F File Offset: 0x0008EB3F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ImpressionElement { get; private set; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00090948 File Offset: 0x0008EB48
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x00090950 File Offset: 0x0008EB50
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime AggregationTime { get; private set; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00090959 File Offset: 0x0008EB59
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x00090961 File Offset: 0x0008EB61
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ModelId { get; private set; }

		// Token: 0x06000CEE RID: 3310 RVA: 0x0009096C File Offset: 0x0008EB6C
		public OfflineOfficeGraphQuery(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("UserId", out obj) && obj is long)
			{
				this.UserId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryTime", out obj) && obj is DateTime)
			{
				this.QueryTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryId", out obj))
			{
				this.QueryId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TenantId", out obj) && obj is Guid)
			{
				this.TenantId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryString", out obj))
			{
				this.QueryString = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClientType", out obj))
			{
				this.ClientType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SourcePageName", out obj))
			{
				this.SourcePageName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ImpressionElement", out obj))
			{
				this.ImpressionElement = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AggregationTime", out obj) && obj is DateTime)
			{
				this.AggregationTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("ModelId", out obj) && obj is Guid)
			{
				this.ModelId = (Guid)obj;
			}
		}
	}
}
