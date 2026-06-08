using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000088 RID: 136
	public class SearchTopologyRemotingStatistics : SPSimpleUsageEvent
	{
		// Token: 0x0600045D RID: 1117 RVA: 0x0007D4EE File Offset: 0x0007B6EE
		public SearchTopologyRemotingStatistics(DateTime pCounterResetTime, string pNodeName, long pConnectionRetries, long pConnectionTimeouts, long pEndpointRetries, long pStaleServiceReferenceExceptions)
		{
			this.CounterResetTime = pCounterResetTime;
			this.NodeName = pNodeName;
			this.ConnectionRetries = pConnectionRetries;
			this.ConnectionTimeouts = pConnectionTimeouts;
			this.EndpointRetries = pEndpointRetries;
			this.StaleServiceReferenceExceptions = pStaleServiceReferenceExceptions;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0007D523 File Offset: 0x0007B723
		internal SearchTopologyRemotingStatistics()
		{
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0007D52C File Offset: 0x0007B72C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "CounterResetTime", this.CounterResetTime },
					{ "NodeName", this.NodeName },
					{ "ConnectionRetries", this.ConnectionRetries },
					{ "ConnectionTimeouts", this.ConnectionTimeouts },
					{ "EndpointRetries", this.EndpointRetries },
					{ "StaleServiceReferenceExceptions", this.StaleServiceReferenceExceptions }
				};
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0007D5BF File Offset: 0x0007B7BF
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SearchTopologyRemotingStatistics", this.PropertyDictionary);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0007D5D4 File Offset: 0x0007B7D4
		public static void WriteLog(DateTime pCounterResetTime, string pNodeName, long pConnectionRetries, long pConnectionTimeouts, long pEndpointRetries, long pStaleServiceReferenceExceptions)
		{
			SPSimpleUsageEventLog.WriteLog("SearchTopologyRemotingStatistics", new Dictionary<string, object>
			{
				{ "CounterResetTime", pCounterResetTime },
				{ "NodeName", pNodeName },
				{ "ConnectionRetries", pConnectionRetries },
				{ "ConnectionTimeouts", pConnectionTimeouts },
				{ "EndpointRetries", pEndpointRetries },
				{ "StaleServiceReferenceExceptions", pStaleServiceReferenceExceptions }
			});
		}

		// Token: 0x0400036D RID: 877
		internal DateTime CounterResetTime;

		// Token: 0x0400036E RID: 878
		internal string NodeName;

		// Token: 0x0400036F RID: 879
		internal long ConnectionRetries;

		// Token: 0x04000370 RID: 880
		internal long ConnectionTimeouts;

		// Token: 0x04000371 RID: 881
		internal long EndpointRetries;

		// Token: 0x04000372 RID: 882
		internal long StaleServiceReferenceExceptions;
	}
}
