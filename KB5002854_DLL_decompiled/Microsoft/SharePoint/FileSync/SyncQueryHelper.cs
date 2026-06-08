using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class SyncQueryHelper
{
	private SyncQueryHelper()
	{
	}

	public static IChunkableQuery BuildDepth0Query(string rootFolderUrl, string rootFolderParentPath, bool foldersOnly, SPFolder folder)
	{
		if (folder == null)
		{
			return new ChunkedFileAndOrDirRefQuery(rootFolderUrl, rootFolderParentPath, foldersOnly);
		}
		return new ChunkedFolderItemsQuery(folder, foldersOnly);
	}

	public static IChunkableQuery BuildGetChildrenQuery(string parentPath)
	{
		return new ChunkedFileDirRefAllChildrenQuery(parentPath);
	}

	public static IChunkableQuery BuildDepth1Query(string[] folderUrlList)
	{
		return new ChunkedFileDirRefQuery(folderUrlList);
	}

	public static IChunkableQuery BuildBulkGetByPathQuery(IEnumerable<string> folderUrlList)
	{
		return new ChunkedFileRefQuery(folderUrlList);
	}

	public static IChunkableQuery BuildBulkGetByIDQuery(IEnumerable<int> itemIds)
	{
		return new ChunkedItemIdQuery(itemIds);
	}

	public static bool TryGetParentPath(string path, out string parentPath)
	{
		string text = path.Trim('/');
		int num = text.LastIndexOf('/');
		if (num > 0)
		{
			parentPath = text.Substring(0, num);
			return true;
		}
		parentPath = null;
		return false;
	}

	private static ChunkedQueryOptions CreateQueryForView(ISyncView view, IPagingKnowledge pageKnowledge, bool recursiveAll)
	{
		ChunkedQueryOptions chunkedQueryOptions = new ChunkedQueryOptions(view, pageKnowledge);
		chunkedQueryOptions.RecursiveAll = recursiveAll;
		return chunkedQueryOptions;
	}

	public static IEnumerable<SyncRecordBase> ExecuteListQueryWithPaging(SPList list, IChunkableQuery chunkableQuery, IPagingKnowledge PagingKnowledge, ISyncView view, SyncRequestContext syncRequestContext = null)
	{
		ChunkedQueryOptions query = CreateQueryForView(view, PagingKnowledge, recursiveAll: true);
		ChunkedRecordAdapter chunkedRecordAdapter = new ChunkedRecordAdapter(list, query);
		SPListItemCollection allItems = chunkedRecordAdapter.GetAllItems(chunkableQuery);
		return from SPListItem listItem in allItems
			select new SyncRecord(listItem, view, recalcHashIfRequired: false, syncRequestContext);
	}

	internal static IEnumerable<SyncRecordBase> ExecuteFullListQueryWithPaging(SPList list, IPagingKnowledge PagingKnowledge, ISyncView view, SyncRequestContext syncRequestContext, bool parsableFilesOnly)
	{
		ChunkedQueryOptions chunkedQueryOptions = CreateQueryForView(view, PagingKnowledge, recursiveAll: true);
		chunkedQueryOptions.ParsableFilesOnly = parsableFilesOnly;
		IChunkableQuery chunkableQuery = new ChunkedAllItemsQuery(parsableFilesOnly);
		ChunkedRecordAdapter chunkedRecordAdapter = new ChunkedRecordAdapter(list, chunkedQueryOptions);
		SPListItemCollection allItems = chunkedRecordAdapter.GetAllItems(chunkableQuery, (!parsableFilesOnly) ? 1 : 4);
		return (from SPListItem listItem in allItems
			select new SyncRecord(listItem, view, recalcHashIfRequired: false, syncRequestContext)).ToList();
	}

	public static ICollection<SyncRecordBase> ExecuteChunkedQuery(SPList list, IChunkableQuery query, ISyncView view, SyncRequestContext syncRequestContext = null)
	{
		ChunkedQueryOptions query2 = CreateQueryForView(view, null, query.Folder == null);
		ChunkedRecordAdapter chunkedRecordAdapter = new ChunkedRecordAdapter(list, query2);
		IEnumerable<SPListItem> items = chunkedRecordAdapter.GetItems(query);
		return items.Select((Func<SPListItem, SyncRecordBase>)((SPListItem listItem) => new SyncRecord(listItem, view, recalcHashIfRequired: false, syncRequestContext))).ToList();
	}

	internal static void ValidateFields(SPFieldCollection fields)
	{
		if (fields == null)
		{
			return;
		}
		foreach (SPField field in fields)
		{
			if ((field.Required || field.ValidationFormula != null) && field.InternalName != "FileLeafRef")
			{
				ULS.SendTraceTag(6047582u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Sync on library with required column or field with validation formula is not supported. InternalName [{0}] Required [{1}]", field.InternalName, field.Required);
				throw new SyncNotConfiguredException(3019, "Sync on library with required column or field with validation formula is not supported.");
			}
		}
	}
}
