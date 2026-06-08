using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal abstract class QueryExecutorBase : IQueryExecutor
{
	protected static int MaxParentRecordCount = 200;

	public abstract SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext);

	protected IEnumerable<SyncRecordBase> GetMissingParentRecords(SPList list, SyncRecordBase rootRecord, IEnumerable<SyncRecordBase> currentResultSet, ISyncView view, bool emitPermissions, SyncRequestContext syncRequestContext)
	{
		using (new SPMonitoredScope("GetMissingParentRecords"))
		{
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			string internalPath = rootRecord.InternalPath;
			foreach (SyncRecordBase item in currentResultSet)
			{
				string internalPath2 = item.InternalPath;
				if (string.IsNullOrEmpty(internalPath2))
				{
					continue;
				}
				if (SyncItemType.Folder == item.ItemType)
				{
					dictionary[internalPath2] = true;
				}
				string parentPath = internalPath2;
				while (SyncQueryHelper.TryGetParentPath(parentPath, out parentPath) && parentPath.Length > internalPath.Length)
				{
					if (!dictionary.ContainsKey(parentPath))
					{
						dictionary[parentPath] = false;
					}
				}
			}
			string[] array = (from kvp in dictionary
				where !kvp.Value
				select kvp.Key).ToArray();
			ULS.SendTraceTag(4018263u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "GetMissingParentRecords : Found {0} Missing Paths", array.Length);
			if (array.Length > 0)
			{
				Dictionary<string, int> pathToIdCache = null;
				IEnumerable<SyncRecordBase> itemsForPaths = GetItemsForPaths(list, view, array, ref pathToIdCache, emitPermissions, syncRequestContext);
				IEnumerable<SyncRecordBase> enumerable = null;
				if (emitPermissions && itemsForPaths.Count() != array.Length)
				{
					enumerable = GetGapFolders(list, view, dictionary, array, itemsForPaths, pathToIdCache, syncRequestContext);
				}
				return (enumerable == null) ? itemsForPaths : itemsForPaths.Concat(enumerable);
			}
			return new SyncRecordBase[0];
		}
	}

	private static IEnumerable<SyncRecordBase> GetGapFolders(SPList list, ISyncView view, Dictionary<string, bool> folderStatus, string[] missingPaths, IEnumerable<SyncRecordBase> missingRecords, Dictionary<string, int> pathToIdCache, SyncRequestContext syncRequestContext)
	{
		foreach (SyncRecordBase missingRecord in missingRecords)
		{
			folderStatus[missingRecord.InternalPath] = true;
		}
		string[] paths = missingPaths.Where((string path) => !folderStatus[path]).ToArray();
		IEnumerable<SyncRecordBase> enumerable = null;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems))
		{
			using SPWeb sPWeb = list.ParentWeb.Site.OpenWeb(list.ParentWeb.ID);
			list = sPWeb.Lists[list.ID];
			enumerable = GetItemsForPaths(list, view, paths, ref pathToIdCache, emitPermissions: true, syncRequestContext);
			foreach (SyncRecordBase item in enumerable)
			{
				item.Permissions = Permissions.None;
			}
			return enumerable;
		}
	}

	private static IEnumerable<SyncRecordBase> GetItemsForPaths(SPList list, ISyncView view, string[] paths, ref Dictionary<string, int> pathToIdCache, bool emitPermissions, SyncRequestContext syncRequestContext)
	{
		IChunkableQuery chunkableQuery = null;
		if (list.ParentWeb.Site.ContentDatabase.SupportsSyncOptimizedGetParents)
		{
			if (!emitPermissions)
			{
				List<int> list2 = new List<int>();
				GetItemIdsForPathsFromDB(list, paths, null, list2);
				chunkableQuery = SyncQueryHelper.BuildBulkGetByIDQuery(list2);
			}
			else if (pathToIdCache == null)
			{
				pathToIdCache = new Dictionary<string, int>();
				GetItemIdsForPathsFromDB(list, paths, pathToIdCache, null);
				chunkableQuery = SyncQueryHelper.BuildBulkGetByIDQuery(pathToIdCache.Values);
			}
			else
			{
				IEnumerable<int> itemIdsForPathsFromCache = GetItemIdsForPathsFromCache(paths, pathToIdCache);
				chunkableQuery = SyncQueryHelper.BuildBulkGetByIDQuery(itemIdsForPathsFromCache);
			}
		}
		else
		{
			chunkableQuery = SyncQueryHelper.BuildBulkGetByPathQuery(paths);
		}
		return SyncQueryHelper.ExecuteChunkedQuery(list, chunkableQuery, view, syncRequestContext);
	}

	private static void GetItemIdsForPathsFromDB(SPList list, string[] paths, Dictionary<string, int> pathToIdCache, IList<int> ids)
	{
		SPSite site = list.ParentWeb.Site;
		SPStoredProceduresContent.tvpTwoStringColumnsTable Paths = null;
		if (paths.Length > 5000)
		{
			ULS.SendTraceTag(21284239u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Query for more than 5000 missing parents: {0}", paths.Length);
		}
		using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_GetItemIdsForPaths(site.ID, out Paths, pathToIdCache != null);
		foreach (string text in paths)
		{
			int num = text.LastIndexOf('/');
			string @string = text.Substring(0, num);
			string string2 = text.Substring(num + 1, text.Length - (num + 1));
			Paths.Add(@string, string2);
		}
		using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			if (sqlDataReader.IsDBNull(0))
			{
				ULS.SendTraceTag(21547158u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Skipping item with NULL DocLibRowId in SiteId: {0}, ListId: {1}", site.ID, list.ID);
				continue;
			}
			int @int = sqlDataReader.GetInt32(0);
			if (pathToIdCache != null)
			{
				string key = sqlDataReader.GetString(1);
				pathToIdCache[key] = @int;
			}
			else
			{
				ids.Add(@int);
			}
		}
	}

	private static IEnumerable<int> GetItemIdsForPathsFromCache(string[] paths, Dictionary<string, int> pathToIdCache)
	{
		try
		{
			foreach (string path in paths)
			{
				int id = 0;
				if (pathToIdCache.TryGetValue(path, out id))
				{
					yield return id;
				}
			}
		}
		finally
		{
		}
	}
}
