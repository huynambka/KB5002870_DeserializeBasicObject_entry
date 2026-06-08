using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000084 RID: 132
	internal class SPUnifiedAuditEntryNonAudit : SPSimpleUsageEvent
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x0007CC38 File Offset: 0x0007AE38
		public SPUnifiedAuditEntryNonAudit(string pOrgId, string pWorkload, string pOperation, string pUserKey, string pSerializedData, Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pEventData, string pEventProperties)
		{
			this.OrgId = pOrgId;
			this.Workload = pWorkload;
			this.Operation = pOperation;
			this.UserKey = pUserKey;
			this.SerializedData = pSerializedData;
			this.EventId = pEventId;
			this.EventTimestampUtc = pEventTimestampUtc;
			this.EventType = pEventType;
			this.EventVersion = pEventVersion;
			this.EventSerializer = pEventSerializer;
			this.EventData = pEventData;
			this.EventProperties = pEventProperties;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0007CCA8 File Offset: 0x0007AEA8
		internal SPUnifiedAuditEntryNonAudit()
		{
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0007CCB0 File Offset: 0x0007AEB0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "OrgId", this.OrgId },
					{ "Workload", this.Workload },
					{ "Operation", this.Operation },
					{ "UserKey", this.UserKey },
					{ "SerializedData", this.SerializedData },
					{ "EventId", this.EventId },
					{ "EventTimestampUtc", this.EventTimestampUtc },
					{ "EventType", this.EventType },
					{ "EventVersion", this.EventVersion },
					{ "EventSerializer", this.EventSerializer },
					{ "EventData", this.EventData },
					{ "EventProperties", this.EventProperties }
				};
			}
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0007CD9F File Offset: 0x0007AF9F
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPUnifiedAuditEntryNonAudit", this.PropertyDictionary);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0007CDB4 File Offset: 0x0007AFB4
		public static void WriteLog(string pOrgId, string pWorkload, string pOperation, string pUserKey, string pSerializedData, Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pEventData, string pEventProperties)
		{
			SPSimpleUsageEventLog.WriteLog("SPUnifiedAuditEntryNonAudit", new Dictionary<string, object>
			{
				{ "OrgId", pOrgId },
				{ "Workload", pWorkload },
				{ "Operation", pOperation },
				{ "UserKey", pUserKey },
				{ "SerializedData", pSerializedData },
				{ "EventId", pEventId },
				{ "EventTimestampUtc", pEventTimestampUtc },
				{ "EventType", pEventType },
				{ "EventVersion", pEventVersion },
				{ "EventSerializer", pEventSerializer },
				{ "EventData", pEventData },
				{ "EventProperties", pEventProperties }
			});
		}

		// Token: 0x04000342 RID: 834
		internal string OrgId;

		// Token: 0x04000343 RID: 835
		internal string Workload;

		// Token: 0x04000344 RID: 836
		internal string Operation;

		// Token: 0x04000345 RID: 837
		internal string UserKey;

		// Token: 0x04000346 RID: 838
		internal string SerializedData;

		// Token: 0x04000347 RID: 839
		internal Guid EventId;

		// Token: 0x04000348 RID: 840
		internal DateTime EventTimestampUtc;

		// Token: 0x04000349 RID: 841
		internal string EventType;

		// Token: 0x0400034A RID: 842
		internal string EventVersion;

		// Token: 0x0400034B RID: 843
		internal int EventSerializer;

		// Token: 0x0400034C RID: 844
		internal string EventData;

		// Token: 0x0400034D RID: 845
		internal string EventProperties;
	}
}
