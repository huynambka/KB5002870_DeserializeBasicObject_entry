using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000087 RID: 135
	public class SearchTopologyInvocationStatistics : SPSimpleUsageEvent
	{
		// Token: 0x06000458 RID: 1112 RVA: 0x0007D1D8 File Offset: 0x0007B3D8
		public SearchTopologyInvocationStatistics(DateTime pCounterResetTime, string pNodeName, string pEndpointId, int pInvocationCount, long pMinExecutionMilliseconds, long pMaxExecutionMilliseconds, double pAvgExecutionMilliseconds, double pAvgNetworkMilliseconds, long pMinTxDataSize, long pMaxTxDataSize, double pAvgTxDataSize, long pAggregateTxDataSize, long pMinRxDataSize, long pMaxRxDataSize, double pAvgRxDataSize)
		{
			this.CounterResetTime = pCounterResetTime;
			this.NodeName = pNodeName;
			this.EndpointId = pEndpointId;
			this.InvocationCount = pInvocationCount;
			this.MinExecutionMilliseconds = pMinExecutionMilliseconds;
			this.MaxExecutionMilliseconds = pMaxExecutionMilliseconds;
			this.AvgExecutionMilliseconds = pAvgExecutionMilliseconds;
			this.AvgNetworkMilliseconds = pAvgNetworkMilliseconds;
			this.MinTxDataSize = pMinTxDataSize;
			this.MaxTxDataSize = pMaxTxDataSize;
			this.AvgTxDataSize = pAvgTxDataSize;
			this.AggregateTxDataSize = pAggregateTxDataSize;
			this.MinRxDataSize = pMinRxDataSize;
			this.MaxRxDataSize = pMaxRxDataSize;
			this.AvgRxDataSize = pAvgRxDataSize;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0007D260 File Offset: 0x0007B460
		internal SearchTopologyInvocationStatistics()
		{
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0007D268 File Offset: 0x0007B468
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "CounterResetTime", this.CounterResetTime },
					{ "NodeName", this.NodeName },
					{ "EndpointId", this.EndpointId },
					{ "InvocationCount", this.InvocationCount },
					{ "MinExecutionMilliseconds", this.MinExecutionMilliseconds },
					{ "MaxExecutionMilliseconds", this.MaxExecutionMilliseconds },
					{ "AvgExecutionMilliseconds", this.AvgExecutionMilliseconds },
					{ "AvgNetworkMilliseconds", this.AvgNetworkMilliseconds },
					{ "MinTxDataSize", this.MinTxDataSize },
					{ "MaxTxDataSize", this.MaxTxDataSize },
					{ "AvgTxDataSize", this.AvgTxDataSize },
					{ "AggregateTxDataSize", this.AggregateTxDataSize },
					{ "MinRxDataSize", this.MinRxDataSize },
					{ "MaxRxDataSize", this.MaxRxDataSize },
					{ "AvgRxDataSize", this.AvgRxDataSize }
				};
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0007D3BC File Offset: 0x0007B5BC
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SearchTopologyInvocationStatistics", this.PropertyDictionary);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0007D3D0 File Offset: 0x0007B5D0
		public static void WriteLog(DateTime pCounterResetTime, string pNodeName, string pEndpointId, int pInvocationCount, long pMinExecutionMilliseconds, long pMaxExecutionMilliseconds, double pAvgExecutionMilliseconds, double pAvgNetworkMilliseconds, long pMinTxDataSize, long pMaxTxDataSize, double pAvgTxDataSize, long pAggregateTxDataSize, long pMinRxDataSize, long pMaxRxDataSize, double pAvgRxDataSize)
		{
			SPSimpleUsageEventLog.WriteLog("SearchTopologyInvocationStatistics", new Dictionary<string, object>
			{
				{ "CounterResetTime", pCounterResetTime },
				{ "NodeName", pNodeName },
				{ "EndpointId", pEndpointId },
				{ "InvocationCount", pInvocationCount },
				{ "MinExecutionMilliseconds", pMinExecutionMilliseconds },
				{ "MaxExecutionMilliseconds", pMaxExecutionMilliseconds },
				{ "AvgExecutionMilliseconds", pAvgExecutionMilliseconds },
				{ "AvgNetworkMilliseconds", pAvgNetworkMilliseconds },
				{ "MinTxDataSize", pMinTxDataSize },
				{ "MaxTxDataSize", pMaxTxDataSize },
				{ "AvgTxDataSize", pAvgTxDataSize },
				{ "AggregateTxDataSize", pAggregateTxDataSize },
				{ "MinRxDataSize", pMinRxDataSize },
				{ "MaxRxDataSize", pMaxRxDataSize },
				{ "AvgRxDataSize", pAvgRxDataSize }
			});
		}

		// Token: 0x0400035E RID: 862
		internal DateTime CounterResetTime;

		// Token: 0x0400035F RID: 863
		internal string NodeName;

		// Token: 0x04000360 RID: 864
		internal string EndpointId;

		// Token: 0x04000361 RID: 865
		internal int InvocationCount;

		// Token: 0x04000362 RID: 866
		internal long MinExecutionMilliseconds;

		// Token: 0x04000363 RID: 867
		internal long MaxExecutionMilliseconds;

		// Token: 0x04000364 RID: 868
		internal double AvgExecutionMilliseconds;

		// Token: 0x04000365 RID: 869
		internal double AvgNetworkMilliseconds;

		// Token: 0x04000366 RID: 870
		internal long MinTxDataSize;

		// Token: 0x04000367 RID: 871
		internal long MaxTxDataSize;

		// Token: 0x04000368 RID: 872
		internal double AvgTxDataSize;

		// Token: 0x04000369 RID: 873
		internal long AggregateTxDataSize;

		// Token: 0x0400036A RID: 874
		internal long MinRxDataSize;

		// Token: 0x0400036B RID: 875
		internal long MaxRxDataSize;

		// Token: 0x0400036C RID: 876
		internal double AvgRxDataSize;
	}
}
