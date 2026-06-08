using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class QueryClientTypeDatabaseManager : IQueryClientTypeOperations
{
	private SearchServiceApplication _SearchServiceApplication;

	private SqlSession _SqlSession;

	public QueryClientTypeDatabaseManager(SearchServiceApplication searchApplication)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		_SearchServiceApplication = searchApplication;
		_SqlSession = new SqlSession(_SearchServiceApplication.SearchSettingsDatabaseConnectionString);
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappings(SearchObjectOwner owner)
	{
		List<QueryClientTypeMapping> result = null;
		ThrowIfNoRights(owner, SearchObjectRight.Read);
		ULS.SendTraceTag(1978455u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetClientTypeMappings() is called, SPFarmId={0}, SPSiteSubscriptionId={1}", owner.SPFarmId, owner.SPSiteSubscriptionId);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetClientTypeMappings");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = GetTenantId(owner);
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = _SqlSession.ExecuteReader(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, "GetClientTypeMappings");
			result = ReadClientTypeMappings(reader, owner);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return result;
	}

	public QueryClientTypeMapping GetQueryClientTypeMappingById(int clientTypeId, SearchObjectOwner owner)
	{
		QueryClientTypeMapping result = null;
		ThrowIfNoRights(owner, SearchObjectRight.Read);
		ULS.SendTraceTag(1978456u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetQueryClientTypeMappingById() is called, SPFarmId={0}, SPSiteSubscriptionId={1}", owner.SPFarmId, owner.SPSiteSubscriptionId);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetClientTypeMappingsById");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = GetTenantId(owner);
			sqlCommand.Parameters.Add("@ClientTypeId", SqlDbType.NVarChar).Value = clientTypeId;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = _SqlSession.ExecuteReader(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, "GetQueryClientTypeMappingById");
			List<QueryClientTypeMapping> list = ReadClientTypeMappings(reader, owner);
			if (list.Count > 0)
			{
				result = list[0];
			}
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return result;
	}

	public QueryClientTypeMapping GetQueryClientTypeMappingByName(string clientType, SearchObjectOwner owner)
	{
		QueryClientTypeMapping result = null;
		ThrowIfNoRights(owner, SearchObjectRight.Read);
		ULS.SendTraceTag(1978457u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetQueryClientTypeMappingByName() is called, SPFarmId={0}, SPSiteSubscriptionId={1}", owner.SPFarmId, owner.SPSiteSubscriptionId);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetClientTypeMappingsByName");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = GetTenantId(owner);
			sqlCommand.Parameters.Add("@ClientTypeName", SqlDbType.NVarChar).Value = clientType;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = _SqlSession.ExecuteReader(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, "GetQueryClientTypeMappingByName");
			List<QueryClientTypeMapping> list = ReadClientTypeMappings(reader, owner);
			if (list.Count > 0)
			{
				result = list[0];
			}
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return result;
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappingsByThrottlingTier(QueryThrottlingTier tier, SearchObjectOwner owner)
	{
		List<QueryClientTypeMapping> result = null;
		ThrowIfNoRights(owner, SearchObjectRight.Read);
		ULS.SendTraceTag(1978458u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetQueryClientTypeMappingsByTier() is called, SPFarmId={0}, SPSiteSubscriptionId={1}", owner.SPFarmId, owner.SPSiteSubscriptionId);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetClientTypeMappingsByTier");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = GetTenantId(owner);
			sqlCommand.Parameters.Add("@Tier", SqlDbType.Int).Value = tier;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = _SqlSession.ExecuteReader(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, "GetQueryClientTypeMappingsByTier");
			result = ReadClientTypeMappings(reader, owner);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return result;
	}

	public void CommitQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		if (!clientTypeMapping.IsStoredInSql)
		{
			AddQueryClientTypeMapping(clientTypeMapping);
		}
		else
		{
			UpdateQueryClientTypeMapping(clientTypeMapping);
		}
	}

	public void DeleteQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		ThrowIfReadOnly(clientTypeMapping);
		ThrowIfNoRights(clientTypeMapping.Owner, SearchObjectRight.Manage);
		ULS.SendTraceTag(1978459u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DeleteClientTypeMapping() is called, SPFarmId={0}, SPSiteSubscriptionId={1}", clientTypeMapping.Owner.SPFarmId, clientTypeMapping.Owner.SPSiteSubscriptionId);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_DeleteClientTypeMapping");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForDeleteClientTypeMapping(sqlCommand, clientTypeMapping);
			_SqlSession.ExecuteNonQuery(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, "DeleteClientTypeMapping");
			clientTypeMapping.IsStoredInSql = false;
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public bool IsQueryThrottlingEnabled()
	{
		return _SearchServiceApplication.IsQueryThrottlingEnabled();
	}

	private void AddQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		if (clientTypeMapping == null)
		{
			throw new ArgumentNullException("clientTypeMapping");
		}
		ThrowIfNoRights(clientTypeMapping.Owner, SearchObjectRight.Manage);
		ULS.SendTraceTag(1978460u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "AddClientTypeMapping() is called, SPFarmId={0}, SPSiteSubscriptionId={1}", clientTypeMapping.Owner.SPFarmId, clientTypeMapping.Owner.SPSiteSubscriptionId);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_AddClientTypeMapping");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForAddClientTypeMapping(sqlCommand, clientTypeMapping);
			_SqlSession.ExecuteNonQuery(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, "AddClientTypeMapping");
			clientTypeMapping.ClientTypeId = Convert.ToInt32(sqlCommand.Parameters["@ClientTypeNew"].Value);
			clientTypeMapping.LastModifiedTime = Convert.ToDateTime(sqlCommand.Parameters["@LastModifiedTime"].Value);
			clientTypeMapping.IsStoredInSql = true;
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private void UpdateQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		ThrowIfNoRights(clientTypeMapping.Owner, SearchObjectRight.Manage);
		ULS.SendTraceTag(1978461u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UpdateClientTypeMapping() is called, SPFarmId={0}, SPSiteSubscriptionId={1}", clientTypeMapping.Owner.SPFarmId, clientTypeMapping.Owner.SPSiteSubscriptionId);
		string clientType = _SearchServiceApplication.GetClientType(clientTypeMapping.ClientTypeId);
		if (!string.IsNullOrEmpty(clientTypeMapping.ClientType) && (string.IsNullOrEmpty(clientType) || !string.Equals(clientType, clientTypeMapping.ClientType, StringComparison.InvariantCulture)))
		{
			ThrowIfReadOnly(clientTypeMapping);
			try
			{
				using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RenameClientType");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				AddParametersForRenameClientType(sqlCommand, clientTypeMapping);
				_SqlSession.ExecuteNonQuery(sqlCommand);
				ThrowOnSqlReturnError(sqlCommand, "RenameClientType");
				clientTypeMapping.ClientTypeId = Convert.ToInt32(sqlCommand.Parameters["@ClientTypeNew"].Value);
				clientTypeMapping.LastModifiedTime = Convert.ToDateTime(sqlCommand.Parameters["@LastModifiedTime"].Value);
				return;
			}
			catch (SqlException ex)
			{
				QueryPipelineErrorHandler.TranslateSqlException(ex);
				return;
			}
		}
		try
		{
			using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_UpdateClientTypeMapping");
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			AddParametersForUpdateClientTypeMapping(sqlCommand2, clientTypeMapping);
			_SqlSession.ExecuteNonQuery(sqlCommand2);
			ThrowOnSqlReturnError(sqlCommand2, "UpdateClientTypeMapping");
			clientTypeMapping.LastModifiedTime = Convert.ToDateTime(sqlCommand2.Parameters["@LastModifiedTime"].Value);
		}
		catch (SqlException ex2)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex2);
		}
	}

	private List<QueryClientTypeMapping> ReadClientTypeMappings(SqlDataReader reader, SearchObjectOwner owner)
	{
		List<QueryClientTypeMapping> list = new List<QueryClientTypeMapping>();
		while (reader.Read())
		{
			QueryClientTypeMapping queryClientTypeMapping = new QueryClientTypeMapping(reader, owner);
			if (queryClientTypeMapping.ClientTypeId != 1000)
			{
				list.Add(queryClientTypeMapping);
			}
		}
		return list;
	}

	private void AddParametersForAddClientTypeMapping(SqlCommand command, QueryClientTypeMapping clientTypeMapping)
	{
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = GetTenantId(clientTypeMapping.Owner);
		command.Parameters.Add("@ClientTypeName", SqlDbType.NVarChar).Value = clientTypeMapping.ClientType;
		command.Parameters.Add("@Tier", SqlDbType.Int).Value = clientTypeMapping.ThrottlingTier;
		command.Parameters.Add("@IsSystem", SqlDbType.Bit).Value = clientTypeMapping.IsSystem && clientTypeMapping.Owner.Level == SearchObjectLevel.Ssa;
		command.Parameters.Add("@LastModifiedTime", SqlDbType.DateTime);
		command.Parameters["@LastModifiedTime"].Direction = ParameterDirection.Output;
		command.Parameters.Add("@ClientTypeNew", SqlDbType.Int);
		command.Parameters["@ClientTypeNew"].Direction = ParameterDirection.Output;
		command.Parameters.Add("@ReturnValue", SqlDbType.Int);
		command.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
	}

	private void AddParametersForRenameClientType(SqlCommand command, QueryClientTypeMapping clientTypeMapping)
	{
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = GetTenantId(clientTypeMapping.Owner);
		command.Parameters.Add("@ClientType", SqlDbType.Int).Value = clientTypeMapping.ClientTypeId;
		command.Parameters.Add("@ClientTypeName", SqlDbType.NVarChar).Value = clientTypeMapping.ClientType;
		command.Parameters.Add("@Tier", SqlDbType.Int).Value = clientTypeMapping.ThrottlingTier;
		command.Parameters.Add("@SeenLastModifiedTime", SqlDbType.DateTime).Value = clientTypeMapping.LastModifiedTime;
		command.Parameters.Add("@LastModifiedTime", SqlDbType.DateTime);
		command.Parameters["@LastModifiedTime"].Direction = ParameterDirection.Output;
		command.Parameters.Add("@ClientTypeNew", SqlDbType.Int);
		command.Parameters["@ClientTypeNew"].Direction = ParameterDirection.Output;
		command.Parameters.Add("@ReturnValue", SqlDbType.Int);
		command.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
	}

	private void AddParametersForUpdateClientTypeMapping(SqlCommand command, QueryClientTypeMapping clientTypeMapping)
	{
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = GetTenantId(clientTypeMapping.Owner);
		command.Parameters.Add("@ClientType", SqlDbType.Int).Value = clientTypeMapping.ClientTypeId;
		command.Parameters.Add("@Tier", SqlDbType.Int).Value = clientTypeMapping.ThrottlingTier;
		command.Parameters.Add("@SeenLastModifiedTime", SqlDbType.DateTime).Value = clientTypeMapping.LastModifiedTime;
		command.Parameters.Add("@LastModifiedTime", SqlDbType.DateTime);
		command.Parameters["@LastModifiedTime"].Direction = ParameterDirection.Output;
		command.Parameters.Add("@ReturnValue", SqlDbType.Int);
		command.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
	}

	private void AddParametersForDeleteClientTypeMapping(SqlCommand command, QueryClientTypeMapping clientTypeMapping)
	{
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = GetTenantId(clientTypeMapping.Owner);
		command.Parameters.Add("@ClientType", SqlDbType.Int).Value = clientTypeMapping.ClientTypeId;
		command.Parameters.Add("@SeenLastModifiedTime", SqlDbType.DateTime).Value = clientTypeMapping.LastModifiedTime;
		command.Parameters.Add("@ReturnValue", SqlDbType.Int);
		command.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
	}

	private void ThrowOnSqlReturnError(SqlCommand command, string operation)
	{
		int num = Convert.ToInt32(command.Parameters["@ReturnValue"].Value);
		if (num != 0)
		{
			ULS.SendTraceTag(1978462u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error in {0}. Error Code: {1}", operation, command.Parameters["@ReturnValue"].Value as string);
			QueryPipelineErrorHandler.TranslateSqlErrorCodeToException(num, operation);
		}
	}

	private Guid GetTenantId(SearchObjectOwner owner)
	{
		if (owner.Level != SearchObjectLevel.Ssa)
		{
			return owner.SPSiteSubscriptionId;
		}
		return SearchObjectOwner.DefaultTenantId;
	}

	private void ThrowIfNoRights(SearchObjectOwner owner, SearchObjectRight requestedRights)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (owner.Level < SearchObjectLevel.SPSiteSubscription)
		{
			throw new UnauthorizedAccessException();
		}
		SearchObjectAccessChecker.CheckParentFarmRights(_SearchServiceApplication, owner.Level, requestedRights, throwException: true);
	}

	private void ThrowIfReadOnly(QueryClientTypeMapping clientTypeMapping)
	{
		if (clientTypeMapping == null)
		{
			throw new ArgumentNullException("clientTypeMapping");
		}
		DataVerification.ThrowIfReadOnly(clientTypeMapping.IsRestricted, clientTypeMapping.GetType().Name);
	}
}
