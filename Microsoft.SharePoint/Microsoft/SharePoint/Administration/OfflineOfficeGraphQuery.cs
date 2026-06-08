using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000086 RID: 134
	internal class OfflineOfficeGraphQuery : SPSimpleUsageEvent
	{
		// Token: 0x06000453 RID: 1107 RVA: 0x0007CFCC File Offset: 0x0007B1CC
		public OfflineOfficeGraphQuery(long pUserId, DateTime pQueryTime, string pQueryId, Guid pTenantId, string pQueryString, string pClientType, string pSourcePageName, string pImpressionElement, DateTime pAggregationTime, Guid pModelId)
		{
			this.UserId = pUserId;
			this.QueryTime = pQueryTime;
			this.QueryId = pQueryId;
			this.TenantId = pTenantId;
			this.QueryString = pQueryString;
			this.ClientType = pClientType;
			this.SourcePageName = pSourcePageName;
			this.ImpressionElement = pImpressionElement;
			this.AggregationTime = pAggregationTime;
			this.ModelId = pModelId;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0007D02C File Offset: 0x0007B22C
		internal OfflineOfficeGraphQuery()
		{
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0007D034 File Offset: 0x0007B234
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "UserId", this.UserId },
					{ "QueryTime", this.QueryTime },
					{ "QueryId", this.QueryId },
					{ "TenantId", this.TenantId },
					{ "QueryString", this.QueryString },
					{ "ClientType", this.ClientType },
					{ "SourcePageName", this.SourcePageName },
					{ "ImpressionElement", this.ImpressionElement },
					{ "AggregationTime", this.AggregationTime },
					{ "ModelId", this.ModelId }
				};
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0007D10B File Offset: 0x0007B30B
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("OfflineOfficeGraphQuery", this.PropertyDictionary);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0007D120 File Offset: 0x0007B320
		public static void WriteLog(long pUserId, DateTime pQueryTime, string pQueryId, Guid pTenantId, string pQueryString, string pClientType, string pSourcePageName, string pImpressionElement, DateTime pAggregationTime, Guid pModelId)
		{
			SPSimpleUsageEventLog.WriteLog("OfflineOfficeGraphQuery", new Dictionary<string, object>
			{
				{ "UserId", pUserId },
				{ "QueryTime", pQueryTime },
				{ "QueryId", pQueryId },
				{ "TenantId", pTenantId },
				{ "QueryString", pQueryString },
				{ "ClientType", pClientType },
				{ "SourcePageName", pSourcePageName },
				{ "ImpressionElement", pImpressionElement },
				{ "AggregationTime", pAggregationTime },
				{ "ModelId", pModelId }
			});
		}

		// Token: 0x04000354 RID: 852
		internal long UserId;

		// Token: 0x04000355 RID: 853
		internal DateTime QueryTime;

		// Token: 0x04000356 RID: 854
		internal string QueryId;

		// Token: 0x04000357 RID: 855
		internal Guid TenantId;

		// Token: 0x04000358 RID: 856
		internal string QueryString;

		// Token: 0x04000359 RID: 857
		internal string ClientType;

		// Token: 0x0400035A RID: 858
		internal string SourcePageName;

		// Token: 0x0400035B RID: 859
		internal string ImpressionElement;

		// Token: 0x0400035C RID: 860
		internal DateTime AggregationTime;

		// Token: 0x0400035D RID: 861
		internal Guid ModelId;
	}
}
