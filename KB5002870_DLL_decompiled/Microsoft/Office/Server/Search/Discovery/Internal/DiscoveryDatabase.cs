using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal sealed class DiscoveryDatabase
{
	private SearchServiceApplication searchApplication;

	private SqlSession sqlSession;

	private TimeSpan oldActionsCleanupTimeSpan = TimeSpan.FromDays(Constants.OldActionCleanUpThreashold);

	private SqlSession Sql
	{
		get
		{
			if (sqlSession == null)
			{
				sqlSession = new SqlSession(searchApplication.SearchAdminDatabaseConnectionString);
			}
			return sqlSession;
		}
	}

	internal DiscoveryDatabase(SearchServiceApplication searchApplication)
	{
		this.searchApplication = searchApplication;
	}

	internal DiscoveryActionStatus[] InvokeDiscoveryActions(Guid partitionId, DiscoveryAction[] actions)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (actions == null)
		{
			throw new ArgumentNullException("actions");
		}
		if (actions.Length == 0)
		{
			return null;
		}
		DataTable dataTable = GetDataTable(actions, partitionId);
		using (SqlCommand sqlCommand = new SqlCommand(StoredProcedureNames.AddDiscoveryActions))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = new SqlParameter(SqlParameterNames.DiscoveryActions, dataTable);
			sqlParameter.SqlDbType = SqlDbType.Structured;
			sqlParameter.TypeName = SqlTableNames.DiscoveryActionType;
			sqlCommand.Parameters.Add(sqlParameter);
			SqlParameter sqlParameter2 = new SqlParameter(SqlParameterNames.TimeNow, DateTime.Now.ToUniversalTime());
			sqlParameter2.SqlDbType = SqlDbType.DateTime;
			sqlCommand.Parameters.Add(sqlParameter2);
			SqlParameter sqlParameter3 = new SqlParameter(SqlParameterNames.RetVal, SqlDbType.Int);
			sqlParameter3.Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add(sqlParameter3);
			Sql.ExecuteNonQuery(sqlCommand);
			int num = (int)sqlCommand.Parameters[SqlParameterNames.RetVal].Value;
			if (num != 0)
			{
				throw new SPException(string.Format(ErrorStrings.StoredprocedureReturnvalueError, num, sqlCommand.CommandText));
			}
		}
		return DiscoveryActionStatus.FromDiscoveryActions((IList<IDiscoveryAction>)(object)actions, (DiscoveryStatus)2, string.Empty);
	}

	internal DiscoveryActionStatus[] GetDiscoveryActionStatus()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		using SqlCommand sqlCommand = new SqlCommand(StoredProcedureNames.GetDiscoveryActionStatus);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter(SqlParameterNames.RetVal, SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add(sqlParameter);
		DataSet dataSet = new DataSet();
		Sql.Fill(dataSet, sqlCommand);
		int num = (int)sqlCommand.Parameters[SqlParameterNames.RetVal].Value;
		if (num != 0)
		{
			throw new SPException(string.Format(ErrorStrings.StoredprocedureReturnvalueError, num, sqlCommand.CommandText));
		}
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			return GetActionStatusFromSql(dataSet.Tables[0]);
		}
		return null;
	}

	internal DiscoveryAction[] GetDiscoveryActions()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		using SqlCommand sqlCommand = new SqlCommand(StoredProcedureNames.GetDiscoveryActions);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter(SqlParameterNames.TimeNow, DateTime.Now.ToUniversalTime());
		sqlParameter.SqlDbType = SqlDbType.DateTime;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter(SqlParameterNames.RetVal, SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add(sqlParameter2);
		DataSet dataSet = new DataSet();
		Sql.Fill(dataSet, sqlCommand);
		int num = (int)sqlCommand.Parameters[SqlParameterNames.RetVal].Value;
		if (num != 0)
		{
			throw new SPException(string.Format(ErrorStrings.StoredprocedureReturnvalueError, num, sqlCommand.CommandText));
		}
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			return GetActionsFromSql(dataSet.Tables[0]);
		}
		return null;
	}

	internal void ReportDiscoveryActionStatus(DiscoveryActionStatus[] actionStatus)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (actionStatus == null)
		{
			throw new ArgumentNullException("actionStatus");
		}
		if (actionStatus.Length == 0)
		{
			return;
		}
		DataTable dataTable = GetDataTable(actionStatus);
		using SqlCommand sqlCommand = new SqlCommand(StoredProcedureNames.UpdateDiscoveryActionStatus);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter(SqlParameterNames.DiscoveryActionStatus, dataTable);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = SqlTableNames.DiscoveryActionStatusType;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter(SqlParameterNames.TimeNow, DateTime.Now.ToUniversalTime());
		sqlParameter2.SqlDbType = SqlDbType.DateTime;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter(SqlParameterNames.RetVal, SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add(sqlParameter3);
		Sql.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters[SqlParameterNames.RetVal].Value;
		if (num != 0)
		{
			throw new SPException(string.Format(ErrorStrings.StoredprocedureReturnvalueError, num, sqlCommand.CommandText));
		}
	}

	internal void ClearDiscoveryActions(Guid partitionId, Guid[] actionIds)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (actionIds == null)
		{
			throw new ArgumentNullException("actionIds");
		}
		if (actionIds.Length == 0)
		{
			return;
		}
		DataTable dataTable = GetDataTable(actionIds);
		using SqlCommand sqlCommand = new SqlCommand(StoredProcedureNames.ClearDiscoveryActions);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter(SqlParameterNames.ActionIds, dataTable);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = SqlTableNames.DiscoveryActionIdType;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter(SqlParameterNames.RetVal, SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add(sqlParameter2);
		Sql.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters[SqlParameterNames.RetVal].Value;
		if (num != 0)
		{
			throw new SPException(string.Format(ErrorStrings.StoredprocedureReturnvalueError, num, sqlCommand.CommandText));
		}
	}

	internal void ClearOldDiscoveryActions()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		using SqlCommand sqlCommand = new SqlCommand(StoredProcedureNames.ClearOldDiscoveryActions);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter(SqlParameterNames.CutoffDate, DateTime.Now.ToUniversalTime() - oldActionsCleanupTimeSpan);
		sqlParameter.SqlDbType = SqlDbType.DateTime;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter(SqlParameterNames.RetVal, SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add(sqlParameter2);
		Sql.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters[SqlParameterNames.RetVal].Value;
		if (num != 0)
		{
			throw new SPException(string.Format(ErrorStrings.StoredprocedureReturnvalueError, num, sqlCommand.CommandText));
		}
	}

	internal DiscoveryAction[] GetAllPendingDiscoveryActions()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		using SqlCommand sqlCommand = new SqlCommand(StoredProcedureNames.GetDiscoveryActionsByFilter);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter(SqlParameterNames.AllActions, 1);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter();
		sqlParameter2.ParameterName = SqlParameterNames.OnlyPendingActions;
		sqlParameter2.Value = 1;
		sqlParameter2.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter2);
		DataSet dataSet = new DataSet();
		try
		{
			Sql.Fill(dataSet, sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(99659u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryDatabase::GetAllDiscoveryActions -- SQL Exception : {0}", ex.ToString());
			throw new SPException(string.Format(ErrorStrings.StoredprocedureCallError, sqlCommand.CommandText));
		}
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			return GetActionsFromSql(dataSet.Tables[0]);
		}
		return null;
	}

	internal DiscoveryAction[] GetDiscoveryActionsByIds(Guid[] actionIds)
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (actionIds == null)
		{
			throw new ArgumentNullException("actionIds");
		}
		if (actionIds.Length == 0)
		{
			return null;
		}
		DataTable dataTable = GetDataTable(actionIds);
		using SqlCommand sqlCommand = new SqlCommand(StoredProcedureNames.GetDiscoveryActionsByFilter);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = SqlParameterNames.AllActions;
		sqlParameter.Value = 0;
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter();
		sqlParameter2.ParameterName = SqlParameterNames.OnlyPendingActions;
		sqlParameter2.Value = 0;
		sqlParameter2.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter(SqlParameterNames.ActionIds, dataTable);
		sqlParameter3.SqlDbType = SqlDbType.Structured;
		sqlParameter3.TypeName = SqlTableNames.DiscoveryActionIdType;
		sqlCommand.Parameters.Add(sqlParameter3);
		DataSet dataSet = new DataSet();
		try
		{
			Sql.Fill(dataSet, sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(99660u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::DiscoveryDatabase::GetDiscoveryActionsByIds -- SQL Exception : {0}", ex.ToString());
			throw new SPException(string.Format(ErrorStrings.StoredprocedureCallError, sqlCommand.CommandText));
		}
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			return GetActionsFromSql(dataSet.Tables[0]);
		}
		return null;
	}

	private static DataTable GetDataTable(DiscoveryAction[] actions, Guid partitionId)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (actions == null)
		{
			return null;
		}
		DataTable actionsSchema = GetActionsSchema();
		foreach (DiscoveryAction discoveryAction in actions)
		{
			DataRow dataRow = actionsSchema.NewRow();
			dataRow[SqlColumnNames.ActionId] = discoveryAction.ActionId;
			dataRow[SqlColumnNames.PartitionId] = partitionId;
			dataRow[SqlColumnNames.DiscoveryConsoleId] = discoveryAction.DiscoveryConsoleId;
			dataRow[SqlColumnNames.FederationId] = discoveryAction.FederationId;
			dataRow[SqlColumnNames.ContainerId] = discoveryAction.ContainerId;
			dataRow[SqlColumnNames.ActionType] = discoveryAction.ActionType;
			dataRow[SqlColumnNames.Query] = discoveryAction.Query;
			dataRow[SqlColumnNames.PreservationListQuery] = discoveryAction.PreservationListQuery;
			dataRow[SqlColumnNames.CaseId] = discoveryAction.CaseId;
			dataRow[SqlColumnNames.HoldId] = discoveryAction.HoldId;
			dataRow[SqlColumnNames.WebId] = discoveryAction.WebId;
			dataRow[SqlColumnNames.ExternalFederationId] = discoveryAction.ExternalFederationId;
			dataRow[SqlColumnNames.PropertyBag] = Serialize(discoveryAction.PropertyBag);
			dataRow[SqlColumnNames.CorrelationId] = ULS.CorrelationGet();
			dataRow[SqlColumnNames.Status] = 2;
			actionsSchema.Rows.Add(dataRow);
		}
		return actionsSchema;
	}

	private static DataTable GetDataTable(DiscoveryActionStatus[] actionStatuses)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (actionStatuses == null)
		{
			return null;
		}
		DataTable actionStatusSchema = GetActionStatusSchema();
		foreach (DiscoveryActionStatus discoveryActionStatus in actionStatuses)
		{
			DataRow dataRow = actionStatusSchema.NewRow();
			dataRow[SqlColumnNames.ActionId] = discoveryActionStatus.ActionId;
			dataRow[SqlColumnNames.DiscoveryConsoleId] = discoveryActionStatus.DiscoveryConsoleId;
			dataRow[SqlColumnNames.CaseId] = discoveryActionStatus.CaseId;
			dataRow[SqlColumnNames.Status] = discoveryActionStatus.Status;
			dataRow[SqlColumnNames.ErrorMessage] = discoveryActionStatus.ErrorMessage;
			actionStatusSchema.Rows.Add(dataRow);
		}
		return actionStatusSchema;
	}

	private static DataTable GetDataTable(Guid[] actionIds)
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(SqlColumnNames.ActionId);
		foreach (Guid guid in actionIds)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[SqlColumnNames.ActionId] = guid;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private static DataTable GetActionsSchema()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(SqlColumnNames.ActionId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.PartitionId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.DiscoveryConsoleId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.FederationId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.ContainerId, typeof(string));
		dataTable.Columns.Add(SqlColumnNames.ActionType, typeof(int));
		dataTable.Columns.Add(SqlColumnNames.Query, typeof(string));
		dataTable.Columns.Add(SqlColumnNames.PreservationListQuery, typeof(string));
		dataTable.Columns.Add(SqlColumnNames.CaseId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.HoldId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.WebId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.ExternalFederationId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.CorrelationId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.Status, typeof(int));
		dataTable.Columns.Add(SqlColumnNames.ErrorMessage, typeof(string));
		dataTable.Columns.Add(SqlColumnNames.TimeCreated, typeof(DateTime));
		dataTable.Columns.Add(SqlColumnNames.TimeLastModified, typeof(DateTime));
		dataTable.Columns.Add(SqlColumnNames.PropertyBag, typeof(string));
		return dataTable;
	}

	private static DataTable GetActionStatusSchema()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(SqlColumnNames.ActionId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.DiscoveryConsoleId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.CaseId, typeof(Guid));
		dataTable.Columns.Add(SqlColumnNames.Status, typeof(int));
		dataTable.Columns.Add(SqlColumnNames.ErrorMessage, typeof(string));
		dataTable.Columns.Add(SqlColumnNames.TimeLastModified, typeof(DateTime));
		return dataTable;
	}

	private static DiscoveryActionStatus[] GetActionStatusFromSql(DataTable actionStatusTable)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (actionStatusTable == null)
		{
			return null;
		}
		DiscoveryActionStatus[] array = new DiscoveryActionStatus[actionStatusTable.Rows.Count];
		for (int i = 0; i < actionStatusTable.Rows.Count; i++)
		{
			array[i] = new DiscoveryActionStatus();
			array[i].ActionId = (Guid)actionStatusTable.Rows[i][SqlColumnNames.ActionId];
			array[i].CaseId = (Guid)actionStatusTable.Rows[i][SqlColumnNames.CaseId];
			array[i].HoldId = (Guid)actionStatusTable.Rows[i][SqlColumnNames.HoldId];
			array[i].DiscoveryConsoleId = (Guid)actionStatusTable.Rows[i][SqlColumnNames.DiscoveryConsoleId];
			array[i].ActionType = (DiscoveryActionType)actionStatusTable.Rows[i][SqlColumnNames.ActionType];
			array[i].Status = (DiscoveryStatus)actionStatusTable.Rows[i][SqlColumnNames.Status];
			array[i].ErrorMessage = GetString(actionStatusTable.Rows[i][SqlColumnNames.ErrorMessage]);
			array[i].TimeCreated = (DateTime)actionStatusTable.Rows[i][SqlColumnNames.TimeCreated];
		}
		return array;
	}

	private static DiscoveryAction[] GetActionsFromSql(DataTable actionsTable)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (actionsTable == null)
		{
			return null;
		}
		DiscoveryAction[] array = new DiscoveryAction[actionsTable.Rows.Count];
		for (int i = 0; i < actionsTable.Rows.Count; i++)
		{
			array[i] = new DiscoveryAction();
			array[i].ActionId = (Guid)actionsTable.Rows[i][SqlColumnNames.ActionId];
			array[i].ActionType = (DiscoveryActionType)actionsTable.Rows[i][SqlColumnNames.ActionType];
			array[i].CaseId = (Guid)actionsTable.Rows[i][SqlColumnNames.CaseId];
			array[i].ContainerId = GetString(actionsTable.Rows[i][SqlColumnNames.ContainerId]);
			array[i].CorrelationId = (Guid)actionsTable.Rows[i][SqlColumnNames.CorrelationId];
			array[i].DiscoveryConsoleId = (Guid)actionsTable.Rows[i][SqlColumnNames.DiscoveryConsoleId];
			array[i].ExternalFederationId = GetGuid(actionsTable.Rows[i][SqlColumnNames.ExternalFederationId]);
			array[i].FederationId = GetGuid(actionsTable.Rows[i][SqlColumnNames.FederationId]);
			array[i].HoldId = (Guid)actionsTable.Rows[i][SqlColumnNames.HoldId];
			array[i].PartitionId = (Guid)actionsTable.Rows[i][SqlColumnNames.PartitionId];
			array[i].PreservationListQuery = GetString(actionsTable.Rows[i][SqlColumnNames.PreservationListQuery]);
			array[i].Query = GetString(actionsTable.Rows[i][SqlColumnNames.Query]);
			array[i].WebId = GetGuid(actionsTable.Rows[i][SqlColumnNames.WebId]);
			array[i].PropertyBag = DeSerialize(GetString(actionsTable.Rows[i][SqlColumnNames.PropertyBag]));
		}
		return array;
	}

	private static string GetString(object dbValue)
	{
		if (dbValue != DBNull.Value)
		{
			return (string)dbValue;
		}
		return string.Empty;
	}

	private static Guid GetGuid(object dbValue)
	{
		if (dbValue != DBNull.Value)
		{
			return (Guid)dbValue;
		}
		return Guid.Empty;
	}

	private static string Serialize(Dictionary<string, string> propertyBag)
	{
		if (propertyBag == null || propertyBag.Count == 0)
		{
			return string.Empty;
		}
		DataContractSerializer dataContractSerializer = new DataContractSerializer(propertyBag.GetType());
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		dataContractSerializer.WriteObject(xmlTextWriter, propertyBag);
		xmlTextWriter.Flush();
		return stringWriter.ToString();
	}

	private static Dictionary<string, string> DeSerialize(string propertyBagContents)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (string.IsNullOrEmpty(propertyBagContents))
		{
			return dictionary;
		}
		DataContractSerializer dataContractSerializer = new DataContractSerializer(dictionary.GetType());
		StringReader input = new StringReader(propertyBagContents);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return dataContractSerializer.ReadObject(xmlTextReader) as Dictionary<string, string>;
	}
}
