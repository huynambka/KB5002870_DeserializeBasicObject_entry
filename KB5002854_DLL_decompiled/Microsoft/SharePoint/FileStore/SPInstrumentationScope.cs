using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.PerformanceTracing;
using Cobalt.Server;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal class SPInstrumentationScope : InstrumentationScope
{
	private static Guid QosEventForAllCobaltRequestsKillSwitch = new Guid("4c5a89aa-e8dd-4de1-8ad8-df0d4ae595b6");

	private ConciseFileStateInfo _targetFile;

	private UserAgent _userAgent;

	public SPInstrumentationScope()
	{
	}

	public SPInstrumentationScope(ThreadTracer.Config threadTraceConfig)
		: base(threadTraceConfig)
	{
	}

	public SPInstrumentationScope(SPFile targetFile)
	{
		if (targetFile != null)
		{
			_targetFile = new ConciseFileInfoFromSPFile(targetFile).GetConciseFileStateInfo(PartitionDefinition.Content);
		}
	}

	public static void SetTargetFile(SPFile targetFile, UserAgent userAgent = null)
	{
		if (InstrumentationScope.Current is SPInstrumentationScope { _targetFile: null } sPInstrumentationScope)
		{
			sPInstrumentationScope._targetFile = new ConciseFileInfoFromSPFile(targetFile).GetConciseFileStateInfo(PartitionDefinition.Content);
			sPInstrumentationScope._userAgent = userAgent;
		}
	}

	public static void SetTargetFile(ConciseFileStateInfo targetFile, UserAgent userAgent = null)
	{
		if (InstrumentationScope.Current is SPInstrumentationScope { _targetFile: null } sPInstrumentationScope)
		{
			sPInstrumentationScope._targetFile = targetFile;
			sPInstrumentationScope._userAgent = userAgent;
		}
	}

	protected override void OnScopeFinished(PerformanceTrace performanceTrace)
	{
		using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "OnScopeFinished", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPInstrumentationScope.cs", 181))
		{
			base.OnScopeFinished(performanceTrace);
			foreach (RequestBatchExecutorOperationResult item in base.OperationResults.OfType<RequestBatchExecutorOperationResult>())
			{
				RecordRequestBatchInstrumentation(item, performanceTrace);
			}
			foreach (StreamStorageOperationResult item2 in base.OperationResults.OfType<StreamStorageOperationResult>())
			{
				RecordStreamStorageOperationResult(item2, performanceTrace);
			}
		}
	}

	public void RecordStreamStorageOperationResult(StreamStorageOperationResult operationResult, PerformanceTrace performanceTrace)
	{
		SPSupplementalInstrumentation sPSupplementalInstrumentation = operationResult.SupplementalInstrumentation.OfType<SPSupplementalInstrumentation>().FirstOrDefault();
		if (sPSupplementalInstrumentation == null || sPSupplementalInstrumentation.TargetFile == null)
		{
			if (_targetFile == null)
			{
				ULS.SendTraceTag(23643334u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "RecordStreamStorageOperationResult unable to log due to missing SPSupplementalInstrumentation");
				return;
			}
			sPSupplementalInstrumentation = new SPSupplementalInstrumentation(_targetFile, _userAgent, null);
		}
		StreamStorageTelemetry.Builder builder = new StreamStorageTelemetry.Builder();
		builder.OperationKind = operationResult.OperationKind;
		builder.SiteId = sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId;
		builder.DocId = sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId;
		builder.FileType = FileType.GetFromFilename(sPSupplementalInstrumentation.TargetFile.LeafName);
		builder.StoreSchema = operationResult.StoreSchema;
		builder.UserAgent = sPSupplementalInstrumentation.UserAgent;
		builder.PerformanceTrace = performanceTrace;
		builder.StreamPath = operationResult.StreamPath;
		builder.StreamLengthBefore = operationResult.StreamLengthBefore;
		builder.StreamLengthAfter = operationResult.StreamLengthAfter;
		builder.Result = operationResult.TheResult;
		builder.SetServerBuildNumber(BuildNumber.CobaltBuildNumber);
		StreamStorageTelemetry streamStorageTelemetry = builder.ToImmutable();
		byte[] cobaltTelemetry = streamStorageTelemetry.SerializeToArray();
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			CobaltRequestUsageData cobaltRequestUsageData = new CobaltRequestUsageData();
			cobaltRequestUsageData.DocumentPath = sPSupplementalInstrumentation.TargetFile.DiagnosticPath.ToString();
			cobaltRequestUsageData.OriginalFileSize = sPSupplementalInstrumentation.TargetFileLengthBeforeExecute;
			cobaltRequestUsageData.FinalFileSize = sPSupplementalInstrumentation.CurrentTargetFileLength;
			cobaltRequestUsageData.RoundtripMilliseconds = 0L;
			cobaltRequestUsageData.EventName = $"StreamStorage:{operationResult.OperationKind}";
			cobaltRequestUsageData.CobaltTelemetry = cobaltTelemetry;
			cobaltRequestUsageData.ClientScenarioFlags = 0u;
			cobaltRequestUsageData.ContentRequestResult = operationResult.StoreSchema.ToString();
			CobaltRequestUsageData value = cobaltRequestUsageData;
			current.Items["CobaltRequestUsageData"] = value;
		}
		ConciseValueCollection conciseValueCollection = new ConciseValueCollection();
		conciseValueCollection.Add(new ConciseValue("Url", sPSupplementalInstrumentation.TargetFile.DiagnosticPath.ToString()));
		conciseValueCollection.Add(new ConciseValue("SiteId", sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId));
		conciseValueCollection.Add(new ConciseValue("DocId", sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId));
		conciseValueCollection.Add(new ConciseValue("Level", sPSupplementalInstrumentation.LevelOverride ?? sPSupplementalInstrumentation.TargetFile.Level));
		conciseValueCollection.Add(new ConciseValue("Operation", operationResult.OperationKind));
		conciseValueCollection.Add(new ConciseValue("Path", operationResult.StreamPath));
		conciseValueCollection.Add(new ConciseValue("LenOld", new ByteSize(sPSupplementalInstrumentation.TargetFileLengthBeforeExecute)));
		conciseValueCollection.Add(new ConciseValue("LenNew", new ByteSize(sPSupplementalInstrumentation.CurrentTargetFileLength)));
		conciseValueCollection.Add(new ConciseValue("BxStoreVersion", operationResult.StoreVersionInfo));
		conciseValueCollection.Add(new ConciseValue("UserAgent", sPSupplementalInstrumentation.UserAgent));
		Log.Write(ComponentId.SharePoint, Log.Level.Info, "StreamConcise: {0}", conciseValueCollection);
	}

	private static bool IsOperationReliabilityTracked(StreamStorageOperationKind operationKind)
	{
		if (operationKind != StreamStorageOperationKind.CommitUpdateSession && operationKind != StreamStorageOperationKind.CreateStreamUpdateSession && operationKind != StreamStorageOperationKind.GetStreamData && operationKind != StreamStorageOperationKind.GetUpdateSessionStatus && operationKind != StreamStorageOperationKind.SetStreamData)
		{
			return operationKind == StreamStorageOperationKind.StreamFragmentUpdate;
		}
		return true;
	}

	public void RecordRequestBatchInstrumentation(RequestBatchExecutorOperationResult operationResult, PerformanceTrace performanceTrace)
	{
		SPSupplementalInstrumentation sPSupplementalInstrumentation = operationResult.SupplementalInstrumentation.OfType<SPSupplementalInstrumentation>().FirstOrDefault();
		if (sPSupplementalInstrumentation == null || sPSupplementalInstrumentation.TargetFile == null || operationResult.RequestBatch == null)
		{
			ULS.SendTraceTag(23643337u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "RecordRequestBatchInstrumentation unable to log due to missing SPSupplementalInstrumentation");
			return;
		}
		if (operationResult.RequestBatch != null)
		{
			foreach (string conciseRequestSummary in GetConciseRequestSummaries("", operationResult.RequestBatch, sPSupplementalInstrumentation.TargetFile, sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId, sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId, (byte)sPSupplementalInstrumentation.TargetFile.Level))
			{
				Log.WriteTag(17363793u, ComponentId.SharePoint, Log.Level.Info, conciseRequestSummary);
			}
		}
		string conciseStatement = ServerLogging.GetConciseStatement(operationResult.RequestBatch, ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.VerboseEx) ? ServerLogging.ConciseStatementOptions.All : ServerLogging.ConciseStatementOptions.Default);
		Log.WriteTag(17363790u, ComponentId.SharePoint, Log.Level.Info, conciseStatement);
		RequestBatchTelemetry requestBatchTelemetry = new RequestBatchTelemetry(operationResult.RequestBatch, sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId, sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId, BuildNumber.CobaltBuildNumber, performanceTrace);
		byte[] array = requestBatchTelemetry.SerializeToArray();
		if (array.Length > 2048)
		{
			Log.WriteTag(17363792u, ComponentId.SharePoint, Log.Level.Info, "RequestBatchTelemetry serialization exceeds max size of 2040, triming request specific details: {0}", array.Length);
			requestBatchTelemetry = new RequestBatchTelemetry(operationResult.RequestBatch, sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId, sPSupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId, BuildNumber.CobaltBuildNumber, performanceTrace, excludeDetailedRequestInfo: true);
			array = requestBatchTelemetry.SerializeToArray();
			if (array.Length > 2048)
			{
				Log.WriteTag(17363792u, ComponentId.SharePoint, Log.Level.Info, "RequestBatchTelemetry serialization exceeds max size of 2048 even after triming request specific details: {0}", array.Length);
				array = new byte[4] { 11, 22, 254, 237 };
			}
		}
		HttpContext current2 = HttpContext.Current;
		if (current2 != null)
		{
			RoundtripDetails roundtripDetails = new RoundtripDetails(operationResult.RequestBatch, (ulong)sPSupplementalInstrumentation.TargetFileLengthBeforeExecute, (ulong)sPSupplementalInstrumentation.CurrentTargetFileLength, Path.GetExtension(sPSupplementalInstrumentation.TargetFile.LeafName));
			CobaltRequestUsageData cobaltRequestUsageData = CollectCobaltRequestUsageData(operationResult.RequestBatch, sPSupplementalInstrumentation.TargetFile, roundtripDetails, array);
			if (cobaltRequestUsageData != null && current2.Items["CobaltRequestUsageData"] == null)
			{
				current2.Items["CobaltRequestUsageData"] = cobaltRequestUsageData;
			}
		}
	}

	private static bool ShouldLogRequestTelemetry(Request request)
	{
		if (!SPKillSwitch.IsActivated(QosEventForAllCobaltRequestsKillSwitch, "03/28/2018", "SNAP_QosEventForAllCobaltRequests"))
		{
			return request.RequestCategory != RequestCategory.NoOp;
		}
		if (request.RequestCategory == RequestCategory.Properties)
		{
			return true;
		}
		if (request.PartitionId == FilePartitionId.O14EditorsTable && (request is QueryChangesRequest || request is PutChangesRequest))
		{
			return true;
		}
		if (request.RequestCategory == RequestCategory.Coauth || request.RequestCategory == RequestCategory.CoauthExtensions || request.RequestCategory == RequestCategory.EditorsTable)
		{
			return true;
		}
		return false;
	}

	private static bool IsRequestReliabilityTracked(Request req)
	{
		if (req.PartitionId == FilePartitionId.Content)
		{
			if (!(req is QueryChangesRequest) && !(req is PutChangesRequest) && !(req is CreateStreamUpdateSessionRequest) && !(req is StreamFragmentUpdateRequest) && !(req is CommitStreamUpdateRequest) && !(req is SetStreamDataRequest) && !(req is GetStreamDataRequest))
			{
				return req is GetStreamUpdateStatusRequest;
			}
			return true;
		}
		return false;
	}

	private static bool IsOperationTrackable(RequestBatch requestBatch, out Request primaryRequest)
	{
		IEnumerable<Request> enumerable = requestBatch.Requests.Where(IsRequestReliabilityTracked);
		using IEnumerator<Request> enumerator = enumerable.GetEnumerator();
		Request request = (enumerator.MoveNext() ? enumerator.Current : null);
		if (request == null || enumerator.MoveNext())
		{
			primaryRequest = null;
			return false;
		}
		primaryRequest = request;
		return true;
	}

	private static IList<string> GetConciseRequestSummaries(string loggingTag, RequestBatch requestBatch, ConciseFileStateInfo file, Guid siteId, Guid docId, byte level)
	{
		using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "GetConciseRequestSummaries", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPInstrumentationScope.cs", 624))
		{
			List<string> list = new List<string>();
			foreach (Request request in requestBatch.GetRequests(RequestCategory.Cell, RequestCategory.Stream))
			{
				if (string.IsNullOrEmpty(request.GenericRequestBatchOption.Input.DocUrl) && file != null)
				{
					request.GenericRequestBatchOption.Input.DocUrl = file.FullPath.ToString();
				}
				if (SPMonitoredScope.Current != null)
				{
					HostBlobDataCounter monitor = SPMonitoredScope.Current.GetMonitor<HostBlobDataCounter>();
					HostBlobStoreMetrics metrics = request.GetMetrics<HostBlobStoreMetrics>();
					if (monitor != null && metrics != null)
					{
						monitor.AddMetrics(metrics);
					}
				}
				string userName = "Unknown User";
				if (loggingTag == null)
				{
					loggingTag = string.Empty;
				}
				loggingTag += string.Format(CultureInfo.InvariantCulture, "[SiteId: {0}][DocId: {1}][Level: {2}]", new object[3] { siteId, docId, level });
				ConciseLogEntry entry = ConciseLogEntry.Create(request, userName, loggingTag);
				string message = UlsLogFormatter.GetMessage(entry);
				list.Add(message);
			}
			return list;
		}
	}

	private static CobaltRequestUsageData CollectCobaltRequestUsageData(RequestBatch requestBatch, ConciseFileStateInfo file, RoundtripDetails roundtripDetails, byte[] serializedRequestBatchTelemetry)
	{
		using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "CollectCobaltRequestUsageData", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPInstrumentationScope.cs", 675))
		{
			CobaltRequestUsageData cobaltRequestUsageData = null;
			try
			{
				cobaltRequestUsageData = new CobaltRequestUsageData();
				if (file != null)
				{
					cobaltRequestUsageData.DocumentPath = file.DiagnosticPath.ToString();
				}
				cobaltRequestUsageData.EventName = EventLogInfo.GetEventName(roundtripDetails);
				ResourceConsumptionMetrics metrics = requestBatch.GetMetrics<ResourceConsumptionMetrics>();
				if (metrics != null)
				{
					cobaltRequestUsageData.RoundtripMilliseconds = (long)metrics.WallClockTimeInMsec();
				}
				if (Guid.TryParse(requestBatch.GenericRequestBatchOption.Input.CorrelationId, out var result))
				{
					cobaltRequestUsageData.ClientCorrelationId = result;
				}
				foreach (Request request in requestBatch.Requests)
				{
					if (request is PutChangesRequest)
					{
						CellRequestConciseLoggingMetrics metrics2 = request.GetMetrics<CellRequestConciseLoggingMetrics>();
						if (metrics2 != null)
						{
							cobaltRequestUsageData.OriginalFileSize = metrics2.OldFileSize;
							cobaltRequestUsageData.FinalFileSize = metrics2.NewFileSize;
						}
					}
				}
				cobaltRequestUsageData.CobaltTelemetry = serializedRequestBatchTelemetry;
				cobaltRequestUsageData.ContentRequestResult = null;
				foreach (Request request2 in requestBatch.GetRequests(RequestCategory.Cell, RequestCategory.Stream))
				{
					if (request2.PartitionId == FilePartitionId.Content && (request2 is QueryChangesRequest || request2 is PutChangesRequest))
					{
						cobaltRequestUsageData.ContentRequestResult = (request2.CompletedSuccessfully ? "Success" : request2.Error.ToString());
						break;
					}
				}
				cobaltRequestUsageData.ClientScenarioFlags = roundtripDetails.RequestBatch.CoreRequestBatchOption.Input.RoundtripClientScenario.GetUInt32Value();
			}
			catch (Exception ex)
			{
				cobaltRequestUsageData = null;
				Log.WriteTag(17364384u, ComponentId.SharePoint, Log.Level.Error, "An exception {0} was thrown while collecting Cobalt information for RequestUsage logging; this should not happen and must be fixed.", ex);
			}
			return cobaltRequestUsageData;
		}
	}
}
