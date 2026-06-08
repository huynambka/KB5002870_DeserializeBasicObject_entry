using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.SFEvents;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class DictionaryDeploymentEventAggregator : TraceAggregator<MicrosoftOfficeServerSearchTraceEventParser, DictionaryMonitoringDataBuffer>
{
	internal enum DeploymentStatus : short
	{
		TimerJobFailed = -2,
		Failed,
		InProgress,
		Succeeded,
		ProvisioningSucceeded
	}

	private const int MaxBufferSize = 2000;

	private const string dictionaryManagementMonitoringTableName = "Search_DictionaryManagementMonitoring";

	internal const string ApplicationIdColumnName = "ApplicationId";

	internal const string CorrelationIdColumnName = "CorrelationId";

	internal const string NodeNameColumnName = "NodeName";

	internal const string StatusColumnName = "Status";

	internal const string EventIdColumnName = "EventId";

	internal const string FlowNameColumnName = "FlowName";

	internal const string DictionaryNameColumnName = "DictionaryName";

	internal const string VersionColumnName = "Version";

	internal const string EntriesColumnName = "Entries";

	internal const string SizeColumnName = "Size";

	internal const string CompilationDurationColumnName = "CompilationDuration";

	internal const string OverallDurationColumnName = "OverallDuration";

	internal const string TermsReadColumnName = "TermsRead";

	internal const string TenantsReadColumnName = "TenantsRead";

	internal const string TenantsColumnName = "Tenants";

	internal const string MessageColumnName = "Message";

	private Dictionary<Guid, DictionaryMonitoringDataBuffer> aggregationBuffers = new Dictionary<Guid, DictionaryMonitoringDataBuffer>();

	private ConcurrentDictionary<string, DateTime> lastDeploymentStarted = new ConcurrentDictionary<string, DateTime>();

	private object bufferLock = new object();

	private List<SPColumnDefinition> dictionaryManagementMonitoringColumnCache = new List<SPColumnDefinition>();

	internal static string DictionaryManagementMonitoringTableName => "Search_DictionaryManagementMonitoring";

	private IList<SPColumnDefinition> dictionaryManagementMonitoringColumns
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			if (dictionaryManagementMonitoringColumnCache.Count == 0)
			{
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("ApplicationId", SqlDbType.UniqueIdentifier));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("NodeName", SqlDbType.NVarChar, 128));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("Status", SqlDbType.SmallInt));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("EventId", SqlDbType.Int));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("FlowName", SqlDbType.NVarChar, 128));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("DictionaryName", SqlDbType.NVarChar, 256));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("Version", SqlDbType.NVarChar, 128));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("Entries", SqlDbType.BigInt));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("Size", SqlDbType.BigInt));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("CompilationDuration", SqlDbType.BigInt));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("OverallDuration", SqlDbType.BigInt));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("TermsRead", SqlDbType.BigInt));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("TenantsRead", SqlDbType.BigInt));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("Tenants", SqlDbType.BigInt));
				dictionaryManagementMonitoringColumnCache.Add(new SPColumnDefinition("Message", SqlDbType.NVarChar, 1000));
			}
			return dictionaryManagementMonitoringColumnCache;
		}
	}

	public override void ProvisionSchema(ILoggingProvider persist)
	{
		persist.CreateTable("Search_DictionaryManagementMonitoring", dictionaryManagementMonitoringColumns);
		ULS.SendTraceTag(2101710u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Provisioned the UsageDB table: {0}", new object[1] { "Search_DictionaryManagementMonitoring" }));
	}

	public override void Flush(ILoggingProvider persist)
	{
		ULS.SendTraceTag(2101711u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Entering Flush()"));
		foreach (KeyValuePair<Guid, DictionaryMonitoringDataBuffer> aggregationBuffer in aggregationBuffers)
		{
			long num = -1L;
			if (aggregationBuffer.Value.DeploymentEndTime != DateTime.MinValue && lastDeploymentStarted.TryGetValue(aggregationBuffer.Value.DictionaryName, out var value))
			{
				num = (long)aggregationBuffer.Value.DeploymentEndTime.Subtract(value).TotalMilliseconds;
			}
			persist.WriteDataRowToServer("Search_DictionaryManagementMonitoring", dictionaryManagementMonitoringColumns, aggregationBuffer.Value.EventTime.ToUniversalTime(), Environment.MachineName, new object[16]
			{
				aggregationBuffer.Value.ApplicationId,
				aggregationBuffer.Value.CorrelationId,
				aggregationBuffer.Value.NodeName,
				aggregationBuffer.Value.Status,
				aggregationBuffer.Value.EventId,
				aggregationBuffer.Value.FlowName,
				aggregationBuffer.Value.DictionaryName,
				aggregationBuffer.Value.Version,
				aggregationBuffer.Value.Entries,
				aggregationBuffer.Value.Size,
				aggregationBuffer.Value.CompilationDuration,
				num,
				aggregationBuffer.Value.TermsRead,
				aggregationBuffer.Value.TenantsRead,
				aggregationBuffer.Value.TenantsInDictionary,
				aggregationBuffer.Value.Message
			});
			ULS.SendTraceTag(2101712u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Flush() in DictionaryDeploymentEventAggregator: Persisted aggregated buffer {0}", new object[1] { aggregationBuffer.Value }));
		}
		lock (bufferLock)
		{
			aggregationBuffers.Clear();
		}
	}

	protected override void AttachParserEventHandlers(MicrosoftOfficeServerSearchTraceEventParser parser)
	{
		parser.LinguisticsDictionaryDeploymentStartedMonitoring += OnDictionaryDeploymentStarted;
		parser.LinguisticsSpellingDictionaryUpdateTermsProvisionedMonitoring += OnSpellingDictionaryUpdateTermsProvisioned;
		parser.LinguisticsDictionaryCompilationCompletedMonitoring += OnDictionaryCompilationCompleted;
		parser.LinguisticsDictionaryProvisioningStartedMonitoring += OnDictionaryProvisioningStarted;
		parser.LinguisticsDictionaryDeploymentProvisioningCompletedMonitoring += OnDictionaryProvisioningCompleted;
		parser.LinguisticsDictionaryDeploymentCompletedMonitoring += OnDictionaryDeploymentCompleted;
		parser.LinguisticsDictionaryDeploymentFailedMonitoring += OnDictionaryDeploymentFailed;
		parser.LinguisticsDictionaryDeploymentTimerJobFailedMonitoring += OnDictionaryDeploymentTimerJobFailed;
		parser.LinguisticsSpellingDictionaryUpdateTimerJobFailedMonitoring += OnSpellingDictionaryUpdateTimerJobFailed;
		parser.LinguisticsTermFrequencyReaderResultSummaryMonitoring += OnTermFrequencyReaderResultSummary;
		parser.LinguisticsTermStoreLookupCompletedMonitoring += OnTermStoreLookupCompleted;
	}

	private void OnDictionaryDeploymentStarted(LinguisticsDictionaryDeploymentStartedMonitoringTraceEvent e)
	{
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.ApplicationId = e.SSA;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
		if (!Guid.TryParse(e.CorrelationId, out dictionaryMonitoringDataBuffer.CorrelationId))
		{
			ULS.SendTraceTag(2101713u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
			return;
		}
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.FlowName = e.FlowName;
		dictionaryMonitoringDataBuffer.DictionaryName = e.DictionaryName;
		dictionaryMonitoringDataBuffer.Status = DeploymentStatus.InProgress;
		dictionaryMonitoringDataBuffer.DeploymentStartTime = ((TraceEvent)e).TimeCreated;
		lastDeploymentStarted[e.DictionaryName] = ((TraceEvent)e).TimeCreated;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2101714u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnTermFrequencyReaderResultSummary(LinguisticsTermFrequencyReaderResultSummaryMonitoringTraceEvent e)
	{
		if (!Guid.TryParse(e.CorrelationId, out var result))
		{
			ULS.SendTraceTag(2127701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
			return;
		}
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.CorrelationId = result;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).eventId;
		dictionaryMonitoringDataBuffer.TermsRead = e.TermsRead;
		dictionaryMonitoringDataBuffer.TenantsRead = e.TenantsRead;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2127703u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnTermStoreLookupCompleted(LinguisticsTermStoreLookupCompletedMonitoringTraceEvent e)
	{
		if (!Guid.TryParse(e.CorrelationId, out var result))
		{
			ULS.SendTraceTag(2127704u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
			return;
		}
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.CorrelationId = result;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.DictionaryName = e.DictionaryName;
		dictionaryMonitoringDataBuffer.ApplicationId = e.SSA;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).eventId;
		dictionaryMonitoringDataBuffer.TermsRead = e.TermsRead;
		dictionaryMonitoringDataBuffer.TenantsRead = e.TenantsRead;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2127706u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnSpellingDictionaryUpdateTermsProvisioned(LinguisticsSpellingDictionaryUpdateTermsProvisionedMonitoringTraceEvent e)
	{
		if (!Guid.TryParse(e.CorrelationId, out var result))
		{
			ULS.SendTraceTag(2101715u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
			return;
		}
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.CorrelationId = result;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
		dictionaryMonitoringDataBuffer.TenantsInDictionary = e.Tenants;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2101717u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnDictionaryCompilationCompleted(LinguisticsDictionaryCompilationCompletedMonitoringTraceEvent e)
	{
		if (!Guid.TryParse(e.CorrelationId, out var result))
		{
			ULS.SendTraceTag(2101718u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
			return;
		}
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.CorrelationId = result;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.CompilationDuration = e.Duration;
		dictionaryMonitoringDataBuffer.Entries = e.Entries;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2101720u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnDictionaryProvisioningStarted(LinguisticsDictionaryProvisioningStartedMonitoringTraceEvent e)
	{
		if (!Guid.TryParse(e.CorrelationId, out var result))
		{
			ULS.SendTraceTag(2101721u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
			return;
		}
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.CorrelationId = result;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.DictionaryName = e.DictionaryName;
		dictionaryMonitoringDataBuffer.Version = e.DictionaryVersion;
		dictionaryMonitoringDataBuffer.Size = e.DictionarySize;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2101723u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnDictionaryDeploymentCompleted(LinguisticsDictionaryDeploymentCompletedMonitoringTraceEvent e)
	{
		if (!Guid.TryParse(e.CorrelationId, out var result))
		{
			ULS.SendTraceTag(2101724u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
			return;
		}
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.CorrelationId = result;
		dictionaryMonitoringDataBuffer.ApplicationId = e.SSA;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.FlowName = e.FlowName;
		dictionaryMonitoringDataBuffer.DictionaryName = e.DictionaryName;
		dictionaryMonitoringDataBuffer.Status = DeploymentStatus.Succeeded;
		dictionaryMonitoringDataBuffer.DeploymentEndTime = ((TraceEvent)e).TimeCreated;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2101726u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnDictionaryProvisioningCompleted(LinguisticsDictionaryDeploymentProvisioningCompletedMonitoringTraceEvent e)
	{
		if (!Guid.TryParse(e.CorrelationId, out var result))
		{
			ULS.SendTraceTag(2101727u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
		}
		else if (!(result == Guid.Empty))
		{
			DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
			dictionaryMonitoringDataBuffer.CorrelationId = result;
			dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
			dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
			dictionaryMonitoringDataBuffer.DictionaryName = e.DictionaryName;
			dictionaryMonitoringDataBuffer.Version = e.DictionaryVersion;
			dictionaryMonitoringDataBuffer.Status = DeploymentStatus.ProvisioningSucceeded;
			aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
			ULS.SendTraceTag(2101728u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
		}
	}

	private void OnDictionaryDeploymentFailed(LinguisticsDictionaryDeploymentFailedMonitoringTraceEvent e)
	{
		if (!Guid.TryParse(e.CorrelationId, out var result))
		{
			ULS.SendTraceTag(2101729u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "LHS- Invalid correlation Id in the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
			{
				((TraceEvent)e).EventName,
				e.CorrelationId,
				e.NodeName
			}));
			return;
		}
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.ApplicationId = e.SSA;
		dictionaryMonitoringDataBuffer.CorrelationId = result;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.DictionaryName = e.DictionaryName;
		dictionaryMonitoringDataBuffer.Status = DeploymentStatus.Failed;
		dictionaryMonitoringDataBuffer.Message = e.Failure;
		dictionaryMonitoringDataBuffer.DeploymentEndTime = ((TraceEvent)e).TimeCreated;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2101731u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnDictionaryDeploymentTimerJobFailed(LinguisticsDictionaryDeploymentTimerJobFailedMonitoringTraceEvent e)
	{
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.ApplicationId = e.SSA;
		dictionaryMonitoringDataBuffer.CorrelationId = e.CorrelationId;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
		dictionaryMonitoringDataBuffer.FlowName = e.FlowName;
		dictionaryMonitoringDataBuffer.Status = DeploymentStatus.TimerJobFailed;
		dictionaryMonitoringDataBuffer.Message = e.ErrorMessage;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2101760u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}

	private void OnSpellingDictionaryUpdateTimerJobFailed(LinguisticsSpellingDictionaryUpdateTimerJobFailedMonitoringTraceEvent e)
	{
		DictionaryMonitoringDataBuffer dictionaryMonitoringDataBuffer = new DictionaryMonitoringDataBuffer();
		dictionaryMonitoringDataBuffer.ApplicationId = e.SSA;
		dictionaryMonitoringDataBuffer.CorrelationId = e.CorrelationId;
		dictionaryMonitoringDataBuffer.NodeName = e.NodeName;
		dictionaryMonitoringDataBuffer.EventId = ((TraceEvent)e).EventId;
		dictionaryMonitoringDataBuffer.FlowName = e.FlowName;
		dictionaryMonitoringDataBuffer.Status = DeploymentStatus.TimerJobFailed;
		dictionaryMonitoringDataBuffer.Message = e.ErrorMessage;
		aggregationBuffers.Add(Guid.NewGuid(), dictionaryMonitoringDataBuffer);
		ULS.SendTraceTag(2101761u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LHS- Created a buffer for the event: {0}, CorrelationId: {1}, Node: {2}", new object[3]
		{
			((TraceEvent)e).EventName,
			e.CorrelationId,
			e.NodeName
		}));
	}
}
