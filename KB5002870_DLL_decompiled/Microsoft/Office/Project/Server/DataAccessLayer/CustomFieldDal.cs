using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class CustomFieldDal : MetadataDalBase
{
	private static readonly string _readWithCriteria = "MSP_CustomField_ReadWithCriteria";

	private static readonly string _readWithCriteriaUID = "@prop_uid";

	private static readonly string _readWithCriteriaID = "@prop_id";

	private static readonly string _readWithCriteriaNAME = "@prop_name";

	private static readonly string _readWithCriteriaMASK = "@id_mask";

	private static readonly string _readWithCriteriaMASK_SECONDARY = "@id_mask_secondary";

	private static readonly string _deleteCustomFieldsPublished = "MSP_CustomField_Delete_Published";

	private static readonly string _deleteList = "@uid_list";

	private static readonly string _checkCustomFieldsShadowUids = "MSP_CustomField_cfUidIsInShadowTable";

	private static readonly string _checkIsReservedName = "MSP_CustomField_CheckIsReservedName";

	private static readonly string readBuiltInFields = "MSP_CustomField_ReadBuiltInField";

	private static readonly string readSqlColumnFriendlyName = "MSP_CustomField_ReadSqlColumnFriendlyName";

	private static readonly string readEnterpriseCustomFieldByPropId = "MSP_CustomField_ReadEnterpriseCustomFieldByPropId";

	private static TableInfo _customFieldsTableInfo = new TableInfo("MSP_CUSTOM_FIELDS", new string[30]
	{
		"MD_PROP_UID", "MD_PROP_ID", "MD_ENT_TYPE_UID", "MD_PROP_NAME", "MD_LOOKUP_TABLE_UID", "MD_PROP_IS_REQUIRED", "MD_PROP_IS_WORKFLOW_CONTROLLED", "MD_AGGREGATION_TYPE_ENUM", "MD_PROP_TYPE_ENUM", "MD_PROP_DEFAULT_VALUE",
		"MD_PROP_IS_LEAF_NODE_ONLY", "MD_PROP_MAX_VALUES", "MD_PROP_USE_FOR_MATCHING", "MD_PROP_WEIGHTS_ENUM", "MD_PROP_WEIGHTS_TABLE_UID", "MD_PROP_WEIGHTS_TAB_DEFAULT_VALUE", "MD_PROP_FORMULA", "MD_PROP_GRAPHICAL_INDICATOR", "MD_PROP_SUMM_GRAPHICAL_INDICATOR", "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR",
		"MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP", "MD_PROP_IS_MULTILINE_TEXT", "MD_PROP_DESCRIPTION", "MD_PROP_ROLLDOWN_TO_ASSN", "MD_PROP_UID_SECONDARY", "MD_PROP_ID_SECONDARY", "MD_PROP_DEPARTMENT_UID", "MD_PROP_COPY_ON_REASSIGNMENT", "MD_PROP_IS_EDITABLE_IN_VISIBILITY", "APP_ENTITY_UID"
	}, new string[1] { "MD_PROP_UID" }, hasShadowTable: true, hasTimestamps: true, hasPerRowRevisionCounters: true);

	private static TableInfo _customFieldsShadowTableInfo = new TableInfo("MSP_CUSTOM_FIELDS_SHADOW", new string[3] { "MD_PROP_UID", "DELETED_REV_COUNTER", "DELETED_DATE" }, new string[1] { "MD_PROP_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _currentRevisionCounter = new TableInfo("MSP_CUSTOM_FIELDS", new string[3] { "MD_PROP_UID", "MD_PROP_CURRENT_REV_COUNTER", "MD_PROP_CURRENT_REV_RANK" }, new string[1] { "MD_PROP_UID" }, hasShadowTable: true, hasTimestamps: true, hasPerRowRevisionCounters: true);

	internal CustomFieldDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet ReadBuiltInFields(int lcid, Guid entityUid, string friendlyName)
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], readBuiltInFields, new SqlParameter("@lcid", lcid), new SqlParameter("@entityUid", entityUid), new SqlParameter("@fieldFriendlyName", friendlyName));
		return dataSet;
	}

	public string ReadSqlColumnNameByPropId(string fieldName, Guid entityUid, int lcid, out bool foundField)
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], readSqlColumnFriendlyName, new SqlParameter("@fieldName", fieldName), new SqlParameter("@entityUid", entityUid), new SqlParameter("@lcid", lcid));
		if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			foundField = true;
			return dataSet.Tables[0].Rows[0].ItemArray[0] as string;
		}
		foundField = false;
		return string.Empty;
	}

	public string ReadEnterpriseCustomFieldByPropId(int propId, out bool foundField)
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], readEnterpriseCustomFieldByPropId, new SqlParameter("@propId", propId));
		if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			foundField = true;
			return dataSet.Tables[0].Rows[0].ItemArray[0] as string;
		}
		foundField = false;
		return string.Empty;
	}

	public CustomFieldDataSet ReadCustomFields()
	{
		return ReadAllCustomFields();
	}

	public CustomFieldDataSet ReadCustomFields(Guid[] alPropUIDs)
	{
		if (alPropUIDs == null)
		{
			return ReadCustomFields();
		}
		return ReadCustomFieldsByGuidList(alPropUIDs.ToSet());
	}

	public CustomFieldDataSet ReadCustomFieldsSecondary(Guid[] alSecondaryPropUIDs)
	{
		return ReadCustomFieldsBySecondaryGuidList(PSDBUtility.GuidArrayToCommaDelimitedString(alSecondaryPropUIDs));
	}

	public CustomFieldDataSet ReadCustomFields(string[] names)
	{
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		if (names.Length == 0)
		{
			return customFieldDataSet;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		int num = 0;
		SqlParameter[] array = new SqlParameter[names.Length];
		foreach (string objectValue in names)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "@P{0}", new object[1] { num });
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(text);
			array[num] = DAL.SubDal.CreateStoredProcedureParameter(text, objectValue, SqlDbType.NVarChar, ParameterDirection.Input);
			num++;
		}
		DataStoreEnum store = DataStoreEnum.PublishedStore;
		string sqlCommandString = string.Format(CultureInfo.InvariantCulture, "SELECT MD_PROP_UID, MD_PROP_ID, MD_ENT_TYPE_UID, MD_PROP_NAME, MD_LOOKUP_TABLE_UID, MD_PROP_IS_REQUIRED, MD_AGGREGATION_TYPE_ENUM, MD_PROP_TYPE_ENUM, MD_PROP_DEFAULT_VALUE, MD_PROP_IS_LEAF_NODE_ONLY, MD_PROP_MAX_VALUES, MD_PROP_USE_FOR_MATCHING, MD_PROP_FORMULA, MD_PROP_GRAPHICAL_INDICATOR, MD_PROP_SUMM_GRAPHICAL_INDICATOR, MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR, MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP, MD_PROP_ROLLDOWN_TO_ASSN, MD_PROP_COPY_ON_REASSIGNMENT, MD_PROP_CHECKOUTBY, MD_PROP_CHECKOUTDATE, MOD_DATE FROM [{0}].MSP_TVF_CUSTOM_FIELDS(@siteId) WHERE MD_PROP_NAME IN ({1})", new object[2]
		{
			store.GetSchemaName(_dal),
			stringBuilder.ToString()
		});
		SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString, store, array);
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, sqlCommand);
		return customFieldDataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsByEntity(Guid entityUID)
	{
		return ReadCustomFieldsByEntityUid(entityUID);
	}

	public CustomFieldDataSet ReadCustomFieldsWithCriteria(Guid uid, int id, string name, out int lookupTableUIDCount, int prefixForEntity, out int maxAvailableID, bool needSecondaryID, int prefixForEntity_Secondary, out int maxAvailableID_Secondary, Guid uid_secondary, int id_secondary, out bool matchesIntrinsicFieldName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("RetVal", null, DbType.Int32, ParameterDirection.ReturnValue);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@max_availid", null, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@max_availid_secondary", null, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@matches_intrinsic_field_name", null, DbType.Int32, ParameterDirection.Output);
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, _readWithCriteria, DAL.SubDal.CreateStoredProcedureParameter(_readWithCriteriaUID, uid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_readWithCriteriaID, id, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_readWithCriteriaNAME, name, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_readWithCriteriaMASK, prefixForEntity, DbType.Int32, ParameterDirection.Input), sqlParameter2, DAL.SubDal.CreateStoredProcedureParameter(_readWithCriteriaMASK_SECONDARY, needSecondaryID ? prefixForEntity_Secondary : 0, DbType.Int32, ParameterDirection.Input), sqlParameter3, DAL.SubDal.CreateStoredProcedureParameter("@prop_uid_secondary", needSecondaryID ? uid_secondary : PSUtility.NewSequentialUid(), DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@prop_id_secondary", needSecondaryID ? id_secondary : 0, DbType.Int32, ParameterDirection.Input), sqlParameter4, sqlParameter);
		lookupTableUIDCount = (int)sqlParameter.Value;
		maxAvailableID = ((sqlParameter2.Value != DBNull.Value) ? ((int)sqlParameter2.Value) : 0);
		maxAvailableID_Secondary = ((sqlParameter3.Value != DBNull.Value) ? ((int)sqlParameter3.Value) : 0);
		matchesIntrinsicFieldName = sqlParameter4.Value != DBNull.Value && (int)sqlParameter4.Value > 0;
		return customFieldDataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsForValidate(Guid[] cfGuids, int[] cfIds, Guid entityUid, Guid[] entityPKs, Guid[] cfUIDs, Guid projUid)
	{
		return ReadCustomFieldsForValidate(cfGuids.ToSet(), cfIds.ToSet(), entityUid, entityPKs.ToSet(), cfUIDs.ToSet(), projUid);
	}

	public BatchResultForQuery<CustomFieldDataSet> ReadCustomFieldsForValidate(ISqlBatchRequest request, Guid[] cfGuids, int[] cfIds, Guid entityUid, Guid[] entityPKs, Guid[] cfUIDs, Guid projUid)
	{
		return ReadCustomFieldsForValidate(request, cfGuids.ToSet(), cfIds.ToSet(), entityUid, entityPKs.ToSet(), cfUIDs.ToSet(), projUid);
	}

	private void WriteDeletedCustomFieldsToShadowTable(CustomFieldDataSet cfs, DateTime deletedDate)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.CurrentCulture;
		DataTable dataTable = dataSet.Tables.Add("MSP_CUSTOM_FIELDS_SHADOW");
		dataTable.Columns.Add("MD_PROP_UID", typeof(Guid));
		dataTable.Columns.Add("DELETED_REV_COUNTER", typeof(int));
		dataTable.Columns.Add("DELETED_DATE", typeof(DateTime));
		bool flag = false;
		foreach (DataRow row in cfs.CustomFields.Rows)
		{
			if (row.RowState == DataRowState.Deleted)
			{
				flag = true;
				int num = -1;
				if (cfs.CustomFields.Columns.Contains("MOD_REV_COUNTER"))
				{
					num = (int)row["MOD_REV_COUNTER", DataRowVersion.Original];
				}
				dataTable.Rows.Add(row["MD_PROP_UID", DataRowVersion.Original], num, deletedDate);
				DataColumn column = cfs.CustomFields.Columns["MD_PROP_UID_SECONDARY"];
				if (!row.IsNull(column, DataRowVersion.Original))
				{
					dataTable.Rows.Add(row[column, DataRowVersion.Original], num, deletedDate);
				}
			}
		}
		if (flag)
		{
			UpdateDataTables(new TableInfo[1] { _customFieldsShadowTableInfo }, dataSet);
		}
	}

	public void WriteCustomFieldsViaADONET(CustomFieldDataSet cfs, DateTime now)
	{
		WriteDeletedCustomFieldsToShadowTable(cfs, now);
		string tableName = cfs.CustomFields.TableName;
		cfs.CustomFields.TableName = "MSP_CUSTOM_FIELDS";
		UpdateDataTables(new TableInfo[1] { _customFieldsTableInfo }, cfs);
		cfs.CustomFields.TableName = tableName;
	}

	public DataSet AcquireNextRevisionCounter(string customFields)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@prop_uids", customFields, DbType.String, ParameterDirection.Input);
		return ExecuteStoredProcedureDataSet("MSP_COUNTER_AcquireNextCustomFieldRevisionCounter", sqlParameter);
	}

	public void WriteCurrentRevisionCounter(DataTable currentRevisionCounterTable)
	{
		if (currentRevisionCounterTable.Rows.Count > 0)
		{
			for (int i = 0; i < currentRevisionCounterTable.Rows.Count; i++)
			{
				currentRevisionCounterTable.Rows[i].AcceptChanges();
				currentRevisionCounterTable.Rows[i].SetModified();
			}
			UpdateDataTableIgnoreNullValues(_currentRevisionCounter, currentRevisionCounterTable, DataRowState.Modified);
		}
	}

	public void DeleteCustomFieldsPublished(Guid[] propUids)
	{
		string text = PSDBUtility.GuidArrayToCommaDelimitedString(propUids);
		if (!string.IsNullOrEmpty(text))
		{
			ExecuteStoredProcedureNoResult(_deleteCustomFieldsPublished, DAL.SubDal.CreateStoredProcedureParameter(_deleteList, text, DbType.String, ParameterDirection.Input));
		}
	}

	public bool CfUidIsInShadowTable(Guid cfUid)
	{
		int num = ExecuteStoredProcedureReturnVal(_checkCustomFieldsShadowUids, DAL.SubDal.CreateStoredProcedureParameter("@cf_uid", cfUid, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	public bool IsReservedName(string name)
	{
		int num = ExecuteStoredProcedureReturnVal(_checkIsReservedName, DAL.SubDal.CreateStoredProcedureParameter("@name", name, DbType.String, ParameterDirection.Input));
		return num == 1;
	}

	public DataSet ReadOlapInformation(Guid[] alPropUIDs)
	{
		return ReadOlapInformation(PSDBUtility.GuidArrayToCommaDelimitedString(alPropUIDs));
	}

	public void GetOlapValidationInfo(Guid customFieldTypeUid, out Guid parentEntityTypeGuid, out Guid primaryEntityTypeUID, out string customFieldName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityTypeGuid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PrimaryEntityTypeUID", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@IsPrimary", SqlDbType.Bit, ParameterDirection.Output);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_REPORTING_GET_ATTRIBUTE_INFO_FOR_OLAP_VALIDATION", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		parentEntityTypeGuid = (Guid)sqlParameter2.Value;
		primaryEntityTypeUID = (Guid)sqlParameter3.Value;
		_ = (bool)sqlParameter4.Value;
		customFieldName = (string)sqlParameter5.Value;
	}

	public CustomFieldDataSet.CustomFieldsDataTable ReadEnterpriseFormulaCustomFields()
	{
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_CustomField_ReadEnterpriseFormulaFields");
		return customFieldDataSet.CustomFields;
	}

	internal void GetEnterpriseCustomFieldPropIDsFromUIDs(Dictionary<Guid, int?> customFieldUIDtoID)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<Guid, int?> item in customFieldUIDtoID)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat("{0}", item.Key.ToString(string.Empty, CultureInfo.InvariantCulture));
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@MD_PROP_UIDS", stringBuilder.ToString(), DbType.String, ParameterDirection.Input);
		DataSet dataSet = ExecuteStoredProcedureDataSet("MSP_CustomField_GetProjectsCustomFieldsPropIdsFromUids", sqlParameter);
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			Guid key = new Guid(row["MD_PROP_UID"].ToString());
			int value = (int)row["MD_PROP_ID"];
			customFieldUIDtoID[key] = value;
		}
	}
}
