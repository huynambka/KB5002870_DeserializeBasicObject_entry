using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003483 RID: 13443
	internal class SyncRecordQueryExecutor : QueryExecutorBase
	{
		// Token: 0x0601F5DC RID: 128476 RVA: 0x00AC517C File Offset: 0x00AC337C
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
			string text = null;
			SPFolder spfolder = null;
			string text2;
			SyncRecord syncRecord;
			if (syncRecordQuery.ResourcePointer != null && !syncRecordQuery.ResourcePointer.IsResourcePtrRootFolder(list))
			{
				SPListItem itemFromList = syncRecordQuery.ResourcePointer.GetItemFromList(list, syncRecordQuery.View);
				if (syncRecordQuery.ETagToMatch != null && !SyncUtils.CompareETags(syncRecordQuery.ETagToMatch, itemFromList.ETag, "SyncRecordQueryExecutor.ExecuteQuery"))
				{
					throw new SyncPreconditionFailedException(4001, string.Format(CultureInfo.InvariantCulture, "ETag of item changed: ETagToMatch:[{0}]; Current ETag:[{1}]", new object[] { syncRecordQuery.ETagToMatch, itemFromList.ETag }));
				}
				text2 = (string)itemFromList["FileRef"];
				syncRecord = new SyncRecord(itemFromList, syncRecordQuery.View, true, syncRecordQuery.ForceRecalculateHash, syncRequestContext);
				if (SPFileSystemObjectType.Folder != itemFromList.FileSystemObjectType)
				{
					flag = false;
					DocumentStream defaultStream = syncRecord.DefaultStream;
					if (defaultStream == null || defaultStream.XorHash != null)
					{
						goto IL_01BE;
					}
					try
					{
						string text3 = null;
						DocumentStream documentStream = syncRecord.ForceHashRecalcInternal(itemFromList.File, syncRecordQuery.ETagToMatch, defaultStream, out text3);
						syncRecord.DefaultStream = documentStream;
						syncRecord.ETag = text3;
						goto IL_01BE;
					}
					catch (SyncException ex)
					{
						if (ex.SyncError == 4001)
						{
							throw new SyncPreconditionFailedException(4001);
						}
						goto IL_01BE;
					}
				}
				if (!SyncQueryHelper.TryGetParentPath(text2, out text))
				{
					ULS.SendTraceTag(4485384U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecordQueryExecutor.ExecuteQuery: invalid root folder url [{0}]", new object[] { text2 });
					throw new SyncException(3005);
				}
				spfolder = itemFromList.Folder;
			}
			else
			{
				spfolder = list.RootFolder;
				text2 = list.RootFolderUrl;
				syncRecord = new SyncRecord(list, true);
			}
			IL_01BE:
			syncRecord.AttachToResult(syncQueryResults);
			if (flag)
			{
				IEnumerable<SyncRecordBase> children = this.GetChildren(list, text2, syncRecordQuery.Depth, syncRecordQuery.PageKnowledge, syncRecordQuery.View, text, syncRecordQuery.FoldersOnly, spfolder, syncRequestContext);
				foreach (SyncRecordBase syncRecordBase in children)
				{
					if (!string.Equals(syncRecordBase.InternalPath, text, StringComparison.OrdinalIgnoreCase))
					{
						syncRecordBase.AttachToResult(syncQueryResults);
					}
				}
			}
			SyncKnowledge syncKnowledge = new SyncKnowledge();
			syncKnowledge.Flags = syncRecordQuery.SyncKnowledge.Flags;
			syncKnowledge.ExternalSecurityStateToken = ((syncRequestContext != null) ? syncRequestContext.CurrentExternalSecurityStateToken : null);
			syncQueryResults.RootRecord = syncRecord;
			syncQueryResults.SyncToken = new SyncToken(syncRecordQuery.PageKnowledge, syncKnowledge);
			syncQueryResults.SyncStatus = SyncStatus.NotSet;
			return syncQueryResults;
		}

		// Token: 0x0601F5DD RID: 128477 RVA: 0x00AC545C File Offset: 0x00AC365C
		protected IEnumerable<SyncRecordBase> GetChildren(SPList list, string folderUrl, int depth, IPagingKnowledge PageKnowledge, ISyncView view, string rootFolderParentPath, bool foldersOnly, SPFolder rootFolder, SyncRequestContext syncRequestContext)
		{
			if (depth < 0 || depth > 1)
			{
				ULS.SendTraceTag(4485385U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncRecordQueryExecutor.GetChildren: depth value out of range. depth={0}", new object[] { depth });
				throw new SyncArgumentOutOfRangeException("depth");
			}
			string name = view.Name;
			IChunkableQuery chunkableQuery;
			if (depth == 0)
			{
				chunkableQuery = SyncQueryHelper.BuildDepth0Query(folderUrl, rootFolderParentPath, foldersOnly, rootFolder);
				ULS.SendTraceTag(3762075U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Executing depth 0 list query. View={0}", new object[] { name });
				return SyncQueryHelper.ExecuteChunkedQuery(list, chunkableQuery, view.SummaryView, syncRequestContext);
			}
			ULS.SendTraceTag(3762076U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Executing depth 0 list query. View={0}", new object[] { name });
			chunkableQuery = SyncQueryHelper.BuildDepth0Query(folderUrl, rootFolderParentPath, foldersOnly, rootFolder);
			IEnumerable<SyncRecordBase> enumerable = SyncQueryHelper.ExecuteChunkedQuery(list, chunkableQuery, view, syncRequestContext);
			string[] array = (from item in enumerable
				where item.ItemType == SyncItemType.Folder && !string.Equals(item.InternalPath, rootFolderParentPath, StringComparison.OrdinalIgnoreCase)
				select item.InternalPath).ToArray<string>();
			if (array.Length > 0)
			{
				IChunkableQuery chunkableQuery2 = SyncQueryHelper.BuildDepth1Query(array);
				ULS.SendTraceTag(3762077U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Executing depth 1 list query. View={0}", new object[] { name });
				IEnumerable<SyncRecordBase> enumerable2 = SyncQueryHelper.ExecuteListQueryWithPaging(list, chunkableQuery2, PageKnowledge, view.SummaryView, syncRequestContext);
				return enumerable.Concat<SyncRecordBase>(enumerable2);
			}
			return enumerable;
		}
	}
}
