using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000069 RID: 105
	internal class ExperimentSessionMetrics : SPSimpleUsageEvent
	{
		// Token: 0x060003C2 RID: 962 RVA: 0x00078B54 File Offset: 0x00076D54
		public ExperimentSessionMetrics(Guid pExperimentId, Guid pModelId, bool pIsTreatment, string pTenantId, string pUserId, DateTime pSessionTime, string pMetricType, double pValue)
		{
			this.ExperimentId = pExperimentId;
			this.ModelId = pModelId;
			this.IsTreatment = pIsTreatment;
			this.TenantId = pTenantId;
			this.UserId = pUserId;
			this.SessionTime = pSessionTime;
			this.MetricType = pMetricType;
			this.Value = pValue;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00078BA4 File Offset: 0x00076DA4
		internal ExperimentSessionMetrics()
		{
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00078BAC File Offset: 0x00076DAC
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
					{ "UserId", this.UserId },
					{ "SessionTime", this.SessionTime },
					{ "MetricType", this.MetricType },
					{ "Value", this.Value }
				};
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00078C61 File Offset: 0x00076E61
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ExperimentSessionMetrics", this.PropertyDictionary);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00078C74 File Offset: 0x00076E74
		public static void WriteLog(Guid pExperimentId, Guid pModelId, bool pIsTreatment, string pTenantId, string pUserId, DateTime pSessionTime, string pMetricType, double pValue)
		{
			SPSimpleUsageEventLog.WriteLog("ExperimentSessionMetrics", new Dictionary<string, object>
			{
				{ "ExperimentId", pExperimentId },
				{ "ModelId", pModelId },
				{ "IsTreatment", pIsTreatment },
				{ "TenantId", pTenantId },
				{ "UserId", pUserId },
				{ "SessionTime", pSessionTime },
				{ "MetricType", pMetricType },
				{ "Value", pValue }
			});
		}

		// Token: 0x040001FD RID: 509
		internal Guid ExperimentId;

		// Token: 0x040001FE RID: 510
		internal Guid ModelId;

		// Token: 0x040001FF RID: 511
		internal bool IsTreatment;

		// Token: 0x04000200 RID: 512
		internal string TenantId;

		// Token: 0x04000201 RID: 513
		internal string UserId;

		// Token: 0x04000202 RID: 514
		internal DateTime SessionTime;

		// Token: 0x04000203 RID: 515
		internal string MetricType;

		// Token: 0x04000204 RID: 516
		internal double Value;
	}
}
