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

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200113E RID: 4414
	internal class SPInstrumentationScope : InstrumentationScope
	{
		// Token: 0x0600B0FB RID: 45307 RVA: 0x004737F5 File Offset: 0x004719F5
		public SPInstrumentationScope()
		{
		}

		// Token: 0x0600B0FC RID: 45308 RVA: 0x004737FD File Offset: 0x004719FD
		public SPInstrumentationScope(ThreadTracer.Config threadTraceConfig)
			: base(threadTraceConfig, true)
		{
		}

		// Token: 0x0600B0FD RID: 45309 RVA: 0x00473807 File Offset: 0x00471A07
		public SPInstrumentationScope(SPFile targetFile)
		{
			if (targetFile != null)
			{
				this._targetFile = new ConciseFileInfoFromSPFile(targetFile).GetConciseFileStateInfo(PartitionDefinition.Content);
			}
		}

		// Token: 0x0600B0FE RID: 45310 RVA: 0x00473828 File Offset: 0x00471A28
		public static void SetTargetFile(SPFile targetFile, UserAgent userAgent = null)
		{
			SPInstrumentationScope spinstrumentationScope = InstrumentationScope.Current as SPInstrumentationScope;
			if (spinstrumentationScope != null && spinstrumentationScope._targetFile == null)
			{
				spinstrumentationScope._targetFile = new ConciseFileInfoFromSPFile(targetFile).GetConciseFileStateInfo(PartitionDefinition.Content);
				spinstrumentationScope._userAgent = userAgent;
			}
		}

		// Token: 0x0600B0FF RID: 45311 RVA: 0x00473868 File Offset: 0x00471A68
		public static void SetTargetFile(ConciseFileStateInfo targetFile, UserAgent userAgent = null)
		{
			SPInstrumentationScope spinstrumentationScope = InstrumentationScope.Current as SPInstrumentationScope;
			if (spinstrumentationScope != null && spinstrumentationScope._targetFile == null)
			{
				spinstrumentationScope._targetFile = targetFile;
				spinstrumentationScope._userAgent = userAgent;
			}
		}

		// Token: 0x0600B100 RID: 45312 RVA: 0x0047389C File Offset: 0x00471A9C
		protected override void OnScopeFinished(PerformanceTrace performanceTrace)
		{
			using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "OnScopeFinished", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPInstrumentationScope.cs", 181))
			{
				base.OnScopeFinished(performanceTrace);
				foreach (RequestBatchExecutorOperationResult requestBatchExecutorOperationResult in base.OperationResults.OfType<RequestBatchExecutorOperationResult>())
				{
					this.RecordRequestBatchInstrumentation(requestBatchExecutorOperationResult, performanceTrace);
				}
				foreach (StreamStorageOperationResult streamStorageOperationResult in base.OperationResults.OfType<StreamStorageOperationResult>())
				{
					this.RecordStreamStorageOperationResult(streamStorageOperationResult, performanceTrace);
				}
			}
		}

		// Token: 0x0600B101 RID: 45313 RVA: 0x00473970 File Offset: 0x00471B70
		public void RecordStreamStorageOperationResult(StreamStorageOperationResult operationResult, PerformanceTrace performanceTrace)
		{
			SPSupplementalInstrumentation spsupplementalInstrumentation = operationResult.SupplementalInstrumentation.OfType<SPSupplementalInstrumentation>().FirstOrDefault<SPSupplementalInstrumentation>();
			if (spsupplementalInstrumentation == null || spsupplementalInstrumentation.TargetFile == null)
			{
				if (this._targetFile == null)
				{
					ULS.SendTraceTag(23643334U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "RecordStreamStorageOperationResult unable to log due to missing SPSupplementalInstrumentation");
					return;
				}
				spsupplementalInstrumentation = new SPSupplementalInstrumentation(this._targetFile, this._userAgent, null);
			}
			StreamStorageTelemetry.Builder builder = new StreamStorageTelemetry.Builder();
			builder.OperationKind = operationResult.OperationKind;
			builder.SiteId = spsupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId;
			builder.DocId = spsupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId;
			builder.FileType = FileType.GetFromFilename(spsupplementalInstrumentation.TargetFile.LeafName);
			builder.StoreSchema = operationResult.StoreSchema;
			builder.UserAgent = spsupplementalInstrumentation.UserAgent;
			builder.PerformanceTrace = performanceTrace;
			builder.StreamPath = operationResult.StreamPath;
			builder.StreamLengthBefore = operationResult.StreamLengthBefore;
			builder.StreamLengthAfter = operationResult.StreamLengthAfter;
			builder.Result = operationResult.TheResult;
			builder.SetServerBuildNumber(BuildNumber.CobaltBuildNumber);
			StreamStorageTelemetry streamStorageTelemetry = builder.ToImmutable();
			byte[] array = streamStorageTelemetry.SerializeToArray();
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				CobaltRequestUsageData cobaltRequestUsageData = new CobaltRequestUsageData
				{
					DocumentPath = spsupplementalInstrumentation.TargetFile.DiagnosticPath.ToString(),
					OriginalFileSize = new long?(spsupplementalInstrumentation.TargetFileLengthBeforeExecute),
					FinalFileSize = new long?(spsupplementalInstrumentation.CurrentTargetFileLength),
					RoundtripMilliseconds = new long?(0L),
					EventName = string.Format("StreamStorage:{0}", operationResult.OperationKind),
					CobaltTelemetry = array,
					ClientScenarioFlags = new uint?(0U),
					ContentRequestResult = operationResult.StoreSchema.ToString()
				};
				httpContext.Items["CobaltRequestUsageData"] = cobaltRequestUsageData;
			}
			Log.Write(ComponentId.SharePoint, Log.Level.Info, "StreamConcise: {0}", new object[]
			{
				new ConciseValueCollection
				{
					new ConciseValue("Url", spsupplementalInstrumentation.TargetFile.DiagnosticPath.ToString()),
					new ConciseValue("SiteId", spsupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId),
					new ConciseValue("DocId", spsupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId),
					new ConciseValue("Level", spsupplementalInstrumentation.LevelOverride ?? spsupplementalInstrumentation.TargetFile.Level),
					new ConciseValue("Operation", operationResult.OperationKind),
					new ConciseValue("Path", operationResult.StreamPath),
					new ConciseValue("LenOld", new ByteSize(spsupplementalInstrumentation.TargetFileLengthBeforeExecute)),
					new ConciseValue("LenNew", new ByteSize(spsupplementalInstrumentation.CurrentTargetFileLength)),
					new ConciseValue("BxStoreVersion", operationResult.StoreVersionInfo),
					new ConciseValue("UserAgent", spsupplementalInstrumentation.UserAgent)
				}
			});
		}

		// Token: 0x0600B102 RID: 45314 RVA: 0x00473CD0 File Offset: 0x00471ED0
		private static bool IsOperationReliabilityTracked(StreamStorageOperationKind operationKind)
		{
			return operationKind == StreamStorageOperationKind.CommitUpdateSession || operationKind == StreamStorageOperationKind.CreateStreamUpdateSession || operationKind == StreamStorageOperationKind.GetStreamData || operationKind == StreamStorageOperationKind.GetUpdateSessionStatus || operationKind == StreamStorageOperationKind.SetStreamData || operationKind == StreamStorageOperationKind.StreamFragmentUpdate;
		}

		// Token: 0x0600B103 RID: 45315 RVA: 0x00473CF4 File Offset: 0x00471EF4
		public void RecordRequestBatchInstrumentation(RequestBatchExecutorOperationResult operationResult, PerformanceTrace performanceTrace)
		{
			SPSupplementalInstrumentation spsupplementalInstrumentation = operationResult.SupplementalInstrumentation.OfType<SPSupplementalInstrumentation>().FirstOrDefault<SPSupplementalInstrumentation>();
			if (spsupplementalInstrumentation == null || spsupplementalInstrumentation.TargetFile == null || operationResult.RequestBatch == null)
			{
				ULS.SendTraceTag(23643337U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "RecordRequestBatchInstrumentation unable to log due to missing SPSupplementalInstrumentation");
				return;
			}
			if (operationResult.RequestBatch != null)
			{
				foreach (string text in SPInstrumentationScope.GetConciseRequestSummaries("", operationResult.RequestBatch, spsupplementalInstrumentation.TargetFile, spsupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId, spsupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId, (byte)spsupplementalInstrumentation.TargetFile.Level))
				{
					Log.WriteTag(17363793U, ComponentId.SharePoint, Log.Level.Info, text);
				}
			}
			string conciseStatement = ServerLogging.GetConciseStatement(operationResult.RequestBatch, ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.VerboseEx) ? ServerLogging.ConciseStatementOptions.All : ServerLogging.ConciseStatementOptions.Default);
			Log.WriteTag(17363790U, ComponentId.SharePoint, Log.Level.Info, conciseStatement);
			RequestBatchTelemetry requestBatchTelemetry = new RequestBatchTelemetry(operationResult.RequestBatch, spsupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId, spsupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId, new BuildNumber?(BuildNumber.CobaltBuildNumber), performanceTrace, false);
			byte[] array = requestBatchTelemetry.SerializeToArray();
			if (array.Length > 2048)
			{
				Log.WriteTag(17363792U, ComponentId.SharePoint, Log.Level.Info, "RequestBatchTelemetry serialization exceeds max size of 2040, triming request specific details: {0}", new int[] { array.Length });
				requestBatchTelemetry = new RequestBatchTelemetry(operationResult.RequestBatch, spsupplementalInstrumentation.TargetFile.ConciseFileInfo.SiteId, spsupplementalInstrumentation.TargetFile.ConciseFileInfo.DocId, new BuildNumber?(BuildNumber.CobaltBuildNumber), performanceTrace, true);
				array = requestBatchTelemetry.SerializeToArray();
				if (array.Length > 2048)
				{
					Log.WriteTag(17363792U, ComponentId.SharePoint, Log.Level.Info, "RequestBatchTelemetry serialization exceeds max size of 2048 even after triming request specific details: {0}", new int[] { array.Length });
					array = new byte[] { 11, 22, 254, 237 };
				}
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				RoundtripDetails roundtripDetails = new RoundtripDetails(operationResult.RequestBatch, (ulong)spsupplementalInstrumentation.TargetFileLengthBeforeExecute, (ulong)spsupplementalInstrumentation.CurrentTargetFileLength, Path.GetExtension(spsupplementalInstrumentation.TargetFile.LeafName));
				CobaltRequestUsageData cobaltRequestUsageData = SPInstrumentationScope.CollectCobaltRequestUsageData(operationResult.RequestBatch, spsupplementalInstrumentation.TargetFile, roundtripDetails, array);
				if (cobaltRequestUsageData != null && httpContext.Items["CobaltRequestUsageData"] == null)
				{
					httpContext.Items["CobaltRequestUsageData"] = cobaltRequestUsageData;
				}
			}
		}

		// Token: 0x0600B104 RID: 45316 RVA: 0x00473F84 File Offset: 0x00472184
		private static bool ShouldLogRequestTelemetry(Request request)
		{
			if (!SPKillSwitch.IsActivated(SPInstrumentationScope.QosEventForAllCobaltRequestsKillSwitch, "03/28/2018", "SNAP_QosEventForAllCobaltRequests"))
			{
				return request.RequestCategory != RequestCategory.NoOp;
			}
			return request.RequestCategory == RequestCategory.Properties || (request.PartitionId == FilePartitionId.O14EditorsTable && (request is QueryChangesRequest || request is PutChangesRequest)) || (request.RequestCategory == RequestCategory.Coauth || request.RequestCategory == RequestCategory.CoauthExtensions || request.RequestCategory == RequestCategory.EditorsTable);
		}

		// Token: 0x0600B105 RID: 45317 RVA: 0x00474004 File Offset: 0x00472204
		private static bool IsRequestReliabilityTracked(Request req)
		{
			return req.PartitionId == FilePartitionId.Content && (req is QueryChangesRequest || req is PutChangesRequest || req is CreateStreamUpdateSessionRequest || req is StreamFragmentUpdateRequest || req is CommitStreamUpdateRequest || req is SetStreamDataRequest || req is GetStreamDataRequest || req is GetStreamUpdateStatusRequest);
		}

		// Token: 0x0600B106 RID: 45318 RVA: 0x00474068 File Offset: 0x00472268
		private static bool IsOperationTrackable(RequestBatch requestBatch, out Request primaryRequest)
		{
			IEnumerable<Request> enumerable = requestBatch.Requests.Where<Request>(new Func<Request, bool>(SPInstrumentationScope.IsRequestReliabilityTracked));
			bool flag;
			using (IEnumerator<Request> enumerator = enumerable.GetEnumerator())
			{
				Request request = (enumerator.MoveNext() ? enumerator.Current : null);
				if (request == null || enumerator.MoveNext())
				{
					primaryRequest = null;
					flag = false;
				}
				else
				{
					primaryRequest = request;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600B107 RID: 45319 RVA: 0x004740DC File Offset: 0x004722DC
		private static IList<string> GetConciseRequestSummaries(string loggingTag, RequestBatch requestBatch, ConciseFileStateInfo file, Guid siteId, Guid docId, byte level)
		{
			IList<string> list2;
			using (ComponentTracer.Create(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "GetConciseRequestSummaries", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPInstrumentationScope.cs", 624))
			{
				List<string> list = new List<string>();
				foreach (Request request in requestBatch.GetRequests(new RequestCategory[]
				{
					RequestCategory.Cell,
					RequestCategory.Stream
				}))
				{
					if (string.IsNullOrEmpty(request.GenericRequestBatchOption.Input.DocUrl) && file != null)
					{
						request.GenericRequestBatchOption.Input.DocUrl = file.FullPath.ToString();
					}
					if (SPMonitoredScope.Current != null)
					{
						HostBlobDataCounter monitor = SPMonitoredScope.Current.GetMonitor<HostBlobDataCounter>();
						HostBlobStoreMetrics metrics = request.GetMetrics<HostBlobStoreMetrics>(false);
						if (monitor != null && metrics != null)
						{
							monitor.AddMetrics(metrics);
						}
					}
					string text = "Unknown User";
					if (loggingTag == null)
					{
						loggingTag = string.Empty;
					}
					loggingTag += string.Format(CultureInfo.InvariantCulture, "[SiteId: {0}][DocId: {1}][Level: {2}]", new object[] { siteId, docId, level });
					ConciseLogEntry conciseLogEntry = ConciseLogEntry.Create(request, text, loggingTag);
					string message = UlsLogFormatter.GetMessage(conciseLogEntry);
					list.Add(message);
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x0600B108 RID: 45320 RVA: 0x00474260 File Offset: 0x00472460
		private static CobaltRequestUsageData CollectCobaltRequestUsageData(RequestBatch requestBatch, ConciseFileStateInfo file, RoundtripDetails roundtripDetails, byte[] serializedRequestBatchTelemetry)
		{
			CobaltRequestUsageData cobaltRequestUsageData2;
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
					ResourceConsumptionMetrics metrics = requestBatch.GetMetrics<ResourceConsumptionMetrics>(false);
					if (metrics != null)
					{
						cobaltRequestUsageData.RoundtripMilliseconds = new long?((long)metrics.WallClockTimeInMsec());
					}
					Guid guid;
					if (Guid.TryParse(requestBatch.GenericRequestBatchOption.Input.CorrelationId, out guid))
					{
						cobaltRequestUsageData.ClientCorrelationId = guid;
					}
					foreach (Request request in requestBatch.Requests)
					{
						if (request is PutChangesRequest)
						{
							CellRequestConciseLoggingMetrics metrics2 = request.GetMetrics<CellRequestConciseLoggingMetrics>(false);
							if (metrics2 != null)
							{
								cobaltRequestUsageData.OriginalFileSize = metrics2.OldFileSize;
								cobaltRequestUsageData.FinalFileSize = metrics2.NewFileSize;
							}
						}
					}
					cobaltRequestUsageData.CobaltTelemetry = serializedRequestBatchTelemetry;
					cobaltRequestUsageData.ContentRequestResult = null;
					foreach (Request request2 in requestBatch.GetRequests(new RequestCategory[]
					{
						RequestCategory.Cell,
						RequestCategory.Stream
					}))
					{
						if (request2.PartitionId == FilePartitionId.Content && (request2 is QueryChangesRequest || request2 is PutChangesRequest))
						{
							cobaltRequestUsageData.ContentRequestResult = (request2.CompletedSuccessfully ? "Success" : request2.Error.ToString());
							break;
						}
					}
					cobaltRequestUsageData.ClientScenarioFlags = new uint?(roundtripDetails.RequestBatch.CoreRequestBatchOption.Input.RoundtripClientScenario.GetUInt32Value());
				}
				catch (Exception ex)
				{
					cobaltRequestUsageData = null;
					Log.WriteTag(17364384U, ComponentId.SharePoint, Log.Level.Error, "An exception {0} was thrown while collecting Cobalt information for RequestUsage logging; this should not happen and must be fixed.", new object[] { ex });
				}
				cobaltRequestUsageData2 = cobaltRequestUsageData;
			}
			return cobaltRequestUsageData2;
		}

		// Token: 0x04006578 RID: 25976
		private static Guid QosEventForAllCobaltRequestsKillSwitch = new Guid("4c5a89aa-e8dd-4de1-8ad8-df0d4ae595b6");

		// Token: 0x04006579 RID: 25977
		private ConciseFileStateInfo _targetFile;

		// Token: 0x0400657A RID: 25978
		private UserAgent _userAgent;
	}
}
