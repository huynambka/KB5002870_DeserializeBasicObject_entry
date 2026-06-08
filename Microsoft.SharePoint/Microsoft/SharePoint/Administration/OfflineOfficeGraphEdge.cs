using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000085 RID: 133
	internal class OfflineOfficeGraphEdge : SPSimpleUsageEvent
	{
		// Token: 0x0600044E RID: 1102 RVA: 0x0007CE79 File Offset: 0x0007B079
		public OfflineOfficeGraphEdge(string pQueryId, long pFromNodeId, long pToNodeId, string pFeatureName, string pFeatureValue, DateTime pFeatureComputationTime)
		{
			this.QueryId = pQueryId;
			this.FromNodeId = pFromNodeId;
			this.ToNodeId = pToNodeId;
			this.FeatureName = pFeatureName;
			this.FeatureValue = pFeatureValue;
			this.FeatureComputationTime = pFeatureComputationTime;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0007CEAE File Offset: 0x0007B0AE
		internal OfflineOfficeGraphEdge()
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0007CEB8 File Offset: 0x0007B0B8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "QueryId", this.QueryId },
					{ "FromNodeId", this.FromNodeId },
					{ "ToNodeId", this.ToNodeId },
					{ "FeatureName", this.FeatureName },
					{ "FeatureValue", this.FeatureValue },
					{ "FeatureComputationTime", this.FeatureComputationTime }
				};
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0007CF41 File Offset: 0x0007B141
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("OfflineOfficeGraphEdge", this.PropertyDictionary);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0007CF54 File Offset: 0x0007B154
		public static void WriteLog(string pQueryId, long pFromNodeId, long pToNodeId, string pFeatureName, string pFeatureValue, DateTime pFeatureComputationTime)
		{
			SPSimpleUsageEventLog.WriteLog("OfflineOfficeGraphEdge", new Dictionary<string, object>
			{
				{ "QueryId", pQueryId },
				{ "FromNodeId", pFromNodeId },
				{ "ToNodeId", pToNodeId },
				{ "FeatureName", pFeatureName },
				{ "FeatureValue", pFeatureValue },
				{ "FeatureComputationTime", pFeatureComputationTime }
			});
		}

		// Token: 0x0400034E RID: 846
		internal string QueryId;

		// Token: 0x0400034F RID: 847
		internal long FromNodeId;

		// Token: 0x04000350 RID: 848
		internal long ToNodeId;

		// Token: 0x04000351 RID: 849
		internal string FeatureName;

		// Token: 0x04000352 RID: 850
		internal string FeatureValue;

		// Token: 0x04000353 RID: 851
		internal DateTime FeatureComputationTime;
	}
}
