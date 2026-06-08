using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000072 RID: 114
	internal class ExperimentTenantMetrics : SPSimpleUsageEvent
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x00079D85 File Offset: 0x00077F85
		public ExperimentTenantMetrics(Guid pExperimentId, Guid pModelId, bool pIsTreatment, string pTenantId, string pMetricType, double pValue)
		{
			this.ExperimentId = pExperimentId;
			this.ModelId = pModelId;
			this.IsTreatment = pIsTreatment;
			this.TenantId = pTenantId;
			this.MetricType = pMetricType;
			this.Value = pValue;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00079DBA File Offset: 0x00077FBA
		internal ExperimentTenantMetrics()
		{
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00079DC4 File Offset: 0x00077FC4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ExperimentId", this.ExperimentId },
					{ "ModelId", this.ModelId },
					{ "IsTreatment", this.IsTreatment },
					{ "TenantId", this.TenantId },
					{ "MetricType", this.MetricType },
					{ "Value", this.Value }
				};
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00079E52 File Offset: 0x00078052
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ExperimentTenantMetrics", this.PropertyDictionary);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00079E64 File Offset: 0x00078064
		public static void WriteLog(Guid pExperimentId, Guid pModelId, bool pIsTreatment, string pTenantId, string pMetricType, double pValue)
		{
			SPSimpleUsageEventLog.WriteLog("ExperimentTenantMetrics", new Dictionary<string, object>
			{
				{ "ExperimentId", pExperimentId },
				{ "ModelId", pModelId },
				{ "IsTreatment", pIsTreatment },
				{ "TenantId", pTenantId },
				{ "MetricType", pMetricType },
				{ "Value", pValue }
			});
		}

		// Token: 0x04000251 RID: 593
		internal Guid ExperimentId;

		// Token: 0x04000252 RID: 594
		internal Guid ModelId;

		// Token: 0x04000253 RID: 595
		internal bool IsTreatment;

		// Token: 0x04000254 RID: 596
		internal string TenantId;

		// Token: 0x04000255 RID: 597
		internal string MetricType;

		// Token: 0x04000256 RID: 598
		internal double Value;
	}
}
