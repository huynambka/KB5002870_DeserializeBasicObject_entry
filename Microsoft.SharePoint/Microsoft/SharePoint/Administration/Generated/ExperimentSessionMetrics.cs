using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000F2 RID: 242
	internal class ExperimentSessionMetrics : BaseSlapiEvent
	{
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x00089CB8 File Offset: 0x00087EB8
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x00089CC0 File Offset: 0x00087EC0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ExperimentId { get; private set; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00089CC9 File Offset: 0x00087EC9
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x00089CD1 File Offset: 0x00087ED1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ModelId { get; private set; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x00089CDA File Offset: 0x00087EDA
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x00089CE2 File Offset: 0x00087EE2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsTreatment { get; private set; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00089CEB File Offset: 0x00087EEB
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x00089CF3 File Offset: 0x00087EF3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TenantId { get; private set; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00089CFC File Offset: 0x00087EFC
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x00089D04 File Offset: 0x00087F04
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string UserId { get; private set; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00089D0D File Offset: 0x00087F0D
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x00089D15 File Offset: 0x00087F15
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime SessionTime { get; private set; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00089D1E File Offset: 0x00087F1E
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x00089D26 File Offset: 0x00087F26
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MetricType { get; private set; }

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00089D2F File Offset: 0x00087F2F
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x00089D37 File Offset: 0x00087F37
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double Value { get; private set; }

		// Token: 0x060008E7 RID: 2279 RVA: 0x00089D40 File Offset: 0x00087F40
		public ExperimentSessionMetrics(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ExperimentId", out obj) && obj is Guid)
			{
				this.ExperimentId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ModelId", out obj) && obj is Guid)
			{
				this.ModelId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsTreatment", out obj) && obj is bool)
			{
				this.IsTreatment = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("TenantId", out obj))
			{
				this.TenantId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserId", out obj))
			{
				this.UserId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SessionTime", out obj) && obj is DateTime)
			{
				this.SessionTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("MetricType", out obj))
			{
				this.MetricType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Value", out obj) && obj is double)
			{
				this.Value = (double)obj;
			}
		}
	}
}
