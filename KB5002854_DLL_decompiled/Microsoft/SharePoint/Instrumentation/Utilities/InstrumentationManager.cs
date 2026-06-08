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

namespace Microsoft.SharePoint.Instrumentation.Utilities;

internal class InstrumentationManager
{
	private enum SequenceNumberErrorValues
	{
		SequenceNumberAbsent = -101,
		SequenceNumberParsingError = -102
	}

	internal const string EventData = "EventData";

	internal const string EventId = "EventId";

	internal const string EventProperties = "EventProperties";

	internal const string EventSerializer = "EventSerializer";

	internal const string EventTimestampUtc = "EventTimestampUtc";

	internal const string EventType = "EventType";

	internal const string EventVersion = "EventVersion";

	internal const string Operation = "Operation";

	internal const string OrgId = "OrgId";

	internal const string SerializedData = "SerializedData";

	internal const string UserKey = "UserKey";

	internal const string Workload = "Workload";

	internal const string SequenceNumber = "SequenceNumber";

	internal const string ProcessAuditingIdentity = "ProcessAuditingIdentity";

	internal const string ItemActivity = "ItemActivity";

	internal const string ActivityId = "ActivityId";

	internal const string IsCoalesced = "IsCoalesced";

	internal const string SequenceNumberProperty = "Sequence Number";

	internal const string ProcessAuditingIdentityProperty = "Process Auditing Identity";

	internal const string MachineNameProperty = "Machine Name";

	internal const string ContentDbIdProperty = "ContentDbId";

	internal const string FarmLabelProperty = "FarmLabel";

	internal const string WebUrlProperty = "WebUrl";

	internal const string ActivityProperty = "Activity";

	internal const string ActivityIdProperty = "ActivityId";

	internal const string IsCoalescedProperty = "IsActivityCoalesced";

	private static readonly Guid SiphonEventGenerationKillSwitch = new Guid("38087b0b-4ecd-4871-a63a-cb6942ebe2dd");

	private static readonly Guid SiphonTrackingEventKillSwitch = new Guid("F6EF167A-1AA4-41EA-B543-E3FE76858066");

	internal static void LogToStream(Event e)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)4001))
		{
			return;
		}
		try
		{
			string value = e.SerializeEventData();
			string value2 = e.SerializeEventProperties();
			Dictionary<string, object> schema = e.Schema;
			schema.Add("EventData", value);
			schema.Add("EventProperties", value2);
			SPSimpleUsageEventLog.WriteLog(e.Name, schema);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6361755u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in LogToStream({0}) Error message: {1}", e.GetType().ToString(), ex);
		}
	}

	internal static void LogAuditRecordToStream(Microsoft.Office.Audit.Schema.SLAPI.AuditRecord auditData, PiiDictionary additionalProperties)
	{
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Expected O, but got Unknown
		if (auditData == null || SPFarm.CheckFlag((ServerDebugFlags)4001))
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		additionalProperties = additionalProperties ?? new PiiDictionary();
		AuditingEvent auditingEvent = CreateAuditingEvent(auditData);
		if (auditingEvent == null)
		{
			ULS.SendTraceTag(36988693u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "InstrumentationManager.LogAuditRecordToStream - AuditingEvent object null for Operation={0}", auditData.Operation);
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
		string value = recordSerializer.Write(auditData);
		dictionary.Add("SerializedData", value);
		dictionary.Add("EventData", "{\"CID\":\"00000000-0000-0000-0000-000000000000\"}");
		try
		{
			if (int.TryParse(additionalProperties["Sequence Number"], out var result))
			{
				dictionary.Add("SequenceNumber", (long)result);
			}
			else
			{
				dictionary.Add("SequenceNumber", SequenceNumberErrorValues.SequenceNumberParsingError);
			}
		}
		catch (Exception ex)
		{
			dictionary.Add("SequenceNumber", SequenceNumberErrorValues.SequenceNumberAbsent);
			ULS.SendTraceTag(22402122u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to add sequence number information to SLAPI event with error: {0}", ex.ToString());
		}
		try
		{
			dictionary.Add("ProcessAuditingIdentity", additionalProperties["Process Auditing Identity"]);
		}
		catch (Exception ex2)
		{
			dictionary.Add("ProcessAuditingIdentity", "Unknown_PAI");
			ULS.SendTraceTag(22402123u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to add ProcessAuditingIdentity     information to SLAPI event with error: {0}", ex2.ToString());
		}
		dictionary.Add("EventProperties", additionalProperties.SerializeToJson());
		SPSimpleUsageEventLog.WriteLog(auditingEvent.Name, dictionary);
		try
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditLogMetrics))
			{
				return;
			}
			ActivityEvent val;
			if (!SPKillSwitch.IsActivated(SiphonEventGenerationKillSwitch, "12/01/2017", "Siphon event generation"))
			{
				val = ActivityEventHelper.GenerateActivityEvent(auditData, dictionary, additionalProperties);
			}
			else
			{
				val = ActivityEventHelper.GenerateActivityEvent(auditData, null, additionalProperties);
				((ActivityEvent)val).EventId = (Guid)dictionary["EventId"];
				((ActivityEvent)val).EventTimestampUtc = (DateTime)dictionary["EventTimestampUtc"];
				((ActivityEvent)val).EventActivityType = (string)dictionary["EventType"];
				((ActivityEvent)val).EventVersion = (string)dictionary["EventVersion"];
				((ActivityEvent)val).EventProperties = (string)dictionary["EventProperties"];
				((ActivityEvent)val).SequenceNumber = (long)dictionary["SequenceNumber"];
				((ActivityEvent)val).ProcessAuditingIdentity = (string)dictionary["ProcessAuditingIdentity"];
				if (additionalProperties.ContainsKey("Machine Name"))
				{
					((ActivityEvent)val).MachineName = additionalProperties["Machine Name"];
				}
				if (additionalProperties.ContainsKey("ContentDbId"))
				{
					val.ContentDBId = new Guid(additionalProperties["ContentDbId"]);
				}
				if (additionalProperties.ContainsKey("FarmLabel"))
				{
					val.FarmLabel = additionalProperties["FarmLabel"];
				}
			}
			SPLogger.LogEvent(val, SPLogLevel.Information, "LogAuditRecordToStream", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Instrumentation\\Utilities\\InstrumentationManager.cs", 198);
			if (!SPKillSwitch.IsActivated(SiphonTrackingEventKillSwitch, "12/04/2017", "Siphon tracking event"))
			{
				ActivityTrackingEvent val2 = new ActivityTrackingEvent();
				val2.CheckpointType = "SpoEvent";
				val2.MachineName = ((ActivityEvent)val).MachineName;
				val2.ProcessAuditingIdentity = ((ActivityEvent)val).ProcessAuditingIdentity;
				val2.SequenceNumber = ((ActivityEvent)val).SequenceNumber;
				val2.EventTimestampUtc = ((ActivityEvent)val).EventTimestampUtc.ToUniversalTime();
				val2.LatencyInMs = (long)(DateTime.UtcNow - ((ActivityEvent)val).EventTimestampUtc).TotalMilliseconds;
				val2.CorrelationId = val.CorrelationId;
				SPLogger.LogEvent(val2, SPLogLevel.Information, "LogAuditRecordToStream", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Instrumentation\\Utilities\\InstrumentationManager.cs", 213);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(22402370u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Message=Error in logging activity event in LogAuditRecordToStream;UserKey=({0});Operation={1};Exception={2}", auditData.UserKey, auditData.Operation, ex3);
		}
	}

	internal static AuditingEvent CreateAuditingEvent(Microsoft.Office.Audit.Schema.SLAPI.AuditRecord auditData)
	{
		AuditingEvent result = null;
		if (auditData is ComplianceDLPBaseAuditRecord { SensitiveInfoDetectionIsIncluded: not null, SensitiveInfoDetectionIsIncluded: var sensitiveInfoDetectionIsIncluded } && sensitiveInfoDetectionIsIncluded.Value)
		{
			result = new SecuredAuditingEvent();
		}
		else if (!SPAuditLog.nonAuditOperations.Contains(auditData.Operation))
		{
			result = new AuditingEvent();
		}
		return result;
	}
}
