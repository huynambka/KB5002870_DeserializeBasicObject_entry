using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000082 RID: 130
	internal class SPUnifiedAuditEntry : SPSimpleUsageEvent
	{
		// Token: 0x0600043F RID: 1087 RVA: 0x0007C760 File Offset: 0x0007A960
		public SPUnifiedAuditEntry(string pOrgId, string pWorkload, string pOperation, string pUserKey, string pSerializedData, Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pEventData, string pEventProperties, long pSequenceNumber, string pProcessAuditingIdentity)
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
			this.SequenceNumber = pSequenceNumber;
			this.ProcessAuditingIdentity = pProcessAuditingIdentity;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0007C7E0 File Offset: 0x0007A9E0
		internal SPUnifiedAuditEntry()
		{
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x0007C7E8 File Offset: 0x0007A9E8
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
					{ "EventProperties", this.EventProperties },
					{ "SequenceNumber", this.SequenceNumber },
					{ "ProcessAuditingIdentity", this.ProcessAuditingIdentity }
				};
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0007C8FE File Offset: 0x0007AAFE
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPUnifiedAuditEntry", this.PropertyDictionary);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0007C910 File Offset: 0x0007AB10
		public static void WriteLog(string pOrgId, string pWorkload, string pOperation, string pUserKey, string pSerializedData, Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pEventData, string pEventProperties, long pSequenceNumber, string pProcessAuditingIdentity)
		{
			SPSimpleUsageEventLog.WriteLog("SPUnifiedAuditEntry", new Dictionary<string, object>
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
				{ "EventProperties", pEventProperties },
				{ "SequenceNumber", pSequenceNumber },
				{ "ProcessAuditingIdentity", pProcessAuditingIdentity }
			});
		}

		// Token: 0x04000328 RID: 808
		internal string OrgId;

		// Token: 0x04000329 RID: 809
		internal string Workload;

		// Token: 0x0400032A RID: 810
		internal string Operation;

		// Token: 0x0400032B RID: 811
		internal string UserKey;

		// Token: 0x0400032C RID: 812
		internal string SerializedData;

		// Token: 0x0400032D RID: 813
		internal Guid EventId;

		// Token: 0x0400032E RID: 814
		internal DateTime EventTimestampUtc;

		// Token: 0x0400032F RID: 815
		internal string EventType;

		// Token: 0x04000330 RID: 816
		internal string EventVersion;

		// Token: 0x04000331 RID: 817
		internal int EventSerializer;

		// Token: 0x04000332 RID: 818
		internal string EventData;

		// Token: 0x04000333 RID: 819
		internal string EventProperties;

		// Token: 0x04000334 RID: 820
		internal long SequenceNumber;

		// Token: 0x04000335 RID: 821
		internal string ProcessAuditingIdentity;
	}
}
