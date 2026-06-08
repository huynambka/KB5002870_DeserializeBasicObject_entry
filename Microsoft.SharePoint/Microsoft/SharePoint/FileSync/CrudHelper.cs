using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003447 RID: 13383
	internal class CrudHelper
	{
		// Token: 0x0601F336 RID: 127798 RVA: 0x00ABC099 File Offset: 0x00ABA299
		private CrudHelper()
		{
		}

		// Token: 0x0601F337 RID: 127799 RVA: 0x00ABC0A1 File Offset: 0x00ABA2A1
		public static bool CompareETags(SyncChange clientRecord, SyncChange serverRecord, string LogText = null)
		{
			return SyncUtils.CompareETags(clientRecord.ETag, serverRecord.ETag, LogText);
		}

		// Token: 0x0601F338 RID: 127800 RVA: 0x00ABC0B8 File Offset: 0x00ABA2B8
		public static void BlockRootFolderOperations(SyncChange rootFolderRecord, string ResourceID, bool bMatchParentOnly = false)
		{
			if (bMatchParentOnly)
			{
				if (ResourceID == rootFolderRecord.ParentResourceID)
				{
					ULS.SendTraceTag(4801555U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CrudHelper.BlockRootFolderOperations: Illegal RootFolderParent operation: ResourceID [{0}]", new object[] { ResourceID });
					throw new SyncInvalidRootFolderOperationException();
				}
				return;
			}
			else
			{
				if (ResourceID == rootFolderRecord.ResourceID || ResourceID == rootFolderRecord.ParentResourceID)
				{
					ULS.SendTraceTag(4801556U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "CrudHelper.BlockRootFolderOperations: Illegal RootFolder or RootFolderParent operation: ResourceID [{0}]", new object[] { ResourceID });
					throw new SyncInvalidRootFolderOperationException();
				}
				return;
			}
		}

		// Token: 0x0601F339 RID: 127801 RVA: 0x00ABC144 File Offset: 0x00ABA344
		public static bool IsListReadOnly(SPList list)
		{
			if (list != null && list.ParentWeb.Site.ReadOnly)
			{
				ULS.SendTraceTag(4801557U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "CrudHelper.IsListReadOnly: {0} is marked Readonly", new object[] { SyncUtils.ToString(list.ID) });
				return true;
			}
			return false;
		}

		// Token: 0x0601F33A RID: 127802 RVA: 0x00ABC198 File Offset: 0x00ABA398
		public static SyncChange MergeSyncChangesUploadWithRenameMove(SyncChange UploadChange, SyncChange RenameMoveChange)
		{
			if (!UploadChange.CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit))
			{
				return RenameMoveChange;
			}
			DocumentStream defaultStream = UploadChange.DefaultStream;
			DocumentStream defaultStream2 = RenameMoveChange.DefaultStream;
			string text;
			string text2;
			byte[] array;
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
			DocumentStream documentStream = new DocumentStream(defaultStream.Name, text, text2, defaultStream.Size, array, defaultStream.WriteValidationToken);
			RenameMoveChange.ResetDocumentStreams();
			RenameMoveChange.DefaultStream = documentStream;
			return RenameMoveChange;
		}

		// Token: 0x0601F33B RID: 127803 RVA: 0x00ABC248 File Offset: 0x00ABA448
		public static void ValidateChangeBatchOrderOfOperations(List<SyncChange> inboundSyncChanges, List<SyncRecordBase> outboundSyncRecords)
		{
			if (inboundSyncChanges.Count != outboundSyncRecords.Count)
			{
				ULS.SendTraceTag(5572575U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudHelper.ValidateChangeBatchOrderOfOperations: ItemCountMistmatch - InCount[{0}]], outCount[{1}]", new object[] { inboundSyncChanges.Count, outboundSyncRecords.Count });
				throw new SyncException(500, "ValidateChangeBatchOrderOfOperations: ItemCountMismatch");
			}
			int count = inboundSyncChanges.Count;
			for (int i = 0; i < count; i++)
			{
				SyncChange syncChange = inboundSyncChanges.ElementAt<SyncChange>(i);
				SyncChange syncChange2 = outboundSyncRecords.ElementAt<SyncRecordBase>(i) as SyncChange;
				if (syncChange2 == null)
				{
					ULS.SendTraceTag(5572576U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudHelper.ValidateChangeBatchOrderOfOperations: Null SyncChange. Index:[{0}], inSyncChange[ResourceId:{1}; ParentResourceId:{2}; WriteMode:{3}]", new object[] { i, syncChange.ResourceID, syncChange.ParentResourceID, syncChange.WriteMode });
					throw new SyncException(500, "ValidateChangeBatchOrderOfOperations: Null SyncChange");
				}
				if ((syncChange.WriteMode == WriteMode.Create && string.Compare(SPResourcePath.GetDecodedUrlOrDefault(syncChange.RelationshipName), SPResourcePath.GetDecodedUrlOrDefault(syncChange2.RelationshipName), StringComparison.OrdinalIgnoreCase) != 0) || (syncChange.WriteMode != WriteMode.Create && string.Compare(syncChange.ResourceID, syncChange2.ResourceID, StringComparison.OrdinalIgnoreCase) != 0))
				{
					ULS.SendTraceTag(5572577U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudHelper.ValidateChangeBatchOrderOfOperations: ItemOrderOfOperationsMistmatch - inWriteMode[{0}], outWriteMode[{1}], WriteStatus[{2}], inResourceId[{3}], outResourceId[{4}], inParentResourceId[{5}], outParentResourceId[{6}]", new object[] { syncChange.WriteMode, syncChange2.WriteMode, syncChange2.WriteStatus, syncChange.ResourceID, syncChange2.ResourceID, syncChange.ParentResourceID, syncChange2.ParentResourceID });
					throw new SyncException(500, "ValidateChangeBatchOrderOfOperations: ItemOrderOfOperationsMistmatch!!!");
				}
				if (syncChange2.WriteStatus == WriteStatus.Success && syncChange2.WriteMode != WriteMode.Delete && syncChange2.WriteMode != WriteMode.DeleteIfEmpty && (syncChange2.WriteMode != WriteMode.Create || !string.IsNullOrEmpty(syncChange.ETag)) && SyncUtils.CompareETags(syncChange.ETag, syncChange2.ETag, null))
				{
					ULS.SendTraceTag(5572578U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CrudHelper.ValidateChangeBatchOrderOfOperations: ETagMatchAfterChangeBatch - inWriteMode[{0}], outWriteMode[{1}], WriteStatus[{2}], inResourceId[{3}], outResourceId[{4}], inETag[{5}], outETag[{6}]", new object[] { syncChange.WriteMode, syncChange2.WriteMode, syncChange2.WriteStatus, syncChange.ResourceID, syncChange2.ResourceID, syncChange.ETag, syncChange2.ETag });
					throw new SyncException(500, "ValidateChangeBatchOrderOfOperations: ETag did not bump");
				}
			}
		}
	}
}
