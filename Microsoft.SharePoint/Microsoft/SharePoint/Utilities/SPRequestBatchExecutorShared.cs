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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200110A RID: 4362
	internal static class SPRequestBatchExecutorShared
	{
		// Token: 0x0600AFA7 RID: 44967 RVA: 0x0046B134 File Offset: 0x00469334
		internal static void ExecuteRequestBatch(RequestBatch requestBatch, SPWeb web, SPFile targetFileOverride, SPFileSaveBinaryParameters saveBinaryParameters, SPFileLevel? levelOverride, RequestBatchExecutorOperationResult operationResult, DisposalEscrow disposal)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Info, "ExecuteRequestBatch", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\ExecuteCobaltRequest.cs", 442))
				{
					using (new PushUserAgent(requestBatch.UserAgent))
					{
						SPFile spfile = targetFileOverride ?? SPUtility.GetFileForRequestBatch(web, requestBatch);
						SPSupplementalInstrumentation spsupplementalInstrumentation = new SPSupplementalInstrumentation(spfile, null, levelOverride);
						if (operationResult != null)
						{
							operationResult.AddSupplementalInstrumentation(spsupplementalInstrumentation);
						}
						SPUtility.CheckSpFile(spfile, requestBatch);
						SPUtility.EnsureFileSupportedByClient(spfile, requestBatch);
						bool flag = !SPKillSwitch.IsActivated(SPUtility.PerformGrooveAuditAfterDBRoundTripKillswitchGuid, "02/27/2018", "PerformGrooveAuditPostDBRT");
						bool flag2 = false;
						bool flag3 = false;
						bool flag4 = false;
						bool flag5 = false;
						bool flag6 = false;
						bool flag7 = false;
						bool flag8 = false;
						bool flag9 = false;
						if (!flag)
						{
							flag2 = SPUtility.LogAuditEventsForRequestBatch(spfile, requestBatch);
						}
						else
						{
							flag3 = SPUtility.ShouldAuditAsSyncOrSuppress(requestBatch, spfile, out flag4, out flag5, out flag6, out flag7, out flag8, out flag9);
						}
						using ((flag2 || flag3) ? SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(spfile.FullUrl) : null)
						{
							if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
							{
								spfile.GetCobaltStorage().RequestProcessor.ExecuteRequestBatch(requestBatch);
							}
							else
							{
								ServerRequestManipulator serverRequestManipulator = new ServerRequestManipulator(new OurRequestManipulator(new SPRequestBatchExecutorShared.ExecuteCobaltRequestProcessor(disposal, spfile, saveBinaryParameters, levelOverride), spfile), FileType.GetFromFilename(spfile.Name));
								serverRequestManipulator.ExecuteRequestBatch(requestBatch);
								SPUtility.LogFileUsageEventsForRequestBatch(spfile, requestBatch);
								if (spfile.Exists && requestBatch.GenericRequestBatchOption.Input.UseResourceId)
								{
									requestBatch.GenericRequestBatchOption.Output.ResourceId = SyncUtils.ResourceIdFromSPFile(spfile);
								}
								requestBatch.GenericRequestBatchOption.Output.DocUrl = spfile.FullUrl;
								requestBatch.GenericRequestBatchOption.Output.DocUrlIsEncoded = false;
								requestBatch.GenericRequestBatchOption.Output.WebUrl = SPUtility.GetFullUrl(spfile.Web.Site, spfile.Web.ServerRelativeUrl);
								requestBatch.GenericRequestBatchOption.Output.WebUrlIsEncoded = false;
								SPPerformanceInspector inspector = SPPerformanceInspector.GetInspector(spfile.Web.Site.WebApplication);
								if (inspector != null)
								{
									requestBatch.GenericRequestBatchOption.Output.HealthScore = (ulong)((long)inspector.HealthScore);
								}
							}
						}
						if (flag && flag3 && !flag6)
						{
							SPUtility.LogAuditEventsForRequestBatch(spfile, requestBatch, flag4, flag5, flag7, flag9);
						}
					}
				}
			}
		}

		// Token: 0x0600AFA8 RID: 44968 RVA: 0x0046B3DC File Offset: 0x004695DC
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
			catch (Exception ex)
			{
				Log.WriteObject(ComponentId.SharePoint, Log.Level.Error, "Failed to cache PerformanceTrace while executing the RequestBatch. Exception: ", ex);
			}
		}

		// Token: 0x0600AFA9 RID: 44969 RVA: 0x0046B42C File Offset: 0x0046962C
		internal static Atom GetKeyForCachePerformanceTrace()
		{
			return CobaltVelocityCaches.PerformanceTraceCache.GetPerformanceTraceKey();
		}

		// Token: 0x0600AFAA RID: 44970 RVA: 0x0046B433 File Offset: 0x00469633
		internal static Guid GetCorrelationId()
		{
			return ULS.CorrelationGetVisibleID();
		}

		// Token: 0x0200110B RID: 4363
		private sealed class ExecuteCobaltRequestProcessor : RequestRouterMultiplexier
		{
			// Token: 0x0600AFAB RID: 44971 RVA: 0x0046B43C File Offset: 0x0046963C
			public ExecuteCobaltRequestProcessor(DisposalEscrow disposal, SPFile spFile, SPFileSaveBinaryParameters saveBinaryParameters, SPFileLevel? levelOverride)
				: base(new global::Cobalt.RequestProcessor[0])
			{
				base.NoLogIntercept = true;
				if (!SPKillSwitch.IsActivated(SPUtility.SPHostFileKillSwitchGuid, "11/21/2017", "SNAP_SPHostFile"))
				{
					SPLockAndCoauthoringRequestProcessor splockAndCoauthoringRequestProcessor = new SPLockAndCoauthoringRequestProcessor(new SPHostFile(spFile));
					base.AddProcessor(splockAndCoauthoringRequestProcessor);
				}
				SPStreamStorage spstreamStorage = SPStreamStorage.Create(disposal, spFile, levelOverride);
				if (SPBITSSession.IsDirectCobaltOperationEnabled(ScopePath.Content) && SPBITSSession.IsDirectCobaltOperationEnabled(ScopePath.Preview))
				{
					base.AddProcessor(new StreamStorageProcessor(spstreamStorage, ScopePath.Root));
				}
				else if (SPBITSSession.IsDirectCobaltOperationEnabled(ScopePath.Content))
				{
					base.AddProcessor(new StreamStorageProcessor(spstreamStorage, ScopePath.Content));
				}
				else if (SPBITSSession.IsDirectCobaltOperationEnabled(ScopePath.Preview))
				{
					base.AddProcessor(new StreamStorageProcessor(spstreamStorage, ScopePath.Preview));
				}
				StsCoauthRequestProcessor stsCoauthRequestProcessor = new StsCoauthRequestProcessor();
				base.AddProcessor(stsCoauthRequestProcessor);
				StsEditorsTableRequestProcessor stsEditorsTableRequestProcessor = new StsEditorsTableRequestProcessor(disposal);
				base.AddProcessor(stsEditorsTableRequestProcessor);
				StsCellRequestProcessor stsCellRequestProcessor = new StsCellRequestProcessor(disposal)
				{
					SaveBinaryParams = saveBinaryParameters,
					LevelOverride = levelOverride
				};
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.StreamingRequestExecutor))
				{
					base.AddProcessor(new StreamingRequestExecutor(stsCellRequestProcessor, 8388608UL));
				}
				base.AddProcessor(stsCellRequestProcessor);
				StsCoauthExtensionsRequestProcessor stsCoauthExtensionsRequestProcessor = new StsCoauthExtensionsRequestProcessor();
				base.AddProcessor(stsCoauthExtensionsRequestProcessor);
				DocMetaInfoAndVersionsRequestProcessor docMetaInfoAndVersionsRequestProcessor = new DocMetaInfoAndVersionsRequestProcessor();
				base.AddProcessor(docMetaInfoAndVersionsRequestProcessor);
				StsVersioningRequestProcessor stsVersioningRequestProcessor = new StsVersioningRequestProcessor();
				base.AddProcessor(stsVersioningRequestProcessor);
				StsFileOperationRequestProcessor stsFileOperationRequestProcessor = new StsFileOperationRequestProcessor();
				base.AddProcessor(stsFileOperationRequestProcessor);
				StsPropertiesRequestProcessor stsPropertiesRequestProcessor = new StsPropertiesRequestProcessor();
				base.AddProcessor(stsPropertiesRequestProcessor);
				base.AddProcessor(new CapabilitiesRequestProcessor());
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
	}
}
