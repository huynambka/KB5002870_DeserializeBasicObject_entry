using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.FileSync;

internal class SyncRecordQueryExecutor : QueryExecutorBase
{
	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	public override SyncQueryResults ExecuteQuery(SPList list, ISyncQuery syncQuery, SyncRequestContext syncRequestContext)
	{
		SyncRecordQuery syncRecordQuery = (SyncRecordQuery)syncQuery;
		SyncQueryResults syncQueryResults = new SyncQueryResults();
		if (syncRequestContext != null)
		{
			syncQueryResults.EmitPermissions = syncRequestContext.EmitPermissions;
			syncQueryResults.EmitIrm = syncRequestContext.EmitIrm;
		}
		bool flag = !syncRecordQuery.ExcludeChildren;
		string parentPath = null;
		SPFolder rootFolder = null;
		string text;
		SyncRecord syncRecord;
		if (syncRecordQuery.ResourcePointer != null && !syncRecordQuery.ResourcePointer.IsResourcePtrRootFolder(list))
		{
			SPListItem itemFromList = syncRecordQuery.ResourcePointer.GetItemFromList(list, syncRecordQuery.View);
			if (syncRecordQuery.ETagToMatch != null && !SyncUtils.CompareETags(syncRecordQuery.ETagToMatch, itemFromList.ETag, "SyncRecordQueryExecutor.ExecuteQuery"))
			{
				throw new SyncPreconditionFailedException(4001, string.Format(CultureInfo.InvariantCulture, "ETag of item changed: ETagToMatch:[{0}]; Current ETag:[{1}]", new object[2] { syncRecordQuery.ETagToMatch, itemFromList.ETag }));
			}
			text = (string)itemFromList["FileRef"];
			syncRecord = new SyncRecord(itemFromList, syncRecordQuery.View, recalcHashIfRequired: true, syncRecordQuery.ForceRecalculateHash, syncRequestContext);
			if (SPFileSystemObjectType.Folder != itemFromList.FileSystemObjectType)
			{
				flag = false;
				DocumentStream defaultStream = syncRecord.DefaultStream;
				if (defaultStream != null && defaultStream.XorHash == null)
				{
					try
					{
						string outETag = null;
						DocumentStream defaultStream2 = syncRecord.ForceHashRecalcInternal(itemFromList.File, syncRecordQuery.ETagToMatch, defaultStream, out outETag);
						syncRecord.DefaultStream = defaultStream2;
						syncRecord.ETag = outETag;
					}
					catch (SyncException ex)
					{
						if (ex.SyncError == 4001)
						{
							throw new SyncPreconditionFailedException(4001);
						}
					}
				}
			}
			else
			{
				if (!SyncQueryHelper.TryGetParentPath(text, out parentPath))
				{
					ULS.SendTraceTag(4485384u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecordQueryExecutor.ExecuteQuery: invalid root folder url [{0}]", text);
					throw new SyncException(3005);
				}
				rootFolder = itemFromList.Folder;
			}
		}
		else
		{
			rootFolder = list.RootFolder;
			text = list.RootFolderUrl;
			syncRecord = new SyncRecord(list, initTotalSize: true);
		}
		syncRecord.AttachToResult(syncQueryResults);
		if (flag)
		{
			IEnumerable<SyncRecordBase> children = GetChildren(list, text, syncRecordQuery.Depth, syncRecordQuery.PageKnowledge, syncRecordQuery.View, parentPath, syncRecordQuery.FoldersOnly, rootFolder, syncRequestContext);
			foreach (SyncRecordBase item in children)
			{
				if (!string.Equals(item.InternalPath, parentPath, StringComparison.OrdinalIgnoreCase))
				{
					item.AttachToResult(syncQueryResults);
				}
			}
		}
		SyncKnowledge syncKnowledge = new SyncKnowledge();
		syncKnowledge.Flags = syncRecordQuery.SyncKnowledge.Flags;
		syncKnowledge.ExternalSecurityStateToken = syncRequestContext?.CurrentExternalSecurityStateToken;
		syncQueryResults.RootRecord = syncRecord;
		syncQueryResults.SyncToken = new SyncToken(syncRecordQuery.PageKnowledge, syncKnowledge);
		syncQueryResults.SyncStatus = SyncStatus.NotSet;
		return syncQueryResults;
	}

	protected IEnumerable<SyncRecordBase> GetChildren(SPList list, string folderUrl, int depth, IPagingKnowledge PageKnowledge, ISyncView view, string rootFolderParentPath, bool foldersOnly, SPFolder rootFolder, SyncRequestContext syncRequestContext)
	{
		if (depth < 0 || depth > 1)
		{
			ULS.SendTraceTag(4485385u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecordQueryExecutor.GetChildren: depth value out of range. depth={0}", depth);
			throw new SyncArgumentOutOfRangeException("depth");
		}
		string name = view.Name;
		IChunkableQuery query;
		if (depth == 0)
		{
			query = SyncQueryHelper.BuildDepth0Query(folderUrl, rootFolderParentPath, foldersOnly, rootFolder);
			ULS.SendTraceTag(3762075u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Executing depth 0 list query. View={0}", name);
			return SyncQueryHelper.ExecuteChunkedQuery(list, query, view.SummaryView, syncRequestContext);
		}
		ULS.SendTraceTag(3762076u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Executing depth 0 list query. View={0}", name);
		query = SyncQueryHelper.BuildDepth0Query(folderUrl, rootFolderParentPath, foldersOnly, rootFolder);
		IEnumerable<SyncRecordBase> enumerable = SyncQueryHelper.ExecuteChunkedQuery(list, query, view, syncRequestContext);
		string[] array = (from item in enumerable
			where item.ItemType == SyncItemType.Folder && !string.Equals(item.InternalPath, rootFolderParentPath, StringComparison.OrdinalIgnoreCase)
			select item.InternalPath).ToArray();
		if (array.Length > 0)
		{
			IChunkableQuery chunkableQuery = SyncQueryHelper.BuildDepth1Query(array);
			ULS.SendTraceTag(3762077u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Executing depth 1 list query. View={0}", name);
			IEnumerable<SyncRecordBase> second = SyncQueryHelper.ExecuteListQueryWithPaging(list, chunkableQuery, PageKnowledge, view.SummaryView, syncRequestContext);
			return enumerable.Concat(second);
		}
		return enumerable;
	}
}
