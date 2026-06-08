using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Principal;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class ScopesDatabase
{
	private SearchServiceApplication searchApplication;

	private SqlSession sqlSession;

	private Schema schemaManager;

	internal Schema SchemaManager
	{
		get
		{
			if (schemaManager == null)
			{
				schemaManager = new Schema(searchApplication);
			}
			return schemaManager;
		}
	}

	private SqlSession Sql
	{
		get
		{
			if (sqlSession == null)
			{
				sqlSession = new SqlSession(searchApplication.SearchSettingsDatabaseConnectionString);
			}
			return sqlSession;
		}
	}

	internal ScopesDatabase(SearchServiceApplication searchApplication)
	{
		this.searchApplication = searchApplication;
	}

	internal ScopesManagerInfo GetScopesManagerInfo()
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopesManagerInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@AverageCompilationDuration", SqlDbType.Int);
		sqlCommand.Parameters["@AverageCompilationDuration"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@CompilationScheduleType", SqlDbType.SmallInt);
		sqlCommand.Parameters["@CompilationScheduleType"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@CustomCompilationSchedule", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName);
		sqlCommand.Parameters["@CustomCompilationSchedule"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@LastCompilationTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@LastCompilationTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters["@LastCompilationTime"].IsNullable = true;
		sqlCommand.Parameters.Add("@NextCompilationTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@NextCompilationTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@CompilationState", SqlDbType.SmallInt);
		sqlCommand.Parameters["@CompilationState"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@CompilationStartTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@CompilationStartTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters["@CompilationStartTime"].IsNullable = true;
		sqlCommand.Parameters.Add("@CompilationPercentComplete", SqlDbType.SmallInt);
		sqlCommand.Parameters["@CompilationPercentComplete"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@ScopesNeedingCompilation", SqlDbType.Int);
		sqlCommand.Parameters["@ScopesNeedingCompilation"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		ScopesManagerInfo scopesManagerInfo = new ScopesManagerInfo();
		scopesManagerInfo.AverageCompilationDuration = new TimeSpan(0, 0, (int)sqlCommand.Parameters["@AverageCompilationDuration"].Value);
		scopesManagerInfo.CompilationScheduleType = (ScopesCompilationScheduleType)(short)sqlCommand.Parameters["@CompilationScheduleType"].Value;
		ScopesManager.AssertValidCompilationScheduleType(scopesManagerInfo.CompilationScheduleType);
		scopesManagerInfo.CustomCompilationSchedule = (string)sqlCommand.Parameters["@CustomCompilationSchedule"].Value;
		object value = sqlCommand.Parameters["@LastCompilationTime"].Value;
		if (value != DBNull.Value)
		{
			scopesManagerInfo.LastCompilationTime = (DateTime)value;
		}
		scopesManagerInfo.NextCompilationTime = (DateTime)sqlCommand.Parameters["@NextCompilationTime"].Value;
		scopesManagerInfo.CompilationState = (ScopesCompilationState)(short)sqlCommand.Parameters["@CompilationState"].Value;
		ScopesManager.AssertValidCompilationState(scopesManagerInfo.CompilationState);
		value = sqlCommand.Parameters["@CompilationStartTime"].Value;
		if (value != DBNull.Value)
		{
			scopesManagerInfo.CompilationStartTime = (DateTime)value;
		}
		scopesManagerInfo.CompilationPercentComplete = (short)sqlCommand.Parameters["@CompilationPercentComplete"].Value;
		scopesManagerInfo.ScopesNeedingCompilation = (int)sqlCommand.Parameters["@ScopesNeedingCompilation"].Value;
		return scopesManagerInfo;
	}

	internal VolatileScopesManagerInfo GetVolatileScopesManagerInfo()
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetVolatileScopesManagerInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@AverageCompilationDuration", SqlDbType.Int);
		sqlCommand.Parameters["@AverageCompilationDuration"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@LastCompilationTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@LastCompilationTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters["@LastCompilationTime"].IsNullable = true;
		sqlCommand.Parameters.Add("@NextCompilationTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@NextCompilationTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@CompilationState", SqlDbType.SmallInt);
		sqlCommand.Parameters["@CompilationState"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@CompilationStartTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@CompilationStartTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters["@CompilationStartTime"].IsNullable = true;
		sqlCommand.Parameters.Add("@CompilationPercentComplete", SqlDbType.SmallInt);
		sqlCommand.Parameters["@CompilationPercentComplete"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@ScopesNeedingCompilation", SqlDbType.Int);
		sqlCommand.Parameters["@ScopesNeedingCompilation"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		VolatileScopesManagerInfo volatileScopesManagerInfo = new VolatileScopesManagerInfo();
		volatileScopesManagerInfo.AverageCompilationDuration = new TimeSpan(0, 0, (int)sqlCommand.Parameters["@AverageCompilationDuration"].Value);
		object value = sqlCommand.Parameters["@LastCompilationTime"].Value;
		if (value != DBNull.Value)
		{
			volatileScopesManagerInfo.LastCompilationTime = (DateTime)value;
		}
		volatileScopesManagerInfo.NextCompilationTime = (DateTime)sqlCommand.Parameters["@NextCompilationTime"].Value;
		volatileScopesManagerInfo.CompilationState = (ScopesCompilationState)(short)sqlCommand.Parameters["@CompilationState"].Value;
		ScopesManager.AssertValidCompilationState(volatileScopesManagerInfo.CompilationState);
		value = sqlCommand.Parameters["@CompilationStartTime"].Value;
		if (value != DBNull.Value)
		{
			volatileScopesManagerInfo.CompilationStartTime = (DateTime)value;
		}
		volatileScopesManagerInfo.CompilationPercentComplete = (short)sqlCommand.Parameters["@CompilationPercentComplete"].Value;
		volatileScopesManagerInfo.ScopesNeedingCompilation = (int)sqlCommand.Parameters["@ScopesNeedingCompilation"].Value;
		return volatileScopesManagerInfo;
	}

	internal void SetScopesManagerInfo(ScopesManagerInfo managerInfo)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetScopesManagerInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		ScopesManager.AssertValidCompilationScheduleType(managerInfo.CompilationScheduleType);
		sqlCommand.Parameters.Add("@CompilationScheduleType", SqlDbType.Int).Value = managerInfo.CompilationScheduleType;
		sqlCommand.Parameters.Add("@CustomCompilationSchedule", SqlDbType.NVarChar).Value = managerInfo.CustomCompilationSchedule;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	internal void StartScopesCompilation()
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_StartScopesCompilation");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	internal int GetScopesCount()
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopesCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlCommand.Parameters["@Count"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@Count"].Value;
	}

	internal int GetVisibleScopesCount()
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetVisibleScopesCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlCommand.Parameters["@Count"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@Count"].Value;
	}

	internal List<ScopeInfo> GetScopesInfo()
	{
		List<ScopeInfo> list = new List<ScopeInfo>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopesInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				ScopeInfo item = CreateScopeInfoFromRow(sqlDataReader);
				list.Add(item);
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	internal List<ScopeInfo> GetScopesForConsumer(string consumerName)
	{
		List<ScopeInfo> list = new List<ScopeInfo>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopesForConsumer");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = consumerName;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				ScopeInfo item = CreateScopeInfoFromRow(sqlDataReader);
				list.Add(item);
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	internal List<ScopeInfo> GetUnusedScopesForConsumer(string consumerName)
	{
		List<ScopeInfo> list = new List<ScopeInfo>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetUnusedScopesForConsumer");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = consumerName;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				ScopeInfo item = CreateScopeInfoFromRow(sqlDataReader);
				list.Add(item);
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	private static ScopeInfo CreateScopeInfoFromRow(SqlDataReader reader)
	{
		string alternateResultsPage = null;
		object obj = reader["AlternateResultsPageUrl"];
		if (obj != DBNull.Value)
		{
			alternateResultsPage = (string)obj;
		}
		DateTime lastCompilationTime = DateTime.MinValue;
		obj = reader["LastCompilationTime"];
		if (obj != DBNull.Value)
		{
			lastCompilationTime = (DateTime)obj;
		}
		ScopeInfo scopeInfo = new ScopeInfo();
		scopeInfo.ConsumerName = (string)reader["ConsumerName"];
		scopeInfo.Name = (string)reader["Name"];
		scopeInfo.Description = (string)reader["Description"];
		scopeInfo.DisplayInAdminUI = (bool)reader["DisplayInAdminUI"];
		scopeInfo.AlternateResultsPage = alternateResultsPage;
		scopeInfo.CompilationType = (ScopeCompilationType)(short)reader["CompilationType"];
		scopeInfo.Id = (int)reader["ScopeID"];
		scopeInfo.CompilationState = (ScopeCompilationState)(short)reader["CompilationState"];
		Scope.AssertValidCompilationState(scopeInfo.CompilationState);
		scopeInfo.LastCompilationTime = lastCompilationTime;
		scopeInfo.LastModifiedTime = (DateTime)reader["LastModifiedTime"];
		scopeInfo.LastModifiedBy = (string)reader["LastModifiedBy"];
		scopeInfo.Filter = ((reader["Filter"] != DBNull.Value) ? ((string)reader["Filter"]) : null);
		return scopeInfo;
	}

	internal int GetScopeIDFromName(string consumerName, string name)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeIDFromName");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = consumerName;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = name;
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int);
		sqlCommand.Parameters["@ScopeID"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		if (Convert.IsDBNull(sqlCommand.Parameters["@ScopeID"].Value))
		{
			throw new ScopeNotFoundException();
		}
		return (int)sqlCommand.Parameters["@ScopeID"].Value;
	}

	internal int GetDisplayGroupsCount()
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeDisplayGroupsCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlCommand.Parameters["@Count"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@Count"].Value;
	}

	internal List<DisplayGroupInfo> GetDisplayGroupsInfo()
	{
		List<DisplayGroupInfo> list = new List<DisplayGroupInfo>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeDisplayGroupsInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				DisplayGroupInfo item = CreateDisplayGroupInfoFromRow(sqlDataReader);
				list.Add(item);
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	internal List<DisplayGroupInfo> GetDisplayGroupsForConsumer(string consumerName)
	{
		List<DisplayGroupInfo> list = new List<DisplayGroupInfo>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeDisplayGroupsForConsumer");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = consumerName;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				DisplayGroupInfo item = CreateDisplayGroupInfoFromRow(sqlDataReader);
				list.Add(item);
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	private static DisplayGroupInfo CreateDisplayGroupInfoFromRow(SqlDataReader reader)
	{
		DisplayGroupInfo displayGroupInfo = new DisplayGroupInfo();
		displayGroupInfo.Name = (string)reader["Name"];
		displayGroupInfo.Description = (string)reader["Description"];
		displayGroupInfo.ConsumerName = (string)reader["ConsumerName"];
		displayGroupInfo.DisplayInAdminUI = (bool)reader["DisplayInAdminUI"];
		displayGroupInfo.IsUndeletable = (bool)reader["Undeletable"];
		displayGroupInfo.Id = (int)reader["DisplayGroupID"];
		displayGroupInfo.DefaultScopeID = (int)reader["DefaultScopeID"];
		displayGroupInfo.LastModifiedTime = (DateTime)reader["LastModifiedTime"];
		displayGroupInfo.LastModifiedBy = (string)reader["LastModifiedBy"];
		return displayGroupInfo;
	}

	internal int GetDisplayGroupIDFromName(string consumerName, string name)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeDisplayGroupIDFromName");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = consumerName;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = name;
		sqlCommand.Parameters.Add("@DisplayGroupID", SqlDbType.Int);
		sqlCommand.Parameters["@DisplayGroupID"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@DisplayGroupID"].Value;
	}

	internal int AddScope(ScopeInfo scopeInfo, out int statusCode)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddScope");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName).Value = scopeInfo.Name;
		sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar, ScopesManager.MaxCharactersInDescription).Value = scopeInfo.Description;
		if (!string.IsNullOrEmpty(scopeInfo.SiteUrl))
		{
			new Uri(scopeInfo.SiteUrl);
		}
		string value = (string.IsNullOrEmpty(scopeInfo.ConsumerName) ? null : scopeInfo.ConsumerName);
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName).Value = value;
		sqlCommand.Parameters.Add("@DisplayInAdminUI", SqlDbType.Bit).Value = scopeInfo.DisplayInAdminUI;
		if (scopeInfo.AlternateResultsPage != null)
		{
			sqlCommand.Parameters.Add("@AlternateResultsPageUrl", SqlDbType.NVarChar, ScopesManager.MaxCharactersInUrl).Value = scopeInfo.AlternateResultsPage;
		}
		Scope.AssertValidCompilationType(scopeInfo.CompilationType);
		sqlCommand.Parameters.Add("@CompilationType", SqlDbType.SmallInt).Value = (int)scopeInfo.CompilationType;
		sqlCommand.Parameters.Add("@ModifierName", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName).Value = GetModifierName();
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int);
		sqlCommand.Parameters["@ScopeID"].Direction = ParameterDirection.Output;
		if (scopeInfo.Filter != null)
		{
			sqlCommand.Parameters.Add("@Filter", SqlDbType.NVarChar, ScopesManager.MaxCharactersInFilter).Value = scopeInfo.Filter;
		}
		statusCode = 0;
		try
		{
			Sql.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			statusCode = ex.Number;
			return -1;
		}
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			statusCode = 1;
			return -1;
		}
		return (int)sqlCommand.Parameters["@ScopeID"].Value;
	}

	internal void DropScope(int scopeId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DropScope");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int).Value = scopeId;
		sqlCommand.Parameters.Add("@ModifierName", SqlDbType.NVarChar).Value = GetModifierName();
		Sql.ExecuteNonQuery(sqlCommand);
	}

	internal List<int> GetContainingDisplayGroups(int scopeId)
	{
		List<int> list = new List<int>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetContainingScopeDisplayGroups");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int).Value = scopeId;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				list.Add((int)sqlDataReader["DisplayGroupID"]);
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	internal ScopeInfo GetScopeInfo(int scopeId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int).Value = scopeId;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName);
		sqlCommand.Parameters["@Name"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar, ScopesManager.MaxCharactersInDescription);
		sqlCommand.Parameters["@Description"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName);
		sqlCommand.Parameters["@ConsumerName"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@DisplayInAdminUI", SqlDbType.Bit);
		sqlCommand.Parameters["@DisplayInAdminUI"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@AlternateResultsPageUrl", SqlDbType.NVarChar, ScopesManager.MaxCharactersInUrl);
		sqlCommand.Parameters["@AlternateResultsPageUrl"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters["@AlternateResultsPageUrl"].IsNullable = true;
		sqlCommand.Parameters.Add("@CompilationType", SqlDbType.SmallInt);
		sqlCommand.Parameters["@CompilationType"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@CompilationState", SqlDbType.SmallInt);
		sqlCommand.Parameters["@CompilationState"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@LastCompilationTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@LastCompilationTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters["@LastCompilationTime"].IsNullable = true;
		sqlCommand.Parameters.Add("@LastModifiedTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@LastModifiedTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@LastModifiedBy", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName);
		sqlCommand.Parameters["@LastModifiedBy"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@Filter", SqlDbType.NVarChar, ScopesManager.MaxCharactersInFilter);
		sqlCommand.Parameters["@Filter"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		ScopeInfo scopeInfo = new ScopeInfo();
		scopeInfo.Id = scopeId;
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			scopeInfo.IsDeleted = true;
			return scopeInfo;
		}
		scopeInfo.Name = (string)sqlCommand.Parameters["@Name"].Value;
		scopeInfo.Description = (string)sqlCommand.Parameters["@Description"].Value;
		string consumerName = (string)sqlCommand.Parameters["@ConsumerName"].Value;
		scopeInfo.ConsumerName = consumerName;
		scopeInfo.DisplayInAdminUI = (bool)sqlCommand.Parameters["@DisplayInAdminUI"].Value;
		object value = sqlCommand.Parameters["@AlternateResultsPageUrl"].Value;
		if (value != DBNull.Value)
		{
			scopeInfo.AlternateResultsPage = (string)value;
		}
		else
		{
			scopeInfo.AlternateResultsPage = null;
		}
		scopeInfo.CompilationType = (ScopeCompilationType)(short)sqlCommand.Parameters["@CompilationType"].Value;
		scopeInfo.CompilationState = (ScopeCompilationState)(short)sqlCommand.Parameters["@CompilationState"].Value;
		Scope.AssertValidCompilationState(scopeInfo.CompilationState);
		scopeInfo.LastCompilationTime = DateTime.MinValue;
		value = sqlCommand.Parameters["@LastCompilationTime"].Value;
		if (value != DBNull.Value)
		{
			scopeInfo.LastCompilationTime = (DateTime)value;
		}
		scopeInfo.LastModifiedTime = (DateTime)sqlCommand.Parameters["@LastModifiedTime"].Value;
		scopeInfo.LastModifiedBy = (string)sqlCommand.Parameters["@LastModifiedBy"].Value;
		value = sqlCommand.Parameters["@Filter"].Value;
		if (value != DBNull.Value)
		{
			scopeInfo.Filter = (string)value;
		}
		return scopeInfo;
	}

	internal ScopeInfo GetVolatileScopeInfo(int scopeId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetVolatileScopeInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int).Value = scopeId;
		sqlCommand.Parameters.Add("@CompilationState", SqlDbType.SmallInt);
		sqlCommand.Parameters["@CompilationState"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@LastCompilationTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@LastCompilationTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters["@LastCompilationTime"].IsNullable = true;
		Sql.ExecuteNonQuery(sqlCommand);
		ScopeInfo scopeInfo = new ScopeInfo();
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			scopeInfo.IsDeleted = true;
			return scopeInfo;
		}
		scopeInfo.CompilationState = (ScopeCompilationState)(short)sqlCommand.Parameters["@CompilationState"].Value;
		Scope.AssertValidCompilationState(scopeInfo.CompilationState);
		scopeInfo.LastCompilationTime = DateTime.MinValue;
		object value = sqlCommand.Parameters["@LastCompilationTime"].Value;
		if (value != DBNull.Value)
		{
			scopeInfo.LastCompilationTime = (DateTime)value;
		}
		return scopeInfo;
	}

	internal void SetScopeInfo(ScopeInfo scopeInfo)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetScopeInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int).Value = scopeInfo.Id;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = scopeInfo.Name;
		sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = scopeInfo.Description;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = (string.IsNullOrEmpty(scopeInfo.ConsumerName) ? null : scopeInfo.ConsumerName);
		sqlCommand.Parameters.Add("@DisplayInAdminUI", SqlDbType.Bit).Value = scopeInfo.DisplayInAdminUI;
		if (scopeInfo.AlternateResultsPage != null)
		{
			sqlCommand.Parameters.Add("@AlternateResultsPageUrl", SqlDbType.NVarChar).Value = scopeInfo.AlternateResultsPage;
		}
		Scope.AssertValidCompilationType(scopeInfo.CompilationType);
		sqlCommand.Parameters.Add("@CompilationType", SqlDbType.SmallInt).Value = (short)scopeInfo.CompilationType;
		sqlCommand.Parameters.Add("@ModifierName", SqlDbType.NVarChar).Value = GetModifierName();
		sqlCommand.Parameters.Add("@Filter", SqlDbType.NVarChar).Value = scopeInfo.Filter;
		try
		{
			Sql.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			if (2627 == ex.Number)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DuplicateNameException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.A_Scope_Name),
					scopeInfo.Name
				}));
			}
			throw;
		}
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			DeletedConcurrencyException ex2 = new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Scope_Name),
				scopeInfo.Name
			}));
			scopeInfo.IsDeleted = true;
			throw ex2;
		}
	}

	internal int GetRulesCount(int scopeId, out int statusCode)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeRulesCount");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int).Value = scopeId;
		sqlCommand.Parameters.Add("@Count", SqlDbType.Int);
		sqlCommand.Parameters["@Count"].Direction = ParameterDirection.Output;
		statusCode = 0;
		Sql.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			statusCode = 1;
			return -1;
		}
		return (int)sqlCommand.Parameters["@Count"].Value;
	}

	internal List<RuleInfo> GetRulesInfo(int scopeId, out int statusCode)
	{
		List<RuleInfo> list = new List<RuleInfo>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeRulesInfo"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int).Value = scopeId;
			statusCode = 0;
			SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
			try
			{
				while (sqlDataReader.Read())
				{
					RuleInfo ruleInfo = new RuleInfo();
					ruleInfo.RuleType = (ScopeRuleType)(short)sqlDataReader["RuleType"];
					switch (ruleInfo.RuleType)
					{
					case ScopeRuleType.Url:
						ruleInfo.FilterBehavior = (ScopeRuleFilterBehavior)(short)sqlDataReader["FilterBehavior"];
						ruleInfo.UrlRuleType = (UrlScopeRuleType)(short)sqlDataReader["UrlRuleType"];
						ruleInfo.UserValue = (string)sqlDataReader["UserValueString"];
						break;
					case ScopeRuleType.PropertyQuery:
					{
						ruleInfo.FilterBehavior = (ScopeRuleFilterBehavior)(short)sqlDataReader["FilterBehavior"];
						ManagedProperty managedProperty = SchemaManager.AllManagedProperties[(int)sqlDataReader["PropertyID"]];
						ruleInfo.ManagedProperty = new ManagedPropertyInfo();
						ruleInfo.ManagedProperty.Pid = managedProperty.pid;
						ruleInfo.ManagedProperty.Name = managedProperty.Name;
						ruleInfo.ManagedProperty.ManagedType = managedProperty.ManagedType;
						ruleInfo.ManagedProperty.EnabledForScoping = managedProperty.EnabledForScoping;
						ruleInfo.UserValue = (string)sqlDataReader["UserValueString"];
						break;
					}
					}
					ruleInfo.Id = (int)sqlDataReader["RuleID"];
					list.Add(ruleInfo);
				}
			}
			finally
			{
				sqlDataReader.Close();
			}
			if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
			{
				statusCode = 1;
			}
		}
		return list;
	}

	internal int AddRule(RuleInfo ruleInfo, int scopeId)
	{
		NormalizeRuleInfo(ruleInfo);
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddScopeRule");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ScopeID", SqlDbType.Int).Value = scopeId;
		ScopeRule.AssertValidFilterBehavior(ruleInfo.FilterBehavior);
		sqlCommand.Parameters.Add("@FilterBehavior", SqlDbType.SmallInt).Value = (int)ruleInfo.FilterBehavior;
		ScopeRule.AssertValidRuleType(ruleInfo.RuleType);
		sqlCommand.Parameters.Add("@RuleType", SqlDbType.SmallInt).Value = (int)ruleInfo.RuleType;
		if (ruleInfo.RuleType == ScopeRuleType.Url)
		{
			UrlScopeRule.AssertValidUrlRuleType(ruleInfo.UrlRuleType);
		}
		sqlCommand.Parameters.Add("@UrlRuleType", SqlDbType.SmallInt).Value = (int)ruleInfo.UrlRuleType;
		sqlCommand.Parameters.Add("@PropertyID", SqlDbType.Int).Value = ((ruleInfo.ManagedProperty != null) ? ruleInfo.ManagedProperty.Pid : 0);
		sqlCommand.Parameters.Add("@UserValueString", SqlDbType.NVarChar).Value = ruleInfo.UserValue;
		sqlCommand.Parameters.Add("@ModifierName", SqlDbType.NVarChar).Value = GetModifierName();
		sqlCommand.Parameters.Add("@RuleID", SqlDbType.Int);
		sqlCommand.Parameters["@RuleID"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@RuleID"].Value;
	}

	internal void DropRule(int ruleId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DropScopeRule");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@RuleID", SqlDbType.Int).Value = ruleId;
		sqlCommand.Parameters.Add("@ModifierName", SqlDbType.NVarChar).Value = GetModifierName();
		Sql.ExecuteNonQuery(sqlCommand);
	}

	internal RuleInfo GetRuleInfo(int ruleId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeRuleInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@RuleID", SqlDbType.Int).Value = ruleId;
		sqlCommand.Parameters.Add("@FilterBehavior", SqlDbType.SmallInt);
		sqlCommand.Parameters["@FilterBehavior"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@RuleType", SqlDbType.SmallInt);
		sqlCommand.Parameters["@RuleType"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@UrlRuleType", SqlDbType.SmallInt);
		sqlCommand.Parameters["@UrlRuleType"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@PropertyID", SqlDbType.Int);
		sqlCommand.Parameters["@PropertyID"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@UserValueString", SqlDbType.NVarChar, ScopesManager.MaxCharactersInUrl);
		sqlCommand.Parameters["@UserValueString"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		RuleInfo ruleInfo = new RuleInfo();
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			ruleInfo.IsDeleted = true;
			return ruleInfo;
		}
		ruleInfo.Id = ruleId;
		ruleInfo.RuleType = (ScopeRuleType)(short)sqlCommand.Parameters["@RuleType"].Value;
		switch (ruleInfo.RuleType)
		{
		case ScopeRuleType.Url:
			ruleInfo.FilterBehavior = (ScopeRuleFilterBehavior)(short)sqlCommand.Parameters["@FilterBehavior"].Value;
			ruleInfo.UrlRuleType = (UrlScopeRuleType)(short)sqlCommand.Parameters["@UrlRuleType"].Value;
			ruleInfo.UserValue = (string)sqlCommand.Parameters["@UserValueString"].Value;
			break;
		case ScopeRuleType.PropertyQuery:
		{
			ruleInfo.FilterBehavior = (ScopeRuleFilterBehavior)(short)sqlCommand.Parameters["@FilterBehavior"].Value;
			ManagedProperty managedProperty = SchemaManager.AllManagedProperties[(int)sqlCommand.Parameters["@PropertyID"].Value];
			ruleInfo.ManagedProperty = new ManagedPropertyInfo();
			ruleInfo.ManagedProperty.Pid = managedProperty.pid;
			ruleInfo.ManagedProperty.Name = managedProperty.Name;
			ruleInfo.ManagedProperty.ManagedType = managedProperty.ManagedType;
			ruleInfo.ManagedProperty.EnabledForScoping = managedProperty.EnabledForScoping;
			ruleInfo.UserValue = (string)sqlCommand.Parameters["@UserValueString"].Value;
			break;
		}
		}
		ruleInfo.Id = ruleId;
		return ruleInfo;
	}

	internal void SetRuleInfo(RuleInfo ruleInfo)
	{
		NormalizeRuleInfo(ruleInfo);
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetScopeRuleInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@RuleID", SqlDbType.Int).Value = ruleInfo.Id;
		ScopeRule.AssertValidFilterBehavior(ruleInfo.FilterBehavior);
		sqlCommand.Parameters.Add("@FilterBehavior", SqlDbType.SmallInt).Value = (short)ruleInfo.FilterBehavior;
		if (ruleInfo.RuleType == ScopeRuleType.Url)
		{
			UrlScopeRule.AssertValidUrlRuleType(ruleInfo.UrlRuleType);
		}
		sqlCommand.Parameters.Add("@UrlRuleType", SqlDbType.SmallInt).Value = (short)ruleInfo.UrlRuleType;
		sqlCommand.Parameters.Add("@PropertyID", SqlDbType.Int).Value = ((ruleInfo.ManagedProperty != null) ? ruleInfo.ManagedProperty.Pid : 0);
		sqlCommand.Parameters.Add("@UserValueString", SqlDbType.NVarChar).Value = ruleInfo.UserValue;
		sqlCommand.Parameters.Add("@ModifierName", SqlDbType.NVarChar).Value = GetModifierName();
		Sql.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			DeletedConcurrencyException ex = new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ScopeRule_Name),
				ruleInfo.Id.ToString(CultureInfo.InvariantCulture)
			}));
			ruleInfo.IsDeleted = true;
			throw ex;
		}
	}

	private void NormalizeRuleInfo(RuleInfo rule)
	{
		if (rule.RuleType == ScopeRuleType.Url && rule.UrlRuleType == UrlScopeRuleType.Folder && (bool)searchApplication.GetSetting("Schema:ScopeRule_UrlFolder_UseCrawlZone"))
		{
			rule.UserValue = GetNormalizedMatchingString(rule.UserValue);
		}
	}

	private static string GetNormalizedMatchingString(string matchingString)
	{
		Uri uri = null;
		try
		{
			uri = new Uri(matchingString);
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(1731294579u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "matching string {0} was not a valid URL", matchingString);
		}
		if (uri != null)
		{
			try
			{
				return SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri, (SPUrlZone?)(SPUrlZone)0).ToString().TrimEnd('/');
			}
			catch (Exception)
			{
				ULS.SendTraceTag(1731294580u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "matching string could not be mapped to site {0}", "<PII siteUrl>");
			}
		}
		return matchingString;
	}

	internal int AddDisplayGroup(DisplayGroupInfo displayGroupInfo, out int statusCode)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddScopeDisplayGroup");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName).Value = displayGroupInfo.Name;
		sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar, ScopesManager.MaxCharactersInDescription).Value = displayGroupInfo.Description;
		if (!string.IsNullOrEmpty(displayGroupInfo.SiteUrl))
		{
			new Uri(displayGroupInfo.SiteUrl);
		}
		string value = (string.IsNullOrEmpty(displayGroupInfo.ConsumerName) ? null : displayGroupInfo.ConsumerName);
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName).Value = value;
		sqlCommand.Parameters.Add("@DisplayInAdminUI", SqlDbType.Bit).Value = displayGroupInfo.DisplayInAdminUI;
		sqlCommand.Parameters.Add("@Undeletable", SqlDbType.Bit).Value = displayGroupInfo.IsUndeletable;
		sqlCommand.Parameters.Add("@DefaultScopeID", SqlDbType.Int).Value = displayGroupInfo.DefaultScopeID;
		sqlCommand.Parameters.Add("@ModifierName", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName).Value = GetModifierName();
		sqlCommand.Parameters.Add("@DisplayGroupID", SqlDbType.Int);
		sqlCommand.Parameters["@DisplayGroupID"].Direction = ParameterDirection.Output;
		statusCode = 0;
		try
		{
			Sql.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			statusCode = ex.Number;
			return -1;
		}
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			statusCode = 1;
			return -1;
		}
		return (int)sqlCommand.Parameters["@DisplayGroupID"].Value;
	}

	internal void DropDisplayGroup(int displayGroupId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DropScopeDisplayGroup");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@DisplayGroupID", SqlDbType.Int).Value = displayGroupId;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	internal DisplayGroupInfo GetDisplayGroupInfo(int displayGroupId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeDisplayGroupInfo");
		DisplayGroupInfo displayGroupInfo = new DisplayGroupInfo();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@DisplayGroupID", SqlDbType.Int).Value = displayGroupId;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName);
		sqlCommand.Parameters["@Name"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar, ScopesManager.MaxCharactersInDescription);
		sqlCommand.Parameters["@Description"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName);
		sqlCommand.Parameters["@ConsumerName"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@DisplayInAdminUI", SqlDbType.Bit);
		sqlCommand.Parameters["@DisplayInAdminUI"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@Undeletable", SqlDbType.Bit);
		sqlCommand.Parameters["@Undeletable"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@DefaultScopeID", SqlDbType.Int);
		sqlCommand.Parameters["@DefaultScopeID"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@LastModifiedTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@LastModifiedTime"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@LastModifiedBy", SqlDbType.NVarChar, ScopesManager.MaxCharactersInName);
		sqlCommand.Parameters["@LastModifiedBy"].Direction = ParameterDirection.Output;
		Sql.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			displayGroupInfo.IsDeleted = true;
			return displayGroupInfo;
		}
		displayGroupInfo.Id = displayGroupId;
		displayGroupInfo.Name = (string)sqlCommand.Parameters["@Name"].Value;
		displayGroupInfo.Description = (string)sqlCommand.Parameters["@Description"].Value;
		string consumerName = (string)sqlCommand.Parameters["@ConsumerName"].Value;
		displayGroupInfo.ConsumerName = consumerName;
		displayGroupInfo.DisplayInAdminUI = (bool)sqlCommand.Parameters["@DisplayInAdminUI"].Value;
		displayGroupInfo.IsUndeletable = (bool)sqlCommand.Parameters["@Undeletable"].Value;
		displayGroupInfo.DefaultScopeID = (int)sqlCommand.Parameters["@DefaultScopeID"].Value;
		displayGroupInfo.LastModifiedTime = (DateTime)sqlCommand.Parameters["@LastModifiedTime"].Value;
		displayGroupInfo.LastModifiedBy = (string)sqlCommand.Parameters["@LastModifiedBy"].Value;
		return displayGroupInfo;
	}

	internal void SetDisplayGroupInfo(DisplayGroupInfo displayGroupInfo)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetScopeDisplayGroupInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@DisplayGroupID", SqlDbType.Int).Value = displayGroupInfo.Id;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = displayGroupInfo.Name;
		sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = displayGroupInfo.Description;
		sqlCommand.Parameters.Add("@DisplayInAdminUI", SqlDbType.Bit).Value = displayGroupInfo.DisplayInAdminUI;
		sqlCommand.Parameters.Add("@Undeletable", SqlDbType.Bit).Value = displayGroupInfo.IsUndeletable;
		sqlCommand.Parameters.Add("@DefaultScopeID", SqlDbType.Int).Value = displayGroupInfo.DefaultScopeID;
		sqlCommand.Parameters.Add("@ModifierName", SqlDbType.NVarChar).Value = GetModifierName();
		try
		{
			Sql.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			if (2627 == ex.Number)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.DuplicateNameException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.A_ScopeDisplayGroup_Name),
					displayGroupInfo.Name
				}));
			}
			throw;
		}
		if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
		{
			DeletedConcurrencyException ex2 = new DeletedConcurrencyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_Name),
				displayGroupInfo.Name
			}));
			displayGroupInfo.IsDeleted = true;
			throw ex2;
		}
	}

	internal List<int> GetDisplayGroupListInfo(int displayGroupId)
	{
		List<int> list = new List<int>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetScopeDisplayGroupListInfo");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@DisplayGroupID", SqlDbType.Int).Value = displayGroupId;
		SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand);
		try
		{
			while (sqlDataReader.Read())
			{
				list.Add((int)sqlDataReader["ScopeID"]);
			}
			return list;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	internal void SetDisplayGroupListInfo(int displayGroupId, IList<int> scopeIds)
	{
		SqlSession sql = Sql;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_BeginScopeDisplayGroupList"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@DisplayGroupID", SqlDbType.Int).Value = displayGroupId;
			sql.ExecuteNonQuery(sqlCommand);
		}
		using (SqlCommand sqlCommand2 = new SqlCommand("dbo.proc_MSS_SetScopeDisplayGroupListItem"))
		{
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.Add("@DisplayGroupID", SqlDbType.Int).Value = displayGroupId;
			sqlCommand2.Parameters.Add("@ScopeID", SqlDbType.Int);
			sqlCommand2.Parameters.Add("@Rank", SqlDbType.Int);
			int num = 0;
			foreach (int scopeId in scopeIds)
			{
				sqlCommand2.Parameters["@ScopeID"].Value = scopeId;
				sqlCommand2.Parameters["@Rank"].Value = -num - 1;
				sql.ExecuteNonQuery(sqlCommand2);
				num++;
			}
		}
		using SqlCommand sqlCommand3 = new SqlCommand("dbo.proc_MSS_EndScopeDisplayGroupList");
		sqlCommand3.CommandType = CommandType.StoredProcedure;
		sqlCommand3.Parameters.Add("@DisplayGroupID", SqlDbType.Int).Value = displayGroupId;
		sql.ExecuteNonQuery(sqlCommand3);
	}

	private string GetBestAvailableName(Scope scope)
	{
		if (scope.name == null)
		{
			return scope.id.ToString();
		}
		return scope.name;
	}

	private string GetBestAvailableName(ScopeDisplayGroup group)
	{
		if (group.name == null)
		{
			return group.id.ToString();
		}
		return group.name;
	}

	internal void DropConsumer(string consumerName)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DropConsumer");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = consumerName;
		Sql.ExecuteNonQuery(sqlCommand);
	}

	internal List<string> GetConsumers()
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetConsumers");
		List<string> list = new List<string>();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1684878645u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}", SearchAdminUtils.MakeSqlTraceString(sqlCommand));
		}
		using (SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand))
		{
			while (sqlDataReader.Read())
			{
				list.Add((string)sqlDataReader["ConsumerName"]);
			}
		}
		return list;
	}

	internal int AddConsumer(string consumerName)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddConsumer");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = consumerName;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1684878646u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}", SearchAdminUtils.MakeSqlTraceString(sqlCommand));
		}
		Sql.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@ReturnValue"].Value;
	}

	internal List<string> GetChangedConsumers(ref long lastChangeTimeStamp)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_ScopeCacheGetChangedConsumers");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Since", SqlDbType.BigInt).Value = lastChangeTimeStamp;
		List<string> list = new List<string>();
		using (SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand))
		{
			while (sqlDataReader.Read())
			{
				list.Add((string)sqlDataReader["ConsumerName"]);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				lastChangeTimeStamp = (int)sqlDataReader["LastConsumerChangeID"];
			}
		}
		return list;
	}

	internal ConsumerInfo GetConsumerInformation(string consumerName)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_ScopeCacheGetChanges");
		ConsumerInfo consumerInfo = new ConsumerInfo();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ConsumerName", SqlDbType.NVarChar).Value = consumerName;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1684878647u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}", SearchAdminUtils.MakeSqlTraceString(sqlCommand));
		}
		using (SqlDataReader sqlDataReader = Sql.ExecuteReader(sqlCommand))
		{
			consumerInfo.ConsumerScopes = new List<ScopeInfo>();
			consumerInfo.ConsumerDisplayGroups = new List<DisplayGroupInfo>();
			consumerInfo.DisplayGroupMemberships = new List<DisplayGroupMembership>();
			while (sqlDataReader.Read())
			{
				string alternateResultsPage = null;
				object obj = sqlDataReader["AlternateResultsPageUrl"];
				if (obj != DBNull.Value)
				{
					alternateResultsPage = (string)obj;
				}
				ScopeInfo scopeInfo = new ScopeInfo();
				scopeInfo.Id = (int)sqlDataReader["ScopeID"];
				scopeInfo.Name = (string)sqlDataReader["Name"];
				scopeInfo.Description = (string)sqlDataReader["Description"];
				scopeInfo.AlternateResultsPage = alternateResultsPage;
				scopeInfo.CompilationState = (ScopeCompilationState)(short)sqlDataReader["CompilationState"];
				scopeInfo.Filter = ((sqlDataReader["Filter"] != DBNull.Value) ? ((string)sqlDataReader["Filter"]) : null);
				consumerInfo.ConsumerScopes.Add(scopeInfo);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				DisplayGroupInfo displayGroupInfo = new DisplayGroupInfo();
				displayGroupInfo.Name = (string)sqlDataReader["Name"];
				displayGroupInfo.DefaultScopeID = (int)sqlDataReader["DefaultScopeID"];
				displayGroupInfo.Id = (int)sqlDataReader["DisplayGroupID"];
				consumerInfo.ConsumerDisplayGroups.Add(displayGroupInfo);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				DisplayGroupMembership displayGroupMembership = new DisplayGroupMembership();
				displayGroupMembership.DisplayGroupId = (int)sqlDataReader["DisplayGroupID"];
				displayGroupMembership.ScopeId = (int)sqlDataReader["ScopeID"];
				consumerInfo.DisplayGroupMemberships.Add(displayGroupMembership);
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				consumerInfo.LastRefreshTimeStamp = (long)sqlDataReader["LastUpdate"];
			}
		}
		return consumerInfo;
	}

	private string GetModifierName()
	{
		return WindowsIdentity.GetCurrent().Name;
	}
}
