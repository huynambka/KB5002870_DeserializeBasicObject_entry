using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003480 RID: 13440
	internal abstract class QueryExecutorBase : IQueryExecutor
	{
		// Token: 0x0601F5CE RID: 128462
		public abstract SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext);

		// Token: 0x0601F5CF RID: 128463 RVA: 0x00AC4704 File Offset: 0x00AC2904
		protected IEnumerable<SyncRecordBase> GetMissingParentRecords(SPList list, SyncRecordBase rootRecord, IEnumerable<SyncRecordBase> currentResultSet, ISyncView view, bool emitPermissions, SyncRequestContext syncRequestContext)
		{
			IEnumerable<SyncRecordBase> enumerable2;
			using (new SPMonitoredScope("GetMissingParentRecords"))
			{
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
				string internalPath = rootRecord.InternalPath;
				foreach (SyncRecordBase syncRecordBase in currentResultSet)
				{
					string internalPath2 = syncRecordBase.InternalPath;
					if (!string.IsNullOrEmpty(internalPath2))
					{
						if (SyncItemType.Folder == syncRecordBase.ItemType)
						{
							dictionary[internalPath2] = true;
						}
						string text = internalPath2;
						while (SyncQueryHelper.TryGetParentPath(text, out text) && text.Length > internalPath.Length)
						{
							if (!dictionary.ContainsKey(text))
							{
								dictionary[text] = false;
							}
						}
					}
				}
				string[] array = (from kvp in dictionary
					where !kvp.Value
					select kvp.Key).ToArray<string>();
				ULS.SendTraceTag(4018263U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "GetMissingParentRecords : Found {0} Missing Paths", new object[] { array.Length });
				if (array.Length > 0)
				{
					Dictionary<string, int> dictionary2 = null;
					IEnumerable<SyncRecordBase> itemsForPaths = QueryExecutorBase.GetItemsForPaths(list, view, array, ref dictionary2, emitPermissions, syncRequestContext);
					IEnumerable<SyncRecordBase> enumerable = null;
					if (emitPermissions && itemsForPaths.Count<SyncRecordBase>() != array.Length)
					{
						enumerable = QueryExecutorBase.GetGapFolders(list, view, dictionary, array, itemsForPaths, dictionary2, syncRequestContext);
					}
					enumerable2 = ((enumerable == null) ? itemsForPaths : itemsForPaths.Concat<SyncRecordBase>(enumerable));
				}
				else
				{
					enumerable2 = new SyncRecordBase[0];
				}
			}
			return enumerable2;
		}

		// Token: 0x0601F5D0 RID: 128464 RVA: 0x00AC48E0 File Offset: 0x00AC2AE0
		private static IEnumerable<SyncRecordBase> GetGapFolders(SPList list, ISyncView view, Dictionary<string, bool> folderStatus, string[] missingPaths, IEnumerable<SyncRecordBase> missingRecords, Dictionary<string, int> pathToIdCache, SyncRequestContext syncRequestContext)
		{
			foreach (SyncRecordBase syncRecordBase in missingRecords)
			{
				folderStatus[syncRecordBase.InternalPath] = true;
			}
			string[] array = missingPaths.Where<string>((string path) => !folderStatus[path]).ToArray<string>();
			IEnumerable<SyncRecordBase> enumerable = null;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems))
			{
				using (SPWeb spweb = list.ParentWeb.Site.OpenWeb(list.ParentWeb.ID))
				{
					list = spweb.Lists[list.ID];
					enumerable = QueryExecutorBase.GetItemsForPaths(list, view, array, ref pathToIdCache, true, syncRequestContext);
					foreach (SyncRecordBase syncRecordBase2 in enumerable)
					{
						syncRecordBase2.Permissions = Permissions.None;
					}
				}
			}
			return enumerable;
		}

		// Token: 0x0601F5D1 RID: 128465 RVA: 0x00AC4A1C File Offset: 0x00AC2C1C
		private static IEnumerable<SyncRecordBase> GetItemsForPaths(SPList list, ISyncView view, string[] paths, ref Dictionary<string, int> pathToIdCache, bool emitPermissions, SyncRequestContext syncRequestContext)
		{
			IChunkableQuery chunkableQuery;
			if (list.ParentWeb.Site.ContentDatabase.SupportsSyncOptimizedGetParents)
			{
				if (!emitPermissions)
				{
					List<int> list2 = new List<int>();
					QueryExecutorBase.GetItemIdsForPathsFromDB(list, paths, null, list2);
					chunkableQuery = SyncQueryHelper.BuildBulkGetByIDQuery(list2);
				}
				else if (pathToIdCache == null)
				{
					pathToIdCache = new Dictionary<string, int>();
					QueryExecutorBase.GetItemIdsForPathsFromDB(list, paths, pathToIdCache, null);
					chunkableQuery = SyncQueryHelper.BuildBulkGetByIDQuery(pathToIdCache.Values);
				}
				else
				{
					IEnumerable<int> itemIdsForPathsFromCache = QueryExecutorBase.GetItemIdsForPathsFromCache(paths, pathToIdCache);
					chunkableQuery = SyncQueryHelper.BuildBulkGetByIDQuery(itemIdsForPathsFromCache);
				}
			}
			else
			{
				chunkableQuery = SyncQueryHelper.BuildBulkGetByPathQuery(paths);
			}
			return SyncQueryHelper.ExecuteChunkedQuery(list, chunkableQuery, view, syncRequestContext);
		}

		// Token: 0x0601F5D2 RID: 128466 RVA: 0x00AC4AA8 File Offset: 0x00AC2CA8
		private static void GetItemIdsForPathsFromDB(SPList list, string[] paths, Dictionary<string, int> pathToIdCache, IList<int> ids)
		{
			SPSite site = list.ParentWeb.Site;
			SPStoredProceduresContent.tvpTwoStringColumnsTable tvpTwoStringColumnsTable = null;
			if (paths.Length > 5000)
			{
				ULS.SendTraceTag(21284239U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Query for more than 5000 missing parents: {0}", new object[] { paths.Length });
			}
			using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_GetItemIdsForPaths(new Guid?(site.ID), out tvpTwoStringColumnsTable, new bool?(pathToIdCache != null)))
			{
				foreach (string text in paths)
				{
					int num = text.LastIndexOf('/');
					string text2 = text.Substring(0, num);
					string text3 = text.Substring(num + 1, text.Length - (num + 1));
					tvpTwoStringColumnsTable.Add(text2, text3);
				}
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (sqlDataReader.IsDBNull(0))
						{
							ULS.SendTraceTag(21547158U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Skipping item with NULL DocLibRowId in SiteId: {0}, ListId: {1}", new object[] { site.ID, list.ID });
						}
						else
						{
							int @int = sqlDataReader.GetInt32(0);
							if (pathToIdCache != null)
							{
								string @string = sqlDataReader.GetString(1);
								pathToIdCache[@string] = @int;
							}
							else
							{
								ids.Add(@int);
							}
						}
					}
				}
			}
		}

		// Token: 0x0601F5D3 RID: 128467 RVA: 0x00AC4DD8 File Offset: 0x00AC2FD8
		private static IEnumerable<int> GetItemIdsForPathsFromCache(string[] paths, Dictionary<string, int> pathToIdCache)
		{
			foreach (string path in paths)
			{
				int id = 0;
				if (pathToIdCache.TryGetValue(path, out id))
				{
					yield return id;
				}
			}
			yield break;
		}

		// Token: 0x04019C3E RID: 105534
		protected static int MaxParentRecordCount = 200;
	}
}
