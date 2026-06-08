using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010F3 RID: 4339
	internal class StsCellRequestProcessor : RequestExecutor
	{
		// Token: 0x0600AE8E RID: 44686 RVA: 0x0046140C File Offset: 0x0045F60C
		private void AddUpgradeTelemetry(QueryChangesRequest requestAsQuery, StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry)
		{
			if (!requestAsQuery.Input.Knowledge.KnowsTheSameOrMore(StsCellRequestProcessor.UpgradeTelemetry.VersionKnowledgePostBlobStoreUpgrade) && (!requestAsQuery.Input.Knowledge.KnowsTheSameOrMore(StsCellRequestProcessor.UpgradeTelemetry.VersionKnowledgePostFileSchemaUpgrade) || this.m_spFile.StreamSchema.GetHostBlobStoreSchema() == HostBlobStoreSchema.RtmTagging))
			{
				if (upgradeTelemetry == null)
				{
					upgradeTelemetry = new StsCellRequestProcessor.UpgradeTelemetry(this.m_spFile, this.m_disposalEscrow, false);
				}
				Knowledge knowledge = requestAsQuery.Input.Knowledge;
				if (knowledge.KnowsTheSameOrMore(upgradeTelemetry.PreUpgradeKnowledge))
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Add knowledge of upgraded store.");
					requestAsQuery.Input.Knowledge = Knowledge.Merge(knowledge, upgradeTelemetry.PostUpgradeKnowledge);
					return;
				}
				Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Not adding knowledge of upgraded store because the client wasn't in sync.");
			}
		}

		// Token: 0x0600AE8F RID: 44687 RVA: 0x004614C8 File Offset: 0x0045F6C8
		private void UpgradeIfNeeded(ref HostBlobStore hostBlobStore, ref IHostBlobStoreUpdateCallback updateCallback, ref string etagReturn, ref ulong currentStreamLength, out StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry)
		{
			upgradeTelemetry = null;
			SPHostBlobStore sphostBlobStore = hostBlobStore as SPHostBlobStore;
			bool flag;
			if (this.m_spFile.Length == 0L || CobaltUpgradeToShreddedStore.IsFileSchemaCurrent(this.m_spFile.Name, sphostBlobStore.SourceFileSchema, sphostBlobStore.SourceCellSchemaIsGenericFda, out flag) || flag)
			{
				if (this.m_spFile.StreamSchema.GetCobaltFileSchema() != CobaltFilePartition.Schema.ShreddedCobalt)
				{
					this.m_spFile.Dirty();
				}
				return;
			}
			try
			{
				if (CobaltUtils.IsOneNoteFileType(this.m_spFile.Name))
				{
					CobaltEndpoint cobaltEndpoint = EndpointUtils.CreateCobaltEndpoint(new DisposalEscrow(), sphostBlobStore, null, null, null, null, null, null, null);
					RequestBatch requestBatch = new RequestBatch();
					QueryChangesRequest queryChangesRequest = requestBatch.CreateRequest<QueryChangesRequest>();
					queryChangesRequest.Input = new QueryChangesRequest.InputType();
					queryChangesRequest.Input.TheFilter = new FilterDataElementType(DataElementType.StorageManifest, Filter.UnsupportedBehavior.Fail);
					cobaltEndpoint.ExecuteRequestBatch(requestBatch);
					StorageManifest storageManifest = queryChangesRequest.ResponseDataElementCollection.OfType<StorageManifest>().FirstOrDefault<StorageManifest>();
					bool flag2 = storageManifest != null && (storageManifest.SchemaId == CellStorageUsageConstants.OneNoteCellSchemaId || storageManifest.SchemaId == CellStorageUsageConstants.OneNoteTocCellSchemaId);
					if (flag2)
					{
						return;
					}
				}
				this.Upgrade(sphostBlobStore, updateCallback, out upgradeTelemetry);
				bool flag3;
				bool flag4;
				this.GetContentPartitionBackingStore(null, false, out hostBlobStore, out updateCallback, out etagReturn, out currentStreamLength, out flag3, out flag4);
				ULS.SendTraceTag(17363736U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Upgrading succeeded for {0}. Proceeding to execute client request.", new object[] { this.m_spFile.Path });
			}
			catch (Exception ex)
			{
				this.ProcessUpgradeFailure(ex, upgradeTelemetry);
			}
		}

		// Token: 0x0600AE90 RID: 44688 RVA: 0x0046164C File Offset: 0x0045F84C
		private void Upgrade(SPHostBlobStore spHostBlobStore, IHostBlobStoreUpdateCallback updateCallback, out StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry)
		{
			upgradeTelemetry = null;
			StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry2 = null;
			try
			{
				if (CobaltUtils.IsOneNoteFileType(this.m_spFile.Name))
				{
					using (new LogScope(ComponentId.SharePointShreddedUpgrade, Log.Level.Info, "Attempt to upgrade {0}", new object[] { this.m_spFile.FullPath }))
					{
						using (DisposableUpgradeSemaphore disposableUpgradeSemaphore = new DisposableUpgradeSemaphore())
						{
							if (!CobaltUtils.IsOneNoteToc(this.m_spFile.Name) && !disposableUpgradeSemaphore.Enter())
							{
								throw new ErrorException(new Error(ErrorValue.UpgradeThrottledMaxNotebooks, "Request required upgrading a notebook. It is throttled because there are too many simultaneous OneNote upgrades running on this WFE. The limit is currently set at " + 1.ToString(CultureInfo.InvariantCulture) + ".", 0U), 0U);
							}
							upgradeTelemetry2 = new StsCellRequestProcessor.UpgradeTelemetry(this.m_spFile, this.m_disposalEscrow, false);
							if (upgradeTelemetry2.NonRetryableError != 0UL)
							{
								throw new ErrorException(new Error((ErrorValue)upgradeTelemetry2.NonRetryableError, 0U), 0U);
							}
							string text = string.Concat(new object[]
							{
								"OneNoteUpgrade by ",
								this.m_spFile.Web.CurrentUser.LoginName,
								" - ",
								Guid.NewGuid()
							});
							try
							{
								if (!this.m_spFile.RequiresCheckout && this.m_spFile.CheckedOutByUser == null && this.m_spFile.EffectiveRawPermissions.HasFlag(SPBasePermissions.EditListItems) && !this.m_spFile.Web.Site.ReadOnlyMode)
								{
									this.m_spFile.Lock(SPFile.SPLockType.Exclusive, text, new TimeSpan(0, 30, 0));
								}
								this.UpgradeOneNoteFile(this.m_spFile, upgradeTelemetry2);
							}
							finally
							{
								if (this.m_spFile.LockId == text)
								{
									this.m_spFile.ReleaseLock(text);
								}
							}
						}
						goto IL_0204;
					}
				}
				SPCobaltFilePartitionPullCommitWrapper spcobaltFilePartitionPullCommitWrapper = new SPCobaltFilePartitionPullCommitWrapper(false, this.m_disposalEscrow);
				IntegrationUtils.ConfigureCobaltFilePartition(spcobaltFilePartitionPullCommitWrapper, spHostBlobStore, updateCallback, null, spHostBlobStore.SourceFileSchema, false, this.m_spFile.NewDocId, new bool?(true), null, CobaltFilePartition.FileDataExclusion.NoExclusion, null, false, true, null, null);
				spcobaltFilePartitionPullCommitWrapper.ConvertToSchema(CobaltFilePartition.Schema.ShreddedCobalt);
				this.SaveUpgradedFile(spcobaltFilePartitionPullCommitWrapper, this.m_spFile);
				IL_0204:
				this.m_spFile.Dirty();
			}
			finally
			{
				if (upgradeTelemetry2 != null)
				{
					upgradeTelemetry = new StsCellRequestProcessor.UpgradeTelemetry(this.m_spFile, upgradeTelemetry2, this.m_disposalEscrow);
				}
			}
		}

		// Token: 0x0600AE91 RID: 44689 RVA: 0x004618F4 File Offset: 0x0045FAF4
		private void UpgradeOneNoteFile(SPFile file, StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry)
		{
			bool flag = false;
			int num = 0;
			if (upgradeTelemetry.CountOfFailedAttempts > 30UL)
			{
				if (DateTime.UtcNow.Subtract(new DateTime((long)upgradeTelemetry.LastUpgradeAttemptUtcTicks)).TotalMinutes <= 1440.0)
				{
					flag = true;
					num = 1440;
				}
			}
			else if (upgradeTelemetry.CountOfFailedAttempts > 15UL && DateTime.UtcNow.Subtract(new DateTime((long)upgradeTelemetry.LastUpgradeAttemptUtcTicks)).TotalMinutes <= 60.0)
			{
				flag = true;
				num = 60;
			}
			if (flag)
			{
				Error error = new Error(ErrorValue.UpgradeThrottled, "Upgrade throttled due to too many failed attempts. Allowing 1 per " + num.ToString(CultureInfo.InvariantCulture) + " minutes.", 0U)
				{
					ChainedError = new Error(ErrorValue.TooManyFailedUpgradeAttempts, 0U)
				};
				throw new ErrorException(error, 0U);
			}
			bool flag2 = false;
			try
			{
				upgradeTelemetry.LastUpgradeAttemptUtcTicks = (ulong)DateTime.UtcNow.Ticks;
				RequestBatch requestBatch = new RequestBatch();
				QueryChangesRequest queryChangesRequest = requestBatch.QueryChanges();
				queryChangesRequest.Input = new QueryChangesRequest.InputType();
				object obj;
				Atom atom = requestBatch.SerializeInputToProtocol(ProtocolVersion.FssHttpB, out obj);
				Guid empty = Guid.Empty;
				Stream stream = SPUtility.ExecuteCellStorageBinaryRequest(file, file.Exists, new StreamFromBytes(atom, default(PositiveInt), false), ref empty, file.Web.CurrentUser.LoginName, 30L, false);
				this.m_disposalEscrow.Add(stream);
				requestBatch.DeserializeOutputFromProtocol(Atom.CreateFromStream(stream), obj, false);
				if (queryChangesRequest.Error != null)
				{
					if (ErrorValue.IncompatibleOldStorage.Equals(queryChangesRequest.Error.ErrorValue))
					{
						byte[] array = new byte[4];
						Array.Clear(array, 0, 4);
						try
						{
							using (Stream stream2 = file.OpenBinaryStream(SPOpenBinaryOptions.Unprotected))
							{
								if (stream2 != null && stream2.Length > 68L)
								{
									stream2.Seek(64L, SeekOrigin.Begin);
									stream2.Read(array, 0, 4);
								}
							}
						}
						catch (Exception)
						{
						}
						ULS.SendTraceTag(17363740U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Upgrade OneNote file failed. FileFormatVersion: {0:G}; StreamSchema: {1:G};", new object[]
						{
							BitConverter.ToUInt32(array, 0),
							(uint)file.StreamSchema
						});
					}
					throw new ErrorException(new Error(ErrorValue.OneNoteUpgradeFailed, 0U)
					{
						ChainedError = queryChangesRequest.Error
					}, 0U);
				}
				if (queryChangesRequest.Output.LearnedKnowledge.KnowsNothing)
				{
					flag2 = true;
					throw new ErrorException(new Error(ErrorValue.QueryReturnsNothingToUpgrade, "Upgrade failed because the query to the file returned nothing.", 0U), 0U);
				}
				HostBlobStore hostBlobStore;
				IHostBlobStoreUpdateCallback hostBlobStoreUpdateCallback;
				string text;
				ulong num2;
				bool flag3;
				bool flag4;
				this.GetContentPartitionBackingStore(null, false, out hostBlobStore, out hostBlobStoreUpdateCallback, out text, out num2, out flag3, out flag4);
				SPCobaltFilePartitionPullCommitWrapper spcobaltFilePartitionPullCommitWrapper = new SPCobaltFilePartitionPullCommitWrapper(false, this.m_disposalEscrow);
				IntegrationUtils.ConfigureCobaltFilePartition(spcobaltFilePartitionPullCommitWrapper, hostBlobStore, hostBlobStoreUpdateCallback, null, CobaltFilePartition.Schema.ShreddedCobalt, true, this.m_spFile.NewDocId, new bool?(false), null, CobaltFilePartition.FileDataExclusion.NoExclusion, null, false, false, null, null);
				Roundtrip roundtrip = spcobaltFilePartitionPullCommitWrapper.CobaltEndpoint.CreateRoundtrip();
				PutChangesRequest putChangesRequest = roundtrip.PutChanges();
				putChangesRequest.Input = new PutChangesRequest.InputType
				{
					StorageIndexIdExpected = DataElementId.Nil,
					StorageIndexId = queryChangesRequest.Output.StorageIndexId
				};
				roundtrip.RequestDataElementCollection.AddDataElements(requestBatch.ResponseDataElementCollection);
				roundtrip.Execute();
				roundtrip.ThrowIfAnyError();
				this.SaveUpgradedFile(spcobaltFilePartitionPullCommitWrapper, file);
				Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Deleting thicket folder files.");
				this.DeleteThicketFolder(file);
				upgradeTelemetry.PreUpgradeKnowledge = new Knowledge(new ContainedKnowledge[] { queryChangesRequest.Output.LearnedKnowledge.GetContainedKnowledge<SerialNumberKnowledge>() });
				WaterlineKnowledge waterlineKnowledge = new WaterlineKnowledge();
				ulong nextBSN = (ulong)file.NextBSN;
				Guid guid = new Guid((from b in file.UniqueId.ToByteArray()
					select b ^ byte.MaxValue).ToArray<byte>());
				waterlineKnowledge.Waterlines.Add(new ExtendedGuid(guid, 1U), nextBSN);
				waterlineKnowledge.Waterlines.Add(new ExtendedGuid(guid, 2U), nextBSN);
				upgradeTelemetry.PostUpgradeKnowledge = Knowledge.Merge(putChangesRequest.Output.ResultantKnowledge, new Knowledge(new ContainedKnowledge[] { waterlineKnowledge }));
				upgradeTelemetry.UpgradeDurationInMilliseconds = new TimeSpan(DateTime.UtcNow.Ticks - (long)upgradeTelemetry.LastUpgradeAttemptUtcTicks).TotalMilliseconds;
				upgradeTelemetry.UpgradeSucceeded = true;
				if (SPKillSwitch.IsActivated(StsCellRequestProcessor.DoNotSaveOneNoteUpgradeTelemetryKillSwitchId, "2/12/2018", "DoNotSaveOneNoteUpgradeTelemetry"))
				{
					upgradeTelemetry.Save();
				}
			}
			catch (ErrorException ex)
			{
				if (SPKillSwitch.IsActivated(StsCellRequestProcessor.KillSwitchId, "11/1/2017", "OneNoteUpgradeErrorMapping"))
				{
					throw;
				}
				if (!flag2)
				{
					throw;
				}
				Error error2 = new Error(ErrorValue.OneNoteUpgradeFailed, 0U)
				{
					ChainedError = ex.Error
				};
				throw new ErrorException(error2, 0U);
			}
			catch (Exception ex2)
			{
				if (SPKillSwitch.IsActivated(StsCellRequestProcessor.KillSwitchId, "11/1/2017", "OneNoteUpgradeErrorMapping"))
				{
					throw;
				}
				Error error3 = new Error(ErrorValue.OneNoteUpgradeFailed, ex2.Message, 0U)
				{
					ChainedError = new Error(ErrorValue.UnhandledException, 0U)
				};
				throw new ErrorException(error3, 0U);
			}
		}

		// Token: 0x0600AE92 RID: 44690 RVA: 0x00461E58 File Offset: 0x00460058
		private void DeleteThicketFolder(SPFile file)
		{
			string name = file.Name;
			string text = (Path.HasExtension(name) ? Path.GetFileNameWithoutExtension(name) : name);
			text += (CobaltUtils.IsOneNoteToc(name) ? "_onetoc2files" : "_onefiles");
			try
			{
				SPWeb web = file.Web;
				if (SPKillSwitch.IsActivated(StsCellRequestProcessor.UseSpResourcePathToDeleteThicketFolderKillSwitchId, "09/18/2018", "FileStore:UseSpResourcePathToDeleteThicketFolder"))
				{
					text = web.GetWebRelativeUrl(text, file.ParentFolder, true, true);
					web.GetFolder(text).Delete();
				}
				else
				{
					SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
					SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, file.ParentFolder.Path, SPResourcePath.DirectorySeparator, spresourcePath), true, false);
					web.GetFolder(webRelativeUrlFromUrl).Delete();
				}
			}
			catch (Exception ex)
			{
				this.LogUpgradeException(ex);
			}
		}

		// Token: 0x0600AE93 RID: 44691 RVA: 0x00461F2C File Offset: 0x0046012C
		private void SaveUpgradedFile(SPCobaltFilePartitionPullCommitWrapper cobaltFilePartition, SPFile file)
		{
			byte b = file.FileFragmentManager.GetFileFragmentPartition(SPFileFragmentManager.s_Partition0.ToString("D")).privateToByte();
			SPFileStreamManager spfileStreamManager = new SPFileStreamManager(b, false, new HostBlobStoreSchema?(HostBlobStoreSchema.RtmTagging), file.Web.Site.ContentDatabase.Id, null);
			this.m_disposalEscrow.Add(spfileStreamManager);
			CobaltStream cobaltStream = new CobaltStream(cobaltFilePartition, spfileStreamManager.UserAgent);
			spfileStreamManager.SetInputCobaltStream(cobaltStream);
			try
			{
				file.UndirtyStream(spfileStreamManager);
			}
			catch (Exception ex)
			{
				throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater, "Saving to new file schema failed.", 0U), ex, 0U);
			}
			Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Deleting FFM.");
			file.SaveFFM(null, 0, 0, false, null, null);
		}

		// Token: 0x0600AE94 RID: 44692 RVA: 0x00461FF4 File Offset: 0x004601F4
		private void ProcessUpgradeFailure(Exception exc, StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry)
		{
			if (exc is SPFileLockException)
			{
				ErrorException ex = new ErrorException(new Error(ErrorValue.StoreBusyRetryLater, "Unable to upgrade because file is locked.", 0U), exc, 0U);
				this.LogUpgradeException(ex);
				throw ex;
			}
			this.LogUpgradeException(exc);
			if (upgradeTelemetry == null)
			{
				ULS.SendTraceTag(17363741U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Not recording upgrade failure because telemetry information are missing.");
			}
			else
			{
				upgradeTelemetry.LastFailedAttemptUtcTicks = (ulong)DateTime.UtcNow.Ticks;
				upgradeTelemetry.CountOfFailedAttempts += 1UL;
				ErrorException ex2 = exc as ErrorException;
				if (ex2 != null && (ex2.Error.ErrorValue == ErrorValue.IncompatibleOldStorage || ex2.Error.ErrorValue == ErrorValue.UpgradeFailedFileTooLarge))
				{
					upgradeTelemetry.NonRetryableError = (ulong)ex2.Error.ErrorValue;
				}
				if (SPKillSwitch.IsActivated(StsCellRequestProcessor.DoNotSaveOneNoteUpgradeTelemetryKillSwitchId, "2/12/2018", "DoNotSaveOneNoteUpgradeTelemetry"))
				{
					upgradeTelemetry.Save();
				}
			}
			if (exc is UnauthorizedAccessException)
			{
				throw new ErrorException(new Error(ErrorValue.UpgradeFailedInsufficientPermissions, 0U), 0U);
			}
			throw exc;
		}

		// Token: 0x0600AE95 RID: 44693 RVA: 0x004620DC File Offset: 0x004602DC
		private void LogUpgradeException(Exception e)
		{
			ULS.SendTraceTag(17363742U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Upgrading {0} encountered a potentially non fatal error. {1}", new object[]
			{
				this.m_spFile.FullPath,
				e.ToString()
			});
		}

		// Token: 0x170034C1 RID: 13505
		// (get) Token: 0x0600AE96 RID: 44694 RVA: 0x0046211E File Offset: 0x0046031E
		// (set) Token: 0x0600AE97 RID: 44695 RVA: 0x00462126 File Offset: 0x00460326
		public SPFileSaveBinaryParameters SaveBinaryParams { get; set; }

		// Token: 0x0600AE98 RID: 44696 RVA: 0x0046212F File Offset: 0x0046032F
		public StsCellRequestProcessor(DisposalEscrow disposalEscrow)
		{
			this.m_disposalEscrow = disposalEscrow;
		}

		// Token: 0x0600AE99 RID: 44697 RVA: 0x0046213E File Offset: 0x0046033E
		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.Cell || request.RequestCategory == RequestCategory.Stream;
		}

		// Token: 0x0600AE9A RID: 44698 RVA: 0x00462154 File Offset: 0x00460354
		protected override void OnExecuteRequest(Request request)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Info, "OnExecuteRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CellRequestProcessor.cs", 58))
			{
				using (new LogScope(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, Log.LogFlags.LogElapsedTime, "StsCellRequestProcessor"))
				{
					using (new SPMonitoredScope("StsCellRequestProcessor", 15000U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(),
						new SPExecutionTimeCounter()
					}))
					{
						try
						{
							if (this.m_spFile == null)
							{
								request.SetCompletedWithError(new Error(ErrorValue.Unknown, 0U));
							}
							else if (request is PutChangesRequest && !this.m_spFile.Exists && !this.m_spFile.ParentFolder.Exists)
							{
								request.SetCompletedWithError(CobaltUtils.MapHResultToCobaltError(-2147024893, null, null));
							}
							else
							{
								request.ServerDiagnosticOption.Output.CorrelationId = ULS.CorrelationGet().ToString();
								if (request.ResponseDataElementCollection.TrackingGroupIds)
								{
									request.ResponseDataElementCollection.CurrentGroupId = request.RequestBatch.LastRequestIdTracker.GetGroupForRequest(request);
								}
								if (request.PartitionId == FilePartitionId.O14EditorsTable)
								{
									StsCellRequestProcessor.ProcessEditorsTableCellRequest(request, this.m_spFile);
								}
								else if (request.PartitionId == FilePartitionId.Content)
								{
									this.ProcessContentCellRequest(request, this.SaveBinaryParams);
								}
								else
								{
									this.ProcessCellRequestToAlternatePartition(request, request.PartitionId, !this.m_spFile.Exists);
								}
							}
						}
						catch (ErrorException ex)
						{
							if (!request.Completed)
							{
								request.SetCompletedWithError(ex.Error);
							}
						}
						catch (UnauthorizedAccessException ex2)
						{
							ULS.SendTraceTag(17363522U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Partition {0} request failed with UnauthorizedAccessException: {1}", new object[] { request.PartitionId, ex2.Message });
							if (!request.Completed)
							{
								request.SetCompletedWithError(new Error(CobaltUtils.AccessDeniedError((this.m_spFile != null) ? this.m_spFile.Web.Site : null, request), 0U));
							}
						}
						catch (SPException ex3)
						{
							ULS.SendTraceTag(17363523U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Partition {0} request failed with SPException error code {1}", new object[] { request.PartitionId, ex3.ErrorCode });
							Error error = HostServices.MapExceptionToCobaltError(ex3, request);
							if (!request.Completed)
							{
								request.SetCompletedWithError(error);
							}
						}
						catch (Exception ex4)
						{
							HostServices.Instance.CompleteRequestWithError(request, ex4);
						}
					}
				}
			}
		}

		// Token: 0x0600AE9B RID: 44699 RVA: 0x0046248C File Offset: 0x0046068C
		internal void ProcessContentCellRequest(Request request, SPFileSaveBinaryParameters saveBinaryParams)
		{
			using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Info, "ProcessContentCellRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CellRequestProcessor.cs", 126))
			{
				SPFileSaveBinaryParameters spfileSaveBinaryParameters;
				if ((spfileSaveBinaryParameters = saveBinaryParams) == null)
				{
					spfileSaveBinaryParameters = new SPFileSaveBinaryParameters
					{
						AutoCheckoutOnInvalidData = false
					};
				}
				saveBinaryParams = spfileSaveBinaryParameters;
				QueryChangesRequest queryChangesRequest = request as QueryChangesRequest;
				bool exists = this.m_spFile.Exists;
				if (queryChangesRequest != null && !exists)
				{
					CobaltThrottlingUtils.ThrottleFileNotFoundErrorTrackingIfNeeded(request, this.m_spFile);
				}
				string text = null;
				VersionToken versionToken = null;
				string text2 = null;
				SPFile.SPLockType splockType = ((request.WssCellRequestOption.Input.ExclusiveLockId != null) ? SPFile.SPLockType.Exclusive : SPFile.SPLockType.None);
				if (StsCellRequestProcessor.TryShortcutQueryChangesNoChanges(queryChangesRequest, FilePartitionId.Content, this.m_spFile))
				{
					text = this.m_spFile.ETag;
					CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>(false);
					if (metrics != null)
					{
						metrics.OldFileSize = new long?(exists ? this.m_spFile.Length : 0L);
					}
				}
				else
				{
					ULS.SendTraceTag(22344033U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Check to shortcut query changes not changes not applicable.");
					uint num = (uint)((request.WssCellRequestOption.Input.Timeout != null) ? request.WssCellRequestOption.Input.Timeout.Value : 0UL);
					uint num2 = Math.Max(1U, num / 60U);
					string clientFileId = request.WssCellRequestOption.Input.ClientFileId;
					string text3 = ((request.WssCellRequestOption.Input.ExclusiveLockId != null) ? request.WssCellRequestOption.Input.ExclusiveLockId.Value.ToString() : null);
					if (saveBinaryParams.ETagMatch == null)
					{
						saveBinaryParams.ETagMatch = request.WssCellRequestOption.Input.Etag;
					}
					string contentChangeUnit = request.WssCellRequestOption.Input.ContentChangeUnit;
					bool flag = request.WssCellRequestOption.Input.ExpectNoFileExists != null && request.WssCellRequestOption.Input.ExpectNoFileExists.Value;
					bool flag2 = request.RequestBatchOptions.Option<GenericRequestBatchOption>().Input.ShouldReturnDisambiguatedFileName != null && request.RequestBatchOptions.Option<GenericRequestBatchOption>().Input.ShouldReturnDisambiguatedFileName.Value;
					DateTime? lastModifiedTime = request.WssCellRequestOption.Input.LastModifiedTime;
					ulong num3 = 0UL;
					StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry = null;
					IHostBlobStoreUpdateCallback hostBlobStoreUpdateCallback;
					bool flag3;
					bool flag4;
					bool flag5;
					HostBlobStore hostBlobStore = this.GetSpBackingStore(request, exists, out hostBlobStoreUpdateCallback, ref text, ref num3, ref upgradeTelemetry, out flag3, out flag4, out flag5);
					PutChangesRequest putChangesRequest = request as PutChangesRequest;
					if (putChangesRequest != null)
					{
						if (putChangesRequest.Input.FullFileReplacePut)
						{
							hostBlobStore = new HostBlobStoreEmptyOverride(hostBlobStore);
						}
						if (!SPKillSwitch.IsActivated(StsCellRequestProcessor.ProcessOneNoteClientFileIdInPutChangeRequestKillSwitch, "3/29/2018", "Cobalt_ProcessOneNoteClientFileIdInPutChangeRequestKillSwitch") && FileType.GetFromFilename(this.m_spFile.Name).OwningApps.Contains(FileType.FileTypeApp.OneNote))
						{
							string clientPersistableFileId = request.RequestBatchOptions.Option<GenericRequestBatchOption>().Input.ClientPersistableFileId;
							saveBinaryParams.OneNoteClientFileId = clientPersistableFileId;
						}
					}
					bool flag6 = !CobaltUtils.IsOneNoteFileType(this.m_spFile.Name);
					if (exists)
					{
						using (new LogScope(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "Checking cell schema"))
						{
							flag6 = this.m_spFile.StreamSchema.GetCellSchemaIsGenericFda();
							if (this.m_spFile.StreamSchema.GetCobaltFileSchema() != CobaltFilePartition.Schema.ShreddedCobalt)
							{
								bool flag7 = false;
								if (CobaltUpgradeToShreddedStore.IsFileSchemaCurrent(this.m_spFile, out flag7) || flag7)
								{
									this.m_spFile.Dirty();
								}
								else if (!CobaltUtils.IsOneNoteFileType(this.m_spFile.Name))
								{
									CobaltUpgradeToShreddedStore.Upgrade(this.m_spFile);
								}
								if (this.m_spFile.StreamSchema.GetCobaltFileSchema() != CobaltFilePartition.Schema.ShreddedCobalt)
								{
									throw new ErrorException(new Error(ErrorValue.RequestNotSupported, "File schema doesn't support Cobalt request to the content partition.", 0U), 0U);
								}
							}
						}
					}
					versionToken = new BsnVersionToken(hostBlobStore.CurrentStoreBsn);
					if (exists && !FileType.GetFromFilename(this.m_spFile.Name).OwningApps.Contains(FileType.FileTypeApp.OneNote))
					{
						text2 = this.m_spFile.UIVersionLabel;
					}
					QueryExpectedAccessRequest queryExpectedAccessRequest;
					AllocateExtendedGuidRangeRequest allocateExtendedGuidRangeRequest;
					if (queryChangesRequest != null)
					{
						this.DoQueryChanges(queryChangesRequest, exists, num3, upgradeTelemetry, hostBlobStore, flag6, saveBinaryParams.ETagMatch, flag5);
						if (queryChangesRequest.Output != null)
						{
							queryChangesRequest.Output.UserContentEquivalentVersionReturned = flag4;
						}
					}
					else if (request is PutChangesRequest || request.RequestCategory == RequestCategory.Stream)
					{
						if (request is SetStreamDataRequest || request is CommitStreamUpdateRequest)
						{
							saveBinaryParams.PersistBITSStreamInfo = true;
						}
						this.DoPutChanges(request, exists, ref text, flag, num3, ref hostBlobStore, flag3, flag6, contentChangeUnit, clientFileId, request as PutChangesRequest, hostBlobStoreUpdateCallback, text3, splockType, num2, lastModifiedTime, flag2, request is CommitStreamUpdateRequest || request is SetStreamDataRequest || request is SetMultipleStreamsDataRequest || request is RemoveStreamsRequest, saveBinaryParams);
					}
					else if ((queryExpectedAccessRequest = request as QueryExpectedAccessRequest) != null)
					{
						this.DoQueryExpectedAccess(queryExpectedAccessRequest);
					}
					else if ((allocateExtendedGuidRangeRequest = request as AllocateExtendedGuidRangeRequest) != null)
					{
						this.DoAllocateExtendedGuidRange(allocateExtendedGuidRangeRequest, exists, hostBlobStore, flag6);
					}
					else
					{
						CobaltFilePartition cobaltFilePartition = new CobaltFilePartition(false, this.m_disposalEscrow);
						cobaltFilePartition.Configure(null, hostBlobStore, null, CobaltFilePartition.Schema.ShreddedCobalt, !exists, new bool?(flag6), null, CobaltFilePartition.FileDataExclusion.NoExclusion, null, null, null);
						cobaltFilePartition.CobaltEndpoint.ExecuteRequest(request);
						if (request.HasSideEffects)
						{
							cobaltFilePartition.CommitChanges();
						}
					}
				}
				try
				{
					if (request.CompletedSuccessfully && !string.IsNullOrEmpty(text))
					{
						PutChangesRequest putChangesRequest2 = request as PutChangesRequest;
						QueryChangesRequest queryChangesRequest2 = request as QueryChangesRequest;
						if ((putChangesRequest2 == null || putChangesRequest2.Input.PutChangesType != PutChangesRequest.Type.Partial) && (queryChangesRequest2 == null || !queryChangesRequest2.Output.IsPartialResult) && (queryChangesRequest2 != null || putChangesRequest2 != null))
						{
							request.WssCellRequestOption.Output.Etag = text;
						}
						if (putChangesRequest2 != null)
						{
							putChangesRequest2.Output.PreChangeVersionToken = versionToken;
							bool flag8 = text2 != null && this.m_spFile.UIVersionLabel != text2;
							putChangesRequest2.Output.PreChangeVersionTokenIsRestorable = flag8;
						}
					}
				}
				catch (Exception)
				{
				}
				if (splockType != SPFile.SPLockType.None && request.CompletedSuccessfully)
				{
					LockType cobaltLockTypeFromSPLockType = CobaltUtils.GetCobaltLockTypeFromSPLockType(splockType);
					request.WssCellRequestOption.Output.LockType = cobaltLockTypeFromSPLockType.ToString();
				}
				if (request.WssCellRequestOption.Input.GetFileProps != null && request.WssCellRequestOption.Input.GetFileProps.Value)
				{
					try
					{
						request.WssCellRequestOption.Output.CreateTime = new DateTime?(this.m_spFile.TimeCreated);
						request.WssCellRequestOption.Output.LastModifiedTime = new DateTime?(this.m_spFile.TimeLastModified);
						request.WssCellRequestOption.Output.ModifiedBy = this.m_spFile.ModifiedBy.Name;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17363526U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Fetching ModfiedTime/User/TimeCreated threw error: {0}. ERROR HANDLED and IGNORED.", new object[] { ex.Message.ToString() });
					}
				}
			}
		}

		// Token: 0x0600AE9C RID: 44700 RVA: 0x00462BBC File Offset: 0x00460DBC
		private void DoAllocateExtendedGuidRange(AllocateExtendedGuidRangeRequest allocateExtendedGuidRangeRequest, bool spfileExists, HostBlobStore spBackingStore, bool cellSchemaIsGenericFdaHint)
		{
			CobaltFilePartition cobaltFilePartition = new CobaltFilePartition(false, this.m_disposalEscrow);
			IntegrationUtils.ConfigureCobaltFilePartition(cobaltFilePartition, spBackingStore, null, CobaltFilePartition.Schema.ShreddedCobalt, !spfileExists, this.m_spFile.NewDocId, new bool?(cellSchemaIsGenericFdaHint), null, CobaltFilePartition.FileDataExclusion.NoExclusion, false, false, null, null);
			Roundtrip roundtrip = cobaltFilePartition.CobaltEndpoint.CreateRoundtrip();
			roundtrip.CoreRequestBatchOption.Input = allocateExtendedGuidRangeRequest.RequestBatch.CoreRequestBatchOption.Input;
			AllocateExtendedGuidRangeRequest allocateExtendedGuidRangeRequest2 = roundtrip.AllocateExtendedGuidRange();
			allocateExtendedGuidRangeRequest2.Input = allocateExtendedGuidRangeRequest.Input;
			roundtrip.Execute();
			roundtrip.ThrowIfAnyError();
			cobaltFilePartition.CommitChanges();
			allocateExtendedGuidRangeRequest.Output = allocateExtendedGuidRangeRequest2.Output;
			allocateExtendedGuidRangeRequest.SetCompletedSuccessfully();
		}

		// Token: 0x0600AE9D RID: 44701 RVA: 0x00462C5C File Offset: 0x00460E5C
		private void DoQueryExpectedAccess(QueryExpectedAccessRequest queryExpectedAccessRequest)
		{
			ExpectedStoreAccess expectedAccess = CobaltUtils.GetExpectedAccess(this.m_spFile);
			queryExpectedAccessRequest.Output = new QueryExpectedAccessRequest.OutputType
			{
				ErrorExpectedOnRead = expectedAccess.Read,
				ErrorExpectedOnWrite = expectedAccess.Write,
				ErrorExpectedOnReviewWrite = expectedAccess.ReviewWrite
			};
			queryExpectedAccessRequest.SetCompletedSuccessfully();
		}

		// Token: 0x0600AE9E RID: 44702 RVA: 0x00462CD4 File Offset: 0x00460ED4
		private void DoPutChanges(Request request, bool spfileExists, ref string etagReturn, bool expectNoFileExists, ulong currentStreamLength, ref HostBlobStore spBackingStore, bool backingStoreIsTemporaryForNewFile, bool cellSchemaIsGenericFdaHint, string contentChangeUnit, string clientFileId, PutChangesRequest requestAsPut, IHostBlobStoreUpdateCallback updateCallback, string exclusiveLockId, SPFile.SPLockType lockType, uint timeoutInMinutes, DateTime? timeLastModified, bool shouldReturnDisambiguatedFileName, bool runSavePipeline, SPFileSaveBinaryParameters saveBinaryParams)
		{
			using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Info, "DoPutChanges", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CellRequestProcessor.cs", 457))
			{
				if (saveBinaryParams == null)
				{
					throw new ArgumentNullException("saveBinaryParams");
				}
				if (expectNoFileExists && string.IsNullOrEmpty(saveBinaryParams.ETagMatch) && spfileExists && requestAsPut != null && (requestAsPut.Input.PutChangesType == PutChangesRequest.Type.Single || currentStreamLength != 0UL))
				{
					ULS.SendTraceTag(17363527U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Etag coherency check enabled and ExpectNoFileExists is true, but file already present in the current location");
					if (shouldReturnDisambiguatedFileName)
					{
						ULS.SendTraceTag(17363528U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "shouldReturnDisambiguatedFileName flag is set. Retrieving a unique name from the folder");
						request.GenericRequestBatchOption.Output.SuggestedFileName = this.m_spFile.ParentFolder.GetUniqueFilename(this.m_spFile.Name, " (", ")");
					}
					throw new ErrorException(new Error(ErrorValue.CoherencyFailure, 0U), 0U);
				}
				if (request is StreamFragmentUpdateRequest && this.m_spFile.LockType != SPFile.SPLockType.None)
				{
					throw new ErrorException(new Error(ErrorValue.FileAlreadyLockedOnServer, 0U), 0U);
				}
				object obj = null;
				bool flag = contentChangeUnit != null || clientFileId != null;
				if (flag)
				{
					StsCellRequestProcessor.ConvertSyncParamsToMetaInfo(ref obj, contentChangeUnit, clientFileId, null, null, false);
				}
				BlobStore blobStore = null;
				SPFileStreamStore spfileStreamStore = null;
				bool flag2 = false;
				if ((requestAsPut == null || requestAsPut.Input.PutChangesType == PutChangesRequest.Type.Partial || requestAsPut.Input.PutChangesType == PutChangesRequest.Type.LastPartial) && !(request is SetStreamDataRequest))
				{
					this.GetMrtStore(request, contentChangeUnit, clientFileId, flag, ref obj, cellSchemaIsGenericFdaHint, spfileExists, out spfileStreamStore, out blobStore, out flag2);
					if (flag2 && backingStoreIsTemporaryForNewFile)
					{
						StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry = null;
						bool flag3;
						bool flag4;
						bool flag5;
						spBackingStore = this.GetSpBackingStore(request, this.m_spFile != null, out updateCallback, ref etagReturn, ref currentStreamLength, ref upgradeTelemetry, out flag3, out flag4, out flag5);
					}
				}
				bool flag6 = false;
				if (spfileExists && !CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled())
				{
					this.TryThrottling(ref flag6);
				}
				CobaltFilePartition cobaltFilePartition = null;
				DataHashingMetrics dataHashingMetrics = new DataHashingMetrics();
				StsHostMetadataStorePullCommit stsHostMetadataStorePullCommit = new StsHostMetadataStorePullCommit(this.m_spFile, saveBinaryParams);
				if ((requestAsPut != null && requestAsPut.Input.PutChangesType == PutChangesRequest.Type.Partial && flag2) || (requestAsPut == null && !runSavePipeline))
				{
					cobaltFilePartition = new CobaltFilePartition(false, this.m_disposalEscrow);
					if (currentStreamLength > 0UL)
					{
						cobaltFilePartition.PrimeCachedFileLength(currentStreamLength, null);
					}
					IntegrationUtils.ConfigureCobaltFilePartition(cobaltFilePartition, spBackingStore, null, CobaltFilePartition.Schema.ShreddedCobalt, this.m_spFile == null, this.m_spFile.NewDocId, new bool?(cellSchemaIsGenericFdaHint), cellSchemaIsGenericFdaHint ? BranchCacheInstance.CreateHashGenerationDelegate(this.m_disposalEscrow) : null, CobaltFilePartition.FileDataExclusion.NoExclusion, false, true, dataHashingMetrics, stsHostMetadataStorePullCommit);
				}
				else
				{
					SPCobaltFilePartitionPullCommitWrapper spcobaltFilePartitionPullCommitWrapper = new SPCobaltFilePartitionPullCommitWrapper(false, this.m_disposalEscrow);
					if (currentStreamLength > 0UL)
					{
						spcobaltFilePartitionPullCommitWrapper.PrimeCachedFileLength(currentStreamLength, null);
					}
					cobaltFilePartition = spcobaltFilePartitionPullCommitWrapper;
					IntegrationUtils.ConfigureCobaltFilePartition(spcobaltFilePartitionPullCommitWrapper, spBackingStore, updateCallback, blobStore, CobaltFilePartition.Schema.ShreddedCobalt, !spfileExists, this.m_spFile.NewDocId, new bool?(cellSchemaIsGenericFdaHint), cellSchemaIsGenericFdaHint ? BranchCacheInstance.CreateHashGenerationDelegate(this.m_disposalEscrow) : null, CobaltFilePartition.FileDataExclusion.NoExclusion, requestAsPut != null && requestAsPut.Input.PutChangesType != PutChangesRequest.Type.Partial, requestAsPut != null && requestAsPut.Input.PutChangesType == PutChangesRequest.Type.Partial, true, dataHashingMetrics, stsHostMetadataStorePullCommit);
				}
				Roundtrip roundtrip = cobaltFilePartition.CobaltEndpoint.CreateRoundtrip();
				roundtrip.CoreRequestBatchOption.Input = request.RequestBatch.CoreRequestBatchOption.Input;
				PutChangesRequest putChangesRequest = null;
				Request request2;
				if (requestAsPut != null)
				{
					putChangesRequest = roundtrip.PutChanges();
					putChangesRequest.RequestOptions.SetFromCopy(request.RequestOptions);
					if (flag6)
					{
						putChangesRequest.RequestOptions.Option<DiagnosticRequestOption>().Input.ForceRevisionChainOptimization = new bool?(true);
					}
					putChangesRequest.InputObject = request.InputObject;
					bool returnDataElementsAdded = requestAsPut.Input.ReturnDataElementsAdded;
					if (requestAsPut.Input.PutChangesType != PutChangesRequest.Type.Partial)
					{
						putChangesRequest.Input.ReturnDataElementsAdded = true;
					}
					roundtrip.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElements(request.CellRequestBatchOption.Input.RequestDataElementCollection);
					roundtrip.CellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed = request.CellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed;
					roundtrip.CellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent = request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeGuidComponent;
					roundtrip.CellRequestBatchOption.Input.TransferredExtendedGuidRangeIntegerRangeStart = request.CellRequestBatchOption.Input.TransferredExtendedGuidRangeIntegerRangeStart;
					roundtrip.CellRequestBatchOption.Input.ReturnVersionIdKnowledge = request.CellRequestBatchOption.Input.ReturnVersionIdKnowledge;
					roundtrip.CellRequestBatchOption.Input.NonGenericSchema = request.CellRequestBatchOption.Input.NonGenericSchema;
					roundtrip.CellRequestBatchOption.Input.CollabVectorClockUpdates = request.CellRequestBatchOption.Input.CollabVectorClockUpdates;
					if (requestAsPut.Input.PutChangesType == PutChangesRequest.Type.LastPartial && (string)this.m_spFile.Properties["vti_ZeroByteFileIsOverwriteable"] == "true")
					{
						StsCellRequestProcessor.ConvertSyncParamsToMetaInfo(ref obj, contentChangeUnit, clientFileId, "false", null, false);
						putChangesRequest.Input.StorageIndexIdExpected = DataElementId.Nil;
						putChangesRequest.Input.ImplyNullExpectedIfNoMapping = false;
						WaterlineKnowledge.Builder builder = new WaterlineKnowledge.Builder();
						builder.SetWaterline(new ExtendedGuid(new ArrayGuid((from b in this.m_spFile.UniqueId.ToByteArray()
							select b ^ byte.MaxValue).ToArray<byte>(), false, null), 1U), (ulong)this.m_spFile.NextBSN);
						builder.SetWaterline(new ExtendedGuid(new ArrayGuid((from b in this.m_spFile.UniqueId.ToByteArray()
							select b ^ byte.MaxValue).ToArray<byte>(), false, null), 2U), (ulong)this.m_spFile.NextBSN);
						Knowledge.Builder builder2 = new Knowledge.Builder();
						builder2.AddContainedKnowledge(builder.FinishBuild());
						putChangesRequest.Input.ClientKnowledge = Knowledge.Merge(putChangesRequest.Input.ClientKnowledge, builder2.FinishBuild());
					}
					request2 = putChangesRequest;
				}
				else
				{
					request2 = roundtrip.CreateRequest(request.GetType());
					request2.RequestOptions.SetFromCopy(request.RequestOptions);
					request2.InputObject = request.InputObject;
				}
				CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>(false);
				if (metrics != null)
				{
					request2.AddMetrics(metrics, false);
				}
				try
				{
					if (metrics != null)
					{
						metrics.OldFileSize = new long?(spfileExists ? this.m_spFile.Length : 0L);
						metrics.WasMultiSessionTransactionSupported = flag2;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17363529U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Collecting metrics for logging threw error: {0}. ERROR HANDLED and IGNORED. Stack: {1}", new object[] { ex.Message, ex.StackTrace });
				}
				using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Info, "Executing inner roundtrip", new object[0]))
				{
					roundtrip.Execute();
				}
				if (request2.Error != null && spfileStreamStore != null && request2.Error.ErrorValue == ErrorValue.MrtPartitionReachedQuota)
				{
					spfileStreamStore.DeleteAllBlobs(false);
				}
				roundtrip.ThrowIfAnyError();
				if (cobaltFilePartition.CellSchemaId != null && cobaltFilePartition.CellSchemaId.Value == CellStorageUsageConstants.OneNoteTocCellSchemaId)
				{
					try
					{
						CellId cellId;
						OneNoteTocFile.BuildTocHeader(cobaltFilePartition.CobaltEndpoint, out cellId);
					}
					catch (ErrorException ex2)
					{
						Log.Write(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Error, "Cobalt error when trying to generate TOC header. Error: {0} Message: {1}", new object[]
						{
							ex2.Error.ErrorValue,
							ex2.Error.Message
						});
					}
					catch (Exception ex3)
					{
						Log.Write(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Error, "Non cobalt error when trying to generate TOC header. {0}", new object[] { ex3.ToString() });
					}
				}
				if (cobaltFilePartition.CellSchemaIsGenericFda != null)
				{
					cellSchemaIsGenericFdaHint = cobaltFilePartition.CellSchemaIsGenericFda.Value;
				}
				bool flag7 = false;
				ulong num = 0UL;
				Guid guid;
				if (!spfileExists)
				{
					guid = new Guid((from b in this.m_spFile.NewDocId.ToByteArray()
						select b ^ byte.MaxValue).ToArray<byte>());
				}
				else
				{
					guid = new Guid((from b in this.m_spFile.UniqueId.ToByteArray()
						select b ^ byte.MaxValue).ToArray<byte>());
				}
				Guid guid2 = guid;
				ExtendedGuid extendedGuid = new ExtendedGuid(guid2, 1U);
				ExtendedGuid extendedGuid2 = new ExtendedGuid(guid2, 2U);
				if (runSavePipeline || (requestAsPut != null && requestAsPut.Input.PutChangesType != PutChangesRequest.Type.Partial))
				{
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SavePipeline, Log.Level.Info, "Run Save Pipeline", new object[0]))
					{
						AvStatus avStatus = (spfileExists ? AvScan.VirusScanForRoundtripIfNeeded(this.m_spFile, roundtrip, cobaltFilePartition) : null);
						if (putChangesRequest != null && putChangesRequest.Output.ResultantKnowledge.GetContainedKnowledge<WaterlineKnowledge>().GetWaterline(extendedGuid) >= spBackingStore.CurrentStoreBsn && putChangesRequest.Output.ResultantKnowledge.GetContainedKnowledge<WaterlineKnowledge>().GetWaterline(extendedGuid2) >= spBackingStore.CurrentStoreBsn)
						{
							flag7 = true;
						}
						etagReturn = this.SendPutThroughSavePipeline(requestAsPut, flag, obj, cellSchemaIsGenericFdaHint, spfileExists, (SPCobaltFilePartitionPullCommitWrapper)cobaltFilePartition, request, spfileStreamStore, exclusiveLockId, lockType, timeoutInMinutes, avStatus, out num, timeLastModified, saveBinaryParams);
						goto IL_0921;
					}
				}
				if (flag2)
				{
					cobaltFilePartition.CommitChanges();
				}
				IL_0921:
				if (requestAsPut != null && !requestAsPut.Input.ReturnDataElementsAdded)
				{
					putChangesRequest.Output.DataElementsAdd = ImmutableList<DataElementId>.Empty;
				}
				request.OutputObject = request2.OutputObject;
				if (request2 is CommitStreamUpdateRequest)
				{
					CommitStreamUpdateRequest commitStreamUpdateRequest = request2 as CommitStreamUpdateRequest;
					request.AddMetrics(commitStreamUpdateRequest.GetMetrics<GenericFdaShreddingMetrics>(false), false);
				}
				if (requestAsPut != null && requestAsPut.Input.PutChangesType == PutChangesRequest.Type.Partial && !cellSchemaIsGenericFdaHint && blobStore != null)
				{
					ArrayGuid arrayGuid = ArrayGuid.XorGuid(this.m_spFile.UniqueId, StsCellRequestProcessor.mrtStoreWaterlineSalt);
					WaterlineKnowledge.Builder builder3 = new WaterlineKnowledge.Builder();
					builder3.SetWaterline(new ExtendedGuid(arrayGuid, 1U), blobStore.Reader.CurrentStoreBsn);
					Knowledge.Builder builder4 = new Knowledge.Builder();
					ContainedKnowledge containedKnowledge = builder3.FinishBuild();
					if (!builder4.Contains(containedKnowledge))
					{
						builder4.AddContainedKnowledge(containedKnowledge);
					}
					requestAsPut.Output.ResultantKnowledge = Knowledge.Merge(requestAsPut.Output.ResultantKnowledge, builder4.FinishBuild());
				}
				if (requestAsPut != null)
				{
					requestAsPut.ResponseDataElementCollection.AddDataElements(putChangesRequest.ResponseDataElementCollection);
					if (flag7)
					{
						WaterlineKnowledge.Builder builder5 = new WaterlineKnowledge.Builder();
						builder5.SetWaterline(extendedGuid, num);
						builder5.SetWaterline(extendedGuid2, num);
						Knowledge.Builder builder6 = new Knowledge.Builder();
						builder6.AddContainedKnowledge(builder5.FinishBuild());
						requestAsPut.Output.ResultantKnowledge = Knowledge.Merge(requestAsPut.Output.ResultantKnowledge, builder6.FinishBuild());
					}
					if (requestAsPut.CellRequestBatchOption.Input.ReturnVersionIdKnowledge)
					{
						requestAsPut.Output.ResultantKnowledge = Knowledge.ReplaceContainedKnowledge(requestAsPut.Output.ResultantKnowledge, new VersionTokenKnowledge(new BsnVersionToken(num)));
					}
					if (requestAsPut.Input.PutChangesType != PutChangesRequest.Type.Single)
					{
						PutTelemetry putTelemetry = PutTelemetry.CreateFromRequest(requestAsPut);
						if (metrics != null)
						{
							putTelemetry.ApplyOnMetrics(metrics);
						}
						putTelemetry.InjectNextTelemetryIntoResultantKnowledge(requestAsPut);
					}
				}
				request.SetCompletedSuccessfully();
				request.RequestOptions.SetFromCopy(request2.RequestOptions);
				if (metrics != null)
				{
					metrics.FileHashingBlobBytesRead += dataHashingMetrics.BlobBytesRead;
					metrics.FileHashingBlobsRead += dataHashingMetrics.BlobsRead;
					metrics.FileDataHashesComputed += dataHashingMetrics.DataHashesComputed;
					metrics.TimeSpentHashingFileInMilliseconds += dataHashingMetrics.TimeSpentHashingInMilliseconds;
				}
				HostBlobStoreMetrics hostBlobStore = cobaltFilePartition.GetMetrics().HostBlobStore;
				if (hostBlobStore != null)
				{
					HostBlobStoreMetrics metrics2 = request.GetMetrics<HostBlobStoreMetrics>(false);
					if (metrics2 == null)
					{
						request.AddMetrics(hostBlobStore, false);
					}
					else
					{
						metrics2.AddFrom(hostBlobStore, false);
					}
				}
			}
		}

		// Token: 0x0600AE9F RID: 44703 RVA: 0x00463928 File Offset: 0x00461B28
		private void TryThrottling(ref bool forceChainOptimization)
		{
			ErrorValue errorValue = (ErrorValue)((int)(this.m_spFile.Properties["vti_LastPutErrorValue"] ?? 0));
			if (errorValue == ErrorValue.FileTooLarge)
			{
				forceChainOptimization = true;
			}
			int num = (int)(this.m_spFile.Properties["vti_PutErrorCount"] ?? 0);
			long num2 = ((this.m_spFile.Properties["vti_LastFailedPutUtcTicks"] == null) ? 0L : ((DateTime)this.m_spFile.Properties["vti_LastFailedPutUtcTicks"]).Ticks);
			if (num > 0)
			{
				ULS.SendTraceTag(17363530U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Count of put errors: {0}.  Last error: {1} at {2}", new object[]
				{
					num,
					errorValue,
					new DateTime(num2)
				});
			}
			bool flag = false;
			int num3 = 0;
			if (num > 30)
			{
				if (DateTime.UtcNow.Subtract(new DateTime(num2)).TotalMinutes <= 1440.0)
				{
					flag = true;
					num3 = 1440;
				}
			}
			else if (num > 15 && DateTime.UtcNow.Subtract(new DateTime(num2)).TotalMinutes <= 60.0)
			{
				flag = true;
				num3 = 60;
			}
			if (flag)
			{
				throw new ErrorException(new Error(ErrorValue.TooManyFailedPutAttempts, "Put throttled due to too many failed attempts. Allowing 1 per " + num3.ToString(CultureInfo.InvariantCulture) + " minutes.", 0U)
				{
					ChainedError = new Error(errorValue, 0U)
				}, 0U);
			}
		}

		// Token: 0x0600AEA0 RID: 44704 RVA: 0x00463ADC File Offset: 0x00461CDC
		private string SendPutThroughSavePipeline(PutChangesRequest requestAsPut, bool syncUpdate, object varProperties, bool cellSchemaIsGenericFdaHint, bool spfileExists, SPCobaltFilePartitionPullCommitWrapper cobaltFilePartition, Request request, SPFileStreamStore mrtHostStore, string exclusiveLockId, SPFile.SPLockType lockType, uint timeoutInMinutes, AvStatus avStatus, out ulong maxBsnBeforeSavePipelineModifications, DateTime? lastModifiedTime, SPFileSaveBinaryParameters saveBinaryParams)
		{
			if (saveBinaryParams == null)
			{
				throw new ArgumentNullException("saveBinaryParams");
			}
			Hashtable hashtable = SPUtility.HashtableFromArray(saveBinaryParams.Properties);
			bool flag;
			if (!string.IsNullOrEmpty(saveBinaryParams.ETagMatch) && (!SPFile.CompareETags(this.m_spFile.ETag, saveBinaryParams.ETagMatch, out flag) || !flag))
			{
				throw new ErrorException(ErrorValue.CoherencyFailure, 0U);
			}
			byte b = this.m_spFile.FileFragmentManager.GetFileFragmentPartition(SPFileFragmentManager.s_Partition0.ToString("D")).privateToByte();
			SPFileStreamManager spfileStreamManager = new SPFileStreamManager(b, this.m_spFile.Web.Site.ContentDatabase.Id, new RoundtripClientScenario?(request.CoreRequestBatchOption.Input.RoundtripClientScenario));
			this.m_disposalEscrow.Add(spfileStreamManager);
			CobaltStream cobaltStream = new CobaltStream(cobaltFilePartition, spfileStreamManager.UserAgent);
			spfileStreamManager.SetOutputCobaltStream(cobaltStream);
			string contentChangeUnit = request.WssCellRequestOption.Input.ContentChangeUnit;
			string clientFileId = request.WssCellRequestOption.Input.ClientFileId;
			Guid guid = (spfileExists ? Guid.Empty : this.m_spFile.NewDocId);
			bool flag2 = cobaltStream.PullCommitRequestedNewVersionCreation();
			if (!flag2)
			{
				if (!cellSchemaIsGenericFdaHint)
				{
					flag2 = !spfileExists;
				}
				else if (spfileExists)
				{
					int num = 10;
					flag2 = this.m_spFile.Properties["vti_TimeOfLastCobaltVersionCreation"] == null || DateTime.UtcNow.Subtract((DateTime)this.m_spFile.Properties["vti_TimeOfLastCobaltVersionCreation"]).TotalMinutes > (double)num;
				}
			}
			if (flag2 && !cellSchemaIsGenericFdaHint)
			{
				hashtable["vti_TimeOfLastOneNoteVersionCreation"] = DateTime.UtcNow;
			}
			else if (flag2)
			{
				hashtable["vti_TimeOfLastCobaltVersionCreation"] = DateTime.UtcNow;
			}
			if (cellSchemaIsGenericFdaHint)
			{
				saveBinaryParams.IsBackgroundSave |= request.CoreRequestBatchOption.Input.UserAgent.ClientBuildNumber >= new BuildNumber(15, 0, 0, 0) && request.CoreRequestBatchOption.Input.RoundtripClientScenario.RequestSourceProp == RoundtripClientScenario.RequestSource.AutoGenerated && request.CoreRequestBatchOption.Input.UserAgent.Platform == UserAgentPlatform.Known.Wac && request.CoreRequestBatchOption.Input.UserAgent.Client == UserAgentClient.Known.PowerPoint;
			}
			else if (spfileExists)
			{
				saveBinaryParams.IsBackgroundSave |= !flag2;
			}
			if (saveBinaryParams.LockIdMatch == null)
			{
				saveBinaryParams.LockIdMatch = ((requestAsPut != null && requestAsPut.Input.LockId != null && string.IsNullOrEmpty(exclusiveLockId)) ? requestAsPut.Input.LockId.ToString() : null);
			}
			if (requestAsPut != null)
			{
				switch (requestAsPut.Input.RequestedVersioningBehavior)
				{
				case VersioningBehavior.VersionedChange:
					flag2 = true;
					break;
				case VersioningBehavior.NonVersionedChange:
					flag2 = false;
					break;
				}
				if (!SPKillSwitch.IsActivated(StsCellRequestProcessor.ProcessOneNoteClientFileIdInPutChangeRequestKillSwitch, "3/29/2018", "Cobalt_ProcessOneNoteClientFileIdInPutChangeRequestKillSwitch") && !spfileExists && !string.IsNullOrEmpty(saveBinaryParams.OneNoteClientFileId) && FileType.GetFromFilename(this.m_spFile.Name).OwningApps.Contains(FileType.FileTypeApp.OneNote))
				{
					hashtable["vti_onenoteclientfileid"] = saveBinaryParams.OneNoteClientFileId;
				}
			}
			saveBinaryParams.BypassVirusScan |= !cellSchemaIsGenericFdaHint;
			saveBinaryParams.FileStreamManager = spfileStreamManager;
			saveBinaryParams.PartitionsToDelete = new HashSet<string>(PartitionDefinition.PartitionsToDeleteOnContentUpdate.Select<PartitionDefinition, string>((PartitionDefinition x) => x.Id.ToString("D")));
			saveBinaryParams.CellStoragePartitionsToDelete = new List<string>();
			saveBinaryParams.CreateVersion = saveBinaryParams.CreateVersion || flag2;
			saveBinaryParams.SyncUpdate = syncUpdate;
			saveBinaryParams.NewLockId = exclusiveLockId;
			saveBinaryParams.NewLockType = lockType;
			saveBinaryParams.NewLockTimeout = new TimeSpan(0, (int)timeoutInMinutes, 0);
			saveBinaryParams.FailIfRequiredCheckout = !cellSchemaIsGenericFdaHint;
			saveBinaryParams.ThrowOnVirusFound = true;
			saveBinaryParams.NewDocId = guid;
			if (!cellSchemaIsGenericFdaHint)
			{
				saveBinaryParams.CheckRequiredFields = false;
			}
			if (spfileExists && (saveBinaryParams.IsBackgroundSave || saveBinaryParams.BypassVirusScan))
			{
				saveBinaryParams.NewVirusVendorId = this.m_spFile.VirusVendorId;
				saveBinaryParams.NewVirusStatus = this.m_spFile.VirusStatus;
				saveBinaryParams.NewVirusInfo = this.m_spFile.VirusInfo;
				if (!cellSchemaIsGenericFdaHint)
				{
					saveBinaryParams.NewVirusInfoEx = this.m_spFile.VirusInfoEx;
				}
			}
			if (avStatus != null && avStatus.HaveUpdate)
			{
				saveBinaryParams.NewVirusInfoEx = avStatus.PruneAndSerialize();
				saveBinaryParams.NewVirusVendorId = avStatus.CurrentSignature;
				saveBinaryParams.NewVirusStatus = avStatus.OverallStatus;
				saveBinaryParams.NewVirusInfo = avStatus.OverallMessage;
				if (avStatus.HaveNonODBUpdate)
				{
					hashtable[AvStatus.TimeOfLastOneNoteNonODBAVScanOnUpload] = DateTime.UtcNow;
				}
			}
			if (lastModifiedTime != null)
			{
				saveBinaryParams.TimeLastModified = lastModifiedTime.Value;
				saveBinaryParams.UseTimeLastModified = true;
			}
			if (spfileExists && this.m_spFile.Properties.ContainsKey("vti_LastPutErrorValue"))
			{
				hashtable["vti_LastPutErrorValue"] = null;
				hashtable["vti_PutErrorCount"] = null;
				hashtable["vti_LastFailedPutUtcTicks"] = null;
			}
			if (hashtable.Count > 0)
			{
				StsCellRequestProcessor.ConvertSyncParamsToMetaInfo(ref varProperties, contentChangeUnit, clientFileId, "false", hashtable, false);
			}
			saveBinaryParams.Properties = varProperties;
			try
			{
				this.m_spFile.SaveBinary(null, saveBinaryParams);
			}
			catch (SPException ex)
			{
				if (spfileExists)
				{
					Error error = CobaltUtils.MapHResultToCobaltError(ex.ErrorCode, ex.Message, requestAsPut);
					if (error.ErrorValue != ErrorValue.StoreBusyRetryLater && error.ErrorValue != ErrorValue.CoherencyFailure)
					{
						this.m_spFile.Properties["vti_LastPutErrorValue"] = (int)error.ErrorValue;
						this.m_spFile.Properties["vti_PutErrorCount"] = (int)(this.m_spFile.Properties["vti_PutErrorCount"] ?? 0) + 1;
						this.m_spFile.Properties["vti_LastFailedPutUtcTicks"] = DateTime.UtcNow;
					}
					if (avStatus != null && avStatus.HaveNonODBUpdate)
					{
						this.m_spFile.Properties[AvStatus.TimeOfLastOneNoteNonODBAVScanOnUpload] = DateTime.UtcNow;
					}
					try
					{
						this.m_spFile.UpdateInternal(false, true, saveBinaryParams.LockIdMatch);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(17363531U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "UpdateInternal threw error: {0}. ERROR HANDLED and IGNORED. Stack: {1}", new object[] { ex2.Message, ex2.StackTrace });
					}
				}
				throw;
			}
			finally
			{
				if (requestAsPut != null && requestAsPut.Input.PutChangesType == PutChangesRequest.Type.LastPartial && mrtHostStore != null)
				{
					mrtHostStore.DeleteAllBlobs(false);
				}
			}
			maxBsnBeforeSavePipelineModifications = cobaltStream.MaxBsnBeforeAnyModification;
			try
			{
				CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>(false);
				if (metrics != null)
				{
					metrics.NewFileSize = new long?(this.m_spFile.Length);
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(17363532U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Collecting metrics for logging threw error: {0}. ERROR HANDLED and IGNORED. Stack: {1}", new object[] { ex3.Message, ex3.StackTrace });
			}
			return saveBinaryParams.OutETagNew;
		}

		// Token: 0x0600AEA1 RID: 44705 RVA: 0x0046427C File Offset: 0x0046247C
		private void GetMrtStore(Request request, string contentChangeUnit, string clientFileId, bool syncUpdate, ref object varProperties, bool cellSchemaIsGenericFdaHint, bool spfileExists, out SPFileStreamStore mrtHostStore, out BlobStore mrtStore, out bool shouldUseNewMRTStore)
		{
			if (!cellSchemaIsGenericFdaHint && !spfileExists && request.CoreRequestBatchOption.Input.UserAgent.Client.KnownId == UserAgentClient.Known.Id.OneNote)
			{
				shouldUseNewMRTStore = false;
				throw new ErrorException(new Error(ErrorValue.CoherencyFailure, 0U)
				{
					ChainedError = new Error(ErrorValue.FileNotFound, 0U)
				}, 0U);
			}
			if (!spfileExists)
			{
				using (MemoryStream memoryStream = new MemoryStream(new byte[0]))
				{
					StsCellRequestProcessor.ConvertSyncParamsToMetaInfo(ref varProperties, contentChangeUnit, clientFileId, "true", null, true);
					SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
					spfileCollectionAddParameters.CheckRequiredFields = false;
					spfileCollectionAddParameters.AutoCheckoutOnInvalidData = false;
					spfileCollectionAddParameters.FailIfRequiredCheckout = !cellSchemaIsGenericFdaHint;
					spfileCollectionAddParameters.SyncUpdate = syncUpdate;
					spfileCollectionAddParameters.Overwrite = false;
					spfileCollectionAddParameters.PropertiesArray = varProperties;
					this.m_spFile = this.m_spFile.Web.Files.Add(this.m_spFile.Path, memoryStream, spfileCollectionAddParameters);
				}
			}
			bool flag = request.RequestBatch.CellRequestBatchOption != null && request.RequestBatch.CellRequestBatchOption.Input.NonGenericSchema;
			UserAgentClient client = request.RequestBatch.CoreRequestBatchOption.Input.UserAgent.Client;
			if (SPFileStreamStore.ShouldUseNewMRTStore(this.m_spFile) && !SPUtility.IsOneNoteRequest(this.m_spFile, request.RequestBatch, false) && !flag)
			{
				mrtHostStore = null;
				mrtStore = null;
				shouldUseNewMRTStore = true;
				return;
			}
			SPFileStreamManager spfileStreamManager = new SPFileStreamManager(PartitionDefinition.Mrt.SqlId, this.m_spFile.Web.Site.ContentDatabase.Id, null);
			this.m_disposalEscrow.Add(spfileStreamManager);
			shouldUseNewMRTStore = false;
			mrtHostStore = spfileStreamManager.CreateStoreForDoc(this.m_spFile, null);
			mrtHostStore.SourceCellSchemaIsGenericFdaOverride = new bool?(cellSchemaIsGenericFdaHint);
			mrtStore = BlobAggregator.Create(new SPFileStreamHostBlobStore(mrtHostStore, this.m_disposalEscrow, null, null), null);
			PutChangesRequest putChangesRequest = request as PutChangesRequest;
			if (putChangesRequest != null)
			{
				BlobAggregator blobAggregator = mrtStore as BlobAggregator;
				if (blobAggregator != null)
				{
					putChangesRequest.AddMetrics(blobAggregator.TheBlobAggregatorMetrics.BackingStore, false);
				}
				BlobAggregatorNew blobAggregatorNew = mrtStore as BlobAggregatorNew;
				if (blobAggregatorNew != null)
				{
					putChangesRequest.AddMetrics(blobAggregatorNew.TheBlobAggregatorMetrics.BackingStore, false);
				}
				if (putChangesRequest.Input.PutChangesType == PutChangesRequest.Type.LastPartial)
				{
					try
					{
						CellRequestConciseLoggingMetrics metrics = putChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>(false);
						if (metrics != null)
						{
							if (spfileExists)
							{
								metrics.OldFileSize = new long?(this.m_spFile.Length);
							}
							else
							{
								metrics.OldFileSize = new long?(0L);
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17363533U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Collecting metrics for logging threw error: {0}. ERROR HANDLED and IGNORED. Stack: {1}", new object[]
						{
							ex.Message.ToString(),
							ex.StackTrace
						});
					}
				}
			}
		}

		// Token: 0x0600AEA2 RID: 44706 RVA: 0x0046455C File Offset: 0x0046275C
		private void DoQueryChanges(QueryChangesRequest requestAsQuery, bool spfileExists, ulong currentStreamLength, StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry, HostBlobStore spBackingStore, bool cellSchemaIsGenericFdaHint, string etagMatch, bool getHistoricalVersion)
		{
			bool flag = false;
			string etag = this.m_spFile.ETag;
			if (!string.IsNullOrEmpty(etagMatch) && (!SPFile.CompareETags(etagMatch, etag, out flag) || !flag))
			{
				ULS.SendTraceTag(17363534U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "ETag client mismatch on download for {0}, {1) != {2}", new object[] { this.m_spFile, etag, etagMatch });
				throw new COMException("Client ETag mismatch", -2130575305);
			}
			bool flag2 = false;
			CobaltFilePartition cobaltFilePartition = new CobaltFilePartition(false, this.m_disposalEscrow);
			if (currentStreamLength > 0UL)
			{
				cobaltFilePartition.PrimeCachedFileLength(currentStreamLength, null);
			}
			IntegrationUtils.ConfigureCobaltFilePartition(cobaltFilePartition, spBackingStore, null, CobaltFilePartition.Schema.ShreddedCobalt, !spfileExists, this.m_spFile.NewDocId, new bool?(cellSchemaIsGenericFdaHint), null, CobaltFilePartition.FileDataExclusion.NoExclusion, false, true, null, null);
			if (requestAsQuery.Input.Knowledge == null || requestAsQuery.Input.Knowledge.KnowsNothing)
			{
				requestAsQuery.Input.Knowledge = Knowledge.Empty;
				flag2 = true;
			}
			this.AddUpgradeTelemetry(requestAsQuery, upgradeTelemetry);
			CellRequestConciseLoggingMetrics metrics = requestAsQuery.GetMetrics<CellRequestConciseLoggingMetrics>(true);
			QueryTelemetry queryTelemetry = new QueryTelemetry(requestAsQuery.Input.Knowledge);
			bool flag3 = true;
			try
			{
				if (metrics != null)
				{
					metrics.OldFileSize = new long?(spfileExists ? this.m_spFile.Length : 0L);
				}
				if (queryTelemetry.MrtId != 0UL && metrics != null)
				{
					metrics.MrtId = queryTelemetry.MrtId;
				}
				ULS.SendTraceTag(17363535U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, queryTelemetry.ToString());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17363536U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Collecting metrics for logging threw error: {0}. ERROR HANDLED and IGNORED. Stack: {1}", new object[]
				{
					ex.Message.ToString(),
					ex.StackTrace
				});
			}
			if (queryTelemetry.BouncerAuthTime != 0L)
			{
				ULS.SendTraceTag(17363537U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bouncer Authorized Request for MrtID {0}", new object[] { queryTelemetry.MrtId });
			}
			string text = CobaltThrottlingUtils.SiteThrottlingKeyFromRequest(this.m_spFile);
			ulong num = CobaltThrottlingUtils.CalculatePrechargeValue(currentStreamLength, queryTelemetry, requestAsQuery.Input.DataElementQuotaInBytes);
			if (queryTelemetry.MrtId == 0UL)
			{
				metrics.ThrottlingReason = CobaltThrottlingUtils.ThrottleRequestBasedOnSiteAndGlobalResourceTracking(this.m_spFile, text, requestAsQuery, num, true);
				if (metrics.ThrottlingReason != ThrottleReason.None)
				{
					flag3 = false;
					num = 0UL;
					ULS.SendTraceTag(17363538U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Throttler: Request rejected for {0} for key {1} Scenario {2}", new object[]
					{
						metrics.ThrottlingReason,
						text,
						requestAsQuery.RequestBatchOptions.Option<CoreRequestBatchOption>().Input.RoundtripClientScenario
					});
				}
			}
			else
			{
				CobaltThrottlingUtils.RegisterRequestResourceUsage(text, num, true);
			}
			Roundtrip roundtrip = cobaltFilePartition.CobaltEndpoint.CreateRoundtrip();
			roundtrip.CellRequestBatchOption.Input.HashingScheme = requestAsQuery.CellRequestBatchOption.Input.HashingScheme;
			roundtrip.CellRequestBatchOption.Input.RequestHashesInsteadOfData = requestAsQuery.CellRequestBatchOption.Input.RequestHashesInsteadOfData;
			roundtrip.CellRequestBatchOption.Input.ReturnDataElementHashes = requestAsQuery.CellRequestBatchOption.Input.ReturnDataElementHashes;
			roundtrip.CellRequestBatchOption.Input.ReturnVersionIdKnowledge = requestAsQuery.CellRequestBatchOption.Input.ReturnVersionIdKnowledge;
			QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
			queryChangesRequest.Input = requestAsQuery.Input;
			queryChangesRequest.AddMetrics(requestAsQuery.GetMetrics<CellRequestConciseLoggingMetrics>(false), false);
			if (flag3)
			{
				roundtrip.Execute();
				roundtrip.ThrowIfAnyError();
			}
			else
			{
				queryChangesRequest.ForceSetCompletedWithError(new Error(ErrorValue.StoreBusyRetryLater, 0U));
			}
			requestAsQuery.WssCellRequestOption.Output.HaveOnlyDemotionChanges = new bool?(queryChangesRequest.WssCellRequestOption.Output.HaveOnlyDemotionChanges != null && queryChangesRequest.WssCellRequestOption.Output.HaveOnlyDemotionChanges.Value);
			HostBlobStoreMetrics hostBlobStore = cobaltFilePartition.GetMetrics().HostBlobStore;
			if (hostBlobStore != null)
			{
				requestAsQuery.AddMetrics(hostBlobStore, false);
			}
			ulong num2 = ((hostBlobStore != null) ? (hostBlobStore.ReadBlobBytes + hostBlobStore.ChangeQueriedBlobBytes) : 131072UL);
			ulong num3 = ((num < num2) ? (num2 - num) : 0UL);
			if (num3 > 0UL)
			{
				CobaltThrottlingUtils.RegisterRequestResourceUsage(text, num3, false);
			}
			if (queryChangesRequest.CompletedSuccessfully)
			{
				StsBouncerState.CheckBouncer(this.m_spFile, requestAsQuery, queryTelemetry, metrics, queryChangesRequest, flag2, text, num, currentStreamLength);
			}
			requestAsQuery.Output = queryChangesRequest.Output;
			if (queryChangesRequest.CompletedSuccessfully)
			{
				AvScan.VirusScanForRoundtripIfNeeded(this.m_spFile, roundtrip, cobaltFilePartition);
				requestAsQuery.Output.LearnedKnowledge = Knowledge.Merge(requestAsQuery.Input.Knowledge, requestAsQuery.Output.LearnedKnowledge);
				requestAsQuery.ResponseDataElementCollection.AddDataElements(roundtrip.ResponseDataElementCollection);
				if ((queryChangesRequest.Input.TheFilter == null || queryChangesRequest.Input.IncludeFilteredOutInKnowledge) && !queryChangesRequest.Output.IsPartialResult && !getHistoricalVersion)
				{
					StsCellRequestProcessor.AddBsnTagToOpaqueKnowledge(requestAsQuery, FilePartitionId.Content, this.m_spFile);
				}
				ULS.SendTraceTag(17363539U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Knowledge Before Telemetry Injection {0}", new object[] { requestAsQuery.Output.LearnedKnowledge });
				queryTelemetry.InjectIntoOutputLearnedKnowledge(requestAsQuery);
				Knowledge knowledge = ((this.m_spFile.StreamSchema.GetHostBlobStoreSchema() == HostBlobStoreSchema.RtmTagging) ? StsCellRequestProcessor.UpgradeTelemetry.VersionKnowledgePostBlobStoreUpgrade : StsCellRequestProcessor.UpgradeTelemetry.VersionKnowledgePostFileSchemaUpgrade);
				requestAsQuery.Output.LearnedKnowledge = Knowledge.Merge(requestAsQuery.Output.LearnedKnowledge, knowledge);
				if (requestAsQuery.Input.ReturnFileHash)
				{
					bool flag4;
					byte[] fileHash = cobaltFilePartition.GetFileHash(out flag4, DataHashComputeOption.ComputeNothing, true);
					if (flag4)
					{
						requestAsQuery.Output.FileHash = new FileHash(FileHash.HashType.AggregatedXorHash, fileHash);
					}
				}
				ULS.SendTraceTag(17363540U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Knowledge After Telemetry Injection {0}", new object[] { requestAsQuery.Output.LearnedKnowledge });
				requestAsQuery.SetCompletedSuccessfully();
				return;
			}
			requestAsQuery.SetCompletedWithError(queryChangesRequest.Error);
		}

		// Token: 0x0600AEA3 RID: 44707 RVA: 0x00464B30 File Offset: 0x00462D30
		private HostBlobStore GetSpBackingStore(Request request, bool spfileExists, out IHostBlobStoreUpdateCallback updateCallback, ref string etagReturn, ref ulong currentStreamLength, ref StsCellRequestProcessor.UpgradeTelemetry upgradeTelemetry, out bool backingStoreIsTemporaryForNewFile, out bool userContentEquivalentVersionReturned, out bool getHistoricalVersion)
		{
			userContentEquivalentVersionReturned = false;
			getHistoricalVersion = false;
			HostBlobStore hostBlobStore;
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "GetSpBackingStore", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\CellRequestProcessor.cs", 1549))
			{
				if (spfileExists)
				{
					VersionToken versionToken = null;
					bool flag = false;
					QueryChangesRequest queryChangesRequest = request as QueryChangesRequest;
					QueryDiagnosticStorageDumpRequest queryDiagnosticStorageDumpRequest = request as QueryDiagnosticStorageDumpRequest;
					if (queryChangesRequest != null && queryChangesRequest.Input.Version != null)
					{
						versionToken = queryChangesRequest.Input.Version;
						flag = queryChangesRequest.Input.UserContentEquivalentVersionOk;
					}
					if (queryDiagnosticStorageDumpRequest != null && queryDiagnosticStorageDumpRequest.Input.Version != null)
					{
						versionToken = queryDiagnosticStorageDumpRequest.Input.Version;
					}
					this.GetContentPartitionBackingStore(versionToken, flag, out hostBlobStore, out updateCallback, out etagReturn, out currentStreamLength, out userContentEquivalentVersionReturned, out getHistoricalVersion);
					if (updateCallback != null)
					{
						if (!(request is QueryDiagnosticStorageDumpRequest) && request.RequestCategory != RequestCategory.Stream)
						{
							this.UpgradeIfNeeded(ref hostBlobStore, ref updateCallback, ref etagReturn, ref currentStreamLength, out upgradeTelemetry);
						}
						CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>(false);
						if (upgradeTelemetry != null && metrics != null)
						{
							metrics.UpgradeSucceeded = new bool?(upgradeTelemetry.UpgradeSucceeded);
							metrics.UpgradeDurationInMilliseconds = upgradeTelemetry.UpgradeDurationInMilliseconds;
						}
					}
					backingStoreIsTemporaryForNewFile = false;
				}
				else
				{
					LocalHostBlobStore.Config config = new LocalHostBlobStore.Config
					{
						TargetBlobSize = (ulong)((long)IntegrationUtils.GetNewFileTargetBlobSize())
					};
					hostBlobStore = new LocalHostBlobStore(config, null, false, null);
					this.m_disposalEscrow.Add(hostBlobStore);
					updateCallback = new HostBlobStoreUpdateCallbackOnStore(hostBlobStore);
					backingStoreIsTemporaryForNewFile = true;
				}
			}
			return hostBlobStore;
		}

		// Token: 0x0600AEA4 RID: 44708 RVA: 0x00464CB0 File Offset: 0x00462EB0
		private static void OnFailedStoreOperation(SPFile spFile, ErrorException e)
		{
			if (e.Error.ErrorValue == ErrorValue.CoherencyFailure || e.Error.ErrorValue == ErrorValue.StoreBusyRetryLater)
			{
				spFile.Dirty();
				return;
			}
			throw e;
		}

		// Token: 0x0600AEA5 RID: 44709 RVA: 0x00464CD8 File Offset: 0x00462ED8
		private static bool TryShortcutQueryChangesNoChanges(QueryChangesRequest requestAsQuery, FilePartitionId partitionId, SPFile spFile)
		{
			string text;
			if (requestAsQuery == null || !StsCellRequestProcessor.TryGetBsnTagFromOpaqueKnowledge(requestAsQuery, out text))
			{
				return false;
			}
			byte b = spFile.FileFragmentManager.GetFileFragmentPartition(partitionId.GuidId.ToString("D")).privateToByte();
			string bsntagForPartition = spFile.GetBSNTagForPartition(b);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(17363541U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bsn Opaque Knowledge detected in query. [PartitionId: {0}]KnowledgeTag: {1}][StoreTag: {2}]", new object[] { partitionId, text, bsntagForPartition });
			}
			bool flag;
			if (SPFile.CompareBSNTags(b, text, bsntagForPartition, out flag))
			{
				QueryTelemetry queryTelemetry = new QueryTelemetry(requestAsQuery.Input.Knowledge);
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(17363542U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "{0} for partition {1} in ShortcutQueryChanges with bsnTagMatch", new object[] { queryTelemetry, partitionId });
				}
				if (!CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() && queryTelemetry.IsTightLoopingClient(requestAsQuery.CoreRequestBatchOption.Input.TestOption))
				{
					return false;
				}
				queryTelemetry.UpdateTelemetry(requestAsQuery.CoreRequestBatchOption.Input.TestOption);
				requestAsQuery.NoChanges();
				queryTelemetry.InjectIntoOutputLearnedKnowledge(requestAsQuery);
				requestAsQuery.SetCompletedSuccessfully();
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(17363543U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Bsn Opaque Knowledge detected in query, short circuiting request. [PartitionId: {0}]", new object[] { partitionId });
				}
				return true;
			}
			else
			{
				if (!flag)
				{
					ULS.SendTraceTag(17363544U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Non incremental bsn tags detected, throwing bad knowledge. StoreBsn:{0} FileBsn:{1}", new object[] { bsntagForPartition, text });
					throw new ErrorException(new Error(ErrorValue.BadKnowledge, 0U), 0U);
				}
				return false;
			}
		}

		// Token: 0x0600AEA6 RID: 44710 RVA: 0x00464E88 File Offset: 0x00463088
		private static void AddBsnTagToOpaqueKnowledge(Request request, FilePartitionId partitionId, SPFile spFile)
		{
			ULS.SendTraceTag(17363545U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Adding bsn to Opaque Knowledge for request {0} in partition {1}", new object[]
			{
				request.ToString(),
				partitionId
			});
			byte b = spFile.FileFragmentManager.GetFileFragmentPartition(partitionId.GuidId.ToString("D")).privateToByte();
			string bsntagForPartition = spFile.GetBSNTagForPartition(b);
			AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			byte[] bytes = utf8Encoding.GetBytes(bsntagForPartition);
			atomBuilder.Write(bytes, 0, bytes.Length);
			Atom atom = atomBuilder.FinishBuild(null);
			Knowledge.Builder builder = new Knowledge.Builder();
			OpaqueKnowledge.Builder builder2 = new OpaqueKnowledge.Builder();
			builder2.SetData(SPStaticGuids.BsnOpaqueKnowledgeGuid, atom);
			builder.AddContainedKnowledge(builder2.FinishBuild());
			PutChangesRequest putChangesRequest = request as PutChangesRequest;
			QueryChangesRequest queryChangesRequest = request as QueryChangesRequest;
			if (putChangesRequest != null)
			{
				putChangesRequest.Output.ResultantKnowledge = Knowledge.Merge(putChangesRequest.Output.ResultantKnowledge, builder.FinishBuild());
				return;
			}
			if (queryChangesRequest != null)
			{
				queryChangesRequest.Output.LearnedKnowledge = Knowledge.Merge(queryChangesRequest.Output.LearnedKnowledge, builder.FinishBuild());
			}
		}

		// Token: 0x0600AEA7 RID: 44711 RVA: 0x00464FB8 File Offset: 0x004631B8
		private static bool TryGetBsnTagFromOpaqueKnowledge(QueryChangesRequest request, out string bsnTag)
		{
			bsnTag = null;
			if (request.Input.Knowledge == null)
			{
				return false;
			}
			OpaqueKnowledge containedKnowledge = request.Input.Knowledge.GetContainedKnowledge<OpaqueKnowledge>();
			if (containedKnowledge == null)
			{
				return false;
			}
			Atom data = containedKnowledge.GetData(SPStaticGuids.BsnOpaqueKnowledgeGuid);
			if (data == null)
			{
				return false;
			}
			byte[] array = new byte[data.Length];
			data.ReadIfPossible(0L, array, 0, (int)data.Length);
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			bsnTag = utf8Encoding.GetString(array);
			return true;
		}

		// Token: 0x0600AEA8 RID: 44712 RVA: 0x00465030 File Offset: 0x00463230
		private void GetContentPartitionBackingStore(VersionToken token, bool userContentEquivalentVersionOk, out HostBlobStore hostBlobStore, out IHostBlobStoreUpdateCallback updateCallback, out string etagReturn, out ulong currentStreamLength, out bool userContentEquivalentVersionReturned, out bool getHistoricalVersion)
		{
			etagReturn = string.Empty;
			hostBlobStore = null;
			bool flag = true;
			SPFileVersion spfileVersion = null;
			ulong? num = null;
			userContentEquivalentVersionReturned = false;
			getHistoricalVersion = false;
			if (token != null)
			{
				getHistoricalVersion = true;
				int num2 = 0;
				ulong num3 = 0UL;
				MajorMinorVersionToken majorMinorVersionToken = token as MajorMinorVersionToken;
				if (majorMinorVersionToken != null)
				{
					if ((long)this.m_spFile.MajorVersion == (long)((ulong)majorMinorVersionToken.Major) && (long)this.m_spFile.MinorVersion == (long)((ulong)majorMinorVersionToken.Minor))
					{
						if (this.m_spFile.DocumentLibrary == null || this.m_spFile.DocumentLibrary.EnableVersioning)
						{
							getHistoricalVersion = false;
						}
					}
					else
					{
						num2 = (int)(majorMinorVersionToken.Major * (uint)SPFile.MAX_MINORVERSION + majorMinorVersionToken.Minor);
						spfileVersion = this.m_spFile.Versions.GetVersionFromID(num2);
					}
				}
				else
				{
					BsnVersionToken bsnVersionToken = token as BsnVersionToken;
					if (bsnVersionToken == null)
					{
						throw new ErrorException(ErrorValue.InvalidVersionToken, 0U);
					}
					num3 = bsnVersionToken.BlobSequenceNumber;
					if (this.m_spFile.BlobSequenceNumber == num3)
					{
						ULS.SendTraceTag(23409500U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Provided BSN Version Token {0} matches current version. Targeting the current store.", new object[] { num3 });
						getHistoricalVersion = false;
					}
					else
					{
						spfileVersion = this.m_spFile.Versions.GetVersionFromBsn(num3);
						if (spfileVersion != null)
						{
							ULS.SendTraceTag(23409501U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Found file version {0} from BSN Version Token {1}.", new object[] { spfileVersion, num3 });
						}
						if (spfileVersion == null && userContentEquivalentVersionOk)
						{
							ULS.SendTraceTag(23409502U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Could not find file version from BSN Version Token {0}. Attempting to find content-equivalent version.", new object[] { num3 });
							spfileVersion = this.m_spFile.Versions.GetVersionFromBsnOrNextClosest(num3);
							if (spfileVersion != null)
							{
								ULS.SendTraceTag(23409503U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Found historical version {0} to be the closest to BSN Version Token {1}.", new object[] { spfileVersion, num3 });
								num = new ulong?(num3);
							}
							else if (num3 <= this.m_spFile.BlobSequenceNumber)
							{
								ULS.SendTraceTag(23409504U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Did not find a historical version closest to BSN Version Token {0}. Will check current store.", new object[] { num3 });
								getHistoricalVersion = false;
								num = new ulong?(num3);
							}
							else
							{
								ULS.SendTraceTag(23409505U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Could not find historical version, and BSN Version Token {0} is greater than SPFile BSN {1}. What does this mean?", new object[]
								{
									num3,
									this.m_spFile.BlobSequenceNumber
								});
							}
						}
					}
				}
				if (getHistoricalVersion && spfileVersion == null)
				{
					SPList documentLibrary = this.m_spFile.DocumentLibrary;
					if (documentLibrary != null)
					{
						if (!documentLibrary.EnableVersioning || documentLibrary.MajorVersionLimit == 0)
						{
							throw new ErrorException(ErrorValue.VersioningNotEnabled, 0U);
						}
						if (this.m_spFile.Versions.Count >= documentLibrary.MajorVersionLimit)
						{
							if (num2 != 0 && num2 < this.m_spFile.Versions[0].ID)
							{
								throw new ErrorException(ErrorValue.VersionTooOld, 0U);
							}
							if (num3 != 0UL && num3 < this.m_spFile.Versions[0].BlobSequenceNumber)
							{
								throw new ErrorException(ErrorValue.VersionTooOld, 0U);
							}
						}
					}
					ULS.SendTraceTag(23409506U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "No suitable version found for BSN Version Token {0}.", new object[] { num3 });
					throw new ErrorException(ErrorValue.VersionNotFound, 0U);
				}
			}
			SPFileStreamManager spfileStreamManager = new SPFileStreamManager(PartitionDefinition.Content.SqlId, this.m_spFile.Web.Site.ContentDatabase.Id, null);
			this.m_disposalEscrow.Add(spfileStreamManager);
			bool flag2 = !this.m_spFile.StreamSchema.GetCellSchemaIsGenericFda();
			if (spfileVersion != null)
			{
				hostBlobStore = new SPFileStreamHostBlobStore(spfileStreamManager.CreateStoreForDocVersion(spfileVersion), this.m_disposalEscrow, null, null);
				currentStreamLength = (ulong)spfileVersion.Length;
				flag = false;
			}
			else
			{
				hostBlobStore = this.GetCurrentContentPartitionBackingStore(spfileStreamManager, flag2, out etagReturn);
				currentStreamLength = (ulong)spfileStreamManager.GetStoreFromInputLockBytes().OldStreamLength;
			}
			if (num != null)
			{
				userContentEquivalentVersionReturned = true;
				if (!DataElementGraphOnStore.IsExtendedCoherencyVersion(hostBlobStore, num.Value))
				{
					ULS.SendTraceTag(23409507U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "The acquired store is not content-equivalent to specified BSN Version Token {0}.", new object[] { num.Value });
					throw new ErrorException(ErrorValue.VersionNotFound, 0U);
				}
			}
			updateCallback = (flag ? (hostBlobStore as SPHostBlobStore) : null);
		}

		// Token: 0x0600AEA9 RID: 44713 RVA: 0x004654C0 File Offset: 0x004636C0
		private HostBlobStore GetCurrentContentPartitionBackingStore(SPFileStreamManager spFsm, bool skipAV, out string etagReturn)
		{
			SPOpenBinaryOptions spopenBinaryOptions = SPOpenBinaryOptions.None;
			if (skipAV)
			{
				spopenBinaryOptions = (SPOpenBinaryOptions)260;
			}
			InstrumentationScope instrumentationScope = new InstrumentationScope(new ThreadTracer.Config(false, PerformanceTraceType.None, 0UL), false);
			using (PushInstrumentationScope.Push(instrumentationScope))
			{
				string text;
				this.m_spFile.OpenBinaryStream(spopenBinaryOptions, null, spFsm, out etagReturn, out text);
			}
			this.m_disposalEscrow.Add(new DisposableLockBytes(spFsm.GetInputStream()));
			return new SPFileStreamHostBlobStore(spFsm.GetStoreFromInputLockBytes(), this.m_disposalEscrow, null, null);
		}

		// Token: 0x0600AEAA RID: 44714 RVA: 0x00465550 File Offset: 0x00463750
		internal void ProcessCellRequestToAlternatePartition(Request request, FilePartitionId partitionId, bool newFile)
		{
			if (!this.m_spFile.Exists)
			{
				throw new SPException("File not found", (int)SPWin32ErrorHelper.HresultFromWin32(2U));
			}
			QueryChangesRequest queryChangesRequest = request as QueryChangesRequest;
			if (StsCellRequestProcessor.TryShortcutQueryChangesNoChanges(queryChangesRequest, partitionId, this.m_spFile))
			{
				return;
			}
			byte b = this.m_spFile.FileFragmentManager.GetFileFragmentPartition(partitionId.GuidId.ToString("D")).privateToByte();
			SPFileStreamManager spfileStreamManager = new SPFileStreamManager(b, this.m_spFile.Web.Site.ContentDatabase.Id, null);
			this.m_disposalEscrow.Add(spfileStreamManager);
			SPFileStreamStore spfileStreamStore = spfileStreamManager.CreateStoreForDoc(this.m_spFile, this.LevelOverride);
			SPFileStreamHostBlobStore spfileStreamHostBlobStore = new SPFileStreamHostBlobStore(spfileStreamStore, this.m_disposalEscrow, null, null);
			CobaltFilePartition cobaltFilePartition = new CobaltFilePartition(false, this.m_disposalEscrow);
			IntegrationUtils.ConfigureCobaltFilePartition(cobaltFilePartition, spfileStreamHostBlobStore, null, CobaltFilePartition.Schema.ShreddedCobalt, newFile, this.m_spFile.NewDocId, null, null, CobaltFilePartition.FileDataExclusion.NoExclusion, true, false, null, null);
			Roundtrip roundtrip = cobaltFilePartition.CobaltEndpoint.CreateRoundtrip();
			HostBlobStoreMetrics hostBlobStore = cobaltFilePartition.GetMetrics().HostBlobStore;
			if (hostBlobStore != null)
			{
				request.AddMetrics(hostBlobStore, false);
			}
			if (queryChangesRequest != null)
			{
				QueryChangesRequest queryChangesRequest2 = roundtrip.QueryChanges();
				CellRequestConciseLoggingMetrics metrics = queryChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>(false);
				QueryTelemetry queryTelemetry = new QueryTelemetry(queryChangesRequest.Input.Knowledge);
				ULS.SendTraceTag(17363551U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "{0} for partition {1}", new object[] { queryTelemetry, partitionId });
				if (!CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() && queryTelemetry.IsTightLoopingClient(request.CoreRequestBatchOption.Input.TestOption))
				{
					queryChangesRequest.ForceSetCompletedWithError(new Error(ErrorValue.BadKnowledge, 0U));
					if (metrics != null)
					{
						metrics.ThrottlingReason = ThrottleReason.TLoop;
					}
					ULS.SendTraceTag(22561305U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Tight Loop Client detected against alternate parition, failing request with BadKnowledge Error");
					return;
				}
				queryChangesRequest2.Input = queryChangesRequest.Input;
				queryChangesRequest2.AddMetrics(queryChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>(false), false);
				roundtrip.Execute();
				roundtrip.ThrowIfAnyError();
				queryTelemetry.UpdateTelemetry(queryChangesRequest.CoreRequestBatchOption.Input.TestOption);
				queryChangesRequest.Output = queryChangesRequest2.Output;
				if (queryChangesRequest2.CompletedSuccessfully)
				{
					request.ResponseDataElementCollection.AddDataElements(roundtrip.ResponseDataElementCollection);
					if ((queryChangesRequest2.Input.TheFilter == null || queryChangesRequest2.Input.IncludeFilteredOutInKnowledge) && !queryChangesRequest2.Output.IsPartialResult)
					{
						StsCellRequestProcessor.AddBsnTagToOpaqueKnowledge(queryChangesRequest, partitionId, this.m_spFile);
					}
					queryTelemetry.InjectIntoOutputLearnedKnowledge(queryChangesRequest);
					queryChangesRequest.SetCompletedSuccessfully();
					return;
				}
				queryChangesRequest.SetCompletedWithError(queryChangesRequest2.Error);
				return;
			}
			else
			{
				PutChangesRequest putChangesRequest = request as PutChangesRequest;
				if (putChangesRequest != null)
				{
					SPSecurity.GrantAdditionalPermissionsInScope grantAdditionalPermissionsInScope = CobaltUtils.GrantAdditionalPermissionsInScopeIfRequred(this.SpFile.EffectiveRawPermissions, putChangesRequest.PartitionId);
					using (grantAdditionalPermissionsInScope)
					{
						PutChangesRequest putChangesRequest2 = roundtrip.PutChanges();
						putChangesRequest2.Input = putChangesRequest.Input;
						putChangesRequest2.AddMetrics(putChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>(false), false);
						roundtrip.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElements(request.RequestDataElementCollection);
						roundtrip.Execute();
						roundtrip.ThrowIfAnyError();
						cobaltFilePartition.CommitChanges();
						putChangesRequest.Output = putChangesRequest2.Output;
						putChangesRequest.ResponseDataElementCollection.AddDataElements(putChangesRequest2.ResponseDataElementCollection);
						putChangesRequest.SetCompletedSuccessfully();
					}
					return;
				}
				QueryTotalDataElementSizeRequest queryTotalDataElementSizeRequest = request as QueryTotalDataElementSizeRequest;
				if (queryTotalDataElementSizeRequest != null)
				{
					QueryTotalDataElementSizeRequest queryTotalDataElementSizeRequest2 = roundtrip.QueryTotalDataElementSize();
					queryTotalDataElementSizeRequest2.Input = queryTotalDataElementSizeRequest.Input;
					queryTotalDataElementSizeRequest2.AddMetrics(queryTotalDataElementSizeRequest.GetMetrics<CellRequestConciseLoggingMetrics>(false), false);
					roundtrip.Execute();
					roundtrip.ThrowIfAnyError();
					queryTotalDataElementSizeRequest.Output = queryTotalDataElementSizeRequest2.Output;
					queryTotalDataElementSizeRequest.ResponseDataElementCollection.AddDataElements(queryTotalDataElementSizeRequest2.ResponseDataElementCollection);
					queryTotalDataElementSizeRequest.SetCompletedSuccessfully();
					return;
				}
				if (request != null)
				{
					Request request2 = roundtrip.CreateRequest(request.GetType());
					request2.CloneInputFrom(request);
					CellRequestConciseLoggingMetrics metrics2 = request.GetMetrics<CellRequestConciseLoggingMetrics>(false);
					if (metrics2 != null)
					{
						request2.AddMetrics(metrics2, false);
					}
					roundtrip.Execute();
					roundtrip.ThrowIfAnyError();
					if (request.HasSideEffects)
					{
						cobaltFilePartition.CommitChanges();
					}
					request.CloneOutputFrom(request2);
				}
				return;
			}
		}

		// Token: 0x0600AEAB RID: 44715 RVA: 0x00465978 File Offset: 0x00463B78
		public static void ProcessEditorsTableCellRequest(Request request, SPFile spFile)
		{
			if (!spFile.Exists)
			{
				throw new SPException("File not found", (int)SPWin32ErrorHelper.HresultFromWin32(2U));
			}
			QueryChangesRequest queryChangesRequest = request as QueryChangesRequest;
			PutChangesRequest putChangesRequest = request as PutChangesRequest;
			if (StsCellRequestProcessor.TryShortcutQueryChangesNoChanges(queryChangesRequest, FilePartitionId.O14EditorsTable, spFile))
			{
				return;
			}
			if (queryChangesRequest == null)
			{
				if (putChangesRequest != null)
				{
					using (DisposalEscrow disposalEscrow = new DisposalEscrow("Temporary Cell Storage"))
					{
						CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition = new CobaltTransientDataBlobPartition<EditorsTableBlob>(spFile, disposalEscrow);
						EditorsTableBlob editorsTableBlob = null;
						int i = 0;
						while (i < StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							i++;
							try
							{
								editorsTableBlob = cobaltTransientDataBlobPartition.GetCobaltBlob(true);
								editorsTableBlob.RoundtripId = request.GenericRequestBatchOption.Input.CorrelationId;
							}
							catch (ErrorException ex)
							{
								StsCellRequestProcessor.OnFailedStoreOperation(spFile, ex);
								continue;
							}
							EditorsTable editorsTable = EditorsTableUtils.DeserializeEditorsTableFromDataElementCollection(putChangesRequest.RequestDataElementCollection, putChangesRequest.Input.StorageIndexId);
							ArrayGuid arrayGuid;
							switch (EditorsTableUtils.InterpretIntendedEditorsTableAction(editorsTable, new EditorsTable(editorsTableBlob.EditorsTableAsDictionary), out arrayGuid))
							{
							case EditorsTableUtils.EditorsTableAction.AddOrRefreshMyself:
								editorsTableBlob.AddClient(arrayGuid, spFile, true, 3600U);
								break;
							case EditorsTableUtils.EditorsTableAction.RemoveMyself:
								editorsTableBlob.RemoveClient(arrayGuid, spFile);
								break;
							default:
								throw new ErrorException(new Error(ErrorValue.CoherencyFailure, 0U), 0U);
							}
							try
							{
								cobaltTransientDataBlobPartition.WriteCobaltBlob(editorsTableBlob);
							}
							catch (ErrorException ex2)
							{
								StsCellRequestProcessor.OnFailedStoreOperation(spFile, ex2);
								continue;
							}
							putChangesRequest.Output = new PutChangesRequest.OutputType
							{
								ResultantKnowledge = null
							};
							putChangesRequest.SetCompletedSuccessfully();
							return;
						}
					}
					throw new ErrorException(new Error(ErrorValue.StoreBusyRetryLater, 0U), 0U);
				}
				return;
			}
			QueryTelemetry queryTelemetry = new QueryTelemetry(queryChangesRequest.Input.Knowledge);
			ULS.SendTraceTag(17363554U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "{0} for Editors Table", new object[] { queryTelemetry });
			if (!CobaltUtils.IsFileStoreWithoutThrottlingFlightEnabled() && queryTelemetry.IsTightLoopingClient(request.CoreRequestBatchOption.Input.TestOption))
			{
				queryChangesRequest.ForceSetCompletedWithError(new Error(ErrorValue.BadKnowledge, 0U));
				queryChangesRequest.GetMetrics<CellRequestConciseLoggingMetrics>(false).ThrottlingReason = ThrottleReason.TLoop;
				ULS.SendTraceTag(22561306U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Tight Loop Client detected against Editors table, failing request with BadKnowledge Error");
				return;
			}
			using (DisposalEscrow disposalEscrow2 = new DisposalEscrow("Temporary Cell Storage"))
			{
				CobaltTransientDataBlobPartition<EditorsTableBlob> cobaltTransientDataBlobPartition2 = new CobaltTransientDataBlobPartition<EditorsTableBlob>(spFile, disposalEscrow2);
				int j = 0;
				EditorsTableBlob editorsTableBlob2 = null;
				while (j < StsCoauthRequestProcessor.c_nRetryBlobLimit)
				{
					j++;
					try
					{
						editorsTableBlob2 = cobaltTransientDataBlobPartition2.GetCobaltBlob(false);
						if (editorsTableBlob2 != null)
						{
							editorsTableBlob2.RoundtripId = request.GenericRequestBatchOption.Input.CorrelationId;
						}
						break;
					}
					catch (ErrorException ex3)
					{
						if (j == StsCoauthRequestProcessor.c_nRetryBlobLimit)
						{
							throw;
						}
						StsCellRequestProcessor.OnFailedStoreOperation(spFile, ex3);
					}
				}
				Knowledge knowledge = queryChangesRequest.Input.Knowledge;
				ulong num = ((editorsTableBlob2 == null) ? 0UL : editorsTableBlob2.Waterline);
				ulong num2 = 0UL;
				if (knowledge != null)
				{
					knowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(StaticGuids.EditorsTableWaterlineExtendedGuid, out num2);
				}
				ULS.SendTraceTag(17363585U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "EditorsTable WL: Client {0} Server {1}", new object[] { num2, num });
				if (num2 == 0UL || num != num2)
				{
					queryChangesRequest.Output = new QueryChangesRequest.OutputType();
					DataElementId dataElementId;
					EditorsTableUtils.WriteEditorsTableToDataElementCollection((editorsTableBlob2 != null) ? new EditorsTable(editorsTableBlob2.EditorsTableAsDictionary) : null, queryChangesRequest.ResponseDataElementCollection, out dataElementId);
					queryChangesRequest.Output.StorageIndexId = dataElementId;
					Knowledge.Builder builder = new Knowledge.Builder();
					WaterlineKnowledge.Builder builder2 = new WaterlineKnowledge.Builder();
					builder2.SetWaterline(StaticGuids.EditorsTableWaterlineExtendedGuid, num);
					builder.AddContainedKnowledge(builder2.FinishBuild());
					queryChangesRequest.Output.LearnedKnowledge = builder.FinishBuild();
				}
				else
				{
					queryChangesRequest.NoChanges();
				}
				StsCellRequestProcessor.AddBsnTagToOpaqueKnowledge(queryChangesRequest, FilePartitionId.O14EditorsTable, spFile);
				queryTelemetry.UpdateTelemetry(queryChangesRequest.CoreRequestBatchOption.Input.TestOption);
				queryTelemetry.InjectIntoOutputLearnedKnowledge(queryChangesRequest);
				queryChangesRequest.SetCompletedSuccessfully();
			}
		}

		// Token: 0x0600AEAC RID: 44716 RVA: 0x00465DA0 File Offset: 0x00463FA0
		internal static void ConvertSyncParamsToMetaInfo(ref object varProperties, string contentChangeUnit, string clientFileID, string isZeroByteFileOverwriteable = null, Hashtable additionalProperties = null, bool isStubFile = false)
		{
			Hashtable hashtable = new Hashtable();
			if (contentChangeUnit != null)
			{
				hashtable.Add("vti_contentchangeunit", contentChangeUnit);
			}
			else
			{
				hashtable.Add("vti_contentchangeunit", string.Empty);
			}
			if (!string.IsNullOrEmpty(clientFileID))
			{
				hashtable.Add("vti_clientid", clientFileID);
			}
			if (!string.IsNullOrEmpty(isZeroByteFileOverwriteable))
			{
				hashtable.Add("vti_ZeroByteFileIsOverwriteable", isZeroByteFileOverwriteable);
			}
			if (isStubFile)
			{
				hashtable.Add("vti_bitsstubfile", true);
			}
			if (additionalProperties != null)
			{
				foreach (object obj in additionalProperties.Keys)
				{
					if (!hashtable.ContainsKey(obj))
					{
						hashtable.Add(obj, additionalProperties[obj]);
					}
				}
			}
			SPUtility.UpdateArrayFromHashtable(ref varProperties, hashtable);
		}

		// Token: 0x170034C2 RID: 13506
		// (get) Token: 0x0600AEAD RID: 44717 RVA: 0x00465E78 File Offset: 0x00464078
		// (set) Token: 0x0600AEAE RID: 44718 RVA: 0x00465E80 File Offset: 0x00464080
		public SPFile SpFile
		{
			get
			{
				return this.m_spFile;
			}
			set
			{
				this.m_spFile = value;
			}
		}

		// Token: 0x170034C3 RID: 13507
		// (get) Token: 0x0600AEAF RID: 44719 RVA: 0x00465E89 File Offset: 0x00464089
		// (set) Token: 0x0600AEB0 RID: 44720 RVA: 0x00465E91 File Offset: 0x00464091
		public SPFileLevel? LevelOverride { get; set; }

		// Token: 0x04006406 RID: 25606
		private const uint onenoteUpgradeLockTimeoutInMinutes = 30U;

		// Token: 0x04006407 RID: 25607
		private const string zeroByteFileTagKey = "vti_ZeroByteFileIsOverwriteable";

		// Token: 0x04006408 RID: 25608
		private const string lastPutErrorValueKey = "vti_LastPutErrorValue";

		// Token: 0x04006409 RID: 25609
		private const string lastFailedPutUtcTicksKey = "vti_LastFailedPutUtcTicks";

		// Token: 0x0400640A RID: 25610
		private const string putErrorCountKey = "vti_PutErrorCount";

		// Token: 0x0400640B RID: 25611
		private const string timeOfLastOneNoteVersionCreation = "vti_TimeOfLastOneNoteVersionCreation";

		// Token: 0x0400640C RID: 25612
		public const string timeOfLastCobaltVersionCreation = "vti_TimeOfLastCobaltVersionCreation";

		// Token: 0x0400640D RID: 25613
		internal static readonly Guid DoNotSaveOneNoteUpgradeTelemetryKillSwitchId = new Guid("355aa2aa-fc3c-4663-8a4b-1c96f336c37c");

		// Token: 0x0400640E RID: 25614
		private static readonly Guid KillSwitchId = new Guid("{36454AF5-3692-4D25-927D-F64120D11AFB}");

		// Token: 0x0400640F RID: 25615
		private static readonly Guid UseSpResourcePathToDeleteThicketFolderKillSwitchId = new Guid("484daf29-f90f-4241-b2e8-8e992207265d");

		// Token: 0x04006410 RID: 25616
		private static Guid mrtStoreWaterlineSalt = new Guid("46DE661D-5AA7-4b17-8B97-3520BB89F0AA");

		// Token: 0x04006411 RID: 25617
		public static readonly DataElementId NonOdbContentId = new DataElementId(SPStaticGuids.NonOdbContent);

		// Token: 0x04006412 RID: 25618
		public static readonly Guid ProcessOneNoteClientFileIdInPutChangeRequestKillSwitch = new Guid("faba2d05-28fe-422f-80ff-d2d541dc60d2");

		// Token: 0x04006413 RID: 25619
		private SPFile m_spFile;

		// Token: 0x04006414 RID: 25620
		private DisposalEscrow m_disposalEscrow;

		// Token: 0x020010F4 RID: 4340
		private class UpgradeTelemetry
		{
			// Token: 0x0600AEB8 RID: 44728 RVA: 0x00465F04 File Offset: 0x00464104
			private static Knowledge InitializeKnowledgeWithExtendedGuid(ExtendedGuid eguid)
			{
				OpaqueKnowledge.Builder builder = new OpaqueKnowledge.Builder();
				builder.SetData(eguid, Atom.Empty);
				return new Knowledge(new ContainedKnowledge[] { builder.FinishBuild() });
			}

			// Token: 0x0600AEB9 RID: 44729 RVA: 0x00465F39 File Offset: 0x00464139
			public UpgradeTelemetry(SPFile file, DisposalEscrow escrow, bool isNew = false)
			{
				this._spFile = file;
				this._escrow = escrow;
				this.Load(isNew);
			}

			// Token: 0x0600AEBA RID: 44730 RVA: 0x00465F58 File Offset: 0x00464158
			public UpgradeTelemetry(SPFile file, StsCellRequestProcessor.UpgradeTelemetry source, DisposalEscrow escrow)
			{
				if (source == null)
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Error, "Can't clone from a null telemetry source.");
					throw new InvalidOperationException();
				}
				this._spFile = file;
				this._escrow = escrow;
				this.LastUpgradeAttemptUtcTicks = source.LastUpgradeAttemptUtcTicks;
				this.UpgradeDurationInMilliseconds = source.UpgradeDurationInMilliseconds;
				this.LastFailedAttemptUtcTicks = source.LastFailedAttemptUtcTicks;
				this.CountOfFailedAttempts = source.CountOfFailedAttempts;
				this.NonRetryableError = source.NonRetryableError;
				this.PreUpgradeKnowledge = source.PreUpgradeKnowledge;
				this.PostUpgradeKnowledge = source.PostUpgradeKnowledge;
				this.UpgradeSucceeded = source.UpgradeSucceeded;
				this._initialized = true;
			}

			// Token: 0x0600AEBB RID: 44731 RVA: 0x00465FFC File Offset: 0x004641FC
			private void Load(bool isNew)
			{
				if (!SPKillSwitch.IsActivated(StsCellRequestProcessor.DoNotSaveOneNoteUpgradeTelemetryKillSwitchId, "2/12/2018", "DoNotSaveOneNoteUpgradeTelemetry"))
				{
					this._initialized = true;
					return;
				}
				if (isNew)
				{
					this._initialized = true;
					return;
				}
				try
				{
					HostBlobStore.BlobQuery blobQuery = new HostBlobStore.BlobQuery
					{
						HostBlobId = 1UL
					};
					this.GetHostBlobStore().ExecuteQuery(new StoreQuery[] { blobQuery });
					if (blobQuery.QueriedBlob == null)
					{
						Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "No upgrade telemetry data found.");
						this.PreUpgradeKnowledge = null;
						this.PostUpgradeKnowledge = null;
					}
					else
					{
						Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Found upgrade telemetry data.");
						using (new PushIdNamespace(StsCellRequestProcessor.UpgradeTelemetry.IdNamespace))
						{
							StsCellRequestProcessor.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = StsCellRequestProcessor.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement.Read(blobQuery.QueriedBlob.Data, 0UL);
							this.LastUpgradeAttemptUtcTicks = this.LastUpgradeAttemptUtcTicks;
							this.LastFailedAttemptUtcTicks = serializedUpgradeTelemetryBlobElement.LastFailedAttemptUtcTicks;
							this.CountOfFailedAttempts = serializedUpgradeTelemetryBlobElement.CountOfFailedAttempts;
							this.PreUpgradeKnowledge = this.DeserializeKnowledge(serializedUpgradeTelemetryBlobElement.PreUpgradeKnowledge);
							this.PostUpgradeKnowledge = this.DeserializeKnowledge(serializedUpgradeTelemetryBlobElement.PostUpgradeKnowledge);
							this.NonRetryableError = serializedUpgradeTelemetryBlobElement.NonRetryableError;
						}
					}
					this._initialized = true;
				}
				catch (Exception ex)
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Info, "Failed to load upgrade telemetry data with exception {0}.", new object[] { ex.ToString() });
					this._initialized = false;
				}
			}

			// Token: 0x0600AEBC RID: 44732 RVA: 0x0046616C File Offset: 0x0046436C
			public void Save()
			{
				if (!this._initialized)
				{
					return;
				}
				try
				{
					using (new PushIdNamespace(StsCellRequestProcessor.UpgradeTelemetry.IdNamespace))
					{
						Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Saving upgrade telemetry data.");
						AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
						BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
						StsCellRequestProcessor.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = new StsCellRequestProcessor.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement
						{
							LastUpgradeAttemptUtcTicks = this.LastUpgradeAttemptUtcTicks,
							LastFailedAttemptUtcTicks = this.LastFailedAttemptUtcTicks,
							CountOfFailedAttempts = this.CountOfFailedAttempts,
							PreUpgradeKnowledge = this.SerializeKnowledge(this.PreUpgradeKnowledge),
							PostUpgradeKnowledge = this.SerializeKnowledge(this.PostUpgradeKnowledge),
							NonRetryableError = this.NonRetryableError
						};
						binarySerializationWriter.WriteStart(serializedUpgradeTelemetryBlobElement, 0);
						binarySerializationWriter.WriteEnd(serializedUpgradeTelemetryBlobElement);
						binarySerializationWriter.Flush();
						HostBlobStore.Update update = this.GetHostBlobStore().CreateUpdate(null, null);
						update.PutBlob(1UL, atomBuilder.FinishBuild(null), BlobChangeFrequency.Infrequent, BlobTag.General);
						update.Commit();
						Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Successfully saved upgrade telemetry data.");
					}
				}
				catch (Exception ex)
				{
					Log.Write(ComponentId.SharePointShreddedUpgrade, Log.Level.Verbose, "Failed to save upgrade telemetry data. {0}", new object[] { ex.ToString() });
				}
				finally
				{
					this._initialized = false;
				}
			}

			// Token: 0x0600AEBD RID: 44733 RVA: 0x004662F4 File Offset: 0x004644F4
			private HostBlobStore GetHostBlobStore()
			{
				HostBlobStore hostBlobStore;
				using (SPFileStreamManager spfileStreamManager = new SPFileStreamManager(PartitionDefinition.Telemetry.SqlId, this._spFile.Web.Site.ContentDatabase.Id, null))
				{
					if (!SPKillSwitch.IsActivated(StsCellRequestProcessor.UpgradeTelemetry.UpgradeOneNoteNoInterleavedPutsKillSwitch, "1/24/2018", "DoNotAllowInterleavedPuts"))
					{
						hostBlobStore = new SPFileStreamHostBlobStore(spfileStreamManager.CreateStoreForDoc(this._spFile, null), this._escrow, new SPFileStreamHostBlobStore.Config
						{
							AllowInterleavedPuts = false
						}, null);
					}
					else
					{
						hostBlobStore = new SPFileStreamHostBlobStore(spfileStreamManager.CreateStoreForDoc(this._spFile, null), this._escrow, new SPFileStreamHostBlobStore.Config
						{
							AllowInterleavedPuts = true
						}, null);
					}
				}
				return hostBlobStore;
			}

			// Token: 0x0600AEBE RID: 44734 RVA: 0x004663E0 File Offset: 0x004645E0
			private Atom SerializeKnowledge(Knowledge knowledge)
			{
				AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
				StreamObjectWriter streamObjectWriter = new StreamObjectWriter(atomBuilder);
				BinaryKnowledgeSerializer.Serialize(knowledge, streamObjectWriter);
				return atomBuilder.FinishBuild(null);
			}

			// Token: 0x0600AEBF RID: 44735 RVA: 0x00466414 File Offset: 0x00464614
			private Knowledge DeserializeKnowledge(Atom knowledgeAtom)
			{
				StreamObjectParser streamObjectParser = new StreamObjectParser(knowledgeAtom, 16U);
				return BinaryKnowledgeSerializer.Deserialize(streamObjectParser);
			}

			// Token: 0x170034C4 RID: 13508
			// (get) Token: 0x0600AEC0 RID: 44736 RVA: 0x00466430 File Offset: 0x00464630
			// (set) Token: 0x0600AEC1 RID: 44737 RVA: 0x00466438 File Offset: 0x00464638
			public ulong LastUpgradeAttemptUtcTicks { get; set; }

			// Token: 0x170034C5 RID: 13509
			// (get) Token: 0x0600AEC2 RID: 44738 RVA: 0x00466441 File Offset: 0x00464641
			// (set) Token: 0x0600AEC3 RID: 44739 RVA: 0x00466449 File Offset: 0x00464649
			public double UpgradeDurationInMilliseconds { get; set; }

			// Token: 0x170034C6 RID: 13510
			// (get) Token: 0x0600AEC4 RID: 44740 RVA: 0x00466452 File Offset: 0x00464652
			// (set) Token: 0x0600AEC5 RID: 44741 RVA: 0x0046645A File Offset: 0x0046465A
			public ulong LastFailedAttemptUtcTicks { get; set; }

			// Token: 0x170034C7 RID: 13511
			// (get) Token: 0x0600AEC6 RID: 44742 RVA: 0x00466463 File Offset: 0x00464663
			// (set) Token: 0x0600AEC7 RID: 44743 RVA: 0x0046646B File Offset: 0x0046466B
			public ulong CountOfFailedAttempts { get; set; }

			// Token: 0x170034C8 RID: 13512
			// (get) Token: 0x0600AEC8 RID: 44744 RVA: 0x00466474 File Offset: 0x00464674
			// (set) Token: 0x0600AEC9 RID: 44745 RVA: 0x0046647C File Offset: 0x0046467C
			public ulong NonRetryableError { get; set; }

			// Token: 0x170034C9 RID: 13513
			// (get) Token: 0x0600AECA RID: 44746 RVA: 0x00466485 File Offset: 0x00464685
			// (set) Token: 0x0600AECB RID: 44747 RVA: 0x0046648D File Offset: 0x0046468D
			public Knowledge PreUpgradeKnowledge { get; set; }

			// Token: 0x170034CA RID: 13514
			// (get) Token: 0x0600AECC RID: 44748 RVA: 0x00466496 File Offset: 0x00464696
			// (set) Token: 0x0600AECD RID: 44749 RVA: 0x0046649E File Offset: 0x0046469E
			public Knowledge PostUpgradeKnowledge { get; set; }

			// Token: 0x170034CB RID: 13515
			// (get) Token: 0x0600AECE RID: 44750 RVA: 0x004664A7 File Offset: 0x004646A7
			// (set) Token: 0x0600AECF RID: 44751 RVA: 0x004664AF File Offset: 0x004646AF
			public bool UpgradeSucceeded { get; set; }

			// Token: 0x0400641D RID: 25629
			private const ulong OneNoteUpgradeTelemetryBlobId = 1UL;

			// Token: 0x0400641E RID: 25630
			public static readonly Knowledge VersionKnowledgePostFileSchemaUpgrade = StsCellRequestProcessor.UpgradeTelemetry.InitializeKnowledgeWithExtendedGuid(SPStaticGuids.VersionIdPostFileSchemaUpgrade);

			// Token: 0x0400641F RID: 25631
			public static readonly Knowledge VersionKnowledgePostBlobStoreUpgrade = StsCellRequestProcessor.UpgradeTelemetry.InitializeKnowledgeWithExtendedGuid(SPStaticGuids.VersionIdPostBlobStoreUpgrade);

			// Token: 0x04006420 RID: 25632
			private static readonly Guid UpgradeOneNoteNoInterleavedPutsKillSwitch = new Guid("06f5fc3f-7aa2-47d3-ab3f-bed3f1e98c55");

			// Token: 0x04006421 RID: 25633
			private static readonly IdNamespace IdNamespace = new IdNamespace { 
			{
				typeof(StsCellRequestProcessor.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement),
				1
			} };

			// Token: 0x04006422 RID: 25634
			private bool _initialized;

			// Token: 0x04006423 RID: 25635
			private SPFile _spFile;

			// Token: 0x04006424 RID: 25636
			private DisposalEscrow _escrow;

			// Token: 0x020010F5 RID: 4341
			private class SerializedUpgradeTelemetryBlobElement : SerializationElementManual
			{
				// Token: 0x0600AED1 RID: 44753 RVA: 0x00466510 File Offset: 0x00464710
				public static StsCellRequestProcessor.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement Read(Atom atom, ulong offset = 0UL)
				{
					if (atom == null)
					{
						throw new ArgumentNullException();
					}
					CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom, offset, 4096);
					StsCellRequestProcessor.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement serializedUpgradeTelemetryBlobElement = new StsCellRequestProcessor.UpgradeTelemetry.SerializedUpgradeTelemetryBlobElement();
					serializedUpgradeTelemetryBlobElement.ReadFromReader(new BinarySerializationReader(cobaltBinaryReader));
					return serializedUpgradeTelemetryBlobElement;
				}

				// Token: 0x170034CC RID: 13516
				// (get) Token: 0x0600AED2 RID: 44754 RVA: 0x0046654B File Offset: 0x0046474B
				// (set) Token: 0x0600AED3 RID: 44755 RVA: 0x00466553 File Offset: 0x00464753
				public ulong LastUpgradeAttemptUtcTicks { get; set; }

				// Token: 0x170034CD RID: 13517
				// (get) Token: 0x0600AED4 RID: 44756 RVA: 0x0046655C File Offset: 0x0046475C
				// (set) Token: 0x0600AED5 RID: 44757 RVA: 0x00466564 File Offset: 0x00464764
				public ulong LastFailedAttemptUtcTicks { get; set; }

				// Token: 0x170034CE RID: 13518
				// (get) Token: 0x0600AED6 RID: 44758 RVA: 0x0046656D File Offset: 0x0046476D
				// (set) Token: 0x0600AED7 RID: 44759 RVA: 0x00466575 File Offset: 0x00464775
				public ulong CountOfFailedAttempts { get; set; }

				// Token: 0x170034CF RID: 13519
				// (get) Token: 0x0600AED8 RID: 44760 RVA: 0x0046657E File Offset: 0x0046477E
				// (set) Token: 0x0600AED9 RID: 44761 RVA: 0x00466586 File Offset: 0x00464786
				public Atom PreUpgradeKnowledge { get; set; }

				// Token: 0x170034D0 RID: 13520
				// (get) Token: 0x0600AEDA RID: 44762 RVA: 0x0046658F File Offset: 0x0046478F
				// (set) Token: 0x0600AEDB RID: 44763 RVA: 0x00466597 File Offset: 0x00464797
				public Atom PostUpgradeKnowledge { get; set; }

				// Token: 0x170034D1 RID: 13521
				// (get) Token: 0x0600AEDC RID: 44764 RVA: 0x004665A0 File Offset: 0x004647A0
				// (set) Token: 0x0600AEDD RID: 44765 RVA: 0x004665A8 File Offset: 0x004647A8
				public ulong NonRetryableError { get; set; }

				// Token: 0x0600AEDE RID: 44766 RVA: 0x004665B4 File Offset: 0x004647B4
				public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
				{
					binaryWriter.WriteBeginItemGroup(0, this.SizeItemGroup());
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.LastUpgradeAttemptUtcTicks);
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.LastFailedAttemptUtcTicks);
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.CountOfFailedAttempts);
					Atom.WriteToBinary(binaryWriter.BinaryWriter, this.PreUpgradeKnowledge);
					Atom.WriteToBinary(binaryWriter.BinaryWriter, this.PostUpgradeKnowledge);
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, this.NonRetryableError);
				}

				// Token: 0x0600AEDF RID: 44767 RVA: 0x00466634 File Offset: 0x00464834
				private ulong SizeItemGroup()
				{
					ulong num = 0UL;
					num += UInt64BinarySerializer.GetBinarySerializedSize(this.LastUpgradeAttemptUtcTicks);
					num += UInt64BinarySerializer.GetBinarySerializedSize(this.LastFailedAttemptUtcTicks);
					num += UInt64BinarySerializer.GetBinarySerializedSize(this.CountOfFailedAttempts);
					num += Atom.GetBinarySerializedSize(this.PreUpgradeKnowledge);
					num += Atom.GetBinarySerializedSize(this.PostUpgradeKnowledge);
					return num + UInt64BinarySerializer.GetBinarySerializedSize(this.NonRetryableError);
				}

				// Token: 0x0600AEE0 RID: 44768 RVA: 0x0046669C File Offset: 0x0046489C
				protected override void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup)
				{
					if (groupId != 0)
					{
						return;
					}
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.LastUpgradeAttemptUtcTicks = UInt64BinarySerializer.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.LastFailedAttemptUtcTicks = UInt64BinarySerializer.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.CountOfFailedAttempts = UInt64BinarySerializer.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.PreUpgradeKnowledge = Atom.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.PostUpgradeKnowledge = Atom.ReadFromBinary(reader);
					if (reader.LogicalPosition >= positionEndOfAttributeGroup)
					{
						return;
					}
					this.NonRetryableError = UInt64BinarySerializer.ReadFromBinary(reader);
				}
			}
		}
	}
}
