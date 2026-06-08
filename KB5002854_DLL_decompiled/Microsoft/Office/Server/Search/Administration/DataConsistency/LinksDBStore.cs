using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Search.Analytics;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public class LinksDBStore : IContentStore
{
	private const int ROWS_TO_FETCH = 1000000;

	private SearchServiceApplication ssa;

	private LinksDBStoreFilter filter;

	private readonly long ExternalUrlStartingId = 4294967296L;

	public string Name => string.Concat("LinksDB [", filter, "]");

	public long StartId
	{
		get
		{
			if (filter != LinksDBStoreFilter.IndexedExternalUrls)
			{
				return 0L;
			}
			return ExternalUrlStartingId;
		}
	}

	public LinksDBStore(SearchServiceApplication ssa, LinksDBStoreFilter filter)
	{
		this.ssa = ssa;
		this.filter = filter;
	}

	public long[] GetDocIds(long fromDocId)
	{
		if (filter == LinksDBStoreFilter.IndexedExternalUrls)
		{
			return GetExternalUrlsDocIds(fromDocId).ToArray();
		}
		throw new NotSupportedException("LinksDBStore does not support quering n number of document identifiers for filter type [ " + filter.ToString() + " ]");
	}

	public long[] GetDocIds(long fromDocId, long toDocId)
	{
		if (filter == LinksDBStoreFilter.IndexedExternalUrls)
		{
			return GetExternalUrlsDocIds(fromDocId, toDocId).ToArray();
		}
		if (filter == LinksDBStoreFilter.Everything)
		{
			SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(ssa);
			return searchAnalyticsApi.GetDocIds(fromDocId, toDocId);
		}
		throw new NotSupportedException("LinksDBStore does not support range quering document identifiers for filter type [ " + filter.ToString() + " ]");
	}

	private List<long> GetExternalUrlsDocIds(long fromDocId)
	{
		List<long> list = new List<long>();
		string cmdText = $"IF ( EXISTS ( SELECT * FROM sys.tables WHERE name = 'MSSCPStatus_v1') )\r\n                                        BEGIN\r\n                                            SELECT TOP {1000000} [InternalID]  \r\n                                            FROM [dbo].[MSSCPStatus_v1]  \r\n                                            WHERE ([InternalID]  >= @FromDocId) AND [Status] = 3 ORDER BY [InternalID]  \r\n                                        END";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@FromDocId", fromDocId);
			foreach (LinksStore item in (IEnumerable<LinksStore>)ssa.LinksStores)
			{
				using SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					list.Add((long)sqlDataReader[0]);
				}
			}
		}
		list.Sort();
		return list;
	}

	private List<long> GetExternalUrlsDocIds(long fromDocId, long toDocId)
	{
		List<long> list = new List<long>();
		if (toDocId < fromDocId)
		{
			throw new ArgumentException("LinkDBStore : The argument toDocId can not be lower than fromDocId.");
		}
		string cmdText = "IF ( EXISTS ( SELECT * FROM sys.tables WHERE name = 'MSSCPStatus_v1') )\r\n                                        BEGIN\r\n                                            SELECT [InternalId]\r\n                                            FROM  [dbo].[MSSCPStatus_v1]\r\n                                            WHERE ([InternalId]  BETWEEN @FromDocId AND @ToDocId) AND [Status] = 3\r\n                                        END";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.AddWithValue("@FromDocId", fromDocId);
			sqlCommand.Parameters.AddWithValue("@ToDocId", toDocId);
			foreach (LinksStore item in (IEnumerable<LinksStore>)ssa.LinksStores)
			{
				using SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					list.Add((long)sqlDataReader[0]);
				}
			}
		}
		list.Sort();
		return list;
	}
}
