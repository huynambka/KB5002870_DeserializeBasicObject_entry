using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class DeleteCrudOperation : CrudOperationBase
{
	public DeleteCrudOperation(WriteMode WriteMode)
		: base(WriteMode)
	{
	}

	public override SyncQueryResults ExecuteCrudOperation(SPList list, SyncChange clientChange, SyncRequestContext requestContext)
	{
		SyncQueryResults syncQueryResults = new SyncQueryResults();
		clientChange = CrudOperationBase.ValidateAndNormalizeInputs(clientChange, clientChange.WriteMode);
		SyncChange syncChange = DeleteOperation(list, clientChange, requestContext);
		ValidateOperationResult(syncChange.WriteStatus, clientChange, syncChange);
		syncQueryResults.Add(syncChange);
		ULS.SendTraceTag(4272834u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "DeleteCrudOperation.ExecuteCrudOperation: [Done] Item ResourceID=[{0}], SyncToken=[{1}]", syncChange.ResourceID, syncQueryResults.SyncToken);
		return syncQueryResults;
	}

	protected SyncChange DeleteOperation(SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
	{
		SetRecord(list, clientChange.WriteMode, WriteStatus.Unknown, clientChange);
		using (new SPMonitoredScope("DeleteOperation.DoDelete"))
		{
			return DoDelete(list, clientChange, syncRequestContext);
		}
	}

	private SyncChange ValidateETag(SyncChange clientChange, ISPFileSyncObject obj, ISyncView view, string logText)
	{
		if (!string.IsNullOrEmpty(clientChange.ETag) && !SyncUtils.CompareETags(clientChange.ETag, obj.ETag, logText))
		{
			clientChange.ETag = obj.ETag;
			if (obj.Item.File != null)
			{
				clientChange.DateModified = obj.Item.File.TimeLastModified;
			}
			throw new SyncException(4001, "DoDelete ETag mismatch");
		}
		return new SyncChange(obj, view, clientChange.ETag);
	}

	protected SyncChange DoDelete(SPList list, SyncChange clientChange, SyncRequestContext syncRequestContext)
	{
		WriteStatus writeStatus = WriteStatus.Unknown;
		WriteMode WriteMode = clientChange.WriteMode;
		SyncChange serverChange = clientChange;
		ISyncView view = SyncViews.SkyDriveCrudView.Instance;
		string thisETag = clientChange.ETag;
		SetRecord(list, WriteMode, writeStatus, serverChange);
		CrudProcessor.RequestContext requestContext = new CrudProcessor.RequestContext("DoDelete", list, clientChange, syncRequestContext);
		CrudProcessor.ProcessChangeWithExceptionHandler(requestContext, ref writeStatus, delegate
		{
			writeStatus = WriteStatus.AccessDenied;
			SyncChange rootFolderRecord = new SyncChange(list);
			CrudHelper.BlockRootFolderOperations(rootFolderRecord, clientChange.ResourceID);
			writeStatus = WriteStatus.ItemDoesNotExist;
			if (clientChange.ItemType == SyncItemType.Document)
			{
				SPFile file = SPFileSyncObjectHelper.GetSPFile(list.ParentWeb, clientChange);
				SyncUtils.ValidateCheckOutState(file, "DoDelete");
				serverChange = ValidateETag(clientChange, file, view, "DoDelete File");
				SyncUtils.LogETagExceptionHandler("DoDelete", thisETag, out var _, ref file, delegate
				{
					file.TryRecycle(thisETag, clientChange.OriginatorId);
				});
				serverChange.ETag = thisETag;
				writeStatus = WriteStatus.Success;
			}
			else
			{
				if (clientChange.ItemType != SyncItemType.Folder)
				{
					ULS.SendTraceTag(4801547u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "DeleteCrudOperation.DoDelete: Operation does not support [{0}]", clientChange.ItemType);
					throw new SyncInvalidResourceTypeException("Crud: not supported item type.");
				}
				SPFolder folder = SPFileSyncObjectHelper.GetSPFolder(list.ParentWeb, clientChange.ResourceID);
				bool DeleteIfEmpty = clientChange.WriteMode == WriteMode.DeleteIfEmpty;
				serverChange = ValidateETag(clientChange, folder, view, "DoDelete Folder");
				if (syncRequestContext != null && SyncUtils.ShouldThrottleSpecialFolderOperations && !string.IsNullOrEmpty(folder.Name) && SyncUtils.IsSpecialFolderToThrottle(folder.Name))
				{
					syncRequestContext.IsFrequentUpdateDetected = true;
				}
				SyncUtils.LogETagExceptionHandler("DoDelete", thisETag, out var _, ref folder, delegate
				{
					folder.TryRecycle(DeleteIfEmpty, thisETag, clientChange.OriginatorId);
				});
				serverChange.ETag = thisETag;
				writeStatus = WriteStatus.Success;
			}
		}, delegate
		{
			SetRecord(list, WriteMode, writeStatus, serverChange);
		});
		ULS.SendTraceTag(4801548u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "DeleteCrudOperation.DoDelete: [Done] ResourceID=[{0}], ParentResourceID=[{1}], WriteMode=[{2}], WriteStatus=[{3}], ETag=[{4}], OriginatorId=[{5}]", serverChange.ResourceID, serverChange.ParentResourceID, serverChange.WriteMode, serverChange.WriteStatus, serverChange.ETag, clientChange.OriginatorId);
		return serverChange;
	}

	protected static void SetRecord(SPList list, WriteMode WriteMode, WriteStatus WriteStatus, SyncChange serverRecord)
	{
		if (WriteStatus == WriteStatus.Success)
		{
			serverRecord.IsDeleted = true;
		}
		else
		{
			serverRecord.IsDeleted = false;
		}
		serverRecord.WriteStatus = WriteStatus;
		serverRecord.WriteMode = WriteMode;
		serverRecord.DateModified = list.LastItemDeletedDate;
	}

	protected WriteStatus ValidateOperationResult(WriteStatus WriteStatus, SyncChange reqChange, SyncChange resultChange)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (reqChange.ResourceID != resultChange.ResourceID || reqChange.ItemType != resultChange.ItemType)
		{
			text = "Item";
			text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ItemType:[{0}];resultChange.ItemType:[{1}];reqChange.ResourceId:[{2}];resultChange.ResourceId:[{3}]", reqChange.ItemType, resultChange.ItemType, reqChange.ResourceID, resultChange.ResourceID);
		}
		else if (resultChange.WriteMode != base.WriteMode)
		{
			text = "WriteMode";
			text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.WriteMode:[{0}];resultChange.WriteMode:[{1}]", new object[2] { reqChange.WriteMode, resultChange.WriteMode });
		}
		else if (resultChange.DateModified.Equals(DateTime.MinValue))
		{
			text = "DateModified";
		}
		if (resultChange.WriteStatus == WriteStatus.Success && string.IsNullOrEmpty(text))
		{
			if (!resultChange.IsDeleted)
			{
				text = "IsDeleted";
			}
			else if (!CrudHelper.CompareETags(reqChange, resultChange))
			{
				text = "MisMatchETags";
			}
			else if (string.Compare(SPResourcePath.GetDecodedUrlOrDefault(reqChange.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(resultChange.RelationshipName), StringComparison.Ordinal) != 0)
			{
				text = "RelationshipName";
				text2 = string.Empty;
			}
			else if (string.Compare(reqChange.ParentResourceID, resultChange.ParentResourceID, StringComparison.OrdinalIgnoreCase) != 0 && !string.IsNullOrEmpty(reqChange.ParentResourceID))
			{
				text = "ParentResourceID";
				text2 = string.Format(CultureInfo.InvariantCulture, "reqChange.ParentResourceID:[{0}];resultChange.ParentResourceID:[{1}]", new object[2] { reqChange.ParentResourceID, resultChange.ParentResourceID });
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(4317535u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "DeleteCrudOperation.ValidateOperationResult: [Done] Sanity Check passed, WriteStatus [{0}]", WriteStatus);
		}
		else
		{
			ULS.SendTraceTag(4317536u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "DeleteCrudOperation.ValidateOperationResult: [Done] Sanity Check failed, WriteStatus [{0}] State: [{1}]. Details: {2}", WriteStatus.Unknown, text, text2);
		}
		return resultChange.WriteStatus;
	}
}
