using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class CrudHelper
{
	private CrudHelper()
	{
	}

	public static bool CompareETags(SyncChange clientRecord, SyncChange serverRecord, string LogText = null)
	{
		return SyncUtils.CompareETags(clientRecord.ETag, serverRecord.ETag, LogText);
	}

	public static void BlockRootFolderOperations(SyncChange rootFolderRecord, string ResourceID, bool bMatchParentOnly = false)
	{
		if (bMatchParentOnly)
		{
			if (ResourceID == rootFolderRecord.ParentResourceID)
			{
				ULS.SendTraceTag(4801555u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CrudHelper.BlockRootFolderOperations: Illegal RootFolderParent operation: ResourceID [{0}]", ResourceID);
				throw new SyncInvalidRootFolderOperationException();
			}
		}
		else if (ResourceID == rootFolderRecord.ResourceID || ResourceID == rootFolderRecord.ParentResourceID)
		{
			ULS.SendTraceTag(4801556u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CrudHelper.BlockRootFolderOperations: Illegal RootFolder or RootFolderParent operation: ResourceID [{0}]", ResourceID);
			throw new SyncInvalidRootFolderOperationException();
		}
	}

	public static bool IsListReadOnly(SPList list)
	{
		if (list != null && list.ParentWeb.Site.ReadOnly)
		{
			ULS.SendTraceTag(4801557u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CrudHelper.IsListReadOnly: {0} is marked Readonly", SyncUtils.ToString(list.ID));
			return true;
		}
		return false;
	}

	public static SyncChange MergeSyncChangesUploadWithRenameMove(SyncChange UploadChange, SyncChange RenameMoveChange)
	{
		if (!UploadChange.CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit))
		{
			return RenameMoveChange;
		}
		DocumentStream defaultStream = UploadChange.DefaultStream;
		DocumentStream defaultStream2 = RenameMoveChange.DefaultStream;
		byte[] array = null;
		string text = null;
		string text2 = null;
		if (RenameMoveChange.WriteStatus == WriteStatus.Success)
		{
			text = defaultStream2.MimeType;
			text2 = defaultStream2.PreAuthURL;
			array = ((defaultStream2.XorHash != null) ? defaultStream2.XorHash : defaultStream.XorHash);
		}
		else
		{
			text = defaultStream.MimeType;
			text2 = defaultStream.PreAuthURL;
			array = defaultStream.XorHash;
		}
		DocumentStream defaultStream3 = new DocumentStream(defaultStream.Name, text, text2, defaultStream.Size, array, defaultStream.WriteValidationToken);
		RenameMoveChange.ResetDocumentStreams();
		RenameMoveChange.DefaultStream = defaultStream3;
		return RenameMoveChange;
	}

	public static void ValidateChangeBatchOrderOfOperations(List<SyncChange> inboundSyncChanges, List<SyncRecordBase> outboundSyncRecords)
	{
		if (inboundSyncChanges.Count != outboundSyncRecords.Count)
		{
			ULS.SendTraceTag(5572575u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudHelper.ValidateChangeBatchOrderOfOperations: ItemCountMistmatch - InCount[{0}]], outCount[{1}]", inboundSyncChanges.Count, outboundSyncRecords.Count);
			throw new SyncException(500, "ValidateChangeBatchOrderOfOperations: ItemCountMismatch");
		}
		int count = inboundSyncChanges.Count;
		for (int i = 0; i < count; i++)
		{
			SyncChange syncChange = inboundSyncChanges.ElementAt(i);
			if (!(outboundSyncRecords.ElementAt(i) is SyncChange syncChange2))
			{
				ULS.SendTraceTag(5572576u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudHelper.ValidateChangeBatchOrderOfOperations: Null SyncChange. Index:[{0}], inSyncChange[ResourceId:{1}; ParentResourceId:{2}; WriteMode:{3}]", i, syncChange.ResourceID, syncChange.ParentResourceID, syncChange.WriteMode);
				throw new SyncException(500, "ValidateChangeBatchOrderOfOperations: Null SyncChange");
			}
			if ((syncChange.WriteMode == WriteMode.Create && string.Compare(SPResourcePath.GetDecodedUrlOrDefault(syncChange.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(syncChange2.RelationshipName), StringComparison.OrdinalIgnoreCase) != 0) || (syncChange.WriteMode != WriteMode.Create && string.Compare(syncChange.ResourceID, syncChange2.ResourceID, StringComparison.OrdinalIgnoreCase) != 0))
			{
				ULS.SendTraceTag(5572577u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudHelper.ValidateChangeBatchOrderOfOperations: ItemOrderOfOperationsMistmatch - inWriteMode[{0}], outWriteMode[{1}], WriteStatus[{2}], inResourceId[{3}], outResourceId[{4}], inParentResourceId[{5}], outParentResourceId[{6}]", syncChange.WriteMode, syncChange2.WriteMode, syncChange2.WriteStatus, syncChange.ResourceID, syncChange2.ResourceID, syncChange.ParentResourceID, syncChange2.ParentResourceID);
				throw new SyncException(500, "ValidateChangeBatchOrderOfOperations: ItemOrderOfOperationsMistmatch!!!");
			}
			if (syncChange2.WriteStatus == WriteStatus.Success && syncChange2.WriteMode != WriteMode.Delete && syncChange2.WriteMode != WriteMode.DeleteIfEmpty && (syncChange2.WriteMode != WriteMode.Create || !string.IsNullOrEmpty(syncChange.ETag)) && SyncUtils.CompareETags(syncChange.ETag, syncChange2.ETag))
			{
				ULS.SendTraceTag(5572578u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudHelper.ValidateChangeBatchOrderOfOperations: ETagMatchAfterChangeBatch - inWriteMode[{0}], outWriteMode[{1}], WriteStatus[{2}], inResourceId[{3}], outResourceId[{4}], inETag[{5}], outETag[{6}]", syncChange.WriteMode, syncChange2.WriteMode, syncChange2.WriteStatus, syncChange.ResourceID, syncChange2.ResourceID, syncChange.ETag, syncChange2.ETag);
				throw new SyncException(500, "ValidateChangeBatchOrderOfOperations: ETag did not bump");
			}
		}
	}
}
