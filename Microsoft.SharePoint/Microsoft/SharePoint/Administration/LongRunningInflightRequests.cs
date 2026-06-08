using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000094 RID: 148
	internal class LongRunningInflightRequests : SPSimpleUsageEvent
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0007E8A4 File Offset: 0x0007CAA4
		public LongRunningInflightRequests(string pAppPool, long pTimeElapsed, string pHost, string pUrl, string pVerb, Guid pRequestCorrelationId, long pDuration, long pCPUDuration, long pIISLatency, long pManagedMemoryBytes, long pLOH, int pQueryCount, long pQueryDurationSum, int pServiceCallCount, long pServiceCallDurationSum, string pIISModule, long pTimeInModule, string pRequestId, DateTime pRequestStartTimeUTC, DateTime pCBLogTimeUTC)
		{
			this.AppPool = pAppPool;
			this.TimeElapsed = pTimeElapsed;
			this.Host = pHost;
			this.Url = pUrl;
			this.Verb = pVerb;
			this.RequestCorrelationId = pRequestCorrelationId;
			this.Duration = pDuration;
			this.CPUDuration = pCPUDuration;
			this.IISLatency = pIISLatency;
			this.ManagedMemoryBytes = pManagedMemoryBytes;
			this.LOH = pLOH;
			this.QueryCount = pQueryCount;
			this.QueryDurationSum = pQueryDurationSum;
			this.ServiceCallCount = pServiceCallCount;
			this.ServiceCallDurationSum = pServiceCallDurationSum;
			this.IISModule = pIISModule;
			this.TimeInModule = pTimeInModule;
			this.RequestId = pRequestId;
			this.RequestStartTimeUTC = pRequestStartTimeUTC;
			this.CBLogTimeUTC = pCBLogTimeUTC;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0007E954 File Offset: 0x0007CB54
		internal LongRunningInflightRequests()
		{
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0007E95C File Offset: 0x0007CB5C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "AppPool", this.AppPool },
					{ "TimeElapsed", this.TimeElapsed },
					{ "Host", this.Host },
					{ "Url", this.Url },
					{ "Verb", this.Verb },
					{ "RequestCorrelationId", this.RequestCorrelationId },
					{ "Duration", this.Duration },
					{ "CPUDuration", this.CPUDuration },
					{ "IISLatency", this.IISLatency },
					{ "ManagedMemoryBytes", this.ManagedMemoryBytes },
					{ "LOH", this.LOH },
					{ "QueryCount", this.QueryCount },
					{ "QueryDurationSum", this.QueryDurationSum },
					{ "ServiceCallCount", this.ServiceCallCount },
					{ "ServiceCallDurationSum", this.ServiceCallDurationSum },
					{ "IISModule", this.IISModule },
					{ "TimeInModule", this.TimeInModule },
					{ "RequestId", this.RequestId },
					{ "RequestStartTimeUTC", this.RequestStartTimeUTC },
					{ "CBLogTimeUTC", this.CBLogTimeUTC }
				};
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0007EB0A File Offset: 0x0007CD0A
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("LongRunningInflightRequests", this.PropertyDictionary);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0007EB1C File Offset: 0x0007CD1C
		public static void WriteLog(string pAppPool, long pTimeElapsed, string pHost, string pUrl, string pVerb, Guid pRequestCorrelationId, long pDuration, long pCPUDuration, long pIISLatency, long pManagedMemoryBytes, long pLOH, int pQueryCount, long pQueryDurationSum, int pServiceCallCount, long pServiceCallDurationSum, string pIISModule, long pTimeInModule, string pRequestId, DateTime pRequestStartTimeUTC, DateTime pCBLogTimeUTC)
		{
			SPSimpleUsageEventLog.WriteLog("LongRunningInflightRequests", new Dictionary<string, object>
			{
				{ "AppPool", pAppPool },
				{ "TimeElapsed", pTimeElapsed },
				{ "Host", pHost },
				{ "Url", pUrl },
				{ "Verb", pVerb },
				{ "RequestCorrelationId", pRequestCorrelationId },
				{ "Duration", pDuration },
				{ "CPUDuration", pCPUDuration },
				{ "IISLatency", pIISLatency },
				{ "ManagedMemoryBytes", pManagedMemoryBytes },
				{ "LOH", pLOH },
				{ "QueryCount", pQueryCount },
				{ "QueryDurationSum", pQueryDurationSum },
				{ "ServiceCallCount", pServiceCallCount },
				{ "ServiceCallDurationSum", pServiceCallDurationSum },
				{ "IISModule", pIISModule },
				{ "TimeInModule", pTimeInModule },
				{ "RequestId", pRequestId },
				{ "RequestStartTimeUTC", pRequestStartTimeUTC },
				{ "CBLogTimeUTC", pCBLogTimeUTC }
			});
		}

		// Token: 0x040003C7 RID: 967
		internal string AppPool;

		// Token: 0x040003C8 RID: 968
		internal long TimeElapsed;

		// Token: 0x040003C9 RID: 969
		internal string Host;

		// Token: 0x040003CA RID: 970
		internal string Url;

		// Token: 0x040003CB RID: 971
		internal string Verb;

		// Token: 0x040003CC RID: 972
		internal Guid RequestCorrelationId;

		// Token: 0x040003CD RID: 973
		internal long Duration;

		// Token: 0x040003CE RID: 974
		internal long CPUDuration;

		// Token: 0x040003CF RID: 975
		internal long IISLatency;

		// Token: 0x040003D0 RID: 976
		internal long ManagedMemoryBytes;

		// Token: 0x040003D1 RID: 977
		internal long LOH;

		// Token: 0x040003D2 RID: 978
		internal int QueryCount;

		// Token: 0x040003D3 RID: 979
		internal long QueryDurationSum;

		// Token: 0x040003D4 RID: 980
		internal int ServiceCallCount;

		// Token: 0x040003D5 RID: 981
		internal long ServiceCallDurationSum;

		// Token: 0x040003D6 RID: 982
		internal string IISModule;

		// Token: 0x040003D7 RID: 983
		internal long TimeInModule;

		// Token: 0x040003D8 RID: 984
		internal string RequestId;

		// Token: 0x040003D9 RID: 985
		internal DateTime RequestStartTimeUTC;

		// Token: 0x040003DA RID: 986
		internal DateTime CBLogTimeUTC;
	}
}
