using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Search.Upgrade;

namespace Microsoft.Office.Server.Search.Administration;

internal class ResultItemTypeDatabase
{
	private const string ADD_PROC = "proc_MSS_AddResultItemType";

	private const string GET_PROC = "proc_MSS_GetResultItemTypes";

	private const string DELETE_PROC = "proc_MSS_DeleteResultItemType";

	private const string UPDATE_PROC = "proc_MSS_UpdateResultItemType";

	private const string IsAnyModified_PROC = "proc_MSS_IsAnyModifiedResultItemTypeTenantSsaLevel";

	private SearchServiceApplication _SearchApp;

	private SqlSession _SqlSession;

	public ResultItemTypeDatabase(SearchServiceApplication searchApp)
	{
		_SearchApp = searchApp;
		_SqlSession = new SqlSession(searchApp.SearchSettingsStoreSqlSession);
	}

	internal ICollection<ResultItemType> GetResultItemTypes(int? id, Guid? InternalID, SearchObjectOwner owner, bool IncludeHigherLevel)
	{
		if (owner == null)
		{
			owner = new SearchObjectOwner(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty);
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "proc_MSS_GetResultItemTypes";
		SqlParameterCollection parameters = sqlCommand.Parameters;
		int? num = id;
		parameters.Add(new SqlParameter("@ID", num.HasValue ? ((object)num.GetValueOrDefault()) : Convert.DBNull));
		SqlParameterCollection parameters2 = sqlCommand.Parameters;
		Guid? guid = InternalID;
		parameters2.Add(new SqlParameter("@InternalID", guid.HasValue ? ((object)guid.GetValueOrDefault()) : Convert.DBNull));
		sqlCommand.Parameters.Add(new SqlParameter("@IncludeHigherLevel", IncludeHigherLevel));
		sqlCommand.Parameters.Add(RichResultsUtils.GetReturnValueParameter());
		owner.AddToCommand(sqlCommand);
		try
		{
			List<ResultItemType> list = new List<ResultItemType>();
			using (SqlDataReader sqlDataReader = RichResultsUtils.ExecuteReader(sqlCommand, _SqlSession))
			{
				while (sqlDataReader.Read())
				{
					ResultItemType item = new ResultItemType(sqlDataReader);
					list.Add(item);
				}
			}
			return list;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(643207u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error retrieving ResultItemTypes from the database: " + Logs.ExceptionInfo((Exception)ex));
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal void Insert(SqlCommand command, SearchObjectOwner owner)
	{
		command.CommandText = "proc_MSS_AddResultItemType";
		ExecuteDatabaseWrite(command, owner);
	}

	internal void Update(SqlCommand command, SearchObjectOwner owner)
	{
		command.CommandText = "proc_MSS_UpdateResultItemType";
		ExecuteDatabaseWrite(command, owner);
	}

	internal void Delete(SqlCommand command, SearchObjectOwner owner)
	{
		command.CommandText = "proc_MSS_DeleteResultItemType";
		ExecuteDatabaseWrite(command, owner);
	}

	internal bool IsAnyModified(DateTime since, out DateTime nextModifiedSince)
	{
		SqlParameter sqlParameter = new SqlParameter("@HasAnyModified", SqlDbType.Bit);
		SqlParameter sqlParameter2 = new SqlParameter("@NextModification", SqlDbType.DateTime);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "proc_MSS_IsAnyModifiedResultItemTypeTenantSsaLevel";
			sqlCommand.Parameters.Add(new SqlParameter("@Since", since));
			sqlCommand.Parameters.Add(sqlParameter);
			sqlCommand.Parameters.Add(sqlParameter2);
			sqlParameter.Direction = ParameterDirection.Output;
			sqlParameter2.Direction = ParameterDirection.Output;
			try
			{
				_SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1955661u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error checking result type modifications in the database: " + Logs.ExceptionInfo((Exception)ex));
				throw QueryPipelineErrorHandler.TranslateSqlException(ex);
			}
		}
		nextModifiedSince = (DateTime)sqlParameter2.Value;
		return (bool)sqlParameter.Value;
	}

	internal void ProvisionOOBResultTypes()
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = QueryPipelineSqlScripts.ProvisionOOBResultTypes;
		try
		{
			_SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1955662u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Error provisioning result types: " + Logs.ExceptionInfo((Exception)ex));
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private void ExecuteDatabaseWrite(SqlCommand command, SearchObjectOwner owner)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(_SearchApp, owner.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			RichResultsUtils.ExecuteNonQuery(command, _SqlSession);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}
}
