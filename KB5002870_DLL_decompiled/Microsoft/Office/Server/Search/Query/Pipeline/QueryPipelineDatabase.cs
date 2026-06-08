using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Hashing;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class QueryPipelineDatabase : IQuerypipelineManager
{
	private const int MaxQueryStringLength = 1024;

	private const int QueryStatsConnectionTimeout = 1;

	private const int QueryStatsCommandTimeout = 1;

	internal const string SourcesTableName = "MSSSources";

	internal const string ProvidersTableName = "MSSPRoviders";

	private Guid _searchAppId;

	private CrcComputation crcComputation;

	private SqlSession MySqlSession
	{
		get
		{
			SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
			return new SqlSession(application.SearchSettingsDatabaseConnectionString);
		}
	}

	public QueryPipelineDatabase(SearchServiceApplication searchApp)
	{
		_searchAppId = ((SPPersistedObject)searchApp).Id;
		crcComputation = new CrcComputation();
		crcComputation.InitInternalTables();
	}

	public void AddResultSource(SourceRecord source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (source.Owner == null)
		{
			throw new ArgumentNullException("source.Owner");
		}
		if (SearchAdminUtils.IsSPFSKU() && (source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderGuid || source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderGuid))
		{
			throw new RemoteSharepointException("Not supported in SPF");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, source.Owner.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			if (source.HasPermissionToReadAuthInfo && source.AuthInfo != null)
			{
				source.AuthInfo.SearchApplication = application;
			}
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddResultSource");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			foreach (MemberDescription<SourceRecord> item in SourceRecord.Members.List)
			{
				item.AddAsInput(sqlCommand, source);
			}
			DataTable dataTable = QueryTransformDatabaseHelper.CreateQueryTransformDataTable();
			DataTable dataTable2 = QueryTransformDatabaseHelper.CreateQueryPropertyExpressionDataTable();
			DataTable dataTable3 = QueryTransformDatabaseHelper.CreateQueryParametersDataTable();
			QueryTransformDatabaseHelper.WriteQueryTransform(source.Id, source.QueryTransform, dataTable, dataTable2, dataTable3);
			SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue(SourceRecord.Members.QueryTransform.Name, dataTable);
			sqlParameter.SqlDbType = SqlDbType.Structured;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.AddWithValue(SourceRecord.Members.QueryPropertyExpressions.Name, dataTable2);
			sqlParameter2.SqlDbType = SqlDbType.Structured;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.AddWithValue("@QueryParameters", dataTable3);
			sqlParameter3.SqlDbType = SqlDbType.Structured;
			source.Owner.AddToCommand(sqlCommand);
			ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void DeleteResultSource(string sourceName, SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, owner.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteResultSource");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SourceRecord.Members.Name.AddAsInputWithValue(sqlCommand, sourceName);
			owner.AddToCommand(sqlCommand);
			ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public SourceRecord UpdateResultSource(SourceRecord source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (source.Owner == null)
		{
			throw new ArgumentNullException("source.Owner");
		}
		if (SearchAdminUtils.IsSPFSKU() && (source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderGuid || source.ProviderId == Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderGuid))
		{
			throw new RemoteSharepointException("Not supported in SPF");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, source.Owner.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			if (source.HasPermissionToReadAuthInfo && source.AuthInfo != null)
			{
				source.AuthInfo.SearchApplication = application;
			}
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateResultSource"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				foreach (MemberDescription<SourceRecord> item in SourceRecord.Members.List)
				{
					item.AddAsInput(sqlCommand, source);
				}
				DataTable dataTable = QueryTransformDatabaseHelper.CreateQueryTransformDataTable();
				DataTable dataTable2 = QueryTransformDatabaseHelper.CreateQueryPropertyExpressionDataTable();
				DataTable dataTable3 = QueryTransformDatabaseHelper.CreateQueryParametersDataTable();
				QueryTransformDatabaseHelper.WriteQueryTransform(source.Id, source.QueryTransform, dataTable, dataTable2, dataTable3);
				SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue(SourceRecord.Members.QueryTransform.Name, dataTable);
				sqlParameter.SqlDbType = SqlDbType.Structured;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.AddWithValue(SourceRecord.Members.QueryPropertyExpressions.Name, dataTable2);
				sqlParameter2.SqlDbType = SqlDbType.Structured;
				SqlParameter sqlParameter3 = sqlCommand.Parameters.AddWithValue("@QueryParameters", dataTable3);
				sqlParameter3.SqlDbType = SqlDbType.Structured;
				source.Owner.AddToCommand(sqlCommand);
				using SqlDataReader sqlDataReader = MySqlSession.ExecuteReader(sqlCommand);
				if (!sqlDataReader.Read())
				{
					ULS.SendTraceTag(922518u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "QueryPipelineDatabase:UpdateResultSource - Got no records when updating source {0}", source.Id.ToString());
					throw QueryPipelineErrorHandler.DefaultSqlException;
				}
				source.LastModifiedDate = SourceRecord.Members.LastModifiedDate.Read<DateTime>(sqlDataReader);
				if (sqlDataReader.Read())
				{
					ULS.SendTraceTag(922519u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "QueryPipelineDatabase:UpdateResultSource - Got more than one record when updating source {0}", source.Id.ToString());
					throw QueryPipelineErrorHandler.DefaultSqlException;
				}
			}
			return source;
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public DateTime? UpdateResultSourceActiveValue(Guid sourceId, SearchObjectOwner owner, bool active)
	{
		if (sourceId == Guid.Empty)
		{
			throw new InvalidOperationException("Cannot activate or deactivate a source that is not yet committed!");
		}
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, owner.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateResultSourceActiveValue");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SourceRecord.Members.Id.AddAsInputWithValue(sqlCommand, sourceId);
			SourceRecord.Members.Active.AddAsInputWithValue(sqlCommand, active);
			owner.AddToCommand(sqlCommand);
			using SqlDataReader sqlDataReader = MySqlSession.ExecuteReader(sqlCommand);
			DateTime? dateTime = null;
			if (!sqlDataReader.Read())
			{
				ULS.SendTraceTag(1397590u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "QueryPipelineDatabase:UpdateResultSourceActiveValue - Got no records when updating Active value for source {0}", sourceId.ToString());
				throw QueryPipelineErrorHandler.DefaultSqlException;
			}
			dateTime = SourceRecord.Members.LastModifiedDate.Read<DateTime>(sqlDataReader);
			if (sqlDataReader.Read())
			{
				ULS.SendTraceTag(1397591u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "QueryPipelineDatabase:UpdateResultSourceActiveValue - Got more than one record when updating Active value for source {0}", sourceId.ToString());
				throw QueryPipelineErrorHandler.DefaultSqlException;
			}
			return dateTime;
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public SourceRecord GetResultSourceById(Guid sourceId, SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, owner.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetResultSourceById");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			owner.AddToCommand(sqlCommand);
			SourceRecord.Members.Id.AddAsInputWithValue(sqlCommand, sourceId);
			return GetResultSource(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public SourceRecord GetResultSourceByName(string name, SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		name = name.Trim();
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, owner.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetResultSourceByName");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			owner.AddToCommand(sqlCommand);
			SourceRecord.Members.Name.AddAsInputWithValue(sqlCommand, name);
			return GetResultSource(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public IDictionary<Guid, string> GetResultSourceNamesByIds(IEnumerable<Guid> sourceIds)
	{
		int count;
		DataTable idsTable = GetIdsTable(sourceIds, out count);
		if (count > 0)
		{
			try
			{
				using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetResultSourceNamesByIds");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@Ids", idsTable).SqlDbType = SqlDbType.Structured;
				using SqlDataReader sqlDataReader = MySqlSession.ExecuteReader(sqlCommand);
				Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>(count);
				while (sqlDataReader.Read())
				{
					try
					{
						dictionary.Add(SourceRecord.Members.Id.Read<Guid>(sqlDataReader), SourceRecord.Members.Name.Read<string>(sqlDataReader));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1650712u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryPipelineDatabase:GetResultSourceNamesByIds - Error while getting source name from the Database: {0}", ex.ToString());
					}
				}
				return dictionary;
			}
			catch (SqlException ex2)
			{
				throw QueryPipelineErrorHandler.TranslateSqlException(ex2);
			}
		}
		return null;
	}

	private static DataTable GetIdsTable(IEnumerable<Guid> ids, out int count)
	{
		count = 0;
		if (ids != null)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Id", Type.GetType("System.Guid"));
			{
				foreach (Guid id in ids)
				{
					dataTable.Rows.Add(id);
					count++;
				}
				return dataTable;
			}
		}
		return null;
	}

	public List<SourceRecord> GetResultSourceList(SearchObjectFilter filter, bool includeInactive)
	{
		SourceRecord defaultSource;
		return GetResultSourceListOptionallyWithDefault(filter, includeInactive, getDefaultSource: false, out defaultSource);
	}

	public List<SourceRecord> GetResultSourceListWithDefault(SearchObjectFilter filter, bool includeInactive, out SourceRecord defaultSource)
	{
		return GetResultSourceListOptionallyWithDefault(filter, includeInactive, getDefaultSource: true, out defaultSource);
	}

	private List<SourceRecord> GetResultSourceListOptionallyWithDefault(SearchObjectFilter filter, bool includeInactive, bool getDefaultSource, out SourceRecord defaultSource)
	{
		bool flag = false;
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		if (filter.Owner == null)
		{
			throw new ArgumentNullException("filter.Owner");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, filter.Level, SearchObjectRight.Read, throwException: true);
		defaultSource = null;
		string cmdText = (getDefaultSource ? "dbo.proc_MSS_GetResultSourceListWithDefault" : "dbo.proc_MSS_GetResultSourceList");
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			filter.Owner.AddToCommand(sqlCommand);
			filter.AddToCommand(sqlCommand);
			sqlCommand.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;
			using SqlDataReader sqlDataReader = MySqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				SearchObjectOwner searchObjectOwner = new SearchObjectOwner(sqlDataReader);
				if (filter.Owner.Level == SearchObjectLevel.SPWeb && searchObjectOwner.Level == SearchObjectLevel.SPWeb && searchObjectOwner.DisableInheritance)
				{
					flag = true;
				}
			}
			sqlDataReader.NextResult();
			List<SourceRecord> list = new List<SourceRecord>();
			while (sqlDataReader.Read())
			{
				SourceRecord sourceRecord = null;
				try
				{
					sourceRecord = new SourceRecord(sqlDataReader, application);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1890000u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryPipelineDatabase:ReadResultSourceList - Error while getting source from the Database: {0}", ex.ToString());
					continue;
				}
				if (!flag || sourceRecord.Owner.Level == SearchObjectLevel.SPWeb || sourceRecord.BuiltIn)
				{
					list.Add(sourceRecord);
				}
			}
			sqlDataReader.NextResult();
			Dictionary<Guid, SourceRecord> dictionary = list.ToDictionary((SourceRecord r) => r.Id, (SourceRecord r) => r);
			QueryTransformDatabaseHelper.ReadQueryTransformTable(sqlDataReader, dictionary, readOnlyMode: false);
			if (getDefaultSource && sqlDataReader.NextResult())
			{
				defaultSource = ReadResultSource(sqlDataReader);
				if (dictionary.ContainsKey(defaultSource.Id))
				{
					defaultSource = dictionary[defaultSource.Id];
				}
			}
			return list;
		}
		catch (SqlException ex2)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex2);
		}
	}

	public SourceRecord UpdateDefaultResultSource(Guid sourceId, SearchObjectOwner owner)
	{
		if (sourceId == Guid.Empty)
		{
			throw new SearchObjectInvalidDefaultSource();
		}
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, owner.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddOrUpdateDefaultResultSource");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SourceRecord.Members.Id.AddAsInputWithValue(sqlCommand, sourceId);
			owner.AddToCommand(sqlCommand);
			return GetResultSource(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void DeleteDefaultResultSource(SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, owner.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteDefaultResultSource");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			owner.AddToCommand(sqlCommand);
			ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public SourceRecord GetDefaultResultSource(SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SearchObjectAccessChecker.CheckParentFarmRights(application, owner.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetDefaultResultSource");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			owner.AddToCommand(sqlCommand);
			return GetResultSource(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private SourceRecord GetResultSource(SqlCommand command)
	{
		using SqlDataReader reader = MySqlSession.ExecuteReader(command);
		return ReadResultSource(reader);
	}

	private SourceRecord ReadResultSource(SqlDataReader reader)
	{
		Dictionary<Guid, SourceRecord> dictionary = new Dictionary<Guid, SourceRecord>();
		SearchServiceApplication application = SearchServiceApplication.GetApplication(_searchAppId);
		SourceRecord sourceRecord = null;
		if (reader.Read())
		{
			try
			{
				sourceRecord = new SourceRecord(reader, application);
				dictionary.Add(sourceRecord.Id, sourceRecord);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890001u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryPipelineDatabase:GetResultSource - Error while getting source from the Database: {1}", ex.ToString());
			}
		}
		if (reader.NextResult())
		{
			QueryTransformDatabaseHelper.ReadQueryTransformTable(reader, dictionary, readOnlyMode: false);
		}
		return sourceRecord;
	}

	public List<Microsoft.Office.Server.Search.Administration.Query.SearchProvider> GetSearchProviderList()
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetSearchProviderList");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = MySqlSession.ExecuteReader(sqlCommand);
			List<Microsoft.Office.Server.Search.Administration.Query.SearchProvider> list = new List<Microsoft.Office.Server.Search.Administration.Query.SearchProvider>();
			while (sqlDataReader.Read())
			{
				Microsoft.Office.Server.Search.Administration.Query.SearchProvider searchProvider = null;
				try
				{
					searchProvider = new Microsoft.Office.Server.Search.Administration.Query.SearchProvider(sqlDataReader);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(922524u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryPipelineDatabase:GetSearchProviderList - Error while getting provider from the Database: {0}", ex.ToString());
					continue;
				}
				list.Add(searchProvider);
			}
			return list;
		}
		catch (SqlException ex2)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex2);
		}
	}

	internal SqlDataReader GetQueryConfigurationForConsumer(Guid sourceId, Guid farmId, Guid tenantId, Guid siteCollectionId, Guid siteId, byte levels, bool includeInactive, bool includeBestBetsOnly)
	{
		try
		{
			SqlDataReader result = null;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetQueryConfigurationForConsumer"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@SourceId", SqlDbType.UniqueIdentifier).Value = sourceId;
				sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((farmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)farmId));
				sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((tenantId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)tenantId));
				sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((siteCollectionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)siteCollectionId));
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((siteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)siteId));
				sqlCommand.Parameters.Add("@IncludeLevels", SqlDbType.TinyInt).Value = levels;
				sqlCommand.Parameters.Add("@IncludeInactive", SqlDbType.Bit).Value = includeInactive;
				sqlCommand.Parameters.Add("@IncludeBestBetOnly", SqlDbType.Bit).Value = includeBestBetsOnly;
				result = MySqlSession.ExecuteReader(sqlCommand);
			}
			return result;
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal BloomFilter<int> GetPopularQueriesBloomFilterForTenant(Guid tenantId)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetTenantPopularQueriesBloomFilter");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@PopularQueries", SqlDbType.VarBinary, -1).Direction = ParameterDirection.Output;
			MySqlSession.ExecuteNonQuery(sqlCommand);
			object value = sqlCommand.Parameters["@PopularQueries"].Value;
			if (value == null || DBNull.Value.Equals(value))
			{
				return new BloomFilter<int>(2);
			}
			return new BloomFilter<int>((byte[])value);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal SqlDataReader GetConfigurationModifications(DateTime LastTime)
	{
		try
		{
			SqlDataReader result = null;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetConfigurationModifications"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@LastTime", SqlDbType.DateTime).Value = LastTime;
				result = MySqlSession.ExecuteReader(sqlCommand);
			}
			return result;
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal SqlDataReader GetQueryConfigurationModifications(DateTime LastTime)
	{
		try
		{
			SqlDataReader result = null;
			using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryConfigurationModifications"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@LastTime", SqlDbType.DateTime).Value = LastTime;
				result = MySqlSession.ExecuteReader(sqlCommand);
			}
			return result;
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal SqlDataReader GetConfiguredOwners()
	{
		try
		{
			SqlDataReader result = null;
			using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetConfiguredOwners"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				result = MySqlSession.ExecuteReader(sqlCommand);
			}
			return result;
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal void RemoveQueryPipelineConfigurationForTenant(Guid tenantId)
	{
		if (tenantId == Guid.Empty)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TenantMove_SearchQueryPipelineConfig_EmptyTenant));
		}
		if (tenantId == SearchObjectOwner.DefaultTenantId)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TenantMove_SearchQueryPipelineConfig_DefaultTenant));
		}
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveQueryPipelineConfigurationForTenant");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantToCleanId", SqlDbType.UniqueIdentifier).Value = tenantId;
		ExecuteNonQuery(sqlCommand);
	}

	internal void CleanupQueryConfigurationOldRecords(DateTime KeepAfter)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_CleanupQueryConfigurationOldRecords");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@KeepAfter", SqlDbType.DateTime).Value = KeepAfter;
			ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal IDataReader GetQueryStatisticsReader(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string[] queries, CultureInfo culture)
	{
		IDataReader dataReader = null;
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("Idx", Type.GetType("System.Int32"));
		dataTable.Columns.Add("QueryString", Type.GetType("System.String"));
		dataTable.Columns.Add("QueryStringHash", Type.GetType("System.Int32"));
		for (int i = 0; i < queries.Length; i++)
		{
			string text = queries[i];
			if (text.Length > 1024)
			{
				ULS.SendTraceTag(2228830u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryPipelineDatabase:GetQueryStatisticsReader - Ignore query, since its length {0} exceeds max length {1}", text.Length, 1024);
			}
			else
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = i;
				dataRow[1] = text;
				dataRow[2] = QueryLogUtility.GetHash(crcComputation, queries[i], culture.LCID);
				dataTable.Rows.Add(dataRow);
			}
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetQueryStats");
			sqlCommand.CommandTimeout = 1;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@tenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("@siteId", SqlDbType.UniqueIdentifier).Value = siteId;
			sqlCommand.Parameters.Add("@webId", SqlDbType.UniqueIdentifier).Value = webId;
			sqlCommand.Parameters.Add("@sourceId", SqlDbType.UniqueIdentifier).Value = sourceId;
			SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@queries", dataTable);
			sqlParameter.SqlDbType = SqlDbType.Structured;
			SqlSession mySqlSession = MySqlSession;
			mySqlSession.ConnectionTimeout = 1;
			mySqlSession.MinimumCommandTimeout = 1;
			dataReader = mySqlSession.ExecuteReader(sqlCommand);
			return dataReader;
		}
		catch (Exception)
		{
			dataReader?.Dispose();
			throw;
		}
	}

	private void ExecuteNonQuery(SqlCommand command)
	{
		MySqlSession.ExecuteNonQuery(command);
	}
}
