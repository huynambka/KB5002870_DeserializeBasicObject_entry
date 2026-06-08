using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class CrawlDatabaseInfoAccessor
{
	private SearchServiceApplication ssa;

	internal CrawlDatabaseInfoAccessor(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		this.ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
		if ((SPPersistedObject)(object)this.ssa == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Cloned search service application was null.");
		}
	}

	public static void RefreshCrawlDatabaseInfo(SearchServiceApplication ssa)
	{
		CrawlLog crawlLog = new CrawlLog(ssa);
		Dictionary<Guid, CrawlDatabaseInfo> crawlDatabaseInfo = crawlLog.GetCrawlDatabaseInfo();
		CrawlDatabaseInfoAccessor crawlDatabaseInfoAccessor = new CrawlDatabaseInfoAccessor(ssa);
		crawlDatabaseInfoAccessor.SetCrawlDatabaseInfo(crawlDatabaseInfo);
	}

	public Dictionary<Guid, CrawlDatabaseInfo> GetCrawlDatabaseInfo()
	{
		string cmdText = "proc_MSS_GetCrawlPartitionSizes";
		Dictionary<Guid, CrawlDatabaseInfo> dictionary = new Dictionary<Guid, CrawlDatabaseInfo>();
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = GetAdminSqlSession().ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(0);
				int int2 = sqlDataReader.GetInt32(1);
				string partitionName = sqlDataReader.GetString(2);
				Guid guid = sqlDataReader.GetGuid(3);
				string text = sqlDataReader.GetString(4);
				string hostName = sqlDataReader.GetString(5);
				int int3 = sqlDataReader.GetInt32(6);
				if (!ssa.CrawlStores.Contains(guid))
				{
					ULS.SendTraceTag(2228674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlDatabaseInfoAccessor.GetCrawlDatabaseInfo:  MSSCrawlPartitionSizes contained a row for partition {0} containing {1} documents on crawl store {2} ({3}), but the search service application does not contain this crawl store. It it likely that this crawl store has been deleted but the cache has not yet been updated.", @int, int3, text, guid);
					continue;
				}
				if (!dictionary.ContainsKey(guid))
				{
					CrawlDatabaseInfo value = new CrawlDatabaseInfo(guid, text);
					dictionary.Add(guid, value);
				}
				CrawlDatabasePartitionInfo partition = new CrawlDatabasePartitionInfo(int2, @int, partitionName, hostName, int3);
				dictionary[guid].AddPartition(partition);
			}
		}
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			if (!dictionary.ContainsKey(item.Id))
			{
				CrawlDatabaseInfo value2 = new CrawlDatabaseInfo(item.Id, item.Name);
				dictionary.Add(item.Id, value2);
			}
		}
		return dictionary;
	}

	public void SetCrawlDatabaseInfo(Dictionary<Guid, CrawlDatabaseInfo> crawlDatabaseInfo)
	{
		ClearCrawlDatabaseInfo();
		foreach (KeyValuePair<Guid, CrawlDatabaseInfo> item in crawlDatabaseInfo)
		{
			Guid key = item.Key;
			if (ssa.CrawlStores == null)
			{
				throw new InvalidOperationException($"The search service application {((SPPersistedObject)ssa).Id} crawl store collection was null.");
			}
			if (!ssa.CrawlStores.Contains(key))
			{
				throw new InvalidOperationException($"The search service application {((SPPersistedObject)ssa).Id} crawl store collection does not contain crawl store with ID {key}.");
			}
			string name = ssa.CrawlStores[key].Name;
			foreach (CrawlDatabasePartitionInfo partition in item.Value.Partitions)
			{
				SetCrawlPartitionInfo(key, name, partition);
			}
		}
	}

	public void ClearCrawlDatabaseInfo()
	{
		string cmdText = "proc_MSS_ClearCrawlPartitionSizes";
		ULS.SendTraceTag(2228677u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PartitionMover.ClearPartitionSplitState:  Clearing all cached crawl stoer partition sizes for SSA {0}.", ((SPPersistedObject)ssa).Id);
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		GetAdminSqlSession().ExecuteNonQuery(sqlCommand);
	}

	private void SetCrawlPartitionInfo(Guid crawlStoreID, string crawlStoreName, CrawlDatabasePartitionInfo crawlPartitionInfo)
	{
		string cmdText = "proc_MSS_SetCrawlPartitionSize";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PartitionID", SqlDbType.Int).Value = crawlPartitionInfo.ID;
		sqlCommand.Parameters.Add("@MasterPartitionID", SqlDbType.Int).Value = crawlPartitionInfo.MasterPartitionID;
		sqlCommand.Parameters.Add("@MasterPartitionName", SqlDbType.NVarChar).Value = crawlPartitionInfo.Name;
		sqlCommand.Parameters.Add("@CrawlStoreID", SqlDbType.UniqueIdentifier).Value = crawlStoreID;
		sqlCommand.Parameters.Add("@CrawlStoreName", SqlDbType.NVarChar).Value = crawlStoreName;
		sqlCommand.Parameters.Add("@HostName", SqlDbType.NVarChar).Value = crawlPartitionInfo.HostName;
		sqlCommand.Parameters.Add("@DocumentCount", SqlDbType.Int).Value = crawlPartitionInfo.DocumentCount;
		GetAdminSqlSession().ExecuteNonQuery(sqlCommand);
	}

	private SqlSession GetAdminSqlSession()
	{
		return ssa.SearchAdminDatabase.SqlSession;
	}
}
