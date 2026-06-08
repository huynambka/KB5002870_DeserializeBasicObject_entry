using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class RulesDal : RulesDalBase
{
	public static readonly TableInfo _RulesTableInfo = new TableInfo("Rules", "MSP_RULES", new ColumnInfo[19]
	{
		new ColumnInfo("RULE_UID", ValidationType.SkipGuidValid),
		new ColumnInfo("RES_UID_MGR", ValidationType.SkipGuidValid),
		new ColumnInfo("RULE_NAME", ValidationType.RulesValidateName),
		new ColumnInfo("RULE_IS_AUTOMATIC", ValidationType.RulesValidateBool),
		new ColumnInfo("RULE_AUTOMATIC_PUBLISH", ValidationType.RulesValidateBool),
		new ColumnInfo("RULE_TYPE", ValidationType.RulesValidateType),
		new ColumnInfo("RULE_CONDITION_TYPE", ValidationType.RulesValidateConditionType),
		new ColumnInfo("RULE_FIELD1_UID", ValidationType.SkipGuidValid),
		new ColumnInfo("RULE_FIELD2_UID", ValidationType.SkipGuidValid),
		new ColumnInfo("RULE_OPERATOR", ValidationType.RulesValidateOperator),
		new ColumnInfo("RULE_VALTYPE", ValidationType.RulesValidateValType),
		new ColumnInfo("RULE_INT_VAL", ValidationType.SkipInternal),
		new ColumnInfo("RULE_DATE_VAL", ValidationType.SkipInternal),
		new ColumnInfo("RULE_DECIMAL_VAL", ValidationType.SkipInternal),
		new ColumnInfo("RULE_VARCHAR_VAL", ValidationType.SkipInternal),
		new ColumnInfo("RULE_IS_EXCL_PROJECT", ValidationType.RulesValidateBool),
		new ColumnInfo("RULE_IS_EXCL_RESOURCE", ValidationType.RulesValidateBool),
		new ColumnInfo("RULE_IS_EXCL_DELEGATEE", ValidationType.RulesValidateBool),
		new ColumnInfo("RULE_DESCRIPTION", ValidationType.RulesValidateDescription)
	}, new string[1] { "RULE_UID" }, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: false, hasTimestamps: true);

	public static readonly TableInfo _RulesListsTableInfo = new TableInfo("RulesLists", "MSP_RULES_LISTS", new ColumnInfo[3]
	{
		new ColumnInfo("RULE_UID", ValidationType.SkipGuidValid),
		new ColumnInfo("ITEM_UID", ValidationType.SkipGuidValid),
		new ColumnInfo("ITEM_TYPE", ValidationType.RulesListValidateItemType)
	}, new string[3] { "RULE_UID", "ITEM_UID", "ITEM_TYPE" }, Guid.Empty, Guid.Empty, Guid.Empty, hasShadowTable: false, hasTimestamps: true);

	internal RulesDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void UpdateRules(RulesDataSet ds)
	{
		_dal.BeginTransaction();
		if (ds.Rules.Count > 0)
		{
			UpdateDataTable(_RulesTableInfo, ds.Rules);
		}
		if (ds.RulesLists.Count > 0)
		{
			UpdateDataTable(_RulesListsTableInfo, ds.RulesLists);
		}
		_dal.CommitTransaction();
	}

	private static string BuildGuidParamList(SqlCommand command, List<string> values, ref int paramNum)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (string value in values)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "@P{0}", new object[1] { paramNum });
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(text);
			Guid guid = new Guid(value);
			command.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter(text, guid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
			paramNum++;
		}
		return stringBuilder.ToString();
	}

	public DataSet PopulateDataSetWithStaticFieldValues(string tableName, string keyName, List<string> columnList, List<string> idList, string baselineColumn)
	{
		DataSet dataSet = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			StringBuilder stringBuilder = new StringBuilder();
			int paramNum = 0;
			sqlCommand.CommandTimeout = _dal.Context.SqlCommandTimeout;
			if (columnList.Count > 0 && idList.Count > 0)
			{
				dataSet = new DataSet();
				dataSet.Locale = CultureInfo.InvariantCulture;
				dataSet.Tables.Add(tableName);
				if (string.IsNullOrEmpty(baselineColumn))
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "SELECT PROJ_UID, {2}, {0} FROM [{4}].{1} WHERE {2} IN ({3})", string.Join(", ", columnList), PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(tableName), keyName, BuildGuidParamList(sqlCommand, idList, ref paramNum), _store.GetSchemaName(_dal));
				}
				else
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "SELECT PROJ_UID, {2}, {0} FROM [{4}].{1} WHERE {2} IN ({3}) AND {5}=0", string.Join(", ", columnList), PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(tableName), keyName, BuildGuidParamList(sqlCommand, idList, ref paramNum), _store.GetSchemaName(_dal), baselineColumn);
				}
				sqlCommand.CommandText = stringBuilder.ToString();
				sqlCommand.CommandType = CommandType.Text;
				FillTypedDataSet(dataSet, new string[1] { tableName }, sqlCommand);
			}
		}
		return dataSet;
	}
}
