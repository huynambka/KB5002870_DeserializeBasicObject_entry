using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

internal class SearchAdminFeedingStorage : IFeedingManagerStorage
{
	private const string insertSql = "INSERT INTO MSSTenantRefeedState VALUES(\r\n                                                @ParamTenantId, \r\n                                                @ParamSize,\r\n                                                @ParamTenantType, \r\n                                                @ParamLastUpdated, \r\n                                                @ParamFeedState, \r\n                                                @ParamPriority, \r\n                                                @ParamLastRefeedRequested, \r\n                                                @ParamLastRefeedStarted, \r\n                                                @ParamLastMarkedAsDone)";

	private readonly IDbSession dbSession;

	public SearchAdminFeedingStorage(IDbSession dbSession)
	{
		this.dbSession = dbSession;
	}

	public List<TenantFeedingStatus> GetFeedsInProgress()
	{
		string sql = "SELECT \r\n                            s.TenantId, \r\n                            s.Size, \r\n                            s.LastUpdated,\r\n                            s.FeedState,\r\n                            s.Priority,\r\n                            s.LastRefeedRequested,\r\n                            s.LastRefeedStarted,\r\n                            s.LastMarkedAsDone,\r\n                            p.FeedingProviderId,\r\n                            p.FeedingAttempts,\r\n                            p.DocumentsSucceeded,\r\n                            p.DocumentsFailed,\r\n                            p.LastUpdated,\r\n                            p.Size,\r\n                            p.IsDone\r\n                        FROM MSSTenantRefeedState s, MSSTenantRefeedProgress p\r\n                        WHERE\r\n                            s.TenantId = p.TenantId AND\r\n                            s.FeedState != 0 AND\r\n                            s.FeedState != 1";
		return GetFeedProgress(sql, Guid.Empty);
	}

	public TenantFeedingStatus GetTenantFeedProgress(Guid tenantId)
	{
		string sql = "SELECT \r\n                            TenantId, \r\n                            Size, \r\n                            LastUpdated,\r\n                            FeedState,\r\n                            Priority,\r\n                            LastRefeedRequested,\r\n                            LastRefeedStarted,\r\n                            LastMarkedAsDone\r\n                        FROM MSSTenantRefeedState\r\n                        WHERE \r\n                            TenantId = @ParamTenantId";
		List<TenantFeedingStatus> feedProgress = GetFeedProgress(sql, tenantId);
		if (feedProgress.Count == 0)
		{
			return null;
		}
		return feedProgress[0];
	}

	public List<TenantFeedingStatus> GetFeedsScheduled(int capacity)
	{
		List<TenantFeedingStatus> list = new List<TenantFeedingStatus>();
		int num = 0;
		string cmdText = "SELECT \r\n                            s.TenantId, \r\n                            s.Size, \r\n                            s.LastUpdated,\r\n                            s.FeedState,\r\n                            s.Priority,\r\n                            s.LastRefeedRequested,\r\n                            s.LastRefeedStarted,\r\n                            s.LastMarkedAsDone\r\n                        FROM\r\n                            MSSTenantRefeedState s\r\n                        WHERE\r\n                            s.FeedState = 1\r\n                        ORDER BY\r\n                            s.Priority, s.LastRefeedRequested";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.Text;
		using IDataReader dataReader = dbSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
		while (dataReader.Read())
		{
			Guid guid = dataReader.GetGuid(0);
			TenantFeedingStatus tenantFeedingStatus = new TenantFeedingStatus(guid, dataReader.GetInt16(4), this, dataReader.IsDBNull(2) ? ((DateTime?)null) : new DateTime?(dataReader.GetDateTime(2)), dataReader.IsDBNull(5) ? ((DateTime?)null) : new DateTime?(dataReader.GetDateTime(5)), dataReader.IsDBNull(6) ? ((DateTime?)null) : new DateTime?(dataReader.GetDateTime(6)), dataReader.GetDateTime(7), (FeedingState)dataReader.GetByte(3), (!dataReader.IsDBNull(1)) ? dataReader.GetInt32(1) : 0, 0, 0);
			num += tenantFeedingStatus.Size;
			if (tenantFeedingStatus.Priority == 0 || list.Count == 0 || num <= capacity)
			{
				list.Add(tenantFeedingStatus);
			}
		}
		return list;
	}

	public void Save(TenantFeedingStatus tenantFeedingStatus)
	{
		string cmdText = string.Format("DELETE FROM MSSTenantRefeedState WHERE TenantId = @ParamTenantId; {0}", "INSERT INTO MSSTenantRefeedState VALUES(\r\n                                                @ParamTenantId, \r\n                                                @ParamSize,\r\n                                                @ParamTenantType, \r\n                                                @ParamLastUpdated, \r\n                                                @ParamFeedState, \r\n                                                @ParamPriority, \r\n                                                @ParamLastRefeedRequested, \r\n                                                @ParamLastRefeedStarted, \r\n                                                @ParamLastMarkedAsDone)");
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add("@ParamTenantId", SqlDbType.UniqueIdentifier).Value = tenantFeedingStatus.TenantId;
			sqlCommand.Parameters.Add("@ParamSize", SqlDbType.Int).Value = tenantFeedingStatus.Size;
			sqlCommand.Parameters.Add("@ParamTenantType", SqlDbType.TinyInt).Value = 0;
			sqlCommand.Parameters.Add("@ParamLastUpdated", SqlDbType.DateTime).Value = tenantFeedingStatus.LastUpdated;
			sqlCommand.Parameters.Add("@ParamFeedState", SqlDbType.TinyInt).Value = tenantFeedingStatus.State;
			sqlCommand.Parameters.Add("@ParamPriority", SqlDbType.SmallInt).Value = tenantFeedingStatus.Priority;
			sqlCommand.Parameters.Add("@ParamLastRefeedRequested", SqlDbType.DateTime).Value = tenantFeedingStatus.LastRefeedRequested;
			sqlCommand.Parameters.Add("@ParamLastRefeedStarted", SqlDbType.DateTime).Value = tenantFeedingStatus.LastRefeedStarted;
			sqlCommand.Parameters.Add("@ParamLastMarkedAsDone", SqlDbType.DateTime).Value = tenantFeedingStatus.LastMarkedAsDone;
			dbSession.ExecuteNonQuery(sqlCommand);
		}
		string cmdText2 = "DELETE FROM MSSTenantRefeedProgress WHERE TenantId = @ParamTenantId AND FeedingProviderId = @ParamFeedingProviderId; \r\n                                               INSERT INTO  MSSTenantRefeedProgress VALUES(\r\n                                                    @ParamTenantId, \r\n                                                    @ParamFeedingProviderId,\r\n                                                    @ParamFeedingAttempts,\r\n                                                    @ParamSize,\r\n                                                    @ParamDocumentsSucceeded,\r\n                                                    @ParamDocumentsFailed,\r\n                                                    @ParamIsDone,\r\n                                                    @ParamLastUpdated)";
		foreach (TenantFeedingProviderDetails providerDetail in tenantFeedingStatus.ProviderDetails)
		{
			using SqlCommand sqlCommand2 = new SqlCommand(cmdText2);
			sqlCommand2.CommandType = CommandType.Text;
			sqlCommand2.Parameters.Add("@ParamTenantId", SqlDbType.UniqueIdentifier).Value = providerDetail.TenantId;
			sqlCommand2.Parameters.Add("@ParamFeedingProviderId", SqlDbType.TinyInt).Value = providerDetail.FeedingProviderId;
			sqlCommand2.Parameters.Add("@ParamFeedingAttempts", SqlDbType.TinyInt).Value = providerDetail.FeedingAttempts;
			sqlCommand2.Parameters.Add("@ParamDocumentsSucceeded", SqlDbType.Int).Value = providerDetail.DocumentsSucceeded;
			sqlCommand2.Parameters.Add("@ParamDocumentsFailed", SqlDbType.Int).Value = providerDetail.DocumentsFailed;
			sqlCommand2.Parameters.Add("@ParamSize", SqlDbType.Int).Value = providerDetail.Size;
			sqlCommand2.Parameters.Add("@ParamIsDone", SqlDbType.Bit).Value = providerDetail.IsDone;
			sqlCommand2.Parameters.Add("@ParamLastUpdated", SqlDbType.DateTime).Value = providerDetail.LastUpdated;
			dbSession.ExecuteNonQuery(sqlCommand2);
		}
	}

	public void ScheduleTenantForRefeed(Guid tenantId, int size = 100, int priority = 1)
	{
		DateTime utcNow = DateTime.UtcNow;
		TenantFeedingStatus tenantFeedingStatus = new TenantFeedingStatus(tenantId, priority, this, utcNow, utcNow, utcNow, utcNow, FeedingState.Requested, size, 0, 0);
		Save(tenantFeedingStatus);
	}

	private List<TenantFeedingStatus> GetFeedProgress(string sql, Guid tenantId)
	{
		List<TenantFeedingStatus> list = new List<TenantFeedingStatus>();
		using (SqlCommand sqlCommand = new SqlCommand(sql))
		{
			sqlCommand.CommandType = CommandType.Text;
			if (!tenantId.Equals(Guid.Empty))
			{
				sqlCommand.Parameters.Add("@ParamTenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			}
			Guid guid = Guid.Empty;
			TenantFeedingStatus tenantFeedingStatus = null;
			List<TenantFeedingProviderDetails> list2 = new List<TenantFeedingProviderDetails>();
			using (IDataReader dataReader = dbSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				while (dataReader.Read())
				{
					Guid guid2 = dataReader.GetGuid(0);
					if (guid != guid2)
					{
						if (tenantFeedingStatus != null && list2.Count > 0)
						{
							tenantFeedingStatus.SetProviderDetails(list2);
							list2.Clear();
						}
						tenantFeedingStatus = new TenantFeedingStatus(guid2, dataReader.GetInt16(4), this, dataReader.IsDBNull(2) ? ((DateTime?)null) : new DateTime?(dataReader.GetDateTime(2)), dataReader.IsDBNull(5) ? ((DateTime?)null) : new DateTime?(dataReader.GetDateTime(5)), dataReader.IsDBNull(6) ? ((DateTime?)null) : new DateTime?(dataReader.GetDateTime(6)), dataReader.GetDateTime(7), (FeedingState)dataReader.GetByte(3), (!dataReader.IsDBNull(1)) ? dataReader.GetInt32(1) : 0, 0, 0);
						list.Add(tenantFeedingStatus);
						guid = guid2;
					}
					if (dataReader.FieldCount > 8 && !dataReader.IsDBNull(8))
					{
						TenantFeedingProviderDetails item = new TenantFeedingProviderDetails(guid2, dataReader.GetByte(8), "Foo", dataReader.GetByte(9), dataReader.GetInt32(13), dataReader.GetInt32(10), dataReader.GetInt32(11), dataReader.GetDateTime(12), dataReader.GetBoolean(14));
						list2.Add(item);
					}
				}
			}
			if (tenantFeedingStatus != null && list2.Count > 0)
			{
				tenantFeedingStatus.SetProviderDetails(list2);
			}
		}
		return list;
	}

	public void Save(Guid tenantId, int size)
	{
		DateTime utcNow = DateTime.UtcNow;
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO MSSTenantRefeedState VALUES(\r\n                                                @ParamTenantId, \r\n                                                @ParamSize,\r\n                                                @ParamTenantType, \r\n                                                @ParamLastUpdated, \r\n                                                @ParamFeedState, \r\n                                                @ParamPriority, \r\n                                                @ParamLastRefeedRequested, \r\n                                                @ParamLastRefeedStarted, \r\n                                                @ParamLastMarkedAsDone)");
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add("@ParamTenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		sqlCommand.Parameters.Add("@ParamSize", SqlDbType.Int).Value = size;
		sqlCommand.Parameters.Add("@ParamTenantType", SqlDbType.TinyInt).Value = 0;
		sqlCommand.Parameters.Add("@ParamLastUpdated", SqlDbType.DateTime).Value = utcNow;
		sqlCommand.Parameters.Add("@ParamFeedState", SqlDbType.TinyInt).Value = FeedingState.Done;
		sqlCommand.Parameters.Add("@ParamPriority", SqlDbType.SmallInt).Value = 1;
		sqlCommand.Parameters.Add("@ParamLastRefeedRequested", SqlDbType.DateTime).Value = utcNow;
		sqlCommand.Parameters.Add("@ParamLastRefeedStarted", SqlDbType.DateTime).Value = utcNow;
		sqlCommand.Parameters.Add("@ParamLastMarkedAsDone", SqlDbType.DateTime).Value = utcNow;
		dbSession.ExecuteNonQuery(sqlCommand);
	}

	public void UpdateSize(Guid tenantId, int size)
	{
		string cmdText = "UPDATE MSSTenantRefeedState SET\r\n                            Size = @ParamSize, LastUpdated = @ParamLastUpdated WHERE TenantId = @ParamTenantId AND (FeedState = 0 OR FeedState = 1)";
		DateTime utcNow = DateTime.UtcNow;
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add("@ParamSize", SqlDbType.Int).Value = size;
		sqlCommand.Parameters.Add("@ParamLastUpdated", SqlDbType.DateTime).Value = utcNow;
		sqlCommand.Parameters.Add("@ParamTenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		dbSession.ExecuteNonQuery(sqlCommand);
	}

	public bool Exist(Guid tenantId)
	{
		string cmdText = "SELECT \r\n                            Count(TenantId)\r\n                        FROM\r\n                            MSSTenantRefeedState\r\n                        WHERE\r\n                            TenantId = @ParamTenantId";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Parameters.Add("@ParamTenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			using IDataReader dataReader = dbSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			if (dataReader.Read())
			{
				return dataReader.GetInt32(0) == 1;
			}
		}
		return false;
	}

	public void DeleteUnusedTenants(DateTime date)
	{
		string cmdText = "DELETE FROM MSSTenantRefeedState\r\n                            WHERE (FeedState = 0 OR FeedState = 1) AND LastUpdated < @ParamLastUpdated;\r\n                           DELETE FROM MSSTenantRefeedProgress\r\n                            WHERE NOT EXISTS (SELECT 1 FROM MSSTenantRefeedState WHERE MSSTenantRefeedProgress.TenantId = MSSTenantRefeedState.TenantId)";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add("@ParamLastUpdated", SqlDbType.DateTime).Value = date;
		dbSession.ExecuteNonQuery(sqlCommand);
	}
}
