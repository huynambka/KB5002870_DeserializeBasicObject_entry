using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000FC RID: 252
	internal class ExperimentTenantMetrics : BaseSlapiEvent
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0008B144 File Offset: 0x00089344
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x0008B14C File Offset: 0x0008934C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ExperimentId { get; private set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x0008B155 File Offset: 0x00089355
		// (set) Token: 0x0600099A RID: 2458 RVA: 0x0008B15D File Offset: 0x0008935D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ModelId { get; private set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0008B166 File Offset: 0x00089366
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x0008B16E File Offset: 0x0008936E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsTreatment { get; private set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x0008B177 File Offset: 0x00089377
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x0008B17F File Offset: 0x0008937F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TenantId { get; private set; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0008B188 File Offset: 0x00089388
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x0008B190 File Offset: 0x00089390
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MetricType { get; private set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0008B199 File Offset: 0x00089399
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0008B1A1 File Offset: 0x000893A1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double Value { get; private set; }

		// Token: 0x060009A3 RID: 2467 RVA: 0x0008B1AC File Offset: 0x000893AC
		public ExperimentTenantMetrics(SPLogEventUsageEntry entry)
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
