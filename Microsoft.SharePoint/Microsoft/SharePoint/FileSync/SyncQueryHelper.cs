using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003488 RID: 13448
	internal class SyncQueryHelper
	{
		// Token: 0x0601F5F8 RID: 128504 RVA: 0x00AC7448 File Offset: 0x00AC5648
		private SyncQueryHelper()
		{
		}

		// Token: 0x0601F5F9 RID: 128505 RVA: 0x00AC7450 File Offset: 0x00AC5650
		public static IChunkableQuery BuildDepth0Query(string rootFolderUrl, string rootFolderParentPath, bool foldersOnly, SPFolder folder)
		{
			if (folder == null)
			{
				return new ChunkedFileAndOrDirRefQuery(rootFolderUrl, rootFolderParentPath, foldersOnly);
			}
			return new ChunkedFolderItemsQuery(folder, foldersOnly);
		}

		// Token: 0x0601F5FA RID: 128506 RVA: 0x00AC7465 File Offset: 0x00AC5665
		public static IChunkableQuery BuildGetChildrenQuery(string parentPath)
		{
			return new ChunkedFileDirRefAllChildrenQuery(parentPath);
		}

		// Token: 0x0601F5FB RID: 128507 RVA: 0x00AC746D File Offset: 0x00AC566D
		public static IChunkableQuery BuildDepth1Query(string[] folderUrlList)
		{
			return new ChunkedFileDirRefQuery(folderUrlList);
		}

		// Token: 0x0601F5FC RID: 128508 RVA: 0x00AC7475 File Offset: 0x00AC5675
		public static IChunkableQuery BuildBulkGetByPathQuery(IEnumerable<string> folderUrlList)
		{
			return new ChunkedFileRefQuery(folderUrlList);
		}

		// Token: 0x0601F5FD RID: 128509 RVA: 0x00AC747D File Offset: 0x00AC567D
		public static IChunkableQuery BuildBulkGetByIDQuery(IEnumerable<int> itemIds)
		{
			return new ChunkedItemIdQuery(itemIds);
		}

		// Token: 0x0601F5FE RID: 128510 RVA: 0x00AC7488 File Offset: 0x00AC5688
		public static bool TryGetParentPath(string path, out string parentPath)
		{
			string text = path.Trim(new char[] { '/' });
			int num = text.LastIndexOf('/');
			if (num > 0)
			{
				parentPath = text.Substring(0, num);
				return true;
			}
			parentPath = null;
			return false;
		}

		// Token: 0x0601F5FF RID: 128511 RVA: 0x00AC74C8 File Offset: 0x00AC56C8
		private static ChunkedQueryOptions CreateQueryForView(ISyncView view, IPagingKnowledge pageKnowledge, bool recursiveAll)
		{
			return new ChunkedQueryOptions(view, pageKnowledge)
			{
				RecursiveAll = recursiveAll
			};
		}

		// Token: 0x0601F600 RID: 128512 RVA: 0x00AC7504 File Offset: 0x00AC5704
		public static IEnumerable<SyncRecordBase> ExecuteListQueryWithPaging(SPList list, IChunkableQuery chunkableQuery, IPagingKnowledge PagingKnowledge, ISyncView view, SyncRequestContext syncRequestContext = null)
		{
			ChunkedQueryOptions chunkedQueryOptions = SyncQueryHelper.CreateQueryForView(view, PagingKnowledge, true);
			ChunkedRecordAdapter chunkedRecordAdapter = new ChunkedRecordAdapter(list, chunkedQueryOptions);
			SPListItemCollection allItems = chunkedRecordAdapter.GetAllItems(chunkableQuery, 1);
			return from SPListItem listItem in allItems
				select new SyncRecord(listItem, view, false, syncRequestContext);
		}

		// Token: 0x0601F601 RID: 128513 RVA: 0x00AC757C File Offset: 0x00AC577C
		internal static IEnumerable<SyncRecordBase> ExecuteFullListQueryWithPaging(SPList list, IPagingKnowledge PagingKnowledge, ISyncView view, SyncRequestContext syncRequestContext, bool parsableFilesOnly)
		{
			ChunkedQueryOptions chunkedQueryOptions = SyncQueryHelper.CreateQueryForView(view, PagingKnowledge, true);
			chunkedQueryOptions.ParsableFilesOnly = parsableFilesOnly;
			IChunkableQuery chunkableQuery = new ChunkedAllItemsQuery(parsableFilesOnly);
			ChunkedRecordAdapter chunkedRecordAdapter = new ChunkedRecordAdapter(list, chunkedQueryOptions);
			SPListItemCollection allItems = chunkedRecordAdapter.GetAllItems(chunkableQuery, parsableFilesOnly ? 4 : 1);
			return (from SPListItem listItem in allItems
				select new SyncRecord(listItem, view, false, syncRequestContext)).ToList<SyncRecord>();
		}

		// Token: 0x0601F602 RID: 128514 RVA: 0x00AC7614 File Offset: 0x00AC5814
		public static ICollection<SyncRecordBase> ExecuteChunkedQuery(SPList list, IChunkableQuery query, ISyncView view, SyncRequestContext syncRequestContext = null)
		{
			ChunkedQueryOptions chunkedQueryOptions = SyncQueryHelper.CreateQueryForView(view, null, query.Folder == null);
			ChunkedRecordAdapter chunkedRecordAdapter = new ChunkedRecordAdapter(list, chunkedQueryOptions);
			IEnumerable<SPListItem> items = chunkedRecordAdapter.GetItems(query);
			return items.Select<SPListItem, SyncRecordBase>((SPListItem listItem) => new SyncRecord(listItem, view, false, syncRequestContext)).ToList<SyncRecordBase>();
		}

		// Token: 0x0601F603 RID: 128515 RVA: 0x00AC7674 File Offset: 0x00AC5874
		internal static void ValidateFields(SPFieldCollection fields)
		{
			if (fields != null)
			{
				foreach (object obj in fields)
				{
					SPField spfield = (SPField)obj;
					if ((spfield.Required || spfield.ValidationFormula != null) && spfield.InternalName != "FileLeafRef")
					{
						ULS.SendTraceTag(6047582U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Sync on library with required column or field with validation formula is not supported. InternalName [{0}] Required [{1}]", new object[] { spfield.InternalName, spfield.Required });
						throw new SyncNotConfiguredException(3019, "Sync on library with required column or field with validation formula is not supported.");
					}
				}
			}
		}
	}
}
