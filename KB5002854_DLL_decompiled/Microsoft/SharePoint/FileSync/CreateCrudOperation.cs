using System;
using System.Globalization;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class CreateCrudOperation : CrudOperationBase
{
	public CreateCrudOperation()
		: base(WriteMode.Create)
	{
	}

	public override SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext)
	{
		SyncQueryResults syncQueryResults = new SyncQueryResults();
		clientChange = CrudOperationBase.ValidateAndNormalizeInputs(clientChange, WriteMode.Create);
		SyncChange syncChange = CreateOperation(list, clientChange, requestContext);
		ValidateOperationResult(syncChange.WriteStatus, clientChange, syncChange);
		syncQueryResults.Add(syncChange);
		ULS.SendTraceTag(4317519u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CreateCrudOperation.ExecuteCrudOperation: [Done] Item ResourceID=[{0}], SyncToken=[{1}]", syncChange.ResourceID, syncQueryResults.SyncToken);
		return syncQueryResults;
	}

	protected static SyncChange CreateOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext)
	{
		SyncChange syncChange = clientChange;
		using (new SPMonitoredScope("CreateCrudOperation"))
		{
			syncChange = ((!clientChange.IsFileCopyChange) ? DoCreate(list, clientChange, requestContext) : DoCopy(list, clientChange, requestContext));
			if (syncChange.WriteStatus != WriteStatus.Success)
			{
				ULS.SendTraceTag(4317520u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CreateCrudOperation.CreateOperation: [Error] Item ResourceID=[{0}], ParentResourceID=[{1}], WriteStatus=[{2}]", syncChange.ResourceID, syncChange.ParentResourceID, syncChange.WriteStatus);
				return syncChange;
			}
		}
		ULS.SendTraceTag(4317521u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CreateCrudOperation.CreateOperation: [Done] Item ResourceID=[{0}], ParentResourceID=[{1}], WriteStatus=[{2}]", syncChange.ResourceID, syncChange.ParentResourceID, syncChange.WriteStatus);
		return syncChange;
	}

	protected static SyncChange DoCreate(SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
	{
		WriteStatus writeStatus = WriteStatus.Unknown;
		ISyncView view = SyncViews.SkyDriveCrudView.Instance;
		SyncChange serverChange = clientChange;
		CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoCreate", list, clientChange, syncRequestContext);
		CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
		{
			writeStatus = WriteStatus.AccessDenied;
			SyncChange rootFolderRecord = new SyncChange(list);
			CrudHelper.BlockRootFolderOperations(rootFolderRecord, clientChange.ParentResourceID, bMatchParentOnly: true);
			writeStatus = WriteStatus.ItemDoesNotExist;
			if (clientChange.ItemType == SyncItemType.Document)
			{
				writeStatus = WriteStatus.BadArgument;
				if (Guid.Empty != clientChange.FragmentSessionID)
				{
					writeStatus = BitsUpload.BITs_Commit(list, clientChange, ref serverChange, syncRequestContext);
				}
			}
			else
			{
				if (clientChange.ItemType != SyncItemType.Folder)
				{
					ULS.SendTraceTag(4485267u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CreateCrudOperation.Create: Operation does not support on item type: [{0}]", clientChange.ItemType);
					throw new SyncInvalidResourceTypeException("Crud: not supported item type.");
				}
				if (syncRequestContext != null && SyncUtils.ShouldThrottleSpecialFolderOperations && !string.IsNullOrEmpty(clientChange.RelationshipName.DecodedUrl) && SyncUtils.IsSpecialFolderToThrottle(clientChange.RelationshipName.DecodedUrl))
				{
					syncRequestContext.IsFrequentUpdateDetected = true;
				}
				string ETagAfterCreate;
				SPFolder folder = SPFileSyncObjectHelper.CreateSPFolder(syncRequestContext, list.ParentWeb, clientChange.ParentResourceID, clientChange.RelationshipName, clientChange.OriginatorId, out ETagAfterCreate);
				string newETag = ETagAfterCreate;
				DateTime dateModifiedOnClient = clientChange.DateModifiedOnClient;
				if (dateModifiedOnClient != DateTime.MinValue)
				{
					try
					{
						SyncUtils.LogETagExceptionHandler("DoCreate:LMT", ETagAfterCreate, out var ETagAfterUpdate, ref folder, delegate
						{
							using (SyncUtils.ShouldSuppressNGSCFileModifiedFromLMTUpdate ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
							{
								SyncUtils.UpdateTimestamps(folder, dateModifiedOnClient, DateTime.MinValue, ETagAfterCreate, clientChange.OriginatorId, out ETagAfterUpdate);
							}
							newETag = ETagAfterUpdate;
						});
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5297349u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "CreateCrudOperation.Create: Best effor operation: setting last modified time on folder [{0}] failed with exception: {1}", clientChange.ETag, ex);
					}
				}
				serverChange = new SyncChange(folder, view, newETag);
				writeStatus = WriteStatus.Success;
			}
		}, delegate
		{
			SetRecord(list, writeStatus, serverChange);
		});
		ULS.SendTraceTag(4801546u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CreateCrudOperation.Create: [Done] ResourceID=[{0}], ParentResourceID=[{1}], WriteMode=[{2}], WriteStatus=[{3}], ETag=[{4}], OriginatorId=[{5}]", serverChange.ResourceID, serverChange.ParentResourceID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag, clientChange.OriginatorId);
		return serverChange;
	}

	protected static SyncChange DoCopy(SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
	{
		WriteStatus writeStatus = WriteStatus.Unknown;
		ISyncView view = SyncViews.SkyDriveCrudView.Instance;
		SyncChange serverChange = clientChange;
		if (!list.ParentWeb.Site.ContentDatabase.SupportsSyncFileCopy)
		{
			throw new ClientSyncBadRequestException("Database does not support file copy");
		}
		ULS.SendTraceTag(21631382u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CreateCrudOperation.DoCopy: [Start] ParentResourceId=[{0}], OriginatorId=[{1}], SourceResourceId=[{2}], SourceETag=[{3}], SourceLength=[{4}]", clientChange.ParentResourceID, clientChange.OriginatorId, clientChange.DefaultStream.SourceSegment.SourceResourceId, clientChange.DefaultStream.SourceSegment.SourceETag, clientChange.DefaultStream.SourceSegment.Length);
		CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoCopy", list, clientChange, syncRequestContext);
		CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
		{
			SyncChange rootFolderRecord = new SyncChange(list);
			CrudHelper.BlockRootFolderOperations(rootFolderRecord, clientChange.ParentResourceID, bMatchParentOnly: true);
			StreamSegment sourceSegment = clientChange.DefaultStream.SourceSegment;
			SPFile sPFile = SPFileSyncObjectHelper.GetSPFile(list.ParentWeb, SyncUtils.UniqueIdFromResourceId(sourceSegment.SourceResourceId));
			if (sPFile.DocumentLibraryId != list.ID)
			{
				throw new SyncInvalidResourceTypeException("Source file is not in this library.");
			}
			if (!SyncUtils.CompareETags(sPFile.ETag, sourceSegment.SourceETag, "DoCopy"))
			{
				throw new SyncException(4001, "CreateCrudOperation.DoCopy");
			}
			if (sPFile.Length != sourceSegment.Length)
			{
				throw new SyncInvalidResourceTypeException("Source file length does not match");
			}
			SPFolder sPFolder = SPFileSyncObjectHelper.GetSPFolder(list.ParentWeb, clientChange.ParentResourceID);
			if (sPFolder.ParentListId != list.ID)
			{
				throw new SyncInvalidResourceTypeException("Destination folder is not in this library.");
			}
			SPResourcePath newUrl = SPResourcePath.Concat(SPResourcePath.FromDecodedUrl(sPFolder.Path.DecodedUrl.Trim('/')), SPResourcePath.DirectorySeparator, clientChange.RelationshipName);
			sPFile.CopyTo(newUrl, sourceSegment.SourceETag, clientChange.OriginatorId, out var newETag, list);
			writeStatus = WriteStatus.Success;
			SPFile newFile = SPFileSyncObjectHelper.GetSPFile(list.ParentWeb, clientChange.ParentResourceID, clientChange.RelationshipName);
			if (clientChange.DateModifiedOnClient != DateTime.MinValue || clientChange.DateCreatedOnClient != DateTime.MinValue)
			{
				try
				{
					SyncUtils.LogETagExceptionHandler("DoCopy:LMT", newETag, out var ETagAfterUpdate, ref newFile, delegate
					{
						using (SyncUtils.ShouldSuppressNGSCFileModifiedFromLMTUpdate ? SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression() : null)
						{
							SyncUtils.UpdateTimestamps(newFile, clientChange.DateModifiedOnClient, clientChange.DateCreatedOnClient, newETag, clientChange.OriginatorId, out ETagAfterUpdate);
						}
						newETag = ETagAfterUpdate;
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21631383u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "CreateCrudOperation.DoCopy: Setting last modified time on new file [{0}] failed with exception: {1}", newETag, ex);
				}
			}
			serverChange = new SyncChange(newFile, view, newETag);
		}, delegate
		{
			serverChange.WriteMode = WriteMode.Create;
			serverChange.WriteStatus = writeStatus;
		});
		ULS.SendTraceTag(21631384u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CreateCrudOperation.DoCopy: [Done] ResourceID=[{0}], ParentResourceID=[{1}], WriteMode=[{2}], WriteStatus=[{3}], ETag=[{4}]", serverChange.ResourceID, serverChange.ParentResourceID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag);
		return serverChange;
	}

	protected static void SetRecord(SPList list, WriteStatus WriteStatus, SyncChange serverRecord)
	{
		serverRecord.WriteMode = WriteMode.Create;
		serverRecord.WriteStatus = WriteStatus;
		serverRecord.DateModified = list.LastItemModifiedDate;
	}

	protected static WriteStatus ValidateOperationResult(WriteStatus WriteStatus, SyncChange reqChange, SyncChange resultChange)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (reqChange.WriteMode != resultChange.WriteMode || reqChange.ItemType != resultChange.ItemType)
		{
			text = "Item";
			text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.WriteMode:[{0}];resultChange.WriteMode:[{1}];reqChange.ItemType:[{2}];resultChange.ItemType:[{3}]", reqChange.WriteMode, resultChange.WriteMode, reqChange.ItemType, resultChange.ItemType);
		}
		else if (resultChange.WriteMode != WriteMode.Create)
		{
			text = "WriteMode";
			text2 = string.Format(CultureInfo.InvariantCulture, "resultChange.WriteMode:[{0}];", new object[1] { resultChange.WriteMode });
		}
		else if (resultChange.IsDeleted)
		{
			text = "IsDeleted";
		}
		if (resultChange.WriteStatus == WriteStatus.Success && string.IsNullOrEmpty(text))
		{
			if (string.IsNullOrEmpty(resultChange.ResourceID))
			{
				text = "ResourceID";
			}
			else if (string.IsNullOrEmpty(resultChange.ETag))
			{
				text = "ETag";
			}
			else if (string.Compare(SPResourcePath.GetDecodedUrlOrDefault(reqChange.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(resultChange.RelationshipName), StringComparison.Ordinal) != 0)
			{
				text = "RelationshipName";
				text2 = string.Empty;
			}
			else if (string.Compare(reqChange.ParentResourceID, resultChange.ParentResourceID, StringComparison.OrdinalIgnoreCase) != 0)
			{
				text = "ParentResourceID";
				text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ParentResourceID:[{0}];resultChange.ParentResourceID:[{1}]", new object[2] { reqChange.ParentResourceID, resultChange.ParentResourceID });
			}
			else if (resultChange.DateModified.Equals(DateTime.MinValue))
			{
				text = "DateModified";
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(4317533u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CreateCrudOperation.ValidateOperationResult: [Done] Sanity Check passed, WriteStatus [{0}]", WriteStatus);
		}
		else
		{
			ULS.SendTraceTag(4485276u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "CreateCrudOperation.ValidateOperationResult: [Done] Sanity Check failed, WriteStatus [{0}] State: [{1}]. Details: {2}", WriteStatus.Unknown, text, text2);
		}
		return resultChange.WriteStatus;
	}
}
