using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.Office.Web.Common.Telemetry;

public class HealthRecorder
{
	public static void Record(QosSession session)
	{
		if (session.DataSource == "Browser")
		{
			if (!string.IsNullOrEmpty(session.WacSessionId))
			{
				Log.CorrelationAdd("UserSessionId", session.WacSessionId);
			}
			else
			{
				Log.TraceTag(36708481u, (LogCategory)913, Log.Level.Warning, "Session does not contain a WacSessionId");
			}
		}
		Log.TraceTag(36708450u, (LogCategory)913, Log.Level.Info, $"{session.FullObjectJson}");
		if (!string.IsNullOrEmpty(session.RecordId) && Config.GetValue("QoSEventSourceEnabled", defaultValue: true))
		{
			if (!string.IsNullOrEmpty(session.DataSource))
			{
				RecordToTelemetryPipeline(session);
			}
			else
			{
				Log.TraceTag(36708480u, (LogCategory)913, Log.Level.Warning, "Session does not contain a datasource");
			}
		}
	}

	private unsafe static void RecordToTelemetryPipeline(QosSession session)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		HashSet<QosPillarName> pillars = QosSessionProcessor.GetPillars(session);
		if (pillars == null || pillars.Count == 0)
		{
			if (session.DataSource == "Browser")
			{
				Log.TraceTag(36708451u, (LogCategory)913, Log.Level.Warning, DataMiningLoggingUtils.GetJsonFormattedWarningOrErrorInfoForLogging("Record", $"Record doesn't have any pillars associated so no MDM data will be written: {session.RecordId}"));
			}
			return;
		}
		string allowEarlyFeatures = session.AllowEarlyFeatures;
		string application = session.Application;
		string applicationLcid = session.ApplicationLcid;
		string applicationMode = session.ApplicationMode;
		string applicationModeExtended = session.ApplicationModeExtended;
		string arrVersion = session.ArrVersion;
		string browser = session.Browser;
		string browserLcid = session.BrowserLcid;
		string browserMajorVersion = session.BrowserMajorVersion;
		string browserMinorVersion = session.BrowserMinorVersion;
		string clientVersion = session.ClientVersion;
		string deviceName = session.DeviceName;
		string documentSessionId = session.DocumentSessionId;
		string dssVersion = session.DssVersion;
		string failureContext = session.FailureContext;
		string fileExtension = session.FileExtension;
		string host = session.Host;
		string hostDatacenterHint = session.HostDatacenterHint;
		string isAnonymousUser = session.IsAnonymousUser;
		string isBasicEditingSession = session.IsBasicEditingSession;
		string isBusinessUser = session.IsBusinessUser;
		string isEduUser = session.IsEduUser;
		string os = session.Os;
		string osMajorVersion = session.OsMajorVersion;
		string osMinorVersion = session.OsMinorVersion;
		string recordId = session.RecordId;
		string ring = session.Ring;
		string wacDatacenter = session.WacDatacenter;
		string wacSessionId = session.WacSessionId;
		string wfeVersion = session.WfeVersion;
		string pillarsJson = JsonConvert.SerializeObject((object)pillars, (JsonConverter[])(object)new JsonConverter[1] { (JsonConverter)new StringEnumConverter() });
		List<QosErrorWithCount> errorMetadata = QosSessionProcessor.GetErrorMetadata(session.Errors);
		string errorsJson = JsonConvert.SerializeObject((object)errorMetadata, (JsonConverter[])(object)new JsonConverter[1] { (JsonConverter)new StringEnumConverter() });
		string durationMs = session.SessionDurationMs.ToString("D");
		QoSEventSource.Instance.WriteQoSSessionInfo(allowEarlyFeatures, application, applicationLcid, applicationMode, applicationModeExtended, arrVersion, browser, browserLcid, browserMajorVersion, browserMinorVersion, clientVersion, deviceName, documentSessionId, errorsJson, fileExtension, session.FlightsJson, host, hostDatacenterHint, isAnonymousUser, isBasicEditingSession, isBusinessUser, isEduUser, os, osMajorVersion, osMinorVersion, pillarsJson, ring, session.Time.ToString("o"), wacDatacenter, wacSessionId, wfeVersion, dssVersion, recordId, failureContext, session.DataJson, session.CustomDimensionsJson, durationMs);
		Dictionary<QosPillarName, QosPillarState> pillarState = QosSessionProcessor.GetPillarState(pillars, errorMetadata);
		foreach (QosPillarName item in pillars)
		{
			QoSEventSource.Instance.WriteQoSSessionCount(application, applicationMode, applicationModeExtended, arrVersion, browser, browserMajorVersion, clientVersion, host, ((object)(*(QosPillarName*)(&item))/*cast due to .constrained prefix*/).ToString(), ring, wacDatacenter, wfeVersion, dssVersion);
			if (pillarState[item].InternalToWAC)
			{
				QoSEventSource.Instance.WriteQoSSessionFailure(application, applicationMode, applicationModeExtended, arrVersion, browser, browserMajorVersion, clientVersion, host, ((object)(*(QosPillarName*)(&item))/*cast due to .constrained prefix*/).ToString(), ring, wacDatacenter, wfeVersion, "TRUE", dssVersion);
			}
			if (pillarState[item].ExternalToWAC)
			{
				QoSEventSource.Instance.WriteQoSSessionFailure(application, applicationMode, applicationModeExtended, arrVersion, browser, browserMajorVersion, clientVersion, host, ((object)(*(QosPillarName*)(&item))/*cast due to .constrained prefix*/).ToString(), ring, wacDatacenter, wfeVersion, "FALSE", dssVersion);
			}
		}
		foreach (KeyValuePair<QosPillarName, QosPillarState> item2 in pillarState)
		{
			foreach (QosError error in item2.Value.Errors)
			{
				QoSEventSource.Instance.WriteQoSEventIndividualFailure(application, applicationMode, applicationModeExtended, arrVersion, browser, browserMajorVersion, clientVersion, host, ((object)item2.Key/*cast due to .constrained prefix*/).ToString(), ring, wacDatacenter, wfeVersion, error.ErrorId, error.ErrorName, ((object)error.Impact/*cast due to .constrained prefix*/).ToString(), error.CauseIsInternalToWac.ToString(), error.IncludedInOverallFailureRateForAlerting.ToString(), dssVersion);
			}
		}
	}
}
