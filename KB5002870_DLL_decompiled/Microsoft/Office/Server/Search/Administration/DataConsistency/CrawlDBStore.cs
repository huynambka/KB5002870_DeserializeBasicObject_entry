using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public sealed class CrawlDBStore : IContentStore, ICrawlDBStore
{
	private const int RowsToFetch = 100000;

	private const int MaxDaysBeforDeletedDocIdIsReused = 30;

	private readonly CrawlDBContentFilter filter;

	private readonly SearchServiceApplication ssa;

	public string Name => string.Concat("CrawlDB [", filter, "]");

	public long StartId => 0L;

	public CrawlDBStore(SearchServiceApplication ssa, CrawlDBContentFilter filter)
	{
		this.ssa = ssa;
		this.filter = filter;
	}

	public long[] GetDocIds(long fromDocId)
	{
		return GetDocIdsInternal(fromDocId, long.MaxValue);
	}

	public long[] GetDocIds(long fromDocId, long toDocId)
	{
		if (toDocId < fromDocId)
		{
			throw new ArgumentException("CrawlDBStore : The argument toDocId can not be lower than fromDocId.");
		}
		return GetDocIdsInternal(fromDocId, toDocId);
	}

	public List<CrawlDBEntry> GetEntries(long fromDocId)
	{
		List<CrawlDBEntry> list = new List<CrawlDBEntry>();
		string cmdText = ((filter == CrawlDBContentFilter.DeletedNotReused) ? GetDeletedNotReusedCommandString(fromDocId) : GetCommandString(fromDocId, long.MaxValue, new string[4] { "[DocID]", "[TenantID]", "[ErrorLevel]", "[ErrorID]" }));
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.Text;
			foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
			{
				SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
				try
				{
					while (sqlDataReader.Read())
					{
						if (filter == CrawlDBContentFilter.DeletedNotReused)
						{
							list.Add(CrawlDBEntry.DeletedCrawlDBEntry((int)sqlDataReader["DocID"]));
						}
						else
						{
							list.Add(new CrawlDBEntry((int)sqlDataReader["DocID"], (Guid)sqlDataReader["TenantID"], (byte)sqlDataReader["ErrorLevel"], (int)sqlDataReader["ErrorID"]));
						}
					}
				}
				finally
				{
					sqlDataReader.Close();
				}
			}
		}
		list.Sort();
		return list;
	}

	private string GetDeletedNotReusedCommandString(long fromDocId)
	{
		return string.Format(CultureInfo.InvariantCulture, "SELECT TOP {0} DocID FROM MSSDocIDsDeleted WITH(NOLOCK) WHERE DocID >= {1} AND DATEDIFF(day, DeletedTime, GetUTCDate()) < {2} ORDER BY DocID", new object[3] { 100000, fromDocId, 30 });
	}

	private string GetCommandString(long fromDocId, long toDocId)
	{
		return GetCommandString(fromDocId, toDocId, new string[1] { "[DocID]" });
	}

	private string GetCommandString(long fromDocId, long toDocId, string[] columns)
	{
		StringBuilder stringBuilder = new StringBuilder("SELECT ");
		if (toDocId == long.MaxValue)
		{
			stringBuilder.AppendFormat("TOP {0} ", 100000);
		}
		stringBuilder.Append(string.Join(", ", columns));
		stringBuilder.AppendFormat(" FROM [dbo].[MSSCrawlURL] WITH(NOLOCK) WHERE ([DocID] >= {0}) ", fromDocId);
		if (toDocId != long.MaxValue)
		{
			stringBuilder.AppendFormat("AND ([DocID] <= {0}) ", toDocId);
		}
		switch (filter)
		{
		case CrawlDBContentFilter.NoIndex:
			stringBuilder.Append("AND [IndexType] = 0 AND [CommitCrawlID] != 0 ");
			break;
		case CrawlDBContentFilter.Indexed:
			stringBuilder.Append("AND [CommitCrawlID] != 0 AND [ErrorLevel] != 2 AND [IndexType] = 1 ");
			break;
		default:
			throw new InvalidOperationException("Unknown filter passed to the CrawlDBStore.");
		case CrawlDBContentFilter.Everything:
			break;
		}
		stringBuilder.Append("ORDER BY [DocID]");
		return stringBuilder.ToString();
	}

	private long[] GetDocIdsInternal(long fromDocId, long toDocId)
	{
		List<long> list = new List<long>();
		string commandString = GetCommandString(fromDocId, toDocId);
		using (SqlCommand sqlCommand = new SqlCommand(commandString))
		{
			sqlCommand.CommandType = CommandType.Text;
			foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
			{
				SqlDataReader sqlDataReader = item.Database.SqlSession.ExecuteReader(sqlCommand);
				try
				{
					while (sqlDataReader.Read())
					{
						list.Add((int)sqlDataReader[0]);
					}
				}
				finally
				{
					sqlDataReader.Close();
				}
			}
		}
		list.Sort();
		return list.ToArray();
	}
}
