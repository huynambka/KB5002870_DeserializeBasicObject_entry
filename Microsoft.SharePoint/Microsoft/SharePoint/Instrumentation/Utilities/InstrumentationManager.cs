using System;
using System.Collections.Generic;
using Cil.Events.Internal.Activity;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Instrumentation.DataContract;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Instrumentation.Utilities
{
	// Token: 0x02001BBC RID: 7100
	internal class InstrumentationManager
	{
		// Token: 0x060119FE RID: 72190 RVA: 0x006D473C File Offset: 0x006D293C
		internal static void LogToStream(Event e)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableLoggingFlightingEvent))
			{
				return;
			}
			try
			{
				string text = e.SerializeEventData();
				string text2 = e.SerializeEventProperties();
				Dictionary<string, object> schema = e.Schema;
				schema.Add("EventData", text);
				schema.Add("EventProperties", text2);
				SPSimpleUsageEventLog.WriteLog(e.Name, schema);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6361755U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in LogToStream({0}) Error message: {1}", new object[]
				{
					e.GetType().ToString(),
					ex
				});
			}
		}

		// Token: 0x060119FF RID: 72191 RVA: 0x006D47D8 File Offset: 0x006D29D8
		internal static void LogAuditRecordToStream(Microsoft.Office.Audit.Schema.SLAPI.AuditRecord auditData, PiiDictionary additionalProperties)
		{
			if (auditData == null)
			{
				return;
			}
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableLoggingFlightingEvent))
			{
				return;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			additionalProperties = additionalProperties ?? new PiiDictionary();
			AuditingEvent auditingEvent = InstrumentationManager.CreateAuditingEvent(auditData);
			if (auditingEvent == null)
			{
				ULS.SendTraceTag(36988693U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "InstrumentationManager.LogAuditRecordToStream - AuditingEvent object null for Operation={0}", new object[] { auditData.Operation });
				return;
			}
			dictionary.Add("EventId", auditingEvent.Id);
			dictionary.Add("EventTimestampUtc", auditingEvent.TimestampUtc);
			dictionary.Add("EventType", auditingEvent.Type);
			dictionary.Add("EventVersion", auditingEvent.Version);
			dictionary.Add("EventSerializer", (int)auditingEvent.Serializer);
			dictionary.Add("OrgId", auditData.OrganizationId.ToString());
			dictionary.Add("UserKey", auditData.UserKey);
			dictionary.Add("Workload", auditData.RecordType.ToString());
			dictionary.Add("Operation", auditData.Operation);
			RecordSerializer recordSerializer = new RecordSerializer();
			string text = recordSerializer.Write(auditData);
			dictionary.Add("SerializedData", text);
			dictionary.Add("EventData", "{\"CID\":\"00000000-0000-0000-0000-000000000000\"}");
			try
			{
				int num;
				if (int.TryParse(additionalProperties["Sequence Number"], out num))
				{
					dictionary.Add("SequenceNumber", (long)num);
				}
				else
				{
					dictionary.Add("SequenceNumber", InstrumentationManager.SequenceNumberErrorValues.SequenceNumberParsingError);
				}
			}
			catch (Exception ex)
			{
				dictionary.Add("SequenceNumber", InstrumentationManager.SequenceNumberErrorValues.SequenceNumberAbsent);
				ULS.SendTraceTag(22402122U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to add sequence number information to SLAPI event with error: {0}", new object[] { ex.ToString() });
			}
			try
			{
				dictionary.Add("ProcessAuditingIdentity", additionalProperties["Process Auditing Identity"]);
			}
			catch (Exception ex2)
			{
				dictionary.Add("ProcessAuditingIdentity", "Unknown_PAI");
				ULS.SendTraceTag(22402123U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to add ProcessAuditingIdentity     information to SLAPI event with error: {0}", new object[] { ex2.ToString() });
			}
			dictionary.Add("EventProperties", additionalProperties.SerializeToJson(null));
			SPSimpleUsageEventLog.WriteLog(auditingEvent.Name, dictionary);
			try
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditLogMetrics))
				{
					Cil.Events.SharepointOnline.Activity.ActivityEvent activityEvent;
					if (!SPKillSwitch.IsActivated(InstrumentationManager.SiphonEventGenerationKillSwitch, "12/01/2017", "Siphon event generation"))
					{
						activityEvent = ActivityEventHelper.GenerateActivityEvent(auditData, dictionary, additionalProperties);
					}
					else
					{
						activityEvent = ActivityEventHelper.GenerateActivityEvent(auditData, null, additionalProperties);
						activityEvent.EventId = (Guid)dictionary["EventId"];
						activityEvent.EventTimestampUtc = (DateTime)dictionary["EventTimestampUtc"];
						activityEvent.EventActivityType = (string)dictionary["EventType"];
						activityEvent.EventVersion = (string)dictionary["EventVersion"];
						activityEvent.EventProperties = (string)dictionary["EventProperties"];
						activityEvent.SequenceNumber = (long)dictionary["SequenceNumber"];
						activityEvent.ProcessAuditingIdentity = (string)dictionary["ProcessAuditingIdentity"];
						if (additionalProperties.ContainsKey("Machine Name"))
						{
							activityEvent.MachineName = additionalProperties["Machine Name"];
						}
						if (additionalProperties.ContainsKey("ContentDbId"))
						{
							activityEvent.ContentDBId = new Guid(additionalProperties["ContentDbId"]);
						}
						if (additionalProperties.ContainsKey("FarmLabel"))
						{
							activityEvent.FarmLabel = additionalProperties["FarmLabel"];
						}
					}
					SPLogger.LogEvent(activityEvent, SPLogLevel.Information, "LogAuditRecordToStream", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Instrumentation\\Utilities\\InstrumentationManager.cs", 198);
					if (!SPKillSwitch.IsActivated(InstrumentationManager.SiphonTrackingEventKillSwitch, "12/04/2017", "Siphon tracking event"))
					{
						SPLogger.LogEvent(new ActivityTrackingEvent
						{
							CheckpointType = "SpoEvent",
							MachineName = activityEvent.MachineName,
							ProcessAuditingIdentity = activityEvent.ProcessAuditingIdentity,
							SequenceNumber = activityEvent.SequenceNumber,
							EventTimestampUtc = activityEvent.EventTimestampUtc.ToUniversalTime(),
							LatencyInMs = (long)(DateTime.UtcNow - activityEvent.EventTimestampUtc).TotalMilliseconds,
							CorrelationId = activityEvent.CorrelationId
						}, SPLogLevel.Information, "LogAuditRecordToStream", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Instrumentation\\Utilities\\InstrumentationManager.cs", 213);
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(22402370U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Message=Error in logging activity event in LogAuditRecordToStream;UserKey=({0});Operation={1};Exception={2}", new object[] { auditData.UserKey, auditData.Operation, ex3 });
			}
		}

		// Token: 0x06011A00 RID: 72192 RVA: 0x006D4CB4 File Offset: 0x006D2EB4
		internal static AuditingEvent CreateAuditingEvent(Microsoft.Office.Audit.Schema.SLAPI.AuditRecord auditData)
		{
			AuditingEvent auditingEvent = null;
			ComplianceDLPBaseAuditRecord complianceDLPBaseAuditRecord = auditData as ComplianceDLPBaseAuditRecord;
			if (complianceDLPBaseAuditRecord != null && complianceDLPBaseAuditRecord.SensitiveInfoDetectionIsIncluded != null && complianceDLPBaseAuditRecord.SensitiveInfoDetectionIsIncluded.Value)
			{
				auditingEvent = new SecuredAuditingEvent();
			}
			else if (!SPAuditLog.nonAuditOperations.Contains(auditData.Operation))
			{
				auditingEvent = new AuditingEvent();
			}
			return auditingEvent;
		}

		// Token: 0x0400B939 RID: 47417
		internal const string EventData = "EventData";

		// Token: 0x0400B93A RID: 47418
		internal const string EventId = "EventId";

		// Token: 0x0400B93B RID: 47419
		internal const string EventProperties = "EventProperties";

		// Token: 0x0400B93C RID: 47420
		internal const string EventSerializer = "EventSerializer";

		// Token: 0x0400B93D RID: 47421
		internal const string EventTimestampUtc = "EventTimestampUtc";

		// Token: 0x0400B93E RID: 47422
		internal const string EventType = "EventType";

		// Token: 0x0400B93F RID: 47423
		internal const string EventVersion = "EventVersion";

		// Token: 0x0400B940 RID: 47424
		internal const string Operation = "Operation";

		// Token: 0x0400B941 RID: 47425
		internal const string OrgId = "OrgId";

		// Token: 0x0400B942 RID: 47426
		internal const string SerializedData = "SerializedData";

		// Token: 0x0400B943 RID: 47427
		internal const string UserKey = "UserKey";

		// Token: 0x0400B944 RID: 47428
		internal const string Workload = "Workload";

		// Token: 0x0400B945 RID: 47429
		internal const string SequenceNumber = "SequenceNumber";

		// Token: 0x0400B946 RID: 47430
		internal const string ProcessAuditingIdentity = "ProcessAuditingIdentity";

		// Token: 0x0400B947 RID: 47431
		internal const string ItemActivity = "ItemActivity";

		// Token: 0x0400B948 RID: 47432
		internal const string ActivityId = "ActivityId";

		// Token: 0x0400B949 RID: 47433
		internal const string IsCoalesced = "IsCoalesced";

		// Token: 0x0400B94A RID: 47434
		internal const string SequenceNumberProperty = "Sequence Number";

		// Token: 0x0400B94B RID: 47435
		internal const string ProcessAuditingIdentityProperty = "Process Auditing Identity";

		// Token: 0x0400B94C RID: 47436
		internal const string MachineNameProperty = "Machine Name";

		// Token: 0x0400B94D RID: 47437
		internal const string ContentDbIdProperty = "ContentDbId";

		// Token: 0x0400B94E RID: 47438
		internal const string FarmLabelProperty = "FarmLabel";

		// Token: 0x0400B94F RID: 47439
		internal const string WebUrlProperty = "WebUrl";

		// Token: 0x0400B950 RID: 47440
		internal const string ActivityProperty = "Activity";

		// Token: 0x0400B951 RID: 47441
		internal const string ActivityIdProperty = "ActivityId";

		// Token: 0x0400B952 RID: 47442
		internal const string IsCoalescedProperty = "IsActivityCoalesced";

		// Token: 0x0400B953 RID: 47443
		private static readonly Guid SiphonEventGenerationKillSwitch = new Guid("38087b0b-4ecd-4871-a63a-cb6942ebe2dd");

		// Token: 0x0400B954 RID: 47444
		private static readonly Guid SiphonTrackingEventKillSwitch = new Guid("F6EF167A-1AA4-41EA-B543-E3FE76858066");

		// Token: 0x02001BBD RID: 7101
		private enum SequenceNumberErrorValues
		{
			// Token: 0x0400B956 RID: 47446
			SequenceNumberAbsent = -101,
			// Token: 0x0400B957 RID: 47447
			SequenceNumberParsingError = -102
		}
	}
}
