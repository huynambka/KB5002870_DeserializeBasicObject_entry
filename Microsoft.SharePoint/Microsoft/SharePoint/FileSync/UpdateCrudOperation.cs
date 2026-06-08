using System;
using System.Globalization;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003445 RID: 13381
	internal class UpdateCrudOperation : CrudOperationBase
	{
		// Token: 0x0601F328 RID: 127784 RVA: 0x00ABB084 File Offset: 0x00AB9284
		public UpdateCrudOperation()
			: base(WriteMode.Update)
		{
		}

		// Token: 0x0601F329 RID: 127785 RVA: 0x00ABB08D File Offset: 0x00AB928D
		public UpdateCrudOperation(WriteMode WriteMode)
			: base(WriteMode)
		{
		}

		// Token: 0x0601F32A RID: 127786 RVA: 0x00ABB098 File Offset: 0x00AB9298
		public override SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext)
		{
			SyncQueryResults syncQueryResults = new SyncQueryResults();
			clientChange = CrudOperationBase.ValidateAndNormalizeInputs(clientChange, WriteMode.Update);
			UpdateCrudOperation.DoUpdateHandler doUpdateHandler = new UpdateCrudOperation.DoUpdateHandler(requestContext);
			SyncChange syncChange = doUpdateHandler.UpdateOperation(list, clientChange);
			UpdateCrudOperation.ValidateOperationResult(syncChange.WriteStatus, clientChange, syncChange);
			syncQueryResults.Add(syncChange);
			ULS.SendTraceTag(4801549U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperation.ExecuteCrudOperation: [Done] Item ResourceID=[{0}], SyncToken=[{1}]", new object[] { syncChange.ResourceID, syncQueryResults.SyncToken });
			return syncQueryResults;
		}

		// Token: 0x0601F32B RID: 127787 RVA: 0x00ABB10C File Offset: 0x00AB930C
		protected static WriteStatus ValidateOperationResult(WriteStatus WriteStatus, SyncChange reqChange, SyncChange resultChange)
		{
			string text = string.Empty;
			CrudUpdateType crudUpdateType = resultChange.CrudUpdateType;
			string text2 = string.Empty;
			if (reqChange.ResourceID != resultChange.ResourceID || reqChange.ItemType != resultChange.ItemType)
			{
				text = "Item";
				text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ItemType:[{0}];resultChange.ItemType:[{1}];reqChange.ResourceId:[{2}];resultChange.ResourceId:[{3}]", new object[] { reqChange.ItemType, resultChange.ItemType, reqChange.ResourceID, resultChange.ResourceID });
			}
			else if (resultChange.WriteMode != WriteMode.Update)
			{
				text = "WriteMode";
				text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.WriteMode:[{0}];resultChange.WriteMode:[{1}]", new object[] { reqChange.WriteMode, resultChange.WriteMode });
			}
			else if (resultChange.IsDeleted)
			{
				text = "IsDeleted";
			}
			else if (resultChange.DateModified.Equals(DateTime.MinValue))
			{
				text = "DateModified";
			}
			if (resultChange.WriteStatus == WriteStatus.Success && string.IsNullOrEmpty(text))
			{
				if (CrudHelper.CompareETags(reqChange, resultChange, null))
				{
					text = "MatchingETags";
				}
				if (resultChange.CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename) && string.Compare(SPResourcePath.GetDecodedUrlOrDefault(reqChange.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(resultChange.RelationshipName), StringComparison.Ordinal) != 0)
				{
					text = ((text.Length > 0) ? (text + ",RelationshipName") : (text + "RelationshipName"));
					text2 = string.Empty;
				}
				if (resultChange.CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) && string.Compare(reqChange.ParentResourceID, resultChange.ParentResourceID, StringComparison.OrdinalIgnoreCase) != 0)
				{
					text = ((text.Length > 0) ? (text + ",ParentResourceID") : (text + "ParentResourceID"));
					text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ParentResourceID:[{0}];resultChange.ParentResourceID:[{1}]", new object[] { reqChange.ParentResourceID, resultChange.ParentResourceID });
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(4317592U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperationExecutor.ValidateOperationResult: [Done] Sanity Check passed, WriteStatus [{0}]", new object[] { WriteStatus });
			}
			else
			{
				ULS.SendTraceTag(4485324U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "UpdateCrudOperationExecutor.ValidateOperationResult: [Done] Sanity Check failed, CrudUpdateType:[{0}], WriteStatus [{1}] State: [{2}], Details: {3}", new object[]
				{
					crudUpdateType,
					WriteStatus.Unknown,
					text,
					text2
				});
			}
			return resultChange.WriteStatus;
		}

		// Token: 0x02003446 RID: 13382
		protected class DoUpdateHandler
		{
			// Token: 0x1700A0C7 RID: 41159
			// (get) Token: 0x0601F32C RID: 127788 RVA: 0x00ABB389 File Offset: 0x00AB9589
			// (set) Token: 0x0601F32D RID: 127789 RVA: 0x00ABB391 File Offset: 0x00AB9591
			private SyncRequestContext SyncRequestContext { get; set; }

			// Token: 0x0601F32E RID: 127790 RVA: 0x00ABB39A File Offset: 0x00AB959A
			public DoUpdateHandler(SyncRequestContext syncRequestContext)
			{
				this.CrudUpdateType = CrudUpdateType.None;
				this.SyncRequestContext = syncRequestContext;
			}

			// Token: 0x0601F32F RID: 127791 RVA: 0x00ABB3B0 File Offset: 0x00AB95B0
			public SyncChange UpdateOperation(SPList list, SyncChange clientChange)
			{
				SyncChange syncChange = clientChange;
				string text = null;
				if (Guid.Empty != clientChange.FragmentSessionID)
				{
					using (new SPMonitoredScope("UpdateCrudOperation.DoUploadContent"))
					{
						syncChange = this.DoUploadContent(list, clientChange);
						if (syncChange.WriteStatus != WriteStatus.Success)
						{
							ULS.SendTraceTag(4317569U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperation.UpdateOperation: [DoUploadContent Error] WriteStatus [{0}]", new object[] { syncChange.WriteStatus });
							return syncChange;
						}
						text = syncChange.ETag;
						syncChange.OldETag = clientChange.ETag;
					}
				}
				if (!syncChange.IsReplay)
				{
					using (new SPMonitoredScope("UpdateCrudOperation.DoMoveAndRename"))
					{
						SyncChange syncChange2 = this.DoMoveAndRename(list, clientChange, text);
						if (syncChange2 != null)
						{
							syncChange = CrudHelper.MergeSyncChangesUploadWithRenameMove(syncChange, syncChange2);
						}
						if (syncChange.WriteStatus != WriteStatus.Success)
						{
							ULS.SendTraceTag(4317570U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperation.UpdateOperation: [DoMoveAndRename Error] WriteStatus [{0}]", new object[] { syncChange.WriteStatus });
							return syncChange;
						}
					}
				}
				ULS.SendTraceTag(4317571U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperation.UpdateOperation: [Done] WriteStatus [{0}]", new object[] { syncChange.WriteStatus });
				return syncChange;
			}

			// Token: 0x0601F330 RID: 127792 RVA: 0x00ABB5A0 File Offset: 0x00AB97A0
			private SyncChange MoveRenameSPFileSyncObject(ISPFileSyncObject fileSyncObject, SPResourcePath destinationPathAndName, string eTagBeforeMove, DateTime dateModifiedOnClient, ISyncView view, Guid originatorId, SPList list)
			{
				string eTagAfterMove = null;
				SyncUtils.LogETagExceptionHandler<ISPFileSyncObject>("MoveRenameSPFileSyncObject", eTagBeforeMove, out eTagAfterMove, ref fileSyncObject, delegate
				{
					fileSyncObject.MoveTo(destinationPathAndName, eTagBeforeMove, originatorId, out eTagAfterMove, list);
				});
				string eTagAfterUpdate = eTagAfterMove;
				if (this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateLastModifiedTime))
				{
					try
					{
						SyncUtils.LogETagExceptionHandler<ISPFileSyncObject>("MoveRenameSPFileSyncObject:LMT", eTagAfterMove, out eTagAfterUpdate, ref fileSyncObject, delegate
						{
							using (SyncUtils.ShouldSuppressNGSCFileModifiedFromLMTUpdate ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
							{
								SyncUtils.UpdateTimestamps(fileSyncObject, dateModifiedOnClient, DateTime.MinValue, eTagAfterMove, originatorId, out eTagAfterUpdate);
							}
						});
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5297350U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "UpdateCrudOperation.MoveRenameSPFileSyncObject: Best effort operation: setting last modified time on object [{0}] failed with exception: {1}", new object[] { eTagBeforeMove, ex });
					}
				}
				SyncChange syncChange = new SyncChange(fileSyncObject, view, eTagAfterUpdate);
				if (syncChange.DefaultStream != null && syncChange.DefaultStream.XorHash == null)
				{
					DocumentStream documentStream = syncChange.ForceHashRecalcOnETag((SPFile)fileSyncObject, eTagAfterUpdate, syncChange.DefaultStream);
					syncChange.DefaultStream = documentStream;
				}
				return syncChange;
			}

			// Token: 0x0601F331 RID: 127793 RVA: 0x00ABBCC4 File Offset: 0x00AB9EC4
			protected SyncChange DoMoveAndRename(SPList list, SyncChange clientChange, string chainedETag)
			{
				bool bDoAction = true;
				string ETagForTopologyChange = chainedETag ?? clientChange.ETag;
				WriteStatus writeStatus = WriteStatus.Unknown;
				ISyncView view = SyncViews.SkyDriveCrudView.Instance;
				SyncChange serverChange = clientChange;
				serverChange.WriteStatus = writeStatus;
				ISPFileSyncObject fileSyncObject = null;
				CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoMoveAndRename", list, clientChange, this.SyncRequestContext);
				CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
				{
					writeStatus = WriteStatus.AccessDenied;
					SyncChange syncChange = new SyncChange(list);
					CrudHelper.BlockRootFolderOperations(syncChange, clientChange.ResourceID, false);
					writeStatus = WriteStatus.ItemDoesNotExist;
					fileSyncObject = SPFileSyncObjectHelper.GetSPFileSyncObjectFromSyncChangeForUpdate(list.ParentWeb, clientChange);
					if (fileSyncObject == null)
					{
						throw new SyncInvalidResourceTypeException("Crud: Invalid item type.");
					}
					SPFile spfile;
					if ((spfile = fileSyncObject as SPFile) != null)
					{
						SyncUtils.ValidateCheckOutState(spfile, "DoMoveAndRename");
					}
					writeStatus = WriteStatus.ParentDidNotSucceed;
					SPFolder spfolder = fileSyncObject.ParentFolder;
					string name = fileSyncObject.Name;
					Guid guid = (string.IsNullOrEmpty(clientChange.ParentResourceID) ? spfolder.UniqueId : Guid.Parse(clientChange.ParentResourceID));
					if (spfolder.UniqueId.CompareTo(guid) != 0)
					{
						this.CrudUpdateType |= CrudUpdateType.UpdateMove;
						if (clientChange.ResourceID == clientChange.ParentResourceID)
						{
							writeStatus = WriteStatus.CycleDetected;
							throw new SyncBadRequestException("Invalid ParentResourceID; CircularDependency");
						}
						spfolder = SPFileSyncObjectHelper.GetSPFolder(list.ParentWeb, clientChange.ParentResourceID);
					}
					string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(clientChange.RelationshipName);
					if (!string.IsNullOrEmpty(decodedUrlOrDefault) && string.Compare(name, decodedUrlOrDefault, StringComparison.Ordinal) != 0)
					{
						this.CrudUpdateType |= CrudUpdateType.UpdateRename;
					}
					DateTime dateModifiedOnClient = clientChange.DateModifiedOnClient;
					if (dateModifiedOnClient != DateTime.MinValue)
					{
						this.CrudUpdateType |= CrudUpdateType.UpdateLastModifiedTime;
					}
					if (this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit) && (this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) || this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename)))
					{
						writeStatus = WriteStatus.InternalError;
						throw new SyncInvalidOperationException(4021, "Cannot update binary content and topology in the same change description");
					}
					requestContext.CrudUpdateType = this.CrudUpdateType;
					requestContext.ParentFolder = spfolder;
					TimeSpan timeSpan = TimeSpan.Zero;
					DateTime? dateTime = null;
					if (this.SyncRequestContext != null && this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) && SyncUtils.ShouldThrottleSpecialFolderOperations && !string.IsNullOrEmpty(decodedUrlOrDefault) && SyncUtils.IsSpecialFolderToThrottle(decodedUrlOrDefault))
					{
						this.SyncRequestContext.IsFrequentUpdateDetected = true;
					}
					SPFolder spfolder2;
					if (this.SyncRequestContext != null && this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) && this.ShouldCheckForFrequentMoves && (spfolder2 = fileSyncObject as SPFolder) != null)
					{
						DateTime? nextToLastTimeModified;
						dateTime = (nextToLastTimeModified = spfolder2.NextToLastTimeModified);
						if (nextToLastTimeModified != null && (timeSpan = DateTime.UtcNow - dateTime.Value) < UpdateCrudOperation.DoUpdateHandler.s_tsFolderMoveCheckDuration && timeSpan.TotalMilliseconds > 0.0)
						{
							this.SyncRequestContext.IsFrequentUpdateDetected = true;
						}
					}
					if (this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) || this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename))
					{
						writeStatus = WriteStatus.VersionNumberDoesNotMatch;
						SPResourcePath path = spfolder.Path;
						SPResourcePath spresourcePath = SPResourcePath.Concat(SPResourcePath.FromDecodedUrl(spfolder.Path.DecodedUrl.Trim(new char[] { '/' })), SPResourcePath.DirectorySeparator, clientChange.RelationshipName);
						serverChange = this.MoveRenameSPFileSyncObject(fileSyncObject, spresourcePath, ETagForTopologyChange, dateModifiedOnClient, view, clientChange.OriginatorId, list);
						writeStatus = WriteStatus.Success;
						return;
					}
					if (this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit))
					{
						serverChange = null;
						bDoAction = false;
						return;
					}
					if (this.CrudUpdateType.HasFlag(CrudUpdateType.UpdateLastModifiedTime))
					{
						string ETagAfterUpdate;
						SyncUtils.LogETagExceptionHandler<ISPFileSyncObject>("DoMoveAndRename:LMT", ETagForTopologyChange, out ETagAfterUpdate, ref fileSyncObject, delegate
						{
							using (SyncUtils.ShouldSuppressNGSCFileModifiedFromLMTUpdate ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
							{
								SyncUtils.UpdateTimestamps(fileSyncObject, dateModifiedOnClient, DateTime.MinValue, ETagForTopologyChange, clientChange.OriginatorId, out ETagAfterUpdate);
							}
						});
						serverChange = new SyncChange(fileSyncObject, view, ETagAfterUpdate);
						writeStatus = WriteStatus.Success;
						return;
					}
					writeStatus = WriteStatus.BadArgument;
					throw new SyncBadRequestException("Undefined Update Operation");
				}, delegate
				{
					if (bDoAction)
					{
						UpdateCrudOperation.DoUpdateHandler.SetRecord(list, this.CrudUpdateType, writeStatus, serverChange);
						serverChange.OldETag = ETagForTopologyChange;
					}
				});
				if (bDoAction)
				{
					ULS.SendTraceTag(4317581U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "UpdateCrudOperation.DoMoveAndRename: [Done] ResourceID=[{0}], ParentResourceID=[{1}], WriteMode=[{2}], WriteStatus=[{3}], ETag=[{4}], OriginatorId=[{5}]", new object[] { serverChange.ResourceID, serverChange.ParentResourceID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag, clientChange.OriginatorId });
				}
				return serverChange;
			}

			// Token: 0x1700A0C8 RID: 41160
			// (get) Token: 0x0601F332 RID: 127794 RVA: 0x00ABBE1D File Offset: 0x00ABA01D
			private bool ShouldCheckForFrequentMoves
			{
				get
				{
					return !SPKillSwitch.IsActivated(UpdateCrudOperation.DoUpdateHandler.s_ksIdShouldCheckForFrequentMoves, "12/27/2017", "ShouldCheckForFrequentMoves");
				}
			}

			// Token: 0x0601F333 RID: 127795 RVA: 0x00ABBF20 File Offset: 0x00ABA120
			protected SyncChange DoUploadContent(SPList list, SyncChange clientChange)
			{
				WriteStatus writeStatus = WriteStatus.Unknown;
				SyncChange serverChange = clientChange;
				this.CrudUpdateType |= CrudUpdateType.UpdateBitsCommit;
				CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoUploadContent", list, clientChange, this.SyncRequestContext);
				CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
				{
					writeStatus = WriteStatus.AccessDenied;
					SyncChange syncChange = new SyncChange(list);
					CrudHelper.BlockRootFolderOperations(syncChange, clientChange.ResourceID, false);
					writeStatus = WriteStatus.ItemDoesNotExist;
					if (clientChange.ItemType == SyncItemType.Document)
					{
						writeStatus = BitsUpload.BITs_Commit(list, clientChange, ref serverChange, this.SyncRequestContext);
						return;
					}
					ULS.SendTraceTag(4485314U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "UpdateCrudOperation.DoUploadContent: Upload Operations do not support [{0}]", new object[] { clientChange.ItemType });
					throw new SyncInvalidResourceTypeException();
				}, delegate
				{
					UpdateCrudOperation.DoUpdateHandler.SetRecord(list, this.CrudUpdateType, writeStatus, serverChange);
					serverChange.OldETag = clientChange.ETag;
				});
				ULS.SendTraceTag(4317591U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "UpdateCrudOperation.DoUploadContent: [Done] ResourceID=[{0}], ParentResourceID=[{1}], FragmentID=[{2}], WriteMode=[{3}], WriteStatus=[{4}], ETag=[{5}], DataSize[{6}], OriginatorId=[{7}]", new object[] { serverChange.ResourceID, serverChange.ParentResourceID, serverChange.FragmentSessionID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag, serverChange.DataSize, clientChange.OriginatorId });
				return serverChange;
			}

			// Token: 0x0601F334 RID: 127796 RVA: 0x00ABC058 File Offset: 0x00ABA258
			protected static void SetRecord(SPList list, CrudUpdateType CrudUpdateType, WriteStatus WriteStatus, SyncChange serverRecord)
			{
				serverRecord.CrudUpdateType = CrudUpdateType;
				serverRecord.WriteMode = WriteMode.Update;
				serverRecord.WriteStatus = WriteStatus;
				serverRecord.DateModified = list.LastItemModifiedDate;
			}

			// Token: 0x04019AB9 RID: 105145
			public CrudUpdateType CrudUpdateType;

			// Token: 0x04019ABA RID: 105146
			private static TimeSpan s_tsFolderMoveCheckDuration = new TimeSpan(0, 1, 0);

			// Token: 0x04019ABB RID: 105147
			private static Guid s_ksIdShouldCheckForFrequentMoves = new Guid("ED6CC051-4552-4F55-AB31-AA4DCAD381C0");
		}
	}
}
