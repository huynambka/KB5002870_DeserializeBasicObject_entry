using System;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Server;
using Cobalt.StreamStorage;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal static class SPRequestBatchExecutorShared
{
	private sealed class ExecuteCobaltRequestProcessor : RequestRouterMultiplexier
	{
		public ExecuteCobaltRequestProcessor(DisposalEscrow disposal, SPFile spFile, SPFileSaveBinaryParameters saveBinaryParameters, SPFileLevel? levelOverride)
		{
			base.NoLogIntercept = true;
			if (!SPKillSwitch.IsActivated(SPUtility.SPHostFileKillSwitchGuid, "11/21/2017", "SNAP_SPHostFile"))
			{
				SPLockAndCoauthoringRequestProcessor processor = new SPLockAndCoauthoringRequestProcessor(new SPHostFile(spFile));
				AddProcessor(processor);
			}
			SPStreamStorage streamStorage = SPStreamStorage.Create(disposal, spFile, levelOverride);
			if (SPBITSSession.IsDirectCobaltOperationEnabled(ScopePath.Content) && SPBITSSession.IsDirectCobaltOperationEnabled(ScopePath.Preview))
			{
				AddProcessor(new StreamStorageProcessor(streamStorage, ScopePath.Root));
			}
			else if (SPBITSSession.IsDirectCobaltOperationEnabled(ScopePath.Content))
			{
				AddProcessor(new StreamStorageProcessor(streamStorage, ScopePath.Content));
			}
			else if (SPBITSSession.IsDirectCobaltOperationEnabled(ScopePath.Preview))
			{
				AddProcessor(new StreamStorageProcessor(streamStorage, ScopePath.Preview));
			}
			StsCoauthRequestProcessor stsCoauthRequestProcessor = new StsCoauthRequestProcessor();
			AddProcessor(stsCoauthRequestProcessor);
			StsEditorsTableRequestProcessor stsEditorsTableRequestProcessor = new StsEditorsTableRequestProcessor(disposal);
			AddProcessor(stsEditorsTableRequestProcessor);
			StsCellRequestProcessor stsCellRequestProcessor = new StsCellRequestProcessor(disposal)
			{
				SaveBinaryParams = saveBinaryParameters,
				LevelOverride = levelOverride
			};
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.StreamingRequestExecutor))
			{
				AddProcessor(new StreamingRequestExecutor(stsCellRequestProcessor, 8388608uL));
			}
			AddProcessor(stsCellRequestProcessor);
			StsCoauthExtensionsRequestProcessor stsCoauthExtensionsRequestProcessor = new StsCoauthExtensionsRequestProcessor();
			AddProcessor(stsCoauthExtensionsRequestProcessor);
			DocMetaInfoAndVersionsRequestProcessor docMetaInfoAndVersionsRequestProcessor = new DocMetaInfoAndVersionsRequestProcessor();
			AddProcessor(docMetaInfoAndVersionsRequestProcessor);
			StsVersioningRequestProcessor stsVersioningRequestProcessor = new StsVersioningRequestProcessor();
			AddProcessor(stsVersioningRequestProcessor);
			StsFileOperationRequestProcessor stsFileOperationRequestProcessor = new StsFileOperationRequestProcessor();
			AddProcessor(stsFileOperationRequestProcessor);
			StsPropertiesRequestProcessor stsPropertiesRequestProcessor = new StsPropertiesRequestProcessor();
			AddProcessor(stsPropertiesRequestProcessor);
			AddProcessor(new CapabilitiesRequestProcessor());
			stsCoauthRequestProcessor.SpFile = spFile;
			stsEditorsTableRequestProcessor.SpFile = spFile;
			stsCellRequestProcessor.SpFile = spFile;
			stsCoauthExtensionsRequestProcessor.SpFile = spFile;
			docMetaInfoAndVersionsRequestProcessor.SpFile = spFile;
			docMetaInfoAndVersionsRequestProcessor.SpWeb = spFile.Web;
			stsVersioningRequestProcessor.SpFile = spFile;
			stsFileOperationRequestProcessor.SpFile = spFile;
			stsPropertiesRequestProcessor.SpFile = spFile;
		}
	}

	internal static void ExecuteRequestBatch(RequestBatch requestBatch, SPWeb web, SPFile targetFileOverride, SPFileSaveBinaryParameters saveBinaryParameters, SPFileLevel? levelOverride, RequestBatchExecutorOperationResult operationResult, DisposalEscrow disposal)
	{
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Info, "ExecuteRequestBatch", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 442))
			{
				using (new PushUserAgent(requestBatch.UserAgent))
				{
					SPFile sPFile = targetFileOverride ?? SPUtility.GetFileForRequestBatch(web, requestBatch);
					SPSupplementalInstrumentation obj = new SPSupplementalInstrumentation(sPFile, null, levelOverride);
					operationResult?.AddSupplementalInstrumentation(obj);
					SPUtility.CheckSpFile(sPFile, requestBatch);
					SPUtility.EnsureFileSupportedByClient(sPFile, requestBatch);
					bool flag = !SPKillSwitch.IsActivated(SPUtility.PerformGrooveAuditAfterDBRoundTripKillswitchGuid, "02/27/2018", "PerformGrooveAuditPostDBRT");
					bool flag2 = false;
					bool flag3 = false;
					bool isUpload = false;
					bool isDownload = false;
					bool suppressAudit = false;
					bool isPartial = false;
					bool isMrt = false;
					bool isFinal = false;
					if (!flag)
					{
						flag2 = SPUtility.LogAuditEventsForRequestBatch(sPFile, requestBatch);
					}
					else
					{
						flag3 = SPUtility.ShouldAuditAsSyncOrSuppress(requestBatch, sPFile, out isUpload, out isDownload, out suppressAudit, out isPartial, out isMrt, out isFinal);
					}
					using ((flag2 || flag3) ? SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(sPFile.FullUrl) : null)
					{
						if (SPFarm.CheckFlag((ServerDebugFlags)35016))
						{
							sPFile.GetCobaltStorage().RequestProcessor.ExecuteRequestBatch(requestBatch);
						}
						else
						{
							ServerRequestManipulator serverRequestManipulator = new ServerRequestManipulator(new OurRequestManipulator(new ExecuteCobaltRequestProcessor(disposal, sPFile, saveBinaryParameters, levelOverride), sPFile), FileType.GetFromFilename(sPFile.Name));
							serverRequestManipulator.ExecuteRequestBatch(requestBatch);
							SPUtility.LogFileUsageEventsForRequestBatch(sPFile, requestBatch);
							if (sPFile.Exists && requestBatch.GenericRequestBatchOption.Input.UseResourceId)
							{
								requestBatch.GenericRequestBatchOption.Output.ResourceId = SyncUtils.ResourceIdFromSPFile(sPFile);
							}
							requestBatch.GenericRequestBatchOption.Output.DocUrl = sPFile.FullUrl;
							requestBatch.GenericRequestBatchOption.Output.DocUrlIsEncoded = false;
							requestBatch.GenericRequestBatchOption.Output.WebUrl = SPUtility.GetFullUrl(sPFile.Web.Site, sPFile.Web.ServerRelativeUrl);
							requestBatch.GenericRequestBatchOption.Output.WebUrlIsEncoded = false;
							SPPerformanceInspector inspector = SPPerformanceInspector.GetInspector(sPFile.Web.Site.WebApplication);
							if (inspector != null)
							{
								requestBatch.GenericRequestBatchOption.Output.HealthScore = (ulong)inspector.HealthScore;
							}
						}
					}
					if (flag && flag3 && !suppressAudit)
					{
						SPUtility.LogAuditEventsForRequestBatch(sPFile, requestBatch, isUpload, isDownload, isPartial, isFinal);
					}
				}
			}
		}
	}

	internal static void CachePerformanceTrace(PerformanceTrace performanceTrace, Atom key)
	{
		if (performanceTrace == null)
		{
			throw new ArgumentNullException("performanceTrace");
		}
		try
		{
			CobaltVelocityCaches.PerformanceTraceCache performanceTraceCache = CobaltVelocityCaches.PerformanceTraceCache.Create();
			performanceTraceCache.Put(performanceTrace, key);
		}
		catch (Exception obj)
		{
			Log.WriteObject(ComponentId.SharePoint, Log.Level.Error, "Failed to cache PerformanceTrace while executing the RequestBatch. Exception: ", obj);
		}
	}

	internal static Atom GetKeyForCachePerformanceTrace()
	{
		return CobaltVelocityCaches.PerformanceTraceCache.GetPerformanceTraceKey();
	}

	internal static Guid GetCorrelationId()
	{
		return ULS.CorrelationGetVisibleID();
	}
}
