using System;
using System.Globalization;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class UpdateCrudOperation : CrudOperationBase
{
	protected class DoUpdateHandler
	{
		public CrudUpdateType CrudUpdateType;

		private static TimeSpan s_tsFolderMoveCheckDuration = new TimeSpan(0, 1, 0);

		private static Guid s_ksIdShouldCheckForFrequentMoves = new Guid("ED6CC051-4552-4F55-AB31-AA4DCAD381C0");

		private SyncRequestContext SyncRequestContext { get; set; }

		private bool ShouldCheckForFrequentMoves => !SPKillSwitch.IsActivated(s_ksIdShouldCheckForFrequentMoves, "12/27/2017", "ShouldCheckForFrequentMoves");

		public DoUpdateHandler(SyncRequestContext syncRequestContext)
		{
			CrudUpdateType = CrudUpdateType.None;
			SyncRequestContext = syncRequestContext;
		}

		public SyncChange UpdateOperation(SPList list, SyncChange clientChange)
		{
			SyncChange syncChange = clientChange;
			string chainedETag = null;
			if (Guid.Empty != clientChange.FragmentSessionID)
			{
				using (new SPMonitoredScope("UpdateCrudOperation.DoUploadContent"))
				{
					syncChange = DoUploadContent(list, clientChange);
					if (syncChange.WriteStatus != WriteStatus.Success)
					{
						ULS.SendTraceTag(4317569u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperation.UpdateOperation: [DoUploadContent Error] WriteStatus [{0}]", syncChange.WriteStatus);
						return syncChange;
					}
					chainedETag = syncChange.ETag;
					syncChange.OldETag = clientChange.ETag;
				}
			}
			if (!syncChange.IsReplay)
			{
				using (new SPMonitoredScope("UpdateCrudOperation.DoMoveAndRename"))
				{
					SyncChange syncChange2 = DoMoveAndRename(list, clientChange, chainedETag);
					if (syncChange2 != null)
					{
						syncChange = CrudHelper.MergeSyncChangesUploadWithRenameMove(syncChange, syncChange2);
					}
					if (syncChange.WriteStatus != WriteStatus.Success)
					{
						ULS.SendTraceTag(4317570u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperation.UpdateOperation: [DoMoveAndRename Error] WriteStatus [{0}]", syncChange.WriteStatus);
						return syncChange;
					}
				}
			}
			ULS.SendTraceTag(4317571u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperation.UpdateOperation: [Done] WriteStatus [{0}]", syncChange.WriteStatus);
			return syncChange;
		}

		private SyncChange MoveRenameSPFileSyncObject(ISPFileSyncObject fileSyncObject, SPResourcePath destinationPathAndName, string eTagBeforeMove, DateTime dateModifiedOnClient, ISyncView view, Guid originatorId, SPList list)
		{
			string eTagAfterMove = null;
			SyncUtils.LogETagExceptionHandler("MoveRenameSPFileSyncObject", eTagBeforeMove, out eTagAfterMove, ref fileSyncObject, delegate
			{
				fileSyncObject.MoveTo(destinationPathAndName, eTagBeforeMove, originatorId, out eTagAfterMove, list);
			});
			string eTagAfterUpdate = eTagAfterMove;
			if (CrudUpdateType.HasFlag(CrudUpdateType.UpdateLastModifiedTime))
			{
				try
				{
					SyncUtils.LogETagExceptionHandler("MoveRenameSPFileSyncObject:LMT", eTagAfterMove, out eTagAfterUpdate, ref fileSyncObject, delegate
					{
						using (SyncUtils.ShouldSuppressNGSCFileModifiedFromLMTUpdate ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
						{
							SyncUtils.UpdateTimestamps(fileSyncObject, dateModifiedOnClient, DateTime.MinValue, eTagAfterMove, originatorId, out eTagAfterUpdate);
						}
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5297350u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "UpdateCrudOperation.MoveRenameSPFileSyncObject: Best effort operation: setting last modified time on object [{0}] failed with exception: {1}", eTagBeforeMove, ex);
				}
			}
			SyncChange syncChange = new SyncChange(fileSyncObject, view, eTagAfterUpdate);
			if (syncChange.DefaultStream != null && syncChange.DefaultStream.XorHash == null)
			{
				DocumentStream defaultStream = syncChange.ForceHashRecalcOnETag((SPFile)fileSyncObject, eTagAfterUpdate, syncChange.DefaultStream);
				syncChange.DefaultStream = defaultStream;
			}
			return syncChange;
		}

		protected SyncChange DoMoveAndRename(SPList list, SyncChange clientChange, string chainedETag)
		{
			bool bDoAction = true;
			string ETagForTopologyChange = chainedETag ?? clientChange.ETag;
			WriteStatus writeStatus = WriteStatus.Unknown;
			ISyncView view = SyncViews.SkyDriveCrudView.Instance;
			SyncChange serverChange = clientChange;
			serverChange.WriteStatus = writeStatus;
			ISPFileSyncObject fileSyncObject = null;
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoMoveAndRename", list, clientChange, SyncRequestContext);
			CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
			{
				writeStatus = WriteStatus.AccessDenied;
				SyncChange rootFolderRecord = new SyncChange(list);
				CrudHelper.BlockRootFolderOperations(rootFolderRecord, clientChange.ResourceID);
				writeStatus = WriteStatus.ItemDoesNotExist;
				fileSyncObject = SPFileSyncObjectHelper.GetSPFileSyncObjectFromSyncChangeForUpdate(list.ParentWeb, clientChange);
				if (fileSyncObject == null)
				{
					throw new SyncInvalidResourceTypeException("Crud: Invalid item type.");
				}
				SPFile sPFile = null;
				if (fileSyncObject is SPFile file)
				{
					SyncUtils.ValidateCheckOutState(file, "DoMoveAndRename");
				}
				writeStatus = WriteStatus.ParentDidNotSucceed;
				SPFolder sPFolder = fileSyncObject.ParentFolder;
				string name = fileSyncObject.Name;
				Guid value = (string.IsNullOrEmpty(clientChange.ParentResourceID) ? sPFolder.UniqueId : Guid.Parse(clientChange.ParentResourceID));
				if (sPFolder.UniqueId.CompareTo(value) != 0)
				{
					CrudUpdateType |= CrudUpdateType.UpdateMove;
					if (clientChange.ResourceID == clientChange.ParentResourceID)
					{
						writeStatus = WriteStatus.CycleDetected;
						throw new SyncBadRequestException("Invalid ParentResourceID; CircularDependency");
					}
					sPFolder = SPFileSyncObjectHelper.GetSPFolder(list.ParentWeb, clientChange.ParentResourceID);
				}
				string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(clientChange.RelationshipName);
				if (!string.IsNullOrEmpty(decodedUrlOrDefault) && string.Compare(name, decodedUrlOrDefault, StringComparison.Ordinal) != 0)
				{
					CrudUpdateType |= CrudUpdateType.UpdateRename;
				}
				DateTime dateModifiedOnClient = clientChange.DateModifiedOnClient;
				if (dateModifiedOnClient != DateTime.MinValue)
				{
					CrudUpdateType |= CrudUpdateType.UpdateLastModifiedTime;
				}
				if (CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit) && (CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) || CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename)))
				{
					writeStatus = WriteStatus.InternalError;
					throw new SyncInvalidOperationException(4021, "Cannot update binary content and topology in the same change description");
				}
				requestContext.CrudUpdateType = CrudUpdateType;
				requestContext.ParentFolder = sPFolder;
				SPFolder sPFolder2 = null;
				TimeSpan zero = TimeSpan.Zero;
				DateTime? dateTime = null;
				if (SyncRequestContext != null && CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) && SyncUtils.ShouldThrottleSpecialFolderOperations && !string.IsNullOrEmpty(decodedUrlOrDefault) && SyncUtils.IsSpecialFolderToThrottle(decodedUrlOrDefault))
				{
					SyncRequestContext.IsFrequentUpdateDetected = true;
				}
				if (SyncRequestContext != null && CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) && ShouldCheckForFrequentMoves && fileSyncObject is SPFolder sPFolder3)
				{
					DateTime? dateTime2 = (dateTime = sPFolder3.NextToLastTimeModified);
					if (dateTime2.HasValue && (zero = DateTime.UtcNow - dateTime.Value) < s_tsFolderMoveCheckDuration && zero.TotalMilliseconds > 0.0)
					{
						SyncRequestContext.IsFrequentUpdateDetected = true;
					}
				}
				if (!CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove) && !CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename))
				{
					if (!CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit))
					{
						if (!CrudUpdateType.HasFlag(CrudUpdateType.UpdateLastModifiedTime))
						{
							writeStatus = WriteStatus.BadArgument;
							throw new SyncBadRequestException("Undefined Update Operation");
						}
						SyncUtils.LogETagExceptionHandler("DoMoveAndRename:LMT", ETagForTopologyChange, out var ETagAfterUpdate, ref fileSyncObject, delegate
						{
							using (SyncUtils.ShouldSuppressNGSCFileModifiedFromLMTUpdate ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
							{
								SyncUtils.UpdateTimestamps(fileSyncObject, dateModifiedOnClient, DateTime.MinValue, ETagForTopologyChange, clientChange.OriginatorId, out ETagAfterUpdate);
							}
						});
						serverChange = new SyncChange(fileSyncObject, view, ETagAfterUpdate);
						writeStatus = WriteStatus.Success;
					}
					else
					{
						serverChange = null;
						bDoAction = false;
					}
				}
				else
				{
					writeStatus = WriteStatus.VersionNumberDoesNotMatch;
					_ = sPFolder.Path;
					SPResourcePath destinationPathAndName = SPResourcePath.Concat(SPResourcePath.FromDecodedUrl(sPFolder.Path.DecodedUrl.Trim('/')), SPResourcePath.DirectorySeparator, clientChange.RelationshipName);
					serverChange = MoveRenameSPFileSyncObject(fileSyncObject, destinationPathAndName, ETagForTopologyChange, dateModifiedOnClient, view, clientChange.OriginatorId, list);
					writeStatus = WriteStatus.Success;
				}
			}, delegate
			{
				if (bDoAction)
				{
					SetRecord(list, CrudUpdateType, writeStatus, serverChange);
					serverChange.OldETag = ETagForTopologyChange;
				}
			});
			if (bDoAction)
			{
				ULS.SendTraceTag(4317581u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "UpdateCrudOperation.DoMoveAndRename: [Done] ResourceID=[{0}], ParentResourceID=[{1}], WriteMode=[{2}], WriteStatus=[{3}], ETag=[{4}], OriginatorId=[{5}]", serverChange.ResourceID, serverChange.ParentResourceID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag, clientChange.OriginatorId);
			}
			return serverChange;
		}

		protected SyncChange DoUploadContent(SPList list, SyncChange clientChange)
		{
			WriteStatus writeStatus = WriteStatus.Unknown;
			SyncChange serverChange = clientChange;
			CrudUpdateType |= CrudUpdateType.UpdateBitsCommit;
			CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoUploadContent", list, clientChange, SyncRequestContext);
			CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
			{
				writeStatus = WriteStatus.AccessDenied;
				SyncChange rootFolderRecord = new SyncChange(list);
				CrudHelper.BlockRootFolderOperations(rootFolderRecord, clientChange.ResourceID);
				writeStatus = WriteStatus.ItemDoesNotExist;
				if (clientChange.ItemType == SyncItemType.Document)
				{
					writeStatus = BitsUpload.BITs_Commit(list, clientChange, ref serverChange, SyncRequestContext);
					return;
				}
				ULS.SendTraceTag(4485314u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "UpdateCrudOperation.DoUploadContent: Upload Operations do not support [{0}]", clientChange.ItemType);
				throw new SyncInvalidResourceTypeException();
			}, delegate
			{
				SetRecord(list, CrudUpdateType, writeStatus, serverChange);
				serverChange.OldETag = clientChange.ETag;
			});
			ULS.SendTraceTag(4317591u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "UpdateCrudOperation.DoUploadContent: [Done] ResourceID=[{0}], ParentResourceID=[{1}], FragmentID=[{2}], WriteMode=[{3}], WriteStatus=[{4}], ETag=[{5}], DataSize[{6}], OriginatorId=[{7}]", serverChange.ResourceID, serverChange.ParentResourceID, serverChange.FragmentSessionID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag, serverChange.DataSize, clientChange.OriginatorId);
			return serverChange;
		}

		protected static void SetRecord(SPList list, CrudUpdateType CrudUpdateType, WriteStatus WriteStatus, SyncChange serverRecord)
		{
			serverRecord.CrudUpdateType = CrudUpdateType;
			serverRecord.WriteMode = WriteMode.Update;
			serverRecord.WriteStatus = WriteStatus;
			serverRecord.DateModified = list.LastItemModifiedDate;
		}
	}

	public UpdateCrudOperation()
		: base(WriteMode.Update)
	{
	}

	public UpdateCrudOperation(WriteMode WriteMode)
		: base(WriteMode)
	{
	}

	public override SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext)
	{
		SyncQueryResults syncQueryResults = new SyncQueryResults();
		clientChange = CrudOperationBase.ValidateAndNormalizeInputs(clientChange, WriteMode.Update);
		DoUpdateHandler doUpdateHandler = new DoUpdateHandler(requestContext);
		SyncChange syncChange = doUpdateHandler.UpdateOperation(list, clientChange);
		ValidateOperationResult(syncChange.WriteStatus, clientChange, syncChange);
		syncQueryResults.Add(syncChange);
		ULS.SendTraceTag(4801549u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperation.ExecuteCrudOperation: [Done] Item ResourceID=[{0}], SyncToken=[{1}]", syncChange.ResourceID, syncQueryResults.SyncToken);
		return syncQueryResults;
	}

	protected static WriteStatus ValidateOperationResult(WriteStatus WriteStatus, SyncChange reqChange, SyncChange resultChange)
	{
		string text = string.Empty;
		CrudUpdateType crudUpdateType = resultChange.CrudUpdateType;
		string text2 = string.Empty;
		if (reqChange.ResourceID != resultChange.ResourceID || reqChange.ItemType != resultChange.ItemType)
		{
			text = "Item";
			text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ItemType:[{0}];resultChange.ItemType:[{1}];reqChange.ResourceId:[{2}];resultChange.ResourceId:[{3}]", reqChange.ItemType, resultChange.ItemType, reqChange.ResourceID, resultChange.ResourceID);
		}
		else if (resultChange.WriteMode != WriteMode.Update)
		{
			text = "WriteMode";
			text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.WriteMode:[{0}];resultChange.WriteMode:[{1}]", new object[2] { reqChange.WriteMode, resultChange.WriteMode });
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
			if (CrudHelper.CompareETags(reqChange, resultChange))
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
				text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ParentResourceID:[{0}];resultChange.ParentResourceID:[{1}]", new object[2] { reqChange.ParentResourceID, resultChange.ParentResourceID });
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(4317592u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "UpdateCrudOperationExecutor.ValidateOperationResult: [Done] Sanity Check passed, WriteStatus [{0}]", WriteStatus);
		}
		else
		{
			ULS.SendTraceTag(4485324u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "UpdateCrudOperationExecutor.ValidateOperationResult: [Done] Sanity Check failed, CrudUpdateType:[{0}], WriteStatus [{1}] State: [{2}], Details: {3}", crudUpdateType, WriteStatus.Unknown, text, text2);
		}
		return resultChange.WriteStatus;
	}
}
