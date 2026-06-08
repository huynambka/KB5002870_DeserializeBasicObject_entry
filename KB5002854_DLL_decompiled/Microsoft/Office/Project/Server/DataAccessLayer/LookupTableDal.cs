using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class LookupTableDal : LookupTableDalBase
{
	private static readonly string _readLookupTables = "MSP_Outline_ReadLookupTables";

	private static readonly string _checkLookupTablesShadowUids = "MSP_LookupTables_ltUidIsInShadowTable";

	private static readonly string _checkLookupTableStructuresShadowUids = "MSP_LookupTables_ltStructUidIsInShadowTable";

	private static readonly DataStoreEnum _lookupTableStore = DataStoreEnum.PublishedStore;

	private static TableInfo _mainTableInfo = new TableInfo("MSP_LOOKUP_TABLES", new string[6] { "LT_UID", "LT_NAME", "LT_SORT_ORDER_ENUM", "LT_PRIMARY_LCID", "LT_FILL_ALL_LEVELS", "APP_ENTITY_UID" }, new string[1] { "LT_UID" }, hasShadowTable: true, hasTimestamps: true, hasPerRowRevisionCounters: true);

	private static TableInfo _structureTableInfo = new TableInfo("MSP_LOOKUP_TABLE_STRUCTURES", new string[5] { "LT_STRUCT_UID", "LT_UID", "LT_PARENT_STRUCT_UID", "LT_STRUCT_COOKIE", "APP_ENTITY_UID" }, new string[1] { "LT_STRUCT_UID" }, hasShadowTable: true, hasTimestamps: true, hasPerRowRevisionCounters: true);

	private static TableInfo _valueTableInfo = new TableInfo("MSP_LOOKUP_TABLE_VALUES", new string[16]
	{
		"LT_STRUCT_UID", "LT_UID", "LCID", "LT_VALUE_DUR", "LT_VALUE_DUR_FMT", "LT_VALUE_NUM", "LT_VALUE_DATE", "LT_VALUE_TEXT", "LT_VALUE_DEFAULT_WEIGHT", "LT_VALUE_DEFAULT_BACK_COLOR",
		"LT_VALUE_DEFAULT_FORE_COLOR", "LT_VALUE_DESC", "LT_VALUE_SORT_INDEX", "LT_VALUE_LOCALIZED_COOKIE", "LT_VALUE_FULL", "LT_VALUE_PHONETIC"
	}, new string[3] { "LT_STRUCT_UID", "LT_UID", "LCID" }, hasShadowTable: true, hasTimestamps: true, hasPerRowRevisionCounters: true);

	private static TableInfo _maskStructureTableInfo = new TableInfo("MSP_LOOKUP_TABLE_MASK_STRUCTURES", new string[4] { "LT_UID", "LT_MASK_STRUCT_LEVEL", "LT_MASK_STRUCT_TYPE_ENUM", "LT_MASK_STRUCT_LENGTH" }, new string[2] { "LT_UID", "LT_MASK_STRUCT_LEVEL" }, hasShadowTable: true, hasTimestamps: true, hasPerRowRevisionCounters: true);

	private static TableInfo _maskValueTableInfo = new TableInfo("MSP_LOOKUP_TABLE_MASK_VALUES", new string[4] { "LT_UID", "LT_MASK_STRUCT_LEVEL", "LCID", "LT_MASK_VALUE_SEPARATOR" }, new string[3] { "LT_UID", "LT_MASK_STRUCT_LEVEL", "LCID" }, hasShadowTable: true, hasTimestamps: true, hasPerRowRevisionCounters: true);

	private static TableInfo _languageTableInfo = new TableInfo("MSP_LOOKUP_TABLE_LANGUAGES", new string[2] { "LT_UID", "LCID" }, new string[2] { "LT_UID", "LCID" }, hasShadowTable: true, hasTimestamps: true, hasPerRowRevisionCounters: true);

	private static TableInfo _currentRevisionCounter = new TableInfo("MSP_LOOKUP_TABLES", new string[3] { "LT_UID", "LT_CURRENT_REV_COUNTER", "LT_CURRENT_REV_RANK" }, new string[1] { "LT_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal LookupTableDal(DAL dal)
		: base(dal, _lookupTableStore)
	{
	}

	public LookupTableMultiLangDataSet ReadLookupTables()
	{
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
		FillTypedDataSet(lookupTableMultiLangDataSet, new string[6] { "LookupTables", "LookupTableStructures", "LookupTableValues", "LookupTableMaskStructures", "LookupTableMaskValues", "LookupTableLanguages" }, _readLookupTables);
		return lookupTableMultiLangDataSet;
	}

	public LookupTableDataSet ReadLookupTablesSimpleByUids(int language, params Guid[] ltUids)
	{
		if (ReadLookupDataByQueryDatabaseUpgrade.IsInstalled(_dal))
		{
			return ReadLookupTablesSimpleByUids(language, ltUids.ToSet(), null);
		}
		return ReadLookupTablesSimpleByUids_Obsolete(language, ltUids.ToSet(), null);
	}

	public BatchResultForQuery<LookupTableDataSet> ReadLookupTablesSimpleByUids(ISqlBatchRequest batch, int language, params Guid[] ltUids)
	{
		if (ReadLookupDataByQueryDatabaseUpgrade.IsInstalled(_dal))
		{
			return ReadLookupTablesSimpleByUids(batch, language, ltUids.ToSet(), null);
		}
		return ReadLookupTablesSimpleByUids_Obsolete(batch, language, ltUids.ToSet(), null);
	}

	public LookupTableMultiLangDataSet ReadLookupTableUidFromName(string ltName)
	{
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
		FillTypedDataSet(lookupTableMultiLangDataSet, new string[1] { "LookupTables" }, "MSP_LOOKUPTABLES_ReadLookupTableUidFromName", DAL.SubDal.CreateStoredProcedureParameter("@LT_NAME", ltName, DbType.String, ParameterDirection.Input));
		return lookupTableMultiLangDataSet;
	}

	public void WriteLookupTablesViaADONET(LookupTableMultiLangDataSet ltds)
	{
		if (ltds != null)
		{
			string tableName = ltds.LookupTables.TableName;
			ltds.LookupTables.TableName = "MSP_LOOKUP_TABLES";
			string tableName2 = ltds.LookupTableMaskStructures.TableName;
			ltds.LookupTableMaskStructures.TableName = "MSP_LOOKUP_TABLE_MASK_STRUCTURES";
			string tableName3 = ltds.LookupTableMaskValues.TableName;
			ltds.LookupTableMaskValues.TableName = "MSP_LOOKUP_TABLE_MASK_VALUES";
			string tableName4 = ltds.LookupTableStructures.TableName;
			ltds.LookupTableStructures.TableName = "MSP_LOOKUP_TABLE_STRUCTURES";
			string tableName5 = ltds.LookupTableValues.TableName;
			ltds.LookupTableValues.TableName = "MSP_LOOKUP_TABLE_VALUES";
			string tableName6 = ltds.LookupTableLanguages.TableName;
			ltds.LookupTableLanguages.TableName = "MSP_LOOKUP_TABLE_LANGUAGES";
			UpdateDataTables(new TableInfo[6] { _mainTableInfo, _structureTableInfo, _valueTableInfo, _maskStructureTableInfo, _maskValueTableInfo, _languageTableInfo }, ltds);
			ltds.LookupTables.TableName = tableName;
			ltds.LookupTableMaskStructures.TableName = tableName2;
			ltds.LookupTableMaskValues.TableName = tableName3;
			ltds.LookupTableStructures.TableName = tableName4;
			ltds.LookupTableValues.TableName = tableName5;
			ltds.LookupTableLanguages.TableName = tableName6;
		}
	}

	public DataSet AcquireNextRevisionCounter(string lookupTables)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@lt_uids", lookupTables, DbType.String, ParameterDirection.Input);
		return ExecuteStoredProcedureDataSet("MSP_COUNTER_AcquireNextLookupTableRevisionCounter", sqlParameter);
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

	public void GetLatestRevisionCounter(Guid lookupTableGuid, out int revRank, out int revCount)
	{
		revCount = 0;
		revRank = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@lookupTableUid", lookupTableGuid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", 0, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_COUNTER_GetLatestLookupTableRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
		revCount = (int)sqlParameter2.Value;
		revRank = (int)sqlParameter3.Value;
	}

	public bool LtUidIsInShadowTable(Guid ltUid)
	{
		int num = ExecuteStoredProcedureReturnVal(_checkLookupTablesShadowUids, DAL.SubDal.CreateStoredProcedureParameter("@lt_uid", ltUid, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	public bool LtStructUidIsInShadowTable(Guid ltStructUid)
	{
		int num = ExecuteStoredProcedureReturnVal(_checkLookupTableStructuresShadowUids, DAL.SubDal.CreateStoredProcedureParameter("@ltStruct_uid", ltStructUid, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}
}
