using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000040 RID: 64
	internal class QueryBoxInstrumentation : SPSimpleUsageEvent
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x000754B8 File Offset: 0x000736B8
		public QueryBoxInstrumentation(string pClientType, string pEncodedData, Guid pQueryId, string pJsonData, int pServerElapsedMillis, Guid pSessionId, double pSessionTime, string pTypeName)
		{
			this.ClientType = pClientType;
			this.EncodedData = pEncodedData;
			this.QueryId = pQueryId;
			this.JsonData = pJsonData;
			this.ServerElapsedMillis = pServerElapsedMillis;
			this.SessionId = pSessionId;
			this.SessionTime = pSessionTime;
			this.TypeName = pTypeName;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00075508 File Offset: 0x00073708
		internal QueryBoxInstrumentation()
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00075510 File Offset: 0x00073710
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ClientType", this.ClientType },
					{ "EncodedData", this.EncodedData },
					{ "QueryId", this.QueryId },
					{ "JsonData", this.JsonData },
					{ "ServerElapsedMillis", this.ServerElapsedMillis },
					{ "SessionId", this.SessionId },
					{ "SessionTime", this.SessionTime },
					{ "TypeName", this.TypeName }
				};
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000755C0 File Offset: 0x000737C0
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("QueryBoxInstrumentation", this.PropertyDictionary);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000755D4 File Offset: 0x000737D4
		public static void WriteLog(string pClientType, string pEncodedData, Guid pQueryId, string pJsonData, int pServerElapsedMillis, Guid pSessionId, double pSessionTime, string pTypeName)
		{
			SPSimpleUsageEventLog.WriteLog("QueryBoxInstrumentation", new Dictionary<string, object>
			{
				{ "ClientType", pClientType },
				{ "EncodedData", pEncodedData },
				{ "QueryId", pQueryId },
				{ "JsonData", pJsonData },
				{ "ServerElapsedMillis", pServerElapsedMillis },
				{ "SessionId", pSessionId },
				{ "SessionTime", pSessionTime },
				{ "TypeName", pTypeName }
			});
		}

		// Token: 0x04000108 RID: 264
		internal string ClientType;

		// Token: 0x04000109 RID: 265
		internal string EncodedData;

		// Token: 0x0400010A RID: 266
		internal Guid QueryId;

		// Token: 0x0400010B RID: 267
		internal string JsonData;

		// Token: 0x0400010C RID: 268
		internal int ServerElapsedMillis;

		// Token: 0x0400010D RID: 269
		internal Guid SessionId;

		// Token: 0x0400010E RID: 270
		internal double SessionTime;

		// Token: 0x0400010F RID: 271
		internal string TypeName;
	}
}
