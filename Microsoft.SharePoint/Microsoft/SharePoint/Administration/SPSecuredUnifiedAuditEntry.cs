using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000083 RID: 131
	internal class SPSecuredUnifiedAuditEntry : SPSimpleUsageEvent
	{
		// Token: 0x06000444 RID: 1092 RVA: 0x0007C9F4 File Offset: 0x0007ABF4
		public SPSecuredUnifiedAuditEntry(string pOrgId, string pWorkload, string pOperation, string pUserKey, string pSerializedData, Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pEventData, string pEventProperties)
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

		// Token: 0x06000445 RID: 1093 RVA: 0x0007CA64 File Offset: 0x0007AC64
		internal SPSecuredUnifiedAuditEntry()
		{
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0007CA6C File Offset: 0x0007AC6C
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

		// Token: 0x06000447 RID: 1095 RVA: 0x0007CB5B File Offset: 0x0007AD5B
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPSecuredUnifiedAuditEntry", this.PropertyDictionary);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0007CB70 File Offset: 0x0007AD70
		public static void WriteLog(string pOrgId, string pWorkload, string pOperation, string pUserKey, string pSerializedData, Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pEventData, string pEventProperties)
		{
			SPSimpleUsageEventLog.WriteLog("SPSecuredUnifiedAuditEntry", new Dictionary<string, object>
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

		// Token: 0x04000336 RID: 822
		internal string OrgId;

		// Token: 0x04000337 RID: 823
		internal string Workload;

		// Token: 0x04000338 RID: 824
		internal string Operation;

		// Token: 0x04000339 RID: 825
		internal string UserKey;

		// Token: 0x0400033A RID: 826
		internal string SerializedData;

		// Token: 0x0400033B RID: 827
		internal Guid EventId;

		// Token: 0x0400033C RID: 828
		internal DateTime EventTimestampUtc;

		// Token: 0x0400033D RID: 829
		internal string EventType;

		// Token: 0x0400033E RID: 830
		internal string EventVersion;

		// Token: 0x0400033F RID: 831
		internal int EventSerializer;

		// Token: 0x04000340 RID: 832
		internal string EventData;

		// Token: 0x04000341 RID: 833
		internal string EventProperties;
	}
}
