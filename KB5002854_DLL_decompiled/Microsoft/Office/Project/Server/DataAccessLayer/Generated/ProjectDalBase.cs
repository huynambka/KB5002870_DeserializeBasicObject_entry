using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ProjectDalBase : DAL.SubDal
{
	protected class TaskToWSSListItemsUdtRecord
	{
		internal Guid? TASK_UID;

		internal Guid? WSS_LISTITEM_UID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TaskToWSSListItemsUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("WSS_LISTITEM_UID", SqlDbType.UniqueIdentifier));
			foreach (TaskToWSSListItemsUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TASK_UID, udtRecord.WSS_LISTITEM_UID);
				yield return sqlRecord;
			}
		}
	}

	protected class AssignmentContourUdtRecord
	{
		internal Guid PROJ_UID;

		internal Guid ASSN_UID;

		internal byte[] ASSN_CONTOUR_DATA;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<AssignmentContourUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_CONTOUR_DATA", SqlDbType.VarBinary, -1L));
			foreach (AssignmentContourUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.PROJ_UID, udtRecord.ASSN_UID, udtRecord.ASSN_CONTOUR_DATA);
				yield return sqlRecord;
			}
		}
	}

	protected class ResourceContourUdtRecord
	{
		internal Guid PROJ_UID;

		internal Guid RES_UID;

		internal byte[] RES_AVAILABILITY;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ResourceContourUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RES_AVAILABILITY", SqlDbType.VarBinary, -1L));
			foreach (ResourceContourUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.PROJ_UID, udtRecord.RES_UID, udtRecord.RES_AVAILABILITY);
				yield return sqlRecord;
			}
		}
	}

	protected class AssignmentExternalFieldsUdtRecord : IIndexableUdt
	{
		internal Guid ASSN_UID;

		internal Guid PROJ_UID;

		internal Guid TASK_UID;

		internal Guid RES_UID;

		internal decimal? ASSN_WORK;

		internal int? ASSN_DELAY;

		internal DateTime? ASSN_START_DATE;

		internal DateTime? ASSN_FINISH_DATE;

		internal decimal? ASSN_UNITS;

		internal decimal? ASSN_ACT_COST;

		internal decimal? ASSN_COST;

		internal bool ASSN_IS_OVERALLOCATED;

		internal decimal? ASSN_OVT_WORK;

		internal int? ASSN_PCT_WORK_COMPLETE;

		internal DateTime? ASSN_ACT_START;

		internal DateTime? ASSN_ACT_FINISH;

		internal decimal? ASSN_ACT_OVT_COST;

		internal decimal? ASSN_ACT_OVT_WORK;

		internal decimal? ASSN_ACT_WORK;

		internal decimal? ASSN_OVT_COST;

		internal decimal? ASSN_REM_OVT_COST;

		internal decimal? ASSN_REM_OVT_WORK;

		internal decimal? ASSN_REM_COST;

		internal decimal? ASSN_REM_WORK;

		internal decimal? ASSN_REG_WORK;

		internal DateTime? ASSN_STOP_DATE;

		internal DateTime? ASSN_RESUME_DATE;

		internal decimal? ASSN_BUDGET_WORK;

		internal decimal? ASSN_BUDGET_COST;

		internal int? ASSN_MATERIAL_RATE_FMT;

		internal bool ASSN_SYS_IGNORE_RES_CAL;

		internal int? ASSN_COST_RATE_TABLE;

		public object this[string index]
		{
			set
			{
				switch (index)
				{
				case "ASSN_UID":
					ASSN_UID = (Guid)value;
					break;
				case "PROJ_UID":
					PROJ_UID = (Guid)value;
					break;
				case "TASK_UID":
					TASK_UID = (Guid)value;
					break;
				case "RES_UID":
					RES_UID = (Guid)value;
					break;
				case "ASSN_WORK":
					ASSN_WORK = (decimal?)value;
					break;
				case "ASSN_DELAY":
					ASSN_DELAY = (int?)value;
					break;
				case "ASSN_START_DATE":
					ASSN_START_DATE = (DateTime?)value;
					break;
				case "ASSN_FINISH_DATE":
					ASSN_FINISH_DATE = (DateTime?)value;
					break;
				case "ASSN_UNITS":
					ASSN_UNITS = (decimal?)value;
					break;
				case "ASSN_ACT_COST":
					ASSN_ACT_COST = (decimal?)value;
					break;
				case "ASSN_COST":
					ASSN_COST = (decimal?)value;
					break;
				case "ASSN_IS_OVERALLOCATED":
					ASSN_IS_OVERALLOCATED = (bool)value;
					break;
				case "ASSN_OVT_WORK":
					ASSN_OVT_WORK = (decimal?)value;
					break;
				case "ASSN_PCT_WORK_COMPLETE":
					ASSN_PCT_WORK_COMPLETE = (int?)value;
					break;
				case "ASSN_ACT_START":
					ASSN_ACT_START = (DateTime?)value;
					break;
				case "ASSN_ACT_FINISH":
					ASSN_ACT_FINISH = (DateTime?)value;
					break;
				case "ASSN_ACT_OVT_COST":
					ASSN_ACT_OVT_COST = (decimal?)value;
					break;
				case "ASSN_ACT_OVT_WORK":
					ASSN_ACT_OVT_WORK = (decimal?)value;
					break;
				case "ASSN_ACT_WORK":
					ASSN_ACT_WORK = (decimal?)value;
					break;
				case "ASSN_OVT_COST":
					ASSN_OVT_COST = (decimal?)value;
					break;
				case "ASSN_REM_OVT_COST":
					ASSN_REM_OVT_COST = (decimal?)value;
					break;
				case "ASSN_REM_OVT_WORK":
					ASSN_REM_OVT_WORK = (decimal?)value;
					break;
				case "ASSN_REM_COST":
					ASSN_REM_COST = (decimal?)value;
					break;
				case "ASSN_REM_WORK":
					ASSN_REM_WORK = (decimal?)value;
					break;
				case "ASSN_REG_WORK":
					ASSN_REG_WORK = (decimal?)value;
					break;
				case "ASSN_STOP_DATE":
					ASSN_STOP_DATE = (DateTime?)value;
					break;
				case "ASSN_RESUME_DATE":
					ASSN_RESUME_DATE = (DateTime?)value;
					break;
				case "ASSN_BUDGET_WORK":
					ASSN_BUDGET_WORK = (decimal?)value;
					break;
				case "ASSN_BUDGET_COST":
					ASSN_BUDGET_COST = (decimal?)value;
					break;
				case "ASSN_MATERIAL_RATE_FMT":
					ASSN_MATERIAL_RATE_FMT = (int?)value;
					break;
				case "ASSN_SYS_IGNORE_RES_CAL":
					ASSN_SYS_IGNORE_RES_CAL = (bool)value;
					break;
				case "ASSN_COST_RATE_TABLE":
					ASSN_COST_RATE_TABLE = (int?)value;
					break;
				default:
					throw new ArgumentException("This UDT type does not contain a field named " + index, "index");
				}
			}
		}

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<AssignmentExternalFieldsUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_DELAY", SqlDbType.Int), new SqlMetaData("ASSN_START_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_FINISH_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_UNITS", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_ACT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_IS_OVERALLOCATED", SqlDbType.Bit), new SqlMetaData("ASSN_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_PCT_WORK_COMPLETE", SqlDbType.Int), new SqlMetaData("ASSN_ACT_START", SqlDbType.DateTime), new SqlMetaData("ASSN_ACT_FINISH", SqlDbType.DateTime), new SqlMetaData("ASSN_ACT_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_ACT_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_ACT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REM_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REM_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REM_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REM_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_REG_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_STOP_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_RESUME_DATE", SqlDbType.DateTime), new SqlMetaData("ASSN_BUDGET_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_BUDGET_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("ASSN_MATERIAL_RATE_FMT", SqlDbType.Int), new SqlMetaData("ASSN_SYS_IGNORE_RES_CAL", SqlDbType.Bit), new SqlMetaData("ASSN_COST_RATE_TABLE", SqlDbType.Int));
			foreach (AssignmentExternalFieldsUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ASSN_UID, udtRecord.PROJ_UID, udtRecord.TASK_UID, udtRecord.RES_UID, udtRecord.ASSN_WORK, udtRecord.ASSN_DELAY, udtRecord.ASSN_START_DATE, udtRecord.ASSN_FINISH_DATE, udtRecord.ASSN_UNITS, udtRecord.ASSN_ACT_COST, udtRecord.ASSN_COST, udtRecord.ASSN_IS_OVERALLOCATED, udtRecord.ASSN_OVT_WORK, udtRecord.ASSN_PCT_WORK_COMPLETE, udtRecord.ASSN_ACT_START, udtRecord.ASSN_ACT_FINISH, udtRecord.ASSN_ACT_OVT_COST, udtRecord.ASSN_ACT_OVT_WORK, udtRecord.ASSN_ACT_WORK, udtRecord.ASSN_OVT_COST, udtRecord.ASSN_REM_OVT_COST, udtRecord.ASSN_REM_OVT_WORK, udtRecord.ASSN_REM_COST, udtRecord.ASSN_REM_WORK, udtRecord.ASSN_REG_WORK, udtRecord.ASSN_STOP_DATE, udtRecord.ASSN_RESUME_DATE, udtRecord.ASSN_BUDGET_WORK, udtRecord.ASSN_BUDGET_COST, udtRecord.ASSN_MATERIAL_RATE_FMT, udtRecord.ASSN_SYS_IGNORE_RES_CAL, udtRecord.ASSN_COST_RATE_TABLE);
				yield return sqlRecord;
			}
		}
	}

	protected class AssignmentNodeConsistencyFieldsUdtRecord : IIndexableUdt
	{
		internal Guid ASSN_UID;

		internal Guid PROJ_UID;

		internal int? ASSN_LEVELING_DELAY;

		internal bool? ASSN_COST_IS_VALID;

		internal Guid WRES_UID_MANAGER;

		internal bool? WASSN_MGR_UPDATED;

		internal Guid? RES_UID_OWNER;

		public object this[string index]
		{
			set
			{
				switch (index)
				{
				case "ASSN_UID":
					ASSN_UID = (Guid)value;
					break;
				case "PROJ_UID":
					PROJ_UID = (Guid)value;
					break;
				case "ASSN_LEVELING_DELAY":
					ASSN_LEVELING_DELAY = (int?)value;
					break;
				case "ASSN_COST_IS_VALID":
					ASSN_COST_IS_VALID = (bool?)value;
					break;
				case "WRES_UID_MANAGER":
					WRES_UID_MANAGER = (Guid)value;
					break;
				case "WASSN_MGR_UPDATED":
					WASSN_MGR_UPDATED = (bool?)value;
					break;
				case "RES_UID_OWNER":
					RES_UID_OWNER = (Guid?)value;
					break;
				default:
					throw new ArgumentException("This UDT type does not contain a field named " + index, "index");
				}
			}
		}

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<AssignmentNodeConsistencyFieldsUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_LEVELING_DELAY", SqlDbType.Int), new SqlMetaData("ASSN_COST_IS_VALID", SqlDbType.Bit), new SqlMetaData("WRES_UID_MANAGER", SqlDbType.UniqueIdentifier), new SqlMetaData("WASSN_MGR_UPDATED", SqlDbType.Bit), new SqlMetaData("RES_UID_OWNER", SqlDbType.UniqueIdentifier));
			foreach (AssignmentNodeConsistencyFieldsUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ASSN_UID, udtRecord.PROJ_UID, udtRecord.ASSN_LEVELING_DELAY, udtRecord.ASSN_COST_IS_VALID, udtRecord.WRES_UID_MANAGER, udtRecord.WASSN_MGR_UPDATED, udtRecord.RES_UID_OWNER);
				yield return sqlRecord;
			}
		}
	}

	protected class TaskCustFieldValuesAddModUdtRecord
	{
		internal Guid CUSTOM_FIELD_UID;

		internal Guid PROJ_UID;

		internal Guid TASK_UID;

		internal Guid MD_PROP_UID;

		internal int MD_PROP_ID;

		internal byte FIELD_TYPE_ENUM;

		internal bool? FLAG_VALUE;

		internal int? DUR_VALUE;

		internal decimal? NUM_VALUE;

		internal byte? DUR_FMT;

		internal DateTime? DATE_VALUE;

		internal Guid? CODE_VALUE;

		internal string TEXT_VALUE;

		internal int? INDICATOR_VALUE;

		internal static IList<TaskCustFieldValuesAddModUdtRecord> FromTable(DataTable inputTable, string[] ignoreFields)
		{
			bool flag = ignoreFields.Contains("CUSTOM_FIELD_UID");
			bool flag2 = ignoreFields.Contains("PROJ_UID");
			bool flag3 = ignoreFields.Contains("TASK_UID");
			bool flag4 = ignoreFields.Contains("MD_PROP_UID");
			bool flag5 = ignoreFields.Contains("MD_PROP_ID");
			bool flag6 = ignoreFields.Contains("FIELD_TYPE_ENUM");
			bool flag7 = ignoreFields.Contains("FLAG_VALUE");
			bool flag8 = ignoreFields.Contains("DUR_VALUE");
			bool flag9 = ignoreFields.Contains("NUM_VALUE");
			bool flag10 = ignoreFields.Contains("DUR_FMT");
			bool flag11 = ignoreFields.Contains("DATE_VALUE");
			bool flag12 = ignoreFields.Contains("CODE_VALUE");
			bool flag13 = ignoreFields.Contains("TEXT_VALUE");
			bool flag14 = ignoreFields.Contains("INDICATOR_VALUE");
			List<TaskCustFieldValuesAddModUdtRecord> list = new List<TaskCustFieldValuesAddModUdtRecord>();
			if (inputTable == null)
			{
				return list;
			}
			foreach (DataRow row in inputTable.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					TaskCustFieldValuesAddModUdtRecord taskCustFieldValuesAddModUdtRecord = new TaskCustFieldValuesAddModUdtRecord();
					if (!flag)
					{
						taskCustFieldValuesAddModUdtRecord.CUSTOM_FIELD_UID = row.Field<Guid>("CUSTOM_FIELD_UID");
					}
					if (!flag2)
					{
						taskCustFieldValuesAddModUdtRecord.PROJ_UID = row.Field<Guid>("PROJ_UID");
					}
					if (!flag3)
					{
						taskCustFieldValuesAddModUdtRecord.TASK_UID = row.Field<Guid>("TASK_UID");
					}
					if (!flag4)
					{
						taskCustFieldValuesAddModUdtRecord.MD_PROP_UID = row.Field<Guid>("MD_PROP_UID");
					}
					if (!flag5)
					{
						taskCustFieldValuesAddModUdtRecord.MD_PROP_ID = row.Field<int>("MD_PROP_ID");
					}
					if (!flag6)
					{
						taskCustFieldValuesAddModUdtRecord.FIELD_TYPE_ENUM = row.Field<byte>("FIELD_TYPE_ENUM");
					}
					if (!flag7)
					{
						taskCustFieldValuesAddModUdtRecord.FLAG_VALUE = row.Field<bool?>("FLAG_VALUE");
					}
					if (!flag8)
					{
						taskCustFieldValuesAddModUdtRecord.DUR_VALUE = row.Field<int?>("DUR_VALUE");
					}
					if (!flag9)
					{
						taskCustFieldValuesAddModUdtRecord.NUM_VALUE = row.Field<decimal?>("NUM_VALUE");
					}
					if (!flag10)
					{
						taskCustFieldValuesAddModUdtRecord.DUR_FMT = row.Field<byte?>("DUR_FMT");
					}
					if (!flag11)
					{
						taskCustFieldValuesAddModUdtRecord.DATE_VALUE = row.Field<DateTime?>("DATE_VALUE");
					}
					if (!flag12)
					{
						taskCustFieldValuesAddModUdtRecord.CODE_VALUE = row.Field<Guid?>("CODE_VALUE");
					}
					if (!flag13)
					{
						taskCustFieldValuesAddModUdtRecord.TEXT_VALUE = row.Field<string>("TEXT_VALUE");
					}
					if (!flag14)
					{
						taskCustFieldValuesAddModUdtRecord.INDICATOR_VALUE = row.Field<int?>("INDICATOR_VALUE");
					}
					list.Add(taskCustFieldValuesAddModUdtRecord);
				}
			}
			return list;
		}

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TaskCustFieldValuesAddModUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("CUSTOM_FIELD_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_ID", SqlDbType.Int), new SqlMetaData("FIELD_TYPE_ENUM", SqlDbType.TinyInt), new SqlMetaData("FLAG_VALUE", SqlDbType.Bit), new SqlMetaData("DUR_VALUE", SqlDbType.Int), new SqlMetaData("NUM_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("DUR_FMT", SqlDbType.TinyInt), new SqlMetaData("DATE_VALUE", SqlDbType.DateTime), new SqlMetaData("CODE_VALUE", SqlDbType.UniqueIdentifier), new SqlMetaData("TEXT_VALUE", SqlDbType.NVarChar, 255L), new SqlMetaData("INDICATOR_VALUE", SqlDbType.Int));
			foreach (TaskCustFieldValuesAddModUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.CUSTOM_FIELD_UID, udtRecord.PROJ_UID, udtRecord.TASK_UID, udtRecord.MD_PROP_UID, udtRecord.MD_PROP_ID, udtRecord.FIELD_TYPE_ENUM, udtRecord.FLAG_VALUE, udtRecord.DUR_VALUE, udtRecord.NUM_VALUE, udtRecord.DUR_FMT, udtRecord.DATE_VALUE, udtRecord.CODE_VALUE, udtRecord.TEXT_VALUE, udtRecord.INDICATOR_VALUE);
				yield return sqlRecord;
			}
		}
	}

	protected class TaskCustFieldValuesDeleteUdtRecord
	{
		internal Guid PROJ_UID;

		internal Guid TASK_UID;

		internal Guid MD_PROP_UID;

		internal Guid CUSTOM_FIELD_UID;

		internal static IList<TaskCustFieldValuesDeleteUdtRecord> FromTable(DataTable inputTable, string[] ignoreFields)
		{
			bool flag = ignoreFields.Contains("PROJ_UID");
			bool flag2 = ignoreFields.Contains("TASK_UID");
			bool flag3 = ignoreFields.Contains("MD_PROP_UID");
			bool flag4 = ignoreFields.Contains("CUSTOM_FIELD_UID");
			List<TaskCustFieldValuesDeleteUdtRecord> list = new List<TaskCustFieldValuesDeleteUdtRecord>();
			if (inputTable == null)
			{
				return list;
			}
			foreach (DataRow row in inputTable.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					TaskCustFieldValuesDeleteUdtRecord taskCustFieldValuesDeleteUdtRecord = new TaskCustFieldValuesDeleteUdtRecord();
					if (!flag)
					{
						taskCustFieldValuesDeleteUdtRecord.PROJ_UID = row.Field<Guid>("PROJ_UID");
					}
					if (!flag2)
					{
						taskCustFieldValuesDeleteUdtRecord.TASK_UID = row.Field<Guid>("TASK_UID");
					}
					if (!flag3)
					{
						taskCustFieldValuesDeleteUdtRecord.MD_PROP_UID = row.Field<Guid>("MD_PROP_UID");
					}
					if (!flag4)
					{
						taskCustFieldValuesDeleteUdtRecord.CUSTOM_FIELD_UID = row.Field<Guid>("CUSTOM_FIELD_UID");
					}
					list.Add(taskCustFieldValuesDeleteUdtRecord);
				}
			}
			return list;
		}

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TaskCustFieldValuesDeleteUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("CUSTOM_FIELD_UID", SqlDbType.UniqueIdentifier));
			foreach (TaskCustFieldValuesDeleteUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.PROJ_UID, udtRecord.TASK_UID, udtRecord.MD_PROP_UID, udtRecord.CUSTOM_FIELD_UID);
				yield return sqlRecord;
			}
		}
	}

	protected class AssnCustFieldValuesAddModUdtRecord
	{
		internal Guid CUSTOM_FIELD_UID;

		internal Guid PROJ_UID;

		internal Guid ASSN_UID;

		internal Guid MD_PROP_UID;

		internal int MD_PROP_ID;

		internal byte FIELD_TYPE_ENUM;

		internal bool? FLAG_VALUE;

		internal int? DUR_VALUE;

		internal decimal? NUM_VALUE;

		internal byte? DUR_FMT;

		internal DateTime? DATE_VALUE;

		internal Guid? CODE_VALUE;

		internal string TEXT_VALUE;

		internal int? INDICATOR_VALUE;

		internal static IList<AssnCustFieldValuesAddModUdtRecord> FromTable(DataTable inputTable, string[] ignoreFields)
		{
			bool flag = ignoreFields.Contains("CUSTOM_FIELD_UID");
			bool flag2 = ignoreFields.Contains("PROJ_UID");
			bool flag3 = ignoreFields.Contains("ASSN_UID");
			bool flag4 = ignoreFields.Contains("MD_PROP_UID");
			bool flag5 = ignoreFields.Contains("MD_PROP_ID");
			bool flag6 = ignoreFields.Contains("FIELD_TYPE_ENUM");
			bool flag7 = ignoreFields.Contains("FLAG_VALUE");
			bool flag8 = ignoreFields.Contains("DUR_VALUE");
			bool flag9 = ignoreFields.Contains("NUM_VALUE");
			bool flag10 = ignoreFields.Contains("DUR_FMT");
			bool flag11 = ignoreFields.Contains("DATE_VALUE");
			bool flag12 = ignoreFields.Contains("CODE_VALUE");
			bool flag13 = ignoreFields.Contains("TEXT_VALUE");
			bool flag14 = ignoreFields.Contains("INDICATOR_VALUE");
			List<AssnCustFieldValuesAddModUdtRecord> list = new List<AssnCustFieldValuesAddModUdtRecord>();
			if (inputTable == null)
			{
				return list;
			}
			foreach (DataRow row in inputTable.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					AssnCustFieldValuesAddModUdtRecord assnCustFieldValuesAddModUdtRecord = new AssnCustFieldValuesAddModUdtRecord();
					if (!flag)
					{
						assnCustFieldValuesAddModUdtRecord.CUSTOM_FIELD_UID = row.Field<Guid>("CUSTOM_FIELD_UID");
					}
					if (!flag2)
					{
						assnCustFieldValuesAddModUdtRecord.PROJ_UID = row.Field<Guid>("PROJ_UID");
					}
					if (!flag3)
					{
						assnCustFieldValuesAddModUdtRecord.ASSN_UID = row.Field<Guid>("ASSN_UID");
					}
					if (!flag4)
					{
						assnCustFieldValuesAddModUdtRecord.MD_PROP_UID = row.Field<Guid>("MD_PROP_UID");
					}
					if (!flag5)
					{
						assnCustFieldValuesAddModUdtRecord.MD_PROP_ID = row.Field<int>("MD_PROP_ID");
					}
					if (!flag6)
					{
						assnCustFieldValuesAddModUdtRecord.FIELD_TYPE_ENUM = row.Field<byte>("FIELD_TYPE_ENUM");
					}
					if (!flag7)
					{
						assnCustFieldValuesAddModUdtRecord.FLAG_VALUE = row.Field<bool?>("FLAG_VALUE");
					}
					if (!flag8)
					{
						assnCustFieldValuesAddModUdtRecord.DUR_VALUE = row.Field<int?>("DUR_VALUE");
					}
					if (!flag9)
					{
						assnCustFieldValuesAddModUdtRecord.NUM_VALUE = row.Field<decimal?>("NUM_VALUE");
					}
					if (!flag10)
					{
						assnCustFieldValuesAddModUdtRecord.DUR_FMT = row.Field<byte?>("DUR_FMT");
					}
					if (!flag11)
					{
						assnCustFieldValuesAddModUdtRecord.DATE_VALUE = row.Field<DateTime?>("DATE_VALUE");
					}
					if (!flag12)
					{
						assnCustFieldValuesAddModUdtRecord.CODE_VALUE = row.Field<Guid?>("CODE_VALUE");
					}
					if (!flag13)
					{
						assnCustFieldValuesAddModUdtRecord.TEXT_VALUE = row.Field<string>("TEXT_VALUE");
					}
					if (!flag14)
					{
						assnCustFieldValuesAddModUdtRecord.INDICATOR_VALUE = row.Field<int?>("INDICATOR_VALUE");
					}
					list.Add(assnCustFieldValuesAddModUdtRecord);
				}
			}
			return list;
		}

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<AssnCustFieldValuesAddModUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("CUSTOM_FIELD_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_ID", SqlDbType.Int), new SqlMetaData("FIELD_TYPE_ENUM", SqlDbType.TinyInt), new SqlMetaData("FLAG_VALUE", SqlDbType.Bit), new SqlMetaData("DUR_VALUE", SqlDbType.Int), new SqlMetaData("NUM_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("DUR_FMT", SqlDbType.TinyInt), new SqlMetaData("DATE_VALUE", SqlDbType.DateTime), new SqlMetaData("CODE_VALUE", SqlDbType.UniqueIdentifier), new SqlMetaData("TEXT_VALUE", SqlDbType.NVarChar, 255L), new SqlMetaData("INDICATOR_VALUE", SqlDbType.Int));
			foreach (AssnCustFieldValuesAddModUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.CUSTOM_FIELD_UID, udtRecord.PROJ_UID, udtRecord.ASSN_UID, udtRecord.MD_PROP_UID, udtRecord.MD_PROP_ID, udtRecord.FIELD_TYPE_ENUM, udtRecord.FLAG_VALUE, udtRecord.DUR_VALUE, udtRecord.NUM_VALUE, udtRecord.DUR_FMT, udtRecord.DATE_VALUE, udtRecord.CODE_VALUE, udtRecord.TEXT_VALUE, udtRecord.INDICATOR_VALUE);
				yield return sqlRecord;
			}
		}
	}

	protected class AssnCustFieldValuesDeleteUdtRecord
	{
		internal Guid PROJ_UID;

		internal Guid ASSN_UID;

		internal Guid MD_PROP_UID;

		internal Guid CUSTOM_FIELD_UID;

		internal static IList<AssnCustFieldValuesDeleteUdtRecord> FromTable(DataTable inputTable, string[] ignoreFields)
		{
			bool flag = ignoreFields.Contains("PROJ_UID");
			bool flag2 = ignoreFields.Contains("ASSN_UID");
			bool flag3 = ignoreFields.Contains("MD_PROP_UID");
			bool flag4 = ignoreFields.Contains("CUSTOM_FIELD_UID");
			List<AssnCustFieldValuesDeleteUdtRecord> list = new List<AssnCustFieldValuesDeleteUdtRecord>();
			if (inputTable == null)
			{
				return list;
			}
			foreach (DataRow row in inputTable.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					AssnCustFieldValuesDeleteUdtRecord assnCustFieldValuesDeleteUdtRecord = new AssnCustFieldValuesDeleteUdtRecord();
					if (!flag)
					{
						assnCustFieldValuesDeleteUdtRecord.PROJ_UID = row.Field<Guid>("PROJ_UID");
					}
					if (!flag2)
					{
						assnCustFieldValuesDeleteUdtRecord.ASSN_UID = row.Field<Guid>("ASSN_UID");
					}
					if (!flag3)
					{
						assnCustFieldValuesDeleteUdtRecord.MD_PROP_UID = row.Field<Guid>("MD_PROP_UID");
					}
					if (!flag4)
					{
						assnCustFieldValuesDeleteUdtRecord.CUSTOM_FIELD_UID = row.Field<Guid>("CUSTOM_FIELD_UID");
					}
					list.Add(assnCustFieldValuesDeleteUdtRecord);
				}
			}
			return list;
		}

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<AssnCustFieldValuesDeleteUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("CUSTOM_FIELD_UID", SqlDbType.UniqueIdentifier));
			foreach (AssnCustFieldValuesDeleteUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.PROJ_UID, udtRecord.ASSN_UID, udtRecord.MD_PROP_UID, udtRecord.CUSTOM_FIELD_UID);
				yield return sqlRecord;
			}
		}
	}

	public class BackendContainerDataUdtRecord
	{
		internal Guid PROJ_UID;

		internal Guid CONTAINER_UID;

		internal Guid CNTR_TYPE_UID;

		internal string CNTR_TYPE_NAME;

		internal byte[] BINARY_DATA;

		internal DateTime CREATED_DATE;

		internal DateTime MOD_DATE;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<BackendContainerDataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("CONTAINER_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("CNTR_TYPE_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("CNTR_TYPE_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("BINARY_DATA", SqlDbType.VarBinary, -1L), new SqlMetaData("CREATED_DATE", SqlDbType.DateTime), new SqlMetaData("MOD_DATE", SqlDbType.DateTime));
			foreach (BackendContainerDataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.PROJ_UID, udtRecord.CONTAINER_UID, udtRecord.CNTR_TYPE_UID, udtRecord.CNTR_TYPE_NAME, udtRecord.BINARY_DATA, udtRecord.CREATED_DATE, udtRecord.MOD_DATE);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class CalEnterpriseResourcesUsingCalendarsCalendarTableDataSet : CalendarTableDataSet, ISerializable
	{
		public CalEnterpriseResourcesUsingCalendarsCalendarTableDataSet()
		{
			DataColumnCollection columns = base.Calendars.Columns;
			columns.Remove("PROJ_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("CAL_IS_BASE_CAL");
			columns.Remove("CAL_IS_STANDARD_CAL");
			columns.Remove("CAL_BINARY_DATA");
			columns.Remove("CAL_INFO");
			columns.Remove("CAL_CHECKOUTDATE");
			columns.Remove("CAL_CHECKOUTBY");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CalendarTableDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class CalGetFullBaseCalendarInformationCalendarTableDataSet : CalendarTableDataSet, ISerializable
	{
		public CalGetFullBaseCalendarInformationCalendarTableDataSet()
		{
			DataColumnCollection columns = base.Calendars.Columns;
			columns.Remove("PROJ_UID");
			columns.Remove("CAL_BASE_UID");
			columns.Remove("CAL_IS_BASE_CAL");
			columns.Remove("CAL_BINARY_DATA");
			columns.Remove("CAL_INFO");
			columns.Remove("CAL_CHECKOUTDATE");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CalendarTableDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetEnterpriseStandardCalendarCalendarTableDataSet : CalendarTableDataSet, ISerializable
	{
		public GetEnterpriseStandardCalendarCalendarTableDataSet()
		{
			DataColumnCollection columns = base.Calendars.Columns;
			columns.Remove("PROJ_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("CAL_BASE_UID");
			columns.Remove("CAL_IS_BASE_CAL");
			columns.Remove("CAL_IS_STANDARD_CAL");
			columns.Remove("CAL_BINARY_DATA");
			columns.Remove("CAL_INFO");
			columns.Remove("CAL_CHECKOUTDATE");
			columns.Remove("CAL_CHECKOUTBY");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CalendarTableDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class CalMinimalCalendarsByUIDListCalendarTableDataSet : CalendarTableDataSet, ISerializable
	{
		public CalMinimalCalendarsByUIDListCalendarTableDataSet()
		{
			DataColumnCollection columns = base.Calendars.Columns;
			columns.Remove("PROJ_UID");
			columns.Remove("CAL_BASE_UID");
			columns.Remove("CAL_IS_STANDARD_CAL");
			columns.Remove("CAL_BINARY_DATA");
			columns.Remove("CAL_INFO");
			columns.Remove("CAL_CHECKOUTDATE");
			columns.Remove("CAL_CHECKOUTBY");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CalendarTableDataSet));
			base.GetObjectData(info, context);
		}
	}

	public sealed class GetLatestRevisionCounter_BatchResult : BatchResultForQuery<DataSet>
	{
		public int RevSeed => GetOutParameterValue<int>("@rev_seed");

		public int RevRank => GetOutParameterValue<int>("@rev_rank");
	}

	public sealed class GetLatestSummaryRevisionCounter_BatchResult : BatchResultForQuery<DataSet>
	{
		public int SumSeed => GetOutParameterValue<int>("@sum_seed");

		public int RevRank => GetOutParameterValue<int>("@rev_rank");
	}

	[Serializable]
	private class ReadProjectDataForSRAsStatusingPageLoadDataSet : StatusingPageLoadDataSet, ISerializable
	{
		public ReadProjectDataForSRAsStatusingPageLoadDataSet()
		{
			DataColumnCollection columns = base.Assignments.Columns;
			columns.Remove("ASSN_IS_CONFIRMED1");
			DataColumnCollection columns2 = base.Tasks.Columns;
			columns2.Remove("TASK_HIERARCHY");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusingPageLoadDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetProjectInfoProjectDataSet : ProjectDataSet, ISerializable
	{
		public GetProjectInfoProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_NAME");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetProjectDataForReportingReportingProjectDataSet : ReportingProjectDataSet, ISerializable
	{
		public GetProjectDataForReportingReportingProjectDataSet()
		{
			DataColumnCollection columns = base.ProjectData.Columns;
			columns.Remove("ProjectVisibilityMode");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetProjectDataForReportingWithNewUtilColumnsReportingProjectDataSet : ReportingProjectDataSet, ISerializable
	{
		public GetProjectDataForReportingWithNewUtilColumnsReportingProjectDataSet()
		{
			DataColumnCollection columns = base.ProjectData.Columns;
			columns.Remove("ProjectVisibilityMode");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectLookupTablesSimpleByUidsLookupTableDataSet : LookupTableDataSet, ISerializable
	{
		public ReadProjectLookupTablesSimpleByUidsLookupTableDataSet()
		{
			DataColumnCollection columns = base.LookupTables.Columns;
			columns.Remove("LT_NAME");
			columns.Remove("LT_CHECKOUTBY");
			columns.Remove("LT_CHECKOUTDATE");
			columns.Remove("APP_ENTITY_UID");
			DataColumnCollection columns2 = base.LookupTableTrees.Columns;
			columns2.Remove("LT_VALUE_DEFAULT_WEIGHT");
			columns2.Remove("LT_VALUE_DEFAULT_BACK_COLOR");
			columns2.Remove("LT_VALUE_DEFAULT_FORE_COLOR");
			columns2.Remove("APP_ENTITY_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(LookupTableDataSet));
			base.GetObjectData(info, context);
		}
	}

	public sealed class CheckProjectsExist_BatchResult : BatchResultForNonQuery
	{
		public bool ProjsExist => GetOutParameterValue<bool>("@PROJS_EXIST");
	}

	[Serializable]
	private class GetBasicProjectInfo_ObsoleteProjectDataSet : ProjectDataSet, ISerializable
	{
		public GetBasicProjectInfo_ObsoleteProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetBasicProjectInfoForProjectTypeWithNoLock_ObsoleteProjectDataSet : ProjectDataSet, ISerializable
	{
		public GetBasicProjectInfoForProjectTypeWithNoLock_ObsoleteProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetBasicProjectInfoForProjectTypeWithNoLockProjectDataSet : ProjectDataSet, ISerializable
	{
		public GetBasicProjectInfoForProjectTypeWithNoLockProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetBasicProjectInfoProjectDataSet : ProjectDataSet, ISerializable
	{
		public GetBasicProjectInfoProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetBasicProjectInfoWithNoLockDraftProjectDataSet : ProjectDataSet, ISerializable
	{
		public GetBasicProjectInfoWithNoLockDraftProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetBasicProjectInfoWithNoLockPubProjectDataSet : ProjectDataSet, ISerializable
	{
		public GetBasicProjectInfoWithNoLockPubProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetProjectSetProjectDataSet : ProjectDataSet, ISerializable
	{
		public GetProjectSetProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	public sealed class ProjectHasWriteLock_BatchResult : BatchResultForNonQuery
	{
		public bool HasWriteLock => GetOutParameterValue<bool>("@HAS_WRITE_LOCK");
	}

	[Serializable]
	private class ReadPDPIntrinsicAndCustomFieldValuesProjectCenterDataSet : ProjectCenterDataSet, ISerializable
	{
		public ReadPDPIntrinsicAndCustomFieldValuesProjectCenterDataSet()
		{
			DataColumnCollection columns = base.ProjectSummaries.Columns;
			columns.Remove("TASK_BCWP");
			columns.Remove("TASK_BCWS");
			columns.Remove("TASK_BASE_DUR");
			columns.Remove("TASK_BASE_DUR_FMT");
			columns.Remove("TASK_BASE_START");
			columns.Remove("TASK_BASE_FINISH");
			columns.Remove("TASK_BASE_WORK");
			columns.Remove("TASK_BASE_COST");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("MOD_DATE");
			columns.Remove("TaskCVP");
			columns.Remove("TaskSVP");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("STAGE_NAME");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_INFO");
			columns.Remove("STAGE_STATUS");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_DECISION_DATE");
			columns.Remove("PLANNER_DECISION_DATE");
			columns.Remove("WORKFLOW_OWNER");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("WORKFLOW_CREATED_DATE");
			columns.Remove("WORKFLOW_ERROR");
			columns.Remove("WORKFLOW_ERROR_RESPONSE_CODE");
			columns.Remove("SUBMITTED_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectCenterDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectInfoForCalloutProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectInfoForCalloutProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_TYPE");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectListProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectListProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectListByTypeProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectListByTypeProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_NAME");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectListByTypeWithNoLockProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectListByTypeWithNoLockProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_NAME");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectListEnhancedProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectListEnhancedProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_TYPE");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectLocalCustomFieldDefinitionsCustomFieldDataSet : CustomFieldDataSet, ISerializable
	{
		public ReadProjectLocalCustomFieldDefinitionsCustomFieldDataSet()
		{
			DataColumnCollection columns = base.CustomFields.Columns;
			columns.Remove("MD_PROP_IS_WORKFLOW_CONTROLLED");
			columns.Remove("MD_PROP_IS_EDITABLE_IN_VISIBILITY");
			columns.Remove("MD_PROP_IS_MULTILINE_TEXT");
			columns.Remove("MD_PROP_DESCRIPTION");
			columns.Remove("MD_PROP_DEPARTMENT_UID");
			columns.Remove("MD_PROP_COPY_ON_REASSIGNMENT");
			columns.Remove("MD_PROP_CHECKOUTBY");
			columns.Remove("MD_PROP_CHECKOUTDATE");
			columns.Remove("MOD_DATE");
			columns.Remove("APP_ENTITY_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CustomFieldDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjects_ObsoleteProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjects_ObsoleteProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			DataColumnCollection columns2 = base.Task.Columns;
			columns2.Remove("AddPosition");
			columns2.Remove("AddAfterTaskUID");
			columns2.Remove("DurationType");
			columns2.Remove("WOBJ_DOC_REF_CNT");
			columns2.Remove("WOBJ_ISSUE_REF_CNT");
			columns2.Remove("WOBJ_RISK_REF_CNT");
			columns2.Remove("WOBJ_OTHER_REF_CNT");
			DataColumnCollection columns3 = base.Assignment.Columns;
			columns3.Remove("AssignmentHyperlinkHref");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjects1ProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjects1ProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			DataColumnCollection columns2 = base.Task.Columns;
			columns2.Remove("AddPosition");
			columns2.Remove("AddAfterTaskUID");
			columns2.Remove("DurationType");
			columns2.Remove("WOBJ_DOC_REF_CNT");
			columns2.Remove("WOBJ_ISSUE_REF_CNT");
			columns2.Remove("WOBJ_RISK_REF_CNT");
			columns2.Remove("WOBJ_OTHER_REF_CNT");
			DataColumnCollection columns3 = base.Assignment.Columns;
			columns3.Remove("AssignmentHyperlinkHref");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectsForTimelineProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectsForTimelineProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_TYPE");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectTypeProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectTypeProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadPublishableProjectsProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadPublishableProjectsProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_TYPE");
			columns.Remove("PROJ_PROP_AUTHOR");
			columns.Remove("PROJ_IDENTIFIER");
			columns.Remove("CAL_UID");
			columns.Remove("CAL_NAME");
			columns.Remove("PROJ_PROP_CATEGORY");
			columns.Remove("PROJ_PROP_COMPANY");
			columns.Remove("PROJ_PROP_KEYWORDS");
			columns.Remove("PROJ_PROP_MANAGER");
			columns.Remove("PROJ_PROP_SUBJECT");
			columns.Remove("PROJ_PROP_TITLE");
			columns.Remove("PROJ_OPT_CALC_ACT_COSTS");
			columns.Remove("PROJ_OPT_CRITICAL_SLACK_LIMIT");
			columns.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns.Remove("PROJ_OPT_CURRENCY_CODE");
			columns.Remove("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
			columns.Remove("PROJ_INFO_CURRENT_DATE");
			columns.Remove("PROJ_OPT_DEF_FINISH_TIME");
			columns.Remove("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
			columns.Remove("PROJ_OPT_DEF_OVT_RATE");
			columns.Remove("PROJ_OPT_DEF_STD_RATE");
			columns.Remove("PROJ_OPT_DEF_START_TIME");
			columns.Remove("PROJ_OPT_DEF_TASK_TYPE");
			columns.Remove("WPROJ_TRACKING_METHOD");
			columns.Remove("PROJ_OPT_DUR_ENTRY_FMT");
			columns.Remove("PROJ_INFO_FINISH_DATE");
			columns.Remove("PROJ_OPT_HONOR_CONSTRAINTS");
			columns.Remove("PROJ_OPT_MULT_CRITICAL_PATHS");
			columns.Remove("PROJ_INFO_SCHED_FROM");
			columns.Remove("PROJ_OPT_SPLIT_IN_PROGRESS");
			columns.Remove("PROJ_OPT_SPREAD_ACT_COSTS");
			columns.Remove("PROJ_OPT_SPREAD_PCT_COMP");
			columns.Remove("PROJ_INFO_START_DATE");
			columns.Remove("PROJ_INFO_STATUS_DATE");
			columns.Remove("PROJ_OPT_TASK_UPDATES_RES");
			columns.Remove("PROJ_OPT_WORK_ENTRY_FMT");
			columns.Remove("PROJ_OPT_NEW_TASK_EST");
			columns.Remove("PROJ_PROTECTED_ACTUALS_SYNCH");
			columns.Remove("ProjectOptionDefaultOvertimeRateFormat");
			columns.Remove("ProjectOptionDefaultStandardRateFormat");
			columns.Remove("PROJ_OPT_FY_START_MONTH");
			columns.Remove("PROJ_OPT_FY_USE_START_YR");
			columns.Remove("PROJ_OPT_MINUTES_PER_DAY");
			columns.Remove("PROJ_OPT_MINUTES_PER_WEEK");
			columns.Remove("PROJ_OPT_DAYS_PER_MONTH");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_IF_LATER");
			columns.Remove("PROJ_OPT_MOVE_ACTUAL_TO_STATUS");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_IF_EARLIER");
			columns.Remove("PROJ_OPT_MOVE_REMAINING_TO_STATUS");
			columns.Remove("PROJ_OPT_SHOW_EST_DUR");
			columns.Remove("PROJ_OPT_WEEK_START_DAY");
			columns.Remove("WPROJ_ISSUE_LIST_NAME");
			columns.Remove("WPROJ_RISK_LIST_NAME");
			columns.Remove("WPROJ_STS_SUBWEB_NAME");
			columns.Remove("WSTS_SERVER_UID");
			columns.Remove("ProjectOwnerID");
			columns.Remove("PROJ_CHECKOUTBY");
			columns.Remove("PROJ_CHECKOUTDATE");
			columns.Remove("PROJ_SESSION_UID");
			columns.Remove("PROJ_SESSION_DESCRIPTION");
			columns.Remove("PROJ_STALE_FLAGS");
			columns.Remove("WPROJ_DESCRIPTION");
			columns.Remove("WPROJ_LAST_PUB");
			columns.Remove("PROJ_LAST_SAVED");
			columns.Remove("PROJ_SUMMARY_TASK_UID");
			columns.Remove("CREATED_DATE");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_UID");
			columns.Remove("ENTERPRISE_PROJECT_TYPE_NAME");
			columns.Remove("WORKFLOW_INSTANCE_UID");
			columns.Remove("PHASE_UID");
			columns.Remove("PHASE_NAME");
			columns.Remove("STAGE_UID");
			columns.Remove("STAGE_NAME");
			columns.Remove("SKIP_TO_STAGE_UID");
			columns.Remove("OPTIMIZER_SOLUTION_UID");
			columns.Remove("PLANNER_SOLUTION_UID");
			columns.Remove("OPTIMIZER_DECISION");
			columns.Remove("PLANNER_DECISION");
			columns.Remove("PLANNER_START_DATE");
			columns.Remove("PLANNER_END_DATE");
			columns.Remove("OPTIMIZER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PLANNER_FORCE_ALIAS_LT_VALUE_UID");
			columns.Remove("PROJ_NEW_TASKS_ARE_MANUAL");
			columns.Remove("PROJ_WINPROJ_VERSION_NUMBER");
			columns.Remove("IDEA_WEB_UID");
			columns.Remove("IDEA_LIST_UID");
			columns.Remove("IDEA_ITEM_ID");
			columns.Remove("PROJ_IS_TASK_LIST");
			columns.Remove("HAS_WRITE_LOCK");
			columns.Remove("PROJ_UTILIZATION_TYPE");
			columns.Remove("PROJ_UTILIZATION_DATE");
			columns.Remove("PROJ_WORKSPACE_FULL_URL");
			columns.Remove("TASK_PCT_COMP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	public sealed class PublishProjectSummary_BatchResult : BatchResultForQuery<DataSet>
	{
		public int Value => GetOutParameterValue<int>("@value");

		public string StageName => GetOutParameterValue<string>("@stageName");
	}

	[Serializable]
	private class ReadMatchingCalendarInfoCalendarTableDataSet : CalendarTableDataSet, ISerializable
	{
		public ReadMatchingCalendarInfoCalendarTableDataSet()
		{
			DataColumnCollection columns = base.Calendars.Columns;
			columns.Remove("PROJ_UID");
			columns.Remove("CAL_BASE_UID");
			columns.Remove("CAL_IS_BASE_CAL");
			columns.Remove("CAL_IS_STANDARD_CAL");
			columns.Remove("CAL_BINARY_DATA");
			columns.Remove("CAL_INFO");
			columns.Remove("CAL_CHECKOUTDATE");
			columns.Remove("CAL_CHECKOUTBY");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CalendarTableDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetTaskPositionalFieldsPostRevisionReportingTaskPositionalFieldsDataSet : ReportingTaskPositionalFieldsDataSet, ISerializable
	{
		public GetTaskPositionalFieldsPostRevisionReportingTaskPositionalFieldsDataSet()
		{
			DataColumnCollection columns = base.TaskPositionalData.Columns;
			columns.Remove("ProjectID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingTaskPositionalFieldsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadAssignmentsProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadAssignmentsProjectDataSet()
		{
			DataColumnCollection columns = base.Task.Columns;
			columns.Remove("TASK_PARENT_UID");
			columns.Remove("TASK_NAME");
			columns.Remove("TASK_ID");
			columns.Remove("TASK_IS_MILESTONE");
			columns.Remove("TASK_IS_SUMMARY");
			columns.Remove("TASK_IS_MARKED");
			columns.Remove("TASK_IGNORES_RES_CAL");
			columns.Remove("TASK_IS_EFFORT_DRIVEN");
			columns.Remove("TASK_IS_CRITICAL");
			columns.Remove("TASK_IS_EXTERNAL");
			columns.Remove("TASK_IS_FROM_FINISH_SUBPROJ");
			columns.Remove("TASK_IS_OVERALLOCATED");
			columns.Remove("TASK_IS_RECURRING");
			columns.Remove("TASK_IS_RECURRING_SUMMARY");
			columns.Remove("TASK_IS_SUBPROJ");
			columns.Remove("TASK_IS_READONLY_SUBPROJ");
			columns.Remove("TASK_LOCKDOWN_BY_MANAGER");
			columns.Remove("TASK_LEVELING_DELAY");
			columns.Remove("TASK_LEVELING_DELAY_FMT");
			columns.Remove("TASK_LEVELING_CAN_SPLIT");
			columns.Remove("TASK_LEVELING_ADJUSTS_ASSN");
			columns.Remove("TASK_DUR_IS_EST");
			columns.Remove("TASK_DUR");
			columns.Remove("TASK_DUR_FMT");
			columns.Remove("TASK_DUR_VAR");
			columns.Remove("TASK_EAC");
			columns.Remove("TASK_VAC");
			columns.Remove("TASK_ACT_DUR");
			columns.Remove("TASK_REM_DUR");
			columns.Remove("TASK_CONSTRAINT_TYPE");
			columns.Remove("TASK_CONSTRAINT_DATE");
			columns.Remove("TASK_ACT_START");
			columns.Remove("TASK_ACT_FINISH");
			columns.Remove("TASK_PRIORITY");
			columns.Remove("TASK_PCT_COMP");
			columns.Remove("TASK_PCT_WORK_COMP");
			columns.Remove("TASK_TYPE");
			columns.Remove("TASK_FIXED_COST_ACCRUAL");
			columns.Remove("TASK_DEADLINE");
			columns.Remove("TASK_WORK");
			columns.Remove("TASK_OVT_WORK");
			columns.Remove("TASK_REG_WORK");
			columns.Remove("TASK_ACT_WORK");
			columns.Remove("TASK_ACT_OVT_WORK");
			columns.Remove("TASK_REM_WORK");
			columns.Remove("TASK_REM_OVT_WORK");
			columns.Remove("TASK_COST");
			columns.Remove("TASK_OVT_COST");
			columns.Remove("TASK_FIXED_COST");
			columns.Remove("TASK_ACT_COST");
			columns.Remove("TASK_ACT_OVT_COST");
			columns.Remove("TASK_REM_COST");
			columns.Remove("TASK_REM_OVT_COST");
			columns.Remove("TASK_PHY_PCT_COMP");
			columns.Remove("TASK_EVMETHOD");
			columns.Remove("TASK_OUTLINE_LEVEL");
			columns.Remove("TASK_OUTLINE_NUM");
			columns.Remove("TASK_CAL_UID");
			columns.Remove("TASK_START_DATE");
			columns.Remove("TASK_START_VAR");
			columns.Remove("TASK_FINISH_DATE");
			columns.Remove("TASK_FINISH_VAR");
			columns.Remove("TASK_PRELEVELED_START");
			columns.Remove("TASK_PRELEVELED_FINISH");
			columns.Remove("TASK_EARLY_START");
			columns.Remove("TASK_EARLY_FINISH");
			columns.Remove("TASK_LATE_START");
			columns.Remove("TASK_LATE_FINISH");
			columns.Remove("TB_START");
			columns.Remove("TB_FINISH");
			columns.Remove("TB_COST");
			columns.Remove("TB_WORK");
			columns.Remove("TB_DUR");
			columns.Remove("TB_DUR_FMT");
			columns.Remove("TASK_BCWS");
			columns.Remove("TASK_BCWP");
			columns.Remove("TASK_ACWP");
			columns.Remove("TASK_FREE_SLACK");
			columns.Remove("TASK_TOTAL_SLACK");
			columns.Remove("TASK_HAS_LINKED_FIELDS");
			columns.Remove("TASK_WBS");
			columns.Remove("AddPosition");
			columns.Remove("AddAfterTaskUID");
			columns.Remove("DurationType");
			columns.Remove("WOBJ_DOC_REF_CNT");
			columns.Remove("WOBJ_ISSUE_REF_CNT");
			columns.Remove("WOBJ_RISK_REF_CNT");
			columns.Remove("WOBJ_OTHER_REF_CNT");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
			columns.Remove("PROJ_NAME");
			columns.Remove("PROJ_TYPE");
			columns.Remove("TASK_EXT_TASK_UID");
			columns.Remove("TASK_EXT_PROJ_UID");
			columns.Remove("TASK_BUDGET_COST");
			columns.Remove("TASK_IS_NULL");
			columns.Remove("TASK_BUDGET_WORK");
			columns.Remove("TASK_CONTACT");
			columns.Remove("TASK_COST_VAR");
			columns.Remove("TASK_CPI");
			columns.Remove("TASK_CV");
			columns.Remove("TaskCVP");
			columns.Remove("TASK_START_SLACK");
			columns.Remove("TASK_FINISH_SLACK");
			columns.Remove("TASK_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("TASK_HYPERLINK_ADDRESS");
			columns.Remove("TASK_HYPERLINK_SUB_ADDRESS");
			columns.Remove("TASK_IS_ROLLED_UP");
			columns.Remove("TASK_NOTES");
			columns.Remove("TASK_SPI");
			columns.Remove("TASK_SV");
			columns.Remove("TaskSVP");
			columns.Remove("TASK_TCPI");
			columns.Remove("TASK_WORK_VAR");
			columns.Remove("TASK_COMPLETE_THROUGH");
			columns.Remove("TASK_IS_MANUAL");
			columns.Remove("TASK_IS_ACTIVE");
			columns.Remove("TASK_IS_DISPSUMMARY");
			columns.Remove("TASK_SCHED_START");
			columns.Remove("TASK_SCHED_FINISH");
			columns.Remove("TASK_START_TXT");
			columns.Remove("TASK_FINISH_TXT");
			columns.Remove("TASK_SCHED_DUR");
			columns.Remove("TASK_SCHED_DUR_FMT");
			columns.Remove("TASK_DUR_TXT");
			columns.Remove("StatusManager");
			DataColumnCollection columns2 = base.Assignment.Columns;
			columns2.Remove("ASSN_PARENT_UID");
			columns2.Remove("ASSN_LEVELING_DELAY");
			columns2.Remove("AB_WORK");
			columns2.Remove("AB_START");
			columns2.Remove("AB_FINISH");
			columns2.Remove("AB_COST_PER_USE");
			columns2.Remove("AB_COST");
			columns2.Remove("ASSN_RESUME_DATE");
			columns2.Remove("ASSN_STOP_DATE");
			columns2.Remove("ASSN_ENTSUMPROJID");
			columns2.Remove("ASSN_COST");
			columns2.Remove("ASSN_ACT_OVT_COST");
			columns2.Remove("ASSN_REM_COST");
			columns2.Remove("ASSN_REM_OVT_COST");
			columns2.Remove("ASSN_OVT_COST");
			columns2.Remove("TASK_NAME");
			columns2.Remove("RES_NAME");
			columns2.Remove("ASSN_PCT_WORK_COMPLETE");
			columns2.Remove("ASSN_ACWP");
			columns2.Remove("ASSN_BCWP");
			columns2.Remove("ASSN_BCWS");
			columns2.Remove("ASSN_BOOKING_TYPE");
			columns2.Remove("ASSN_DEMAND_REQ");
			columns2.Remove("ASSN_MATERIAL_RATE_FMT");
			columns2.Remove("ASSN_DELAY_FMT");
			columns2.Remove("ASSN_START_VAR");
			columns2.Remove("ASSN_FINISH_VAR");
			columns2.Remove("ASSN_HAS_LINKED_FIELDS");
			columns2.Remove("WASSN_LOCKDOWN_BY_MANAGER");
			columns2.Remove("ASSN_IS_CONFIRMED");
			columns2.Remove("ASSN_IS_PUBLISHED");
			columns2.Remove("ASSN_IS_OVERALLOCATED");
			columns2.Remove("ASSN_RES_TYPE");
			columns2.Remove("ASSN_RESPONSE_PENDING");
			columns2.Remove("ASSN_UPDATE_NEEDED");
			columns2.Remove("RES_UID_OWNER");
			columns2.Remove("ASSN_BUDGET_COST");
			columns2.Remove("ASSN_BUDGET_WORK");
			columns2.Remove("PROJ_NAME");
			columns2.Remove("PROJ_OPT_CURRENCY_DIGITS");
			columns2.Remove("PROJ_OPT_CURRENCY_POSITION");
			columns2.Remove("PROJ_OPT_CURRENCY_SYMBOL");
			columns2.Remove("ASSN_COST_VAR");
			columns2.Remove("ASSN_CV");
			columns2.Remove("ASSN_HYPERLINK_FRIENDLY_NAME");
			columns2.Remove("ASSN_HYPERLINK_ADDRESS");
			columns2.Remove("AssignmentHyperlinkHref");
			columns2.Remove("ASSN_NOTES");
			columns2.Remove("ASSN_SV");
			columns2.Remove("ASSN_VAC");
			columns2.Remove("ASSN_WORK_VAR");
			columns2.Remove("RES_MATERIAL_LABEL");
			columns2.Remove("RES_BOOKING_TYPE");
			columns2.Remove("RES_TYPE");
			columns2.Remove("RES_GROUP");
			columns2.Remove("ResourceIsGeneric");
			columns2.Remove("MOD_DATE");
			columns2.Remove("CREATED_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal ProjectDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void ArchiveProjectAssignmentBaselines(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_ASSIGNMENT_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectAssignmentBaselines(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_ASSIGNMENT_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectAssignments(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_ASSIGNMENTS_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectAssignments(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_ASSIGNMENTS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectAssignmentCustomFieldValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_ASSN_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectAssignmentCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_ASSN_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectLinks(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_LINKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectLinks(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_LINKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectCustomFieldValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJ_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJ_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectImpactValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJ_IMPACT_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectImpactValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJ_IMPACT_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectResourceCustomFieldValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJ_RES_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectResourceCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJ_RES_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectBackendContainers(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_BACKEND_CONTAINERS_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectBackendContainers(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_BACKEND_CONTAINERS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectCalendars(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_CALENDARS_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectCalendars(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_CALENDARS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectCustomFields(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_CUSTOM_FIELDS_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectCustomFields(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_CUSTOM_FIELDS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectFrontEnd(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_FRONT_END_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectFrontEnd(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_FRONT_END_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectLookupTableMasks(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_LOOKUP_TABLE_MASKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectLookupTableMasks(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_LOOKUP_TABLE_MASKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectLookupTableStructures(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_LOOKUP_TABLE_STRUCTURES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectLookupTableStructures(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_LOOKUP_TABLE_STRUCTURES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectLookupTables(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_LOOKUP_TABLES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectLookupTables(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_LOOKUP_TABLES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectResourceBaselines(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_RESOURCE_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectResourceBaselines(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_RESOURCE_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectResources(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECT_RESOURCES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectResources(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECT_RESOURCES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProject(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_PROJECTS_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProject(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_PROJECTS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectTaskBaselines(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_TASK_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectTaskBaselines(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_TASK_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectTaskCustomFieldValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_TASK_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectTaskCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_TASK_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveProjectTasks(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_TASKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void ArchiveProjectTasks(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ARCHIVE_TASKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public CalendarTableDataSet CalEnterpriseResourcesUsingCalendars(string calUids)
	{
		CalendarTableDataSet calendarTableDataSet = new CalEnterpriseResourcesUsingCalendarsCalendarTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cal_uids", calUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		calendarTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(calendarTableDataSet, new string[1] { "Calendars" }, "MSP_CalEnterpriseResourcesUsingCalendars", sqlParameter);
		return calendarTableDataSet;
	}

	public CalendarTableDataSet CalGetFullBaseCalendarInformation()
	{
		CalendarTableDataSet calendarTableDataSet = new CalGetFullBaseCalendarInformationCalendarTableDataSet();
		calendarTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(calendarTableDataSet, new string[1] { "Calendars" }, "MSP_CalGetBaseCalendarList");
		return calendarTableDataSet;
	}

	protected CalendarTableDataSet GetEnterpriseStandardCalendar()
	{
		CalendarTableDataSet calendarTableDataSet = new GetEnterpriseStandardCalendarCalendarTableDataSet();
		calendarTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(calendarTableDataSet, new string[1] { "Calendars" }, "MSP_CalGetEnterpriseStandardCalendar");
		return calendarTableDataSet;
	}

	public CalendarTableDataSet CalMinimalCalendarsByUIDList(string calUids)
	{
		CalendarTableDataSet calendarTableDataSet = new CalMinimalCalendarsByUIDListCalendarTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cal_uids", calUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		calendarTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(calendarTableDataSet, new string[1] { "Calendars" }, "MSP_CalMinimalCalendarsByUIDList", sqlParameter);
		return calendarTableDataSet;
	}

	public DataSet CalProjectsUsingCalendars(string calUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cal_uids", calUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_CalProjectsUsingCalendars", sqlParameter);
		return dataSet;
	}

	public bool CheckIsResourceMemberOfProjectsNoLock(ISet<string> claims, Guid resUid)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@projectsExists", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CHECK_RESOURCE_MEMBEROF_PROJECT_NOLOCK", sqlParameter, sqlParameter2, sqlParameter3);
		return (bool)sqlParameter3.Value;
	}

	public void ClearPendingPublish(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_CLEAR_PENDING_PUBLISH", sqlParameter);
	}

	public void ClearPendingPublish(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_CLEAR_PENDING_PUBLISH", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet GetLatestRevisionCounter(Guid projUid, out int revSeed, out int revRank)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", SqlDbType.Int, ParameterDirection.Output);
		FillTypedDataSet(dataSet, new string[0], "MSP_COUNTER_GetLatestProjectRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
		revSeed = (int)sqlParameter2.Value;
		revRank = (int)sqlParameter3.Value;
		return dataSet;
	}

	public GetLatestRevisionCounter_BatchResult GetLatestRevisionCounter(ISqlBatchRequest batch, Guid projUid, Action<GetLatestRevisionCounter_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", SqlDbType.Int, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_COUNTER_GetLatestProjectRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetLatestSummaryRevisionCounter(Guid projUid, out int sumSeed, out int revRank)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@sum_seed", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", SqlDbType.Int, ParameterDirection.Output);
		FillTypedDataSet(dataSet, new string[0], "MSP_COUNTER_GetLatestProjectSummaryRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
		sumSeed = (int)sqlParameter2.Value;
		revRank = (int)sqlParameter3.Value;
		return dataSet;
	}

	public GetLatestSummaryRevisionCounter_BatchResult GetLatestSummaryRevisionCounter(ISqlBatchRequest batch, Guid projUid, Action<GetLatestSummaryRevisionCounter_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@sum_seed", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", SqlDbType.Int, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_COUNTER_GetLatestProjectSummaryRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public void SetCurrentProjectRevisionCounter(Guid projUid, int revSeed, int revRank)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", revSeed, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", revRank, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_COUNTER_SetCurrentProjectRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public LocalCustomFieldDataSet ReadProjectLocalCustomFields(ISet<Guid> projectUids)
	{
		LocalCustomFieldDataSet localCustomFieldDataSet = new LocalCustomFieldDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projectUids", DAL.SubDal.IEnumerableToSqlDataRecords(projectUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		localCustomFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(localCustomFieldDataSet, new string[1] { "CustomFields" }, "MSP_CustomField_Read_Project_Local_Custom_Fields", sqlParameter);
		return localCustomFieldDataSet;
	}

	public DataSet GetBookingTypeForSRA(Guid projUid, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_DATAEDIT_GET_BOOKINGTYPE_FOR_SRA", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public StatusingPageLoadDataSet ReadProjectDataForSRAs(Guid projUid, ISet<Guid> resUids)
	{
		StatusingPageLoadDataSet statusingPageLoadDataSet = new ReadProjectDataForSRAsStatusingPageLoadDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@RES_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		statusingPageLoadDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusingPageLoadDataSet, new string[9] { "EnterpriseGlobalCalendar", "EnterpriseGlobalProject", "Assignments", "Tasks", "Projects", "Resources", "EnterpriseResources", "Calendars", "LocalBaseCalendars" }, "MSP_DATAEDIT_GET_DATA_FOR_SRA", sqlParameter, sqlParameter2);
		return statusingPageLoadDataSet;
	}

	public DataSet GetEnterpriseBaseCalendarData(ISet<Guid> guidList, bool isBaseCal)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IS_BASE_CAL", isBaseCal, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_DATAEDIT_GET_ENTERPRISE_BASE_CALENDAR_DATA_2", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GetGlobalUID()
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_DATAEDIT_GET_GLOBAL");
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return cachedData;
		}
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_DATAEDIT_GET_GLOBAL");
		return _sqlDataCache.CacheData(cacheKey, dataSet);
	}

	public DataSet GetGlobalUIDWithNoLock()
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_DATAEDIT_GET_GLOBAL_NOLOCK");
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return cachedData;
		}
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_DATAEDIT_GET_GLOBAL_NOLOCK");
		return _sqlDataCache.CacheData(cacheKey, dataSet);
	}

	public DataSet GetProjectDataForTextConverter(ISet<Guid> projUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@PROJ_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(projUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_DATAEDIT_GET_PROJECT_DATA_FOR_TEXT_CONVERTER", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetProjectDataForTextConverter(ISqlBatchRequest batch, ISet<Guid> projUidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@PROJ_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(projUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DATAEDIT_GET_PROJECT_DATA_FOR_TEXT_CONVERTER", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetProjectsForResource(ISet<string> claims, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_DATAEDIT_GET_PROJECTS_FOR_RESOURCE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public void DeleteAllBackendContainers(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ALL_BACKEND_CNTRS", sqlParameter);
	}

	public void DeleteAllBackendContainers(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ALL_BACKEND_CNTRS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectAssignmentBaselines(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_ASSIGNMENT_BASELINES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectAssignmentBaselines(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_ASSIGNMENT_BASELINES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectAssignments(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_ASSIGNMENTS", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectAssignments(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_ASSIGNMENTS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectAssignmentCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_ASSN_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectAssignmentCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_ASSN_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectLinks(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_LINKS", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectLinks(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_LINKS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJ_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJ_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectImpactValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJ_IMPACT_VALUES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectImpactValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJ_IMPACT_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectResourceCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJ_RES_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectResourceCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJ_RES_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectBackendContainers(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_BACKEND_CONTAINERS", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectBackendContainers(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_BACKEND_CONTAINERS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectCalendars(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_CALENDARS", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectCalendars(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_CALENDARS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectCustomFields(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_CUSTOM_FIELDS", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectCustomFields(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_CUSTOM_FIELDS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectFrontEnd(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_FRONT_END", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectFrontEnd(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_FRONT_END", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectLookupTableMasks(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_LOOKUP_TABLE_MASKS", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectLookupTableMasks(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_LOOKUP_TABLE_MASKS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectLookupTableStructures(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_LOOKUP_TABLE_STRUCTURES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectLookupTableStructures(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_LOOKUP_TABLE_STRUCTURES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectLookupTables(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_LOOKUP_TABLES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectLookupTables(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_LOOKUP_TABLES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectResourceBaselines(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_RESOURCE_BASELINES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectResourceBaselines(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_RESOURCE_BASELINES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectResources(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECT_RESOURCES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectResources(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECT_RESOURCES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjects(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_PROJECTS", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjects(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_PROJECTS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectTaskBaselines(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_TASK_BASELINES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectTaskBaselines(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_TASK_BASELINES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectTaskCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_TASK_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectTaskCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_TASK_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void ArchiveRetentionDeleteProjectTasks(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ARCHIVE_TASKS", sqlParameter);
	}

	public void ArchiveRetentionDeleteProjectTasks(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ARCHIVE_TASKS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentBaselines(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENT_BASELINES", sqlParameter);
	}

	public void DeleteProjectAssignmentBaselines(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENT_BASELINES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentBaselinesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENT_BASELINES_SHADOW", sqlParameter);
	}

	public void DeleteProjectAssignmentBaselinesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENT_BASELINES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentTransactions(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENT_TRANSACTIONS", sqlParameter);
	}

	public void DeleteProjectAssignmentTransactions(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENT_TRANSACTIONS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentTransactionComments(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENT_TRANSACTIONS_COMMENTS", sqlParameter);
	}

	public void DeleteProjectAssignmentTransactionComments(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENT_TRANSACTIONS_COMMENTS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignments(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENTS", sqlParameter);
	}

	public void DeleteProjectAssignments(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENTS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentsSaved(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENTS_SAVED", sqlParameter);
	}

	public void DeleteProjectAssignmentsSaved(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENTS_SAVED", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentsSavedShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENTS_SAVED_SHADOW", sqlParameter);
	}

	public void DeleteProjectAssignmentsSavedShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENTS_SAVED_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentsShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENTS_SHADOW", sqlParameter);
	}

	public void DeleteProjectAssignmentsShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENTS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentsSubmitted(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSIGNMENTS_SUBMITTED", sqlParameter);
	}

	public void DeleteProjectAssignmentsSubmitted(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSIGNMENTS_SUBMITTED", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSN_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void DeleteProjectAssignmentCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSN_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentCustomFieldValuesSaved(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSN_CUSTOM_FIELD_VALUES_SAVED", sqlParameter);
	}

	public void DeleteProjectAssignmentCustomFieldValuesSaved(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSN_CUSTOM_FIELD_VALUES_SAVED", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentCustomFieldValuesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSN_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
	}

	public void DeleteProjectAssignmentCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSN_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAssignmentCustomFieldValuesSubmitted(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ASSN_CUSTOM_FIELD_VALUES_SUBMITTED", sqlParameter);
	}

	public void DeleteProjectAssignmentCustomFieldValuesSubmitted(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ASSN_CUSTOM_FIELD_VALUES_SUBMITTED", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectEngagementSegments(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_EngagementSegmentsForProjectPublishedDelete", sqlParameter);
	}

	public void DeleteProjectEngagementSegments(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_EngagementSegmentsForProjectPublishedDelete", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteEntityLinksForProjectDelete(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ENTITY_LINKS_FOR_PROJECT_DELETE", sqlParameter);
	}

	public void DeleteEntityLinksForProjectDelete(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ENTITY_LINKS_FOR_PROJECT_DELETE", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteEntityLinksForProjectPublish(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_ENTITY_LINKS_FOR_PROJECT_PUBLISH", sqlParameter, sqlParameter2);
	}

	public void DeleteEntityLinksForProjectPublish(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_ENTITY_LINKS_FOR_PROJECT_PUBLISH", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectLinks(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_LINKS", sqlParameter);
	}

	public void DeleteProjectLinks(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_LINKS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectLinksShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_LINKS_SHADOW", sqlParameter);
	}

	public void DeleteProjectLinksShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_LINKS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJ_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void DeleteProjectCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJ_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectCustomFieldValuesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJ_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
	}

	public void DeleteProjectCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJ_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	[DAL.BuildVersionClassReference(typeof(DeleteHierarchyAndFixProjectTypeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void DeleteProjectHierarchies_Obsolete(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJ_HIERARCHIES", sqlParameter);
	}

	[DAL.BuildVersionClassReference(typeof(DeleteHierarchyAndFixProjectTypeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void DeleteProjectHierarchies_Obsolete(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJ_HIERARCHIES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectHierarchiesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJ_HIERARCHIES_SHADOW", sqlParameter);
	}

	public void DeleteProjectHierarchiesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJ_HIERARCHIES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectHierarchies(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJ_HIERARCHIES2", sqlParameter);
	}

	public void DeleteProjectHierarchies(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJ_HIERARCHIES2", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourceCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJ_RES_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void DeleteProjectResourceCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJ_RES_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourceCustomFieldValuesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJ_RES_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
	}

	public void DeleteProjectResourceCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJ_RES_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectAnalysesResults(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_ANALYSES_RESULTS", sqlParameter);
	}

	public void DeleteProjectAnalysesResults(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_ANALYSES_RESULTS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectCalendars(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_CALENDARS", sqlParameter);
	}

	public void DeleteProjectCalendars(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_CALENDARS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectCalendarsShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_CALENDARS_SHADOW", sqlParameter);
	}

	public void DeleteProjectCalendarsShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_CALENDARS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectCustomFields(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_CUSTOM_FIELDS", sqlParameter);
	}

	public void DeleteProjectCustomFields(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_CUSTOM_FIELDS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectCustomFieldsShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_CUSTOM_FIELDS_SHADOW", sqlParameter);
	}

	public void DeleteProjectCustomFieldsShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_CUSTOM_FIELDS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectFrontEnd(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_FRONT_END", sqlParameter);
	}

	public void DeleteProjectFrontEnd(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_FRONT_END", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectFrontEndShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_FRONT_END_SHADOW", sqlParameter);
	}

	public void DeleteProjectFrontEndShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_FRONT_END_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectImpactValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_IMPACT_VALUES", sqlParameter);
	}

	public void DeleteProjectImpactValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_IMPACT_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectLookupTableMasks(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_LOOKUP_TABLE_MASKS", sqlParameter);
	}

	public void DeleteProjectLookupTableMasks(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_LOOKUP_TABLE_MASKS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectLookupTableMasksShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_LOOKUP_TABLE_MASKS_SHADOW", sqlParameter);
	}

	public void DeleteProjectLookupTableMasksShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_LOOKUP_TABLE_MASKS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectLookupTableStructures(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_LOOKUP_TABLE_STRUCTURES", sqlParameter);
	}

	public void DeleteProjectLookupTableStructures(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_LOOKUP_TABLE_STRUCTURES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectLookupTableStructuresShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_LOOKUP_TABLE_STRUCTURES_SHADOW", sqlParameter);
	}

	public void DeleteProjectLookupTableStructuresShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_LOOKUP_TABLE_STRUCTURES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectLookupTables(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_LOOKUP_TABLES", sqlParameter);
	}

	public void DeleteProjectLookupTables(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_LOOKUP_TABLES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectLookupTablesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_LOOKUP_TABLES_SHADOW", sqlParameter);
	}

	public void DeleteProjectLookupTablesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_LOOKUP_TABLES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourceBaselines(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_RESOURCE_BASELINES", sqlParameter);
	}

	public void DeleteProjectResourceBaselines(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_RESOURCE_BASELINES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourceBaselinesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_RESOURCE_BASELINES_SHADOW", sqlParameter);
	}

	public void DeleteProjectResourceBaselinesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_RESOURCE_BASELINES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResources(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_RESOURCES", sqlParameter);
	}

	public void DeleteProjectResources(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_RESOURCES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourcesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECT_RESOURCES_SHADOW", sqlParameter);
	}

	public void DeleteProjectResourcesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECT_RESOURCES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjects(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECTS", sqlParameter);
	}

	public void DeleteProjects(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECTS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PROJECTS_SHADOW", sqlParameter);
	}

	public void DeleteProjectShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PROJECTS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeletePublishedProjectCustomFieldValuesShadow(Guid projUid, int lastPubRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRevCounter", lastPubRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PUB_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void DeletePublishedProjectCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRevCounter, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRevCounter", lastPubRevCounter, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PUB_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeletePublishedProjectResourcePlanCustomFieldValuesShadow(Guid projUid, int lastPubResPlanRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubResPlanRevCounter", lastPubResPlanRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_PUB_RESOURCE_PLAN_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void DeletePublishedProjectResourcePlanCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubResPlanRevCounter, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubResPlanRevCounter", lastPubResPlanRevCounter, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_PUB_RESOURCE_PLAN_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourcePlanAssignments(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_RESOURCE_PLAN_ASSIGNMENTS", sqlParameter);
	}

	public void DeleteProjectResourcePlanAssignments(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_RESOURCE_PLAN_ASSIGNMENTS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourcePlanAssignmentsShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_RESOURCE_PLAN_ASSIGNMENTS_SHADOW", sqlParameter);
	}

	public void DeleteProjectResourcePlanAssignmentsShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_RESOURCE_PLAN_ASSIGNMENTS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourcePlanAssignmentCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void DeleteProjectResourcePlanAssignmentCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourcePlanCustomFieldValuesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
	}

	public void DeleteProjectResourcePlanCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourcePlan(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_RESOURCE_PLANS", sqlParameter);
	}

	public void DeleteProjectResourcePlan(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_RESOURCE_PLANS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectResourcePlanShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_RESOURCE_PLANS_SHADOW", sqlParameter);
	}

	public void DeleteProjectResourcePlanShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_RESOURCE_PLANS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectTaskBaselines(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASK_BASELINES", sqlParameter);
	}

	public void DeleteProjectTaskBaselines(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASK_BASELINES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectTaskBaselinesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASK_BASELINES_SHADOW", sqlParameter);
	}

	public void DeleteProjectTaskBaselinesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASK_BASELINES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectTaskCustomFieldValues(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASK_CUSTOM_FIELD_VALUES", sqlParameter);
	}

	public void DeleteProjectTaskCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASK_CUSTOM_FIELD_VALUES", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectTaskCustomFieldValuesShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASK_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
	}

	public void DeleteProjectTaskCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASK_CUSTOM_FIELD_VALUES_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteTaskPlanLinksForProjectDelete(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASK_PLAN_LINKS_FOR_PROJECT_DELETE", sqlParameter);
	}

	public void DeleteTaskPlanLinksForProjectDelete(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASK_PLAN_LINKS_FOR_PROJECT_DELETE", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteTaskPlanLinksForProjectPublish(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASK_PLAN_LINKS_FOR_PROJECT_PUBLISH", sqlParameter, sqlParameter2);
	}

	public void DeleteTaskPlanLinksForProjectPublish(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASK_PLAN_LINKS_FOR_PROJECT_PUBLISH", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectTasks(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASKS", sqlParameter);
	}

	public void DeleteProjectTasks(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASKS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectTasksSaved(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASKS_SAVED", sqlParameter);
	}

	public void DeleteProjectTasksSaved(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASKS_SAVED", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectTasksShadow(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASKS_SHADOW", sqlParameter);
	}

	public void DeleteProjectTasksShadow(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASKS_SHADOW", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void DeleteProjectTasksSubmitted(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DELETE_TASKS_SUBMITTED", sqlParameter);
	}

	public void DeleteProjectTasksSubmitted(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_DELETE_TASKS_SUBMITTED", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet ExportUserDraftProject(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserDraftProject", sqlParameter);
		dataSet.Tables[0].TableName = "Project";
		return dataSet;
	}

	public DataSet ExportUserProjectList(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserProjectList", sqlParameter);
		return dataSet;
	}

	public DataSet ExportUserPublishedProject(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserPublishedProject", sqlParameter);
		dataSet.Tables[0].TableName = "Project";
		return dataSet;
	}

	public DataSet ExportUserResourcePlanList(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserResourcePlanList", sqlParameter);
		return dataSet;
	}

	public DataSet ExportUserResourcePlansDetails(ISet<Guid> projects)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projects", DAL.SubDal.IEnumerableToSqlDataRecords(projects, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserResourcePlansDetails", sqlParameter);
		dataSet.Tables[0].TableName = "ResourcePlans";
		dataSet.Tables[1].TableName = "ResourcePlanAssignments";
		dataSet.Tables[2].TableName = "ResourcePlanAssignmentCustomFields";
		return dataSet;
	}

	public void FlagProjectForRetentionDelete(Guid projUid, int retentionPolicy)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@retentionPolicy", retentionPolicy, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_FLAG_ARCHIVE_RETENTION_DELETES", sqlParameter, sqlParameter2);
	}

	public void FlagProjectForRetentionDelete(ISqlBatchRequest batch, Guid projUid, int retentionPolicy, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@retentionPolicy", retentionPolicy, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_FLAG_ARCHIVE_RETENTION_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet GetHierarchyOutline(Guid projUid, int maxlevel)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@maxlevel", maxlevel, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_PROJECT_HIERARCHY_OUTLINE", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "projects";
		return dataSet;
	}

	public ProjectDataSet GetProjectInfo(Guid projUid)
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_GET_PROJECT_INFO", projUid);
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return (ProjectDataSet)cachedData;
		}
		ProjectDataSet projectDataSet = new GetProjectInfoProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_GET_PROJECT_INFO", sqlParameter);
		return (ProjectDataSet)_sqlDataCache.CacheData(cacheKey, projectDataSet);
	}

	public BatchResultForQuery<ProjectDataSet> GetProjectInfo(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_GET_PROJECT_INFO", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public DataSet GetPublishedProjectCustomFieldValuesShadowProjectIds()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_PUB_CUSTOM_FIELD_VALUES_SHADOW_PROJECTIDS");
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetPublishedProjectCustomFieldValuesShadowProjectIds(ISqlBatchRequest batch, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		using SqlCommand command = CreateStoredProcedureCommand("MSP_GET_PUB_CUSTOM_FIELD_VALUES_SHADOW_PROJECTIDS");
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetTasksUniqueId(Guid projUid, ISet<Guid> listItemUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@listItemUids", DAL.SubDal.IEnumerableToSqlDataRecords(listItemUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_TASKS_UNIQUE_IDS_FOR_PROJECT", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public ReportingProjectCommitDataSet GetCommittedDataBySolution(Guid solutionUid)
	{
		ReportingProjectCommitDataSet reportingProjectCommitDataSet = new ReportingProjectCommitDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SolutionUID", solutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingProjectCommitDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectCommitDataSet, new string[1] { "CommittedDecisionsData" }, "MSP_GetProjectCommittedDataForReportingBySolution", sqlParameter);
		return reportingProjectCommitDataSet;
	}

	public IProjectServerDataReader GetProjectCustomFieldValues(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_GetProjectCustomFieldValues", sqlParameter);
	}

	public ReportingProjectDataSet GetProjectDataForReporting(Guid projectUid)
	{
		ReportingProjectDataSet reportingProjectDataSet = new GetProjectDataForReportingReportingProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingProjectDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectDataSet, new string[1] { "ProjectData" }, "MSP_GetProjectDataForReporting", sqlParameter);
		return reportingProjectDataSet;
	}

	public ReportingProjectDataSet GetProjectDataForReportingWithNewUtilColumns(Guid projectUid)
	{
		ReportingProjectDataSet reportingProjectDataSet = new GetProjectDataForReportingWithNewUtilColumnsReportingProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingProjectDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectDataSet, new string[1] { "ProjectData" }, "MSP_GetProjectDataForReportingWithNewUtilColumns", sqlParameter);
		return reportingProjectDataSet;
	}

	public ProjectHierarchyDataSet GetProjectHierarchy(Guid projectUid, bool children)
	{
		ProjectHierarchyDataSet projectHierarchyDataSet = new ProjectHierarchyDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@Children", children, SqlDbType.Bit, ParameterDirection.Input);
		projectHierarchyDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectHierarchyDataSet, new string[1] { "ProjectHierarchy" }, "MSP_GetProjectHierarchy", sqlParameter, sqlParameter2);
		return projectHierarchyDataSet;
	}

	public ReportingProjectsListDataSet GetProjectList()
	{
		ReportingProjectsListDataSet reportingProjectsListDataSet = new ReportingProjectsListDataSet();
		reportingProjectsListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectsListDataSet, new string[1] { "ListOfProjects" }, "MSP_GetProjectList");
		return reportingProjectsListDataSet;
	}

	public ReportingAssignmentDataSet GetRegularAssignmentData(Guid projectUid)
	{
		ReportingAssignmentDataSet reportingAssignmentDataSet = new ReportingAssignmentDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingAssignmentDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingAssignmentDataSet, new string[1] { "AssignmentData" }, "MSP_GetRegularAssignmentData", sqlParameter);
		return reportingAssignmentDataSet;
	}

	public bool IsProjectEPTInfoOutOfSync(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@NeedsSync", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_IsProjectEPTInfoOutOfSync", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public bool IsProjectTimephasedDataDirty(Guid projectUid, int firstDayOfWeek, short firstWeekOfYear)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@firstWeekOfYear", firstWeekOfYear, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@isTPDataDirty", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_IsProjectTimephasedDataDirty", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return (bool)sqlParameter4.Value;
	}

	public DataSet NavigateProjectLinks(ISet<Guid> guidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_NAVIGATE_PROJECT_LINKS_2", sqlParameter);
		return dataSet;
	}

	public DataSet NavigateProjectResources(ISet<Guid> guidList, ISet<Guid> resGuidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@RES_GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(resGuidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_NAVIGATE_PROJECT_RESOURCES_2", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public NotificationPublishAssignmentsDataset GetAddedAssignments(Guid projectUid)
	{
		NotificationPublishAssignmentsDataset notificationPublishAssignmentsDataset = new NotificationPublishAssignmentsDataset();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		notificationPublishAssignmentsDataset.EnforceConstraints = false;
		FillTypedDataSet(notificationPublishAssignmentsDataset, new string[1] { "NotificationPublishAssignments" }, "MSP_Notification_GetAddedAssignments", sqlParameter);
		return notificationPublishAssignmentsDataset;
	}

	public NotificationPublishAssignmentsDataset GetDeletedAssignments(Guid projectUid)
	{
		NotificationPublishAssignmentsDataset notificationPublishAssignmentsDataset = new NotificationPublishAssignmentsDataset();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		notificationPublishAssignmentsDataset.EnforceConstraints = false;
		FillTypedDataSet(notificationPublishAssignmentsDataset, new string[1] { "NotificationPublishAssignments" }, "MSP_Notification_GetDeletedAssignments", sqlParameter);
		return notificationPublishAssignmentsDataset;
	}

	public NotificationPublishAssignmentsDataset GetUpdatedAssignments(Guid projectUid)
	{
		NotificationPublishAssignmentsDataset notificationPublishAssignmentsDataset = new NotificationPublishAssignmentsDataset();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		notificationPublishAssignmentsDataset.EnforceConstraints = false;
		FillTypedDataSet(notificationPublishAssignmentsDataset, new string[1] { "NotificationPublishAssignments" }, "MSP_Notification_GetUpdatedAssignments", sqlParameter);
		return notificationPublishAssignmentsDataset;
	}

	[DAL.BuildVersionClassReference(typeof(RemoveGlobalConstraintsFromTempTablesDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public LocalLookupTableDataSet ReadProjectLookupTables_Obsolete(ISet<Guid> projectUids)
	{
		LocalLookupTableDataSet localLookupTableDataSet = new LocalLookupTableDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projectUids", DAL.SubDal.IEnumerableToSqlDataRecords(projectUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		localLookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(localLookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadProjectLookupTables", sqlParameter);
		return localLookupTableDataSet;
	}

	public LookupTableDataSet ReadProjectLookupTablesSimpleByUids(string ltUids, string projUids, string query)
	{
		LookupTableDataSet lookupTableDataSet = new ReadProjectLookupTablesSimpleByUidsLookupTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LT_UIDS", ltUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UIDS", projUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@QUERY", query, SqlDbType.VarChar, 255, ParameterDirection.Input);
		lookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadProjectLookupTables_Simple_ByUids", sqlParameter, sqlParameter2, sqlParameter3);
		return lookupTableDataSet;
	}

	public BatchResultForQuery<LookupTableDataSet> ReadProjectLookupTablesSimpleByUids(ISqlBatchRequest batch, string ltUids, string projUids, string query, Action<BatchResultForQuery<LookupTableDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LT_UIDS", ltUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UIDS", projUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@QUERY", query, SqlDbType.VarChar, 255, ParameterDirection.Input);
		string[] tableNames = new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Outline_ReadProjectLookupTables_Simple_ByUids", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<LookupTableDataSet>, LookupTableDataSet>(command, tableNames, callback);
	}

	public LocalLookupTableDataSet ReadProjectLookupTables2(ISet<Guid> projectUids)
	{
		LocalLookupTableDataSet localLookupTableDataSet = new LocalLookupTableDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projectUids", DAL.SubDal.IEnumerableToSqlDataRecords(projectUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		localLookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(localLookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadProjectLookupTables2", sqlParameter);
		return localLookupTableDataSet;
	}

	public DataSet AcquireReadLock(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_ACQUIRE_READ_LOCK", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> AcquireReadLock(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_ACQUIRE_READ_LOCK", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet AcquireWriteLock(Guid projUid, Guid projCheckoutby, Guid projSessionUid, bool acquireWritePendingLock, bool ignoreCheckOut)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CHECKOUTBY", projCheckoutby, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_UID", projSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ACQUIRE_WRITE_PENDING_LOCK", acquireWritePendingLock, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@IGNORE_CHECK_OUT", ignoreCheckOut, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_ACQUIRE_WRITE_LOCK", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return dataSet;
	}

	public PcsWorkersDataSet AddPcsWorker(Guid projUid, Guid resUid, Guid serverUid, int maxUsersessions)
	{
		PcsWorkersDataSet pcsWorkersDataSet = new PcsWorkersDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@SERVER_UID", serverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MAX_USERSESSIONS", maxUsersessions, SqlDbType.Int, ParameterDirection.Input);
		pcsWorkersDataSet.EnforceConstraints = false;
		FillTypedDataSet(pcsWorkersDataSet, new string[1] { "PcsWorkers" }, "MSP_PROJECT_ADD_PCS_WORKER", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return pcsWorkersDataSet;
	}

	public BatchResultForQuery<PcsWorkersDataSet> AddPcsWorker(ISqlBatchRequest batch, Guid projUid, Guid resUid, Guid serverUid, int maxUsersessions, Action<BatchResultForQuery<PcsWorkersDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@SERVER_UID", serverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MAX_USERSESSIONS", maxUsersessions, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "PcsWorkers" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_ADD_PCS_WORKER", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<PcsWorkersDataSet>, PcsWorkersDataSet>(command, tableNames, callback);
	}

	public bool CheckProjectsExist(ISet<Guid> projUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJS_EXIST", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_CHECK_PROJECTS_EXIST", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public CheckProjectsExist_BatchResult CheckProjectsExist(ISqlBatchRequest batch, ISet<Guid> projUids, Action<CheckProjectsExist_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJS_EXIST", SqlDbType.Bit, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_CHECK_PROJECTS_EXIST", sqlParameter, sqlParameter2);
		return batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet CheckinProject(Guid projUid, Guid projSessionUid, Guid resUid, bool force)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_UID", projSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@FORCE", force, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_CHECKIN_PROJECT", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return dataSet;
	}

	public DataSet CheckoutProject(Guid projUid, Guid projSessionUid, string projSessionDescription, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_UID", projSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_DESCRIPTION", projSessionDescription, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_CHECKOUT_PROJECT_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return dataSet;
	}

	public void DeletePDPQueueJobUids(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_DELETE_PDP_QUEUE_JOB_UIDS", sqlParameter);
	}

	public DataSet FilterForExistingProjects(ISet<Guid> projUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_FILTER_FOR_EXISTING_PROJECTS", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> FilterForExistingProjects(ISqlBatchRequest batch, ISet<Guid> projUids, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_FILTER_FOR_EXISTING_PROJECTS", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public string GenerateProjectIdentifier(Guid eptUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@eptUid", eptUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@projectIdentifier", SqlDbType.NVarChar, 30, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_GENERATE_PROJECT_IDENTIFIER", sqlParameter, sqlParameter2);
		return sqlParameter2.Value as string;
	}

	public DataSet GetAllSummaryTasks(ISet<Guid> projectUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@project_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projectUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GET_ALL_SUMMARY_TASKS_2", sqlParameter);
		return dataSet;
	}

	[DAL.BuildVersionClassReference(typeof(GetTaskListSyncFlagForProjectDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ProjectDataSet GetBasicProjectInfo_Obsolete(Guid projUid, string projName, short? projType)
	{
		ProjectDataSet projectDataSet = new GetBasicProjectInfo_ObsoleteProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_GET_BASIC_PROJECT_INFO", sqlParameter, sqlParameter2, sqlParameter3);
		return projectDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(GetTaskListSyncFlagForProjectDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<ProjectDataSet> GetBasicProjectInfo_Obsolete(ISqlBatchRequest batch, Guid projUid, string projName, short? projType, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_GET_BASIC_PROJECT_INFO", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	[DAL.BuildVersionClassReference(typeof(ReadFromProjectWithNoLockDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ProjectDataSet GetBasicProjectInfoForProjectTypeWithNoLock_Obsolete(short? projType)
	{
		ProjectDataSet projectDataSet = new GetBasicProjectInfoForProjectTypeWithNoLock_ObsoleteProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_GET_BASIC_PROJECT_INFO_FOR_PROJECTTYPE_#NOLOCK", sqlParameter);
		return projectDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ReadFromProjectWithNoLockDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<ProjectDataSet> GetBasicProjectInfoForProjectTypeWithNoLock_Obsolete(ISqlBatchRequest batch, short? projType, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_GET_BASIC_PROJECT_INFO_FOR_PROJECTTYPE_#NOLOCK", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public ProjectDataSet GetBasicProjectInfoForProjectTypeWithNoLock(short? projType)
	{
		ProjectDataSet projectDataSet = new GetBasicProjectInfoForProjectTypeWithNoLockProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_GET_BASIC_PROJECT_INFO_FOR_PROJECTTYPE2_NOLOCK", sqlParameter);
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> GetBasicProjectInfoForProjectTypeWithNoLock(ISqlBatchRequest batch, short? projType, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_GET_BASIC_PROJECT_INFO_FOR_PROJECTTYPE2_NOLOCK", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public ProjectDataSet GetBasicProjectInfo(Guid projUid, string projName, short? projType)
	{
		ProjectDataSet projectDataSet = new GetBasicProjectInfoProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_GET_BASIC_PROJECT_INFO2", sqlParameter, sqlParameter2, sqlParameter3);
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> GetBasicProjectInfo(ISqlBatchRequest batch, Guid projUid, string projName, short? projType, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_GET_BASIC_PROJECT_INFO2", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public ProjectDataSet GetBasicProjectInfoWithNoLockDraft(Guid projUid, string projName, short? projType)
	{
		ProjectDataSet projectDataSet = new GetBasicProjectInfoWithNoLockDraftProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_GET_BASIC_PROJECT_INFO2_NOLOCK_DRAFT", sqlParameter, sqlParameter2, sqlParameter3);
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> GetBasicProjectInfoWithNoLockDraft(ISqlBatchRequest batch, Guid projUid, string projName, short? projType, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_GET_BASIC_PROJECT_INFO2_NOLOCK_DRAFT", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public ProjectDataSet GetBasicProjectInfoWithNoLockPub(Guid projUid, string projName, short? projType)
	{
		ProjectDataSet projectDataSet = new GetBasicProjectInfoWithNoLockPubProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_GET_BASIC_PROJECT_INFO2_NOLOCK_PUB", sqlParameter, sqlParameter2, sqlParameter3);
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> GetBasicProjectInfoWithNoLockPub(ISqlBatchRequest batch, Guid projUid, string projName, short? projType, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType.HasValue ? ((object)projType.Value) : DBNull.Value, SqlDbType.SmallInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_GET_BASIC_PROJECT_INFO2_NOLOCK_PUB", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public DataSet GetEnterpriseProjetCalendarOptions()
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_PROJECT_GET_ENTERPRISE_PROJECT_CALENDAR_OPTIONS");
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return cachedData;
		}
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GET_ENTERPRISE_PROJECT_CALENDAR_OPTIONS");
		return _sqlDataCache.CacheData(cacheKey, dataSet);
	}

	public Guid GetEptFromProject(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@eptUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_GET_ENTERPRISE_PROJECT_TYPE", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	public ProjectDataSet GetProjectSet()
	{
		ProjectDataSet projectDataSet = new GetProjectSetProjectDataSet();
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_GET_PROJECT_SET");
		return projectDataSet;
	}

	public PcsWorkersDataSet GetPcsWorkerForProject(Guid projUid)
	{
		PcsWorkersDataSet pcsWorkersDataSet = new PcsWorkersDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		pcsWorkersDataSet.EnforceConstraints = false;
		FillTypedDataSet(pcsWorkersDataSet, new string[1] { "PcsWorkers" }, "MSP_PROJECT_GET_WORKER_ENTRY_FOR_PROJECT", sqlParameter);
		return pcsWorkersDataSet;
	}

	public DataSet GetWorkingProjects(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GET_WORKING_PROJECTS", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["PROJ_UID"] };
		dataSet.Tables[0].TableName = "MSP_PROJECTS";
		return dataSet;
	}

	public byte GetAutoCreateSubweb(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@autocreate", SqlDbType.TinyInt, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_GETAUTOCREATESUBWEB", sqlParameter, sqlParameter2);
		return (byte)sqlParameter2.Value;
	}

	public DataSet GetDefaultStartAndFinishTime(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GetDefaultStartAndFinishTime", sqlParameter);
		return dataSet;
	}

	public DataSet GetDefaultTimelineViewData(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GetDefaultTimelineViewData", sqlParameter);
		return dataSet;
	}

	public DataSet GetDefaultTimelineViewDataWithNoLock(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GetDefaultTimelineViewData_NoLock", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectsEarliestAndLatestDates(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GetEarliestAndLatestDates", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectSiteUserSync(ISet<Guid> projUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GETPROJECTSITEUSERSYNC", sqlParameter);
		return dataSet;
	}

	public bool GetTaskListSyncFlag(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@syncFlag", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_GETTASKLISTSYNCFLAG", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public DataSet GetTimelineViewData(Guid projUid, string viewname)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@VIEWNAME", viewname, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GetTimelineViewData", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GuidsToNames(ISet<Guid> projUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_GuidsToNames", sqlParameter);
		return dataSet;
	}

	public bool ProjectHasWriteLock(Guid projUid, bool ignoreWritePendingLock)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IGNORE_WRITE_PENDING_LOCK", ignoreWritePendingLock, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@HAS_WRITE_LOCK", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_HAS_WRITE_LOCK", sqlParameter, sqlParameter2, sqlParameter3);
		return (bool)sqlParameter3.Value;
	}

	public ProjectHasWriteLock_BatchResult ProjectHasWriteLock(ISqlBatchRequest batch, Guid projUid, bool ignoreWritePendingLock, Action<ProjectHasWriteLock_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IGNORE_WRITE_PENDING_LOCK", ignoreWritePendingLock, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@HAS_WRITE_LOCK", SqlDbType.Bit, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_HAS_WRITE_LOCK", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteNonQuery(command, callback);
	}

	public ProjectImpactDataSet ReadStrategicImpactValues(ISet<Guid> projectUidList, ISet<Guid> driverUidList)
	{
		ProjectImpactDataSet projectImpactDataSet = new ProjectImpactDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projectUidList", DAL.SubDal.IEnumerableToSqlDataRecords(projectUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@driverUidList", DAL.SubDal.IEnumerableToSqlDataRecords(driverUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		projectImpactDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectImpactDataSet, new string[1] { "ProjectImpactValues" }, "MSP_PROJECT_READ_IMPACT_VALUES_FOR_PROJECTS_AND_DRIVERS_2", sqlParameter, sqlParameter2);
		return projectImpactDataSet;
	}

	public PcsWorkersDataSet ReadPcsWorkers(Guid serverUid)
	{
		PcsWorkersDataSet pcsWorkersDataSet = new PcsWorkersDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SERVER_UID", serverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		pcsWorkersDataSet.EnforceConstraints = false;
		FillTypedDataSet(pcsWorkersDataSet, new string[1] { "PcsWorkers" }, "MSP_PROJECT_READ_PCS_WORKERS", sqlParameter);
		return pcsWorkersDataSet;
	}

	public PDPQueueJobDataSet ReadPDPQueueJobUid(Guid projUid, Guid? pdpUid, Guid? wpUid)
	{
		PDPQueueJobDataSet pDPQueueJobDataSet = new PDPQueueJobDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@pdp_uid", pdpUid.HasValue ? ((object)pdpUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@wp_uid", wpUid.HasValue ? ((object)wpUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		pDPQueueJobDataSet.EnforceConstraints = false;
		FillTypedDataSet(pDPQueueJobDataSet, new string[1] { "QueueJobInfo" }, "MSP_PROJECT_READ_PDP_QUEUE_JOB_UID", sqlParameter, sqlParameter2, sqlParameter3);
		return pDPQueueJobDataSet;
	}

	public BatchResultForQuery<PDPQueueJobDataSet> ReadPDPQueueJobUid(ISqlBatchRequest batch, Guid projUid, Guid? pdpUid, Guid? wpUid, Action<BatchResultForQuery<PDPQueueJobDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@pdp_uid", pdpUid.HasValue ? ((object)pdpUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@wp_uid", wpUid.HasValue ? ((object)wpUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "QueueJobInfo" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_READ_PDP_QUEUE_JOB_UID", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<PDPQueueJobDataSet>, PDPQueueJobDataSet>(command, tableNames, callback);
	}

	public DataSet ReadPDPRequiredCustomFieldsWithNoValue(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_READ_PDP_REQUIRED_CUSTOM_FIELDS_WITH_NO_VALUE", sqlParameter);
		dataSet.Tables[0].TableName = "CustomFields";
		return dataSet;
	}

	public ProjectImpactDataSet ReadProjectImpactValues(Guid projUid, int lcid)
	{
		ProjectImpactDataSet projectImpactDataSet = new ProjectImpactDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		projectImpactDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectImpactDataSet, new string[4] { "ProjectImpactValues", "Drivers", "LookupTableValues", "ImpactStatements" }, "MSP_PROJECT_READ_PROJECT_IMPACT_VALUES", sqlParameter, sqlParameter2);
		return projectImpactDataSet;
	}

	public ProjectImpactDataSet ReadProjectImpactValuesFromPublished(Guid projUid, int lcid)
	{
		ProjectImpactDataSet projectImpactDataSet = new ProjectImpactDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		projectImpactDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectImpactDataSet, new string[4] { "ProjectImpactValues", "Drivers", "LookupTableValues", "ImpactStatements" }, "MSP_PROJECT_READ_PROJECT_IMPACT_VALUES_FROM_PUBLISHED", sqlParameter, sqlParameter2);
		return projectImpactDataSet;
	}

	public DataSet ReadSchedulingData(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_READ_SCHEDULING_DATA", sqlParameter);
		return dataSet;
	}

	public DataSet ReadTaskHierarchy(Guid masterProjUid, ISet<Guid> subProjUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@MASTER_PROJ_UID", masterProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@SUB_PROJ_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(subProjUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_READ_TASK_HIERARCHY", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet ReadTaskHierarchyWithNoLock(Guid masterProjUid, ISet<Guid> subProjUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@MASTER_PROJ_UID", masterProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@SUB_PROJ_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(subProjUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_READ_TASK_HIERARCHY_NOLOCK", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet ReadAllProjectWssSiteInfo()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_ReadAllProjectWssSiteInfo");
		return dataSet;
	}

	public DataSet ReadLastCreatedProjNameByOwner(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_ReadLastCreatedProjNameByOwner", sqlParameter);
		return dataSet;
	}

	public ProjectCenterDataSet ReadPDPIntrinsicAndCustomFieldValues(Guid projUid, ISet<Guid> propUids)
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_PROJECT_ReadPDPIntrinsicAndCustomFieldValues_2", projUid, propUids);
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return (ProjectCenterDataSet)cachedData;
		}
		ProjectCenterDataSet projectCenterDataSet = new ReadPDPIntrinsicAndCustomFieldValuesProjectCenterDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@propUids", DAL.SubDal.IEnumerableToSqlDataRecords(propUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		projectCenterDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectCenterDataSet, new string[2] { "ProjectSummaries", "ProjectSummaryCustomFields" }, "MSP_PROJECT_ReadPDPIntrinsicAndCustomFieldValues_2", sqlParameter, sqlParameter2);
		return (ProjectCenterDataSet)_sqlDataCache.CacheData(cacheKey, projectCenterDataSet);
	}

	public BatchResultForQuery<ProjectCenterDataSet> ReadPDPIntrinsicAndCustomFieldValues(ISqlBatchRequest batch, Guid projUid, ISet<Guid> propUids, Action<BatchResultForQuery<ProjectCenterDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@propUids", DAL.SubDal.IEnumerableToSqlDataRecords(propUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[2] { "ProjectSummaries", "ProjectSummaryCustomFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_ReadPDPIntrinsicAndCustomFieldValues_2", sqlParameter, sqlParameter2);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectCenterDataSet>, ProjectCenterDataSet>(command, tableNames, callback);
	}

	public DataSet ReadProjectFEProps(Guid projUid, Guid pfeUid, Guid mdEntTypeUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PFE_UID", pfeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@MD_ENT_TYPE_UID", mdEntTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_ReadProjectFEProps", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public ProjectDataSet ReadProjectInfoForCallout(Guid projUid)
	{
		ProjectDataSet projectDataSet = new ReadProjectInfoForCalloutProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_ReadProjectInfoForCallout", sqlParameter);
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> ReadProjectInfoForCallout(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_ReadProjectInfoForCallout", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public ProjectDataSet ReadProjectList()
	{
		ProjectDataSet projectDataSet = new ReadProjectListProjectDataSet();
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_ReadProjectList");
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> ReadProjectList(ISqlBatchRequest batch, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_ReadProjectList");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public ProjectDataSet ReadProjectListByType(int projType)
	{
		ProjectDataSet projectDataSet = new ReadProjectListByTypeProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projType", projType, SqlDbType.Int, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_ReadProjectListByType", sqlParameter);
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> ReadProjectListByType(ISqlBatchRequest batch, int projType, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projType", projType, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_ReadProjectListByType", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public ProjectDataSet ReadProjectListByTypeWithNoLock(int projType)
	{
		ProjectDataSet projectDataSet = new ReadProjectListByTypeWithNoLockProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projType", projType, SqlDbType.Int, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_ReadProjectListByType_#NOLOCK", sqlParameter);
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> ReadProjectListByTypeWithNoLock(ISqlBatchRequest batch, int projType, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projType", projType, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_ReadProjectListByType_#NOLOCK", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public ProjectDataSet ReadProjectListEnhanced()
	{
		ProjectDataSet projectDataSet = new ReadProjectListEnhancedProjectDataSet();
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_ReadProjectListEnhanced");
		return projectDataSet;
	}

	public CustomFieldDataSet ReadProjectLocalCustomFieldDefinitions(Guid projUid)
	{
		CustomFieldDataSet customFieldDataSet = new ReadProjectLocalCustomFieldDefinitionsCustomFieldDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_PROJECT_ReadProjectLocalCustomFieldDefinitions", sqlParameter);
		return customFieldDataSet;
	}

	public BatchResultForQuery<CustomFieldDataSet> ReadProjectLocalCustomFieldDefinitions(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<CustomFieldDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "CustomFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_ReadProjectLocalCustomFieldDefinitions", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<CustomFieldDataSet>, CustomFieldDataSet>(command, tableNames, callback);
	}

	[DAL.BuildVersionClassReference(typeof(UpdateSVPAndCVPCalculationInReadProjectDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ProjectDataSet ReadProjects_Obsolete(ISet<Guid> projUidList)
	{
		ProjectDataSet projectDataSet = new ReadProjects_ObsoleteProjectDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@PROJ_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(projUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[9] { "Project", "Task", "ProjectResource", "Assignment", "Dependency", "ProjectCustomFields", "TaskCustomFields", "ProjectResourceCustomFields", "AssignmentCustomFields" }, "MSP_PROJECT_ReadProjects", sqlParameter);
		return projectDataSet;
	}

	public ProjectDataSet ReadProjects1(ISet<Guid> projUidList)
	{
		ProjectDataSet projectDataSet = new ReadProjects1ProjectDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@PROJ_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(projUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[9] { "Project", "Task", "ProjectResource", "Assignment", "Dependency", "ProjectCustomFields", "TaskCustomFields", "ProjectResourceCustomFields", "AssignmentCustomFields" }, "MSP_PROJECT_ReadProjects_1", sqlParameter);
		return projectDataSet;
	}

	public DataSet ReadProjectsFiltered(string filter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@filter", filter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_ReadProjectsFiltered", sqlParameter);
		return dataSet;
	}

	public ProjectDataSet ReadProjectsForTimeline(ISet<Guid> projUids)
	{
		ProjectDataSet projectDataSet = new ReadProjectsForTimelineProjectDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_ReadProjectsForTimeline", sqlParameter);
		return projectDataSet;
	}

	public ProjectDataSet ReadProjectType(Guid projUid)
	{
		ProjectDataSet projectDataSet = new ReadProjectTypeProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_ReadProjectType", sqlParameter);
		return projectDataSet;
	}

	public DataSet ReadProjectWssSiteInfo(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_ReadProjectWssSiteInfo", sqlParameter);
		return dataSet;
	}

	public ProjectDataSet ReadPublishableProjects(ISet<string> claims, Guid resUid)
	{
		ProjectDataSet projectDataSet = new ReadPublishableProjectsProjectDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_PROJECT_ReadPublishableProjects", sqlParameter, sqlParameter2);
		return projectDataSet;
	}

	public DataSet ReadTasksForTimeline(Guid projUid, ISet<Guid> taskUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@TASK_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(taskUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_ReadTasksForTimeline", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet ReleaseReadLock(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_RELEASE_READ_LOCK", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> ReleaseReadLock(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_RELEASE_READ_LOCK", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet ReleaseWriteLock(Guid projUid, Guid projCheckoutby, Guid projSessionUid, bool ignoreCheckOut)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CHECKOUTBY", projCheckoutby, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_UID", projSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@IGNORE_CHECK_OUT", ignoreCheckOut, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_RELEASE_WRITE_LOCK", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return dataSet;
	}

	public DataSet RemovePcsWorker(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_REMOVE_PCS_WORKER", sqlParameter);
		return dataSet;
	}

	public DataSet SaveTimelineViewData(Guid projUid, string viewname, string tlviewdata, bool projPublishedAndCheckedin)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@VIEWNAME", viewname, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@TLVIEWDATA", tlviewdata, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_PUBLISHED_AND_CHECKEDIN", projPublishedAndCheckedin, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_SaveTimelineViewData", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return dataSet;
	}

	public void SetNextRevisionCounterSeed(Guid projUid, int revNextSeed)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@REV_NEXT_SEED", revNextSeed, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_SET_NEXT_REVISION_COUNTER_SEED", sqlParameter, sqlParameter2);
	}

	public void SetProjectStaleFlags(Guid projUid, int setFlags, int clearFlags)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@SET_FLAGS", setFlags, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CLEAR_FLAGS", clearFlags, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_SET_PROJECT_STALE_FLAGS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public DataSet SetWorkerTimeoutState(Guid projUid, Guid timedoutTrackingUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TIMEDOUT_TRACKING_UID", timedoutTrackingUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_SET_WORKER_TIMEOUT", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public void UpdatePDPQueueJobUid(Guid projUid, Guid pdpUid, Guid wpUid, Guid? jobUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@pdp_uid", pdpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@wp_uid", wpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@job_uid", jobUid.HasValue ? ((object)jobUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_UPDATE_PDP_QUEUE_JOB_UID", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public DataSet UpdateProjectMode(Guid projUid, bool mode)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MODE", mode, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_UPDATE_PROJECT_MODE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet UpdateReadLock(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_UPDATE_READ_LOCK", sqlParameter);
		return dataSet;
	}

	public DataSet UpdateWriteLock(Guid projUid, Guid projCheckoutby, Guid projSessionUid, bool acquireWritePendingLock, bool ignoreCheckOut)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CHECKOUTBY", projCheckoutby, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_UID", projSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ACQUIRE_WRITE_PENDING_LOCK", acquireWritePendingLock, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@IGNORE_CHECK_OUT", ignoreCheckOut, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_UPDATE_WRITE_LOCK", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> UpdateWriteLock(ISqlBatchRequest batch, Guid projUid, Guid projCheckoutby, Guid projSessionUid, bool acquireWritePendingLock, bool ignoreCheckOut, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CHECKOUTBY", projCheckoutby, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_UID", projSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ACQUIRE_WRITE_PENDING_LOCK", acquireWritePendingLock, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@IGNORE_CHECK_OUT", ignoreCheckOut, SqlDbType.Bit, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_UPDATE_WRITE_LOCK", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet UpdateProjectFEProps(Guid projUid, Guid pfeUid, string viewname, Guid mdEntTypeUid, string pfeData)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PFE_UID", pfeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@VIEWNAME", viewname, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MD_ENT_TYPE_UID", mdEntTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@PFE_DATA", pfeData, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PROJECT_UpdateProjectFEProps", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return dataSet;
	}

	public ProjectCheckedOutDataSet VerifyProjectCheckedOut(Guid projUid)
	{
		ProjectCheckedOutDataSet projectCheckedOutDataSet = new ProjectCheckedOutDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		projectCheckedOutDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectCheckedOutDataSet, new string[1] { "CheckedOut" }, "MSP_PROJECT_VERIFY_PROJECT_CHECKEDOUT", sqlParameter);
		return projectCheckedOutDataSet;
	}

	public BatchResultForQuery<ProjectCheckedOutDataSet> VerifyProjectCheckedOut(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<ProjectCheckedOutDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "CheckedOut" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PROJECT_VERIFY_PROJECT_CHECKEDOUT", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectCheckedOutDataSet>, ProjectCheckedOutDataSet>(command, tableNames, callback);
	}

	public void PublishProjectAssignmentBaselinesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENT_BASELINES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentBaselinesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENT_BASELINES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentBaselinesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENT_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentBaselinesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENT_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentBaselinesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENT_BASELINES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentBaselinesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENT_BASELINES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentBaselinesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENT_BASELINES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentBaselinesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENT_BASELINES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsSavedDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_SAVED_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsSavedDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_SAVED_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsSavedInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_SAVED_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsSavedInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_SAVED_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsSavedUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_SAVED_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsSavedUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_SAVED_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	[DAL.BuildVersionClassReference(typeof(PublishAssignmentsSubmittedDeletesDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void PublishProjectAssignmentsSubmittedDelete_Obsolete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_DELETES", sqlParameter, sqlParameter2);
	}

	[DAL.BuildVersionClassReference(typeof(PublishAssignmentsSubmittedDeletesDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void PublishProjectAssignmentsSubmittedDelete_Obsolete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsSubmittedDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_DELETES2", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsSubmittedDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_DELETES2", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsSubmittedUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsSubmittedUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentsUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentsUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSIGNMENTS_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentCustomFieldValuesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentCustomFieldValuesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentCustomFieldValuesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentCustomFieldValuesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentCustomFieldValuesSavedDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentCustomFieldValuesSavedDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentCustomFieldValuesSavedInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentCustomFieldValuesSavedInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentCustomFieldValuesSavedUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentCustomFieldValuesSavedUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentCustomFieldValuesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectAssignmentCustomFieldValuesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectAssignmentCustomFieldValuesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLinksDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_LINKS_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLinksDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_LINKS_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLinksInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_LINKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLinksInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_LINKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLinksShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_LINKS_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLinksShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_LINKS_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLinksUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_LINKS_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLinksUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_LINKS_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCustomFieldValuesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCustomFieldValuesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCustomFieldValuesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCustomFieldValuesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCustomFieldValuesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCustomFieldValuesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCustomFieldValuesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectHierarchiesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_HIERARCHIES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectHierarchiesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_HIERARCHIES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectHierarchiesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_HIERARCHIES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectHierarchiesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_HIERARCHIES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectHierarchiesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_HIERARCHIES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectHierarchiesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_HIERARCHIES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectHierarchiesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_HIERARCHIES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectHierarchiesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_HIERARCHIES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourceCustomFieldValuesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourceCustomFieldValuesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourceCustomFieldValuesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourceCustomFieldValuesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourceCustomFieldValuesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourceCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourceCustomFieldValuesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourceCustomFieldValuesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCalendarsDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_CALENDARS_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCalendarsDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_CALENDARS_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCalendarsInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_CALENDARS_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCalendarsInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_CALENDARS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCalendarsShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_CALENDARS_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCalendarsShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_CALENDARS_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCalendarsUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_CALENDARS_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCalendarsUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_CALENDARS_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCustomFieldsDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCustomFieldsDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCustomFieldsInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCustomFieldsInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCustomFieldsShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCustomFieldsShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectCustomFieldsUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectCustomFieldsUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectFrontEndDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_FRONT_END_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectFrontEndDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_FRONT_END_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectFrontEndInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_FRONT_END_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectFrontEndInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_FRONT_END_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectFrontEndShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_FRONT_END_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectFrontEndShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_FRONT_END_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectFrontEndUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_FRONT_END_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectFrontEndUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_FRONT_END_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectImpactValuesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_IMPACT_VALUES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectImpactValuesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_IMPACT_VALUES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectImpactValuesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_IMPACT_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectImpactValuesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_IMPACT_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTableMasksDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTableMasksDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTableMasksInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTableMasksInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTableMasksShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTableMasksShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTableMasksUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTableMasksUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTableStructuresDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTableStructuresDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTableStructuresInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTableStructuresInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTableStructuresShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTableStructuresShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTableStructuresUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTableStructuresUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTablesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTablesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTablesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTablesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTablesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTablesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectLookupTablesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_LOOKUP_TABLES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectLookupTablesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_LOOKUP_TABLES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourceBaselinesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourceBaselinesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourceBaselinesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourceBaselinesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourceBaselinesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourceBaselinesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourceBaselinesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourceBaselinesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourcesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_RESOURCES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourcesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_RESOURCES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourcesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_RESOURCES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourcesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_RESOURCES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourcesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_RESOURCES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourcesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_RESOURCES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectResourcesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECT_RESOURCES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectResourcesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_RESOURCES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet PublishProjectSummary(Guid projUid, int lastSumRev, out int value, out string stageName)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastSumRev", lastSumRev, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@value", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		FillTypedDataSet(dataSet, new string[0], "MSP_PUBLISH_PROJECT_SUMMARY_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		value = (int)sqlParameter3.Value;
		stageName = (string)sqlParameter4.Value;
		return dataSet;
	}

	public PublishProjectSummary_BatchResult PublishProjectSummary(ISqlBatchRequest batch, Guid projUid, int lastSumRev, Action<PublishProjectSummary_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastSumRev", lastSumRev, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@value", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@stageName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECT_SUMMARY_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public void PublishProjectsInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECTS_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectsInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECTS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectsShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECTS_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectsShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECTS_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectsUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_PROJECTS_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectsUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_PROJECTS_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet SetPublishStatus(Guid projUid, int status)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@status", status, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_PUBLISH_STAGE_STATUS_UPDATE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> SetPublishStatus(ISqlBatchRequest batch, Guid projUid, int status, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@status", status, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_STAGE_STATUS_UPDATE", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public void PublishProjectTaskBaselinesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASK_BASELINES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTaskBaselinesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASK_BASELINES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTaskBaselinesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASK_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTaskBaselinesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASK_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTaskBaselinesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASK_BASELINES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTaskBaselinesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASK_BASELINES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTaskBaselinesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASK_BASELINES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTaskBaselinesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASK_BASELINES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTaskCustomFieldValuesDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTaskCustomFieldValuesDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTaskCustomFieldValuesInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTaskCustomFieldValuesInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTaskCustomFieldValuesShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTaskCustomFieldValuesShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTaskCustomFieldValuesUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTaskCustomFieldValuesUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksSavedDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_SAVED_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksSavedDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_SAVED_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksSavedInsert(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_SAVED_INSERT", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksSavedInsert(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_SAVED_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksSavedUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_SAVED_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksSavedUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_SAVED_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksShadow(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_SHADOW", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksShadow(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_SHADOW", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksSubmittedDelete(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_SUBMITTED_DELETES", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksSubmittedDelete(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_SUBMITTED_DELETES", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksSubmittedUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_SUBMITTED_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksSubmittedUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_SUBMITTED_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void PublishProjectTasksUpdate(Guid projUid, int lastPubRev)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_TASKS_UPDATE", sqlParameter, sqlParameter2);
	}

	public void PublishProjectTasksUpdate(ISqlBatchRequest batch, Guid projUid, int lastPubRev, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lastPubRev", lastPubRev, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_PUBLISH_TASKS_UPDATE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet CheckForBudgetResourceAssignments(Guid projUid, ISet<Guid> guidListTask, ISet<Guid> guidListResource)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST_TASK", DAL.SubDal.IEnumerableToSqlDataRecords(guidListTask, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@GUID_LIST_RESOURCE", DAL.SubDal.IEnumerableToSqlDataRecords(guidListResource, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_READ_SUMMARY_TASKS_AND_BUDGET_RESOURCES_2", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet ReadTasksForSyncronization(Guid projUid, bool retrieveTimelines)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RETRIEVE_TIMELINES", retrieveTimelines, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_READ_TASKS_FOR_SYNCRONIZATION", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public CalendarTableDataSet ReadMatchingCalendarInfo(string calName)
	{
		CalendarTableDataSet calendarTableDataSet = new ReadMatchingCalendarInfoCalendarTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cal_name", calName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		calendarTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(calendarTableDataSet, new string[1] { "Calendars" }, "MSP_ReadMatchingCalendarInfo", sqlParameter);
		return calendarTableDataSet;
	}

	public ReportingProjectsListDataSet GetListOfAllProjects()
	{
		ReportingProjectsListDataSet reportingProjectsListDataSet = new ReportingProjectsListDataSet();
		reportingProjectsListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectsListDataSet, new string[1] { "ListOfProjects" }, "MSP_REPORTING_GET_LIST_OF_ALL_PROJECTS");
		return reportingProjectsListDataSet;
	}

	public ReportingCustomFieldCodeDataSet GetProjectCF_CODEValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldCodeDataSet reportingCustomFieldCodeDataSet = new ReportingCustomFieldCodeDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldCodeDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldCodeDataSet, new string[1] { "CustomFieldCodeData" }, "MSP_REPORTING_GET_PROJECT_CF_CODE_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldCodeDataSet;
	}

	public ReportingCustomFieldDateTimeDataSet GetProjectCF_DATEValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDateTimeDataSet reportingCustomFieldDateTimeDataSet = new ReportingCustomFieldDateTimeDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDateTimeDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDateTimeDataSet, new string[1] { "CustomFieldDateTimeData" }, "MSP_REPORTING_GET_PROJECT_CF_DATE_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDateTimeDataSet;
	}

	public ReportingCustomFieldDecimalDataSet GetProjectCF_DURATIONValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDecimalDataSet reportingCustomFieldDecimalDataSet = new ReportingCustomFieldDecimalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDecimalDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDecimalDataSet, new string[1] { "CustomFieldDecimalData" }, "MSP_REPORTING_GET_PROJECT_CF_DURATION_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDecimalDataSet;
	}

	public ReportingCustomFieldBooleanDataSet GetProjectCF_FLAGValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldBooleanDataSet reportingCustomFieldBooleanDataSet = new ReportingCustomFieldBooleanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldBooleanDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldBooleanDataSet, new string[1] { "CustomFieldBooleanData" }, "MSP_REPORTING_GET_PROJECT_CF_FLAG_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldBooleanDataSet;
	}

	public ReportingCustomFieldDecimalDataSet GetProjectCF_NUMBERValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDecimalDataSet reportingCustomFieldDecimalDataSet = new ReportingCustomFieldDecimalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDecimalDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDecimalDataSet, new string[1] { "CustomFieldDecimalData" }, "MSP_REPORTING_GET_PROJECT_CF_NUMBER_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDecimalDataSet;
	}

	public ReportingCustomFieldStringDataSet GetProjectCF_TEXTValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldStringDataSet reportingCustomFieldStringDataSet = new ReportingCustomFieldStringDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldStringDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldStringDataSet, new string[1] { "CustomFieldStringData" }, "MSP_REPORTING_GET_PROJECT_CF_TEXT_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldStringDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(NewReportingSprocToReadNullCustomFieldValuesAsDeletedDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ReportingCustomFieldValueDeleteDataSet GetProjectCF_ValueDeleted_Obsolete(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldValueDeleteDataSet reportingCustomFieldValueDeleteDataSet = new ReportingCustomFieldValueDeleteDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldValueDeleteDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldValueDeleteDataSet, new string[1] { "CustomFieldDeletedData" }, "MSP_REPORTING_GET_PROJECT_CF_VALUES_DELETED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldValueDeleteDataSet;
	}

	public ReportingCustomFieldValueDeleteDataSet GetProjectCF_ValueDeleted(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldValueDeleteDataSet reportingCustomFieldValueDeleteDataSet = new ReportingCustomFieldValueDeleteDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldValueDeleteDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldValueDeleteDataSet, new string[1] { "CustomFieldDeletedData" }, "MSP_REPORTING_GET_PROJECT_CF_VALUES_DELETED_POST_REVISION_COUNTER2", sqlParameter, sqlParameter2);
		return reportingCustomFieldValueDeleteDataSet;
	}

	public ReportingProjectCoreDataset GetProjectData(Guid projectUid)
	{
		ReportingProjectCoreDataset reportingProjectCoreDataset = new ReportingProjectCoreDataset();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingProjectCoreDataset.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectCoreDataset, new string[1] { "ProjectCoreData" }, "MSP_REPORTING_GET_PROJECT_DATA", sqlParameter);
		return reportingProjectCoreDataset;
	}

	public DataSet GetProjectHierarchyDeletedPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_REPORTING_GET_PROJECT_HIERARCHY_DELETED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GetProjectHierarchyUpdated(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_REPORTING_GET_PROJECT_HIERARCHY_UPDATED", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectHierarchyUpdatedPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_REPORTING_GET_PROJECT_HIERARCHY_UPDATED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public ReportingProjectCommitDataSet GetSolutionCommittedDecisions(Guid optimizerSolutionUid)
	{
		ReportingProjectCommitDataSet reportingProjectCommitDataSet = new ReportingProjectCommitDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OptimizerSolutionUID", optimizerSolutionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingProjectCommitDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingProjectCommitDataSet, new string[1] { "CommittedDecisionsData" }, "MSP_REPORTING_GET_SOLUTION_COMMITTED_DECISIONS", sqlParameter);
		return reportingProjectCommitDataSet;
	}

	public ReportingTaskPositionalFieldsDataSet GetTaskPositionalFieldsPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskPositionalFieldsDataSet reportingTaskPositionalFieldsDataSet = new GetTaskPositionalFieldsPostRevisionReportingTaskPositionalFieldsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskPositionalFieldsDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskPositionalFieldsDataSet, new string[1] { "TaskPositionalData" }, "MSP_REPORTING_GET_UPDATED_TASK_POSITIONAL_FIELDS_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingTaskPositionalFieldsDataSet;
	}

	public void ResetProjectRevisionCounters(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESET_PROJECT_REVISION_COUNTERS", sqlParameter);
	}

	public void ResetProjectRevisionCounters(ISqlBatchRequest batch, Guid projUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESET_PROJECT_REVISION_COUNTERS", sqlParameter);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectAssignmentBaselines(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_ASSIGNMENT_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectAssignmentBaselines(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_ASSIGNMENT_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectAssignments(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_ASSIGNMENTS_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectAssignments(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_ASSIGNMENTS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectAssignmentCustomFieldValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_ASSN_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectAssignmentCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_ASSN_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectLinks(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_LINKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectLinks(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_LINKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectCustomFieldValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJ_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJ_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectImpactValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJ_IMPACT_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectImpactValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJ_IMPACT_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectResourceCustomFieldValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJ_RES_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectResourceCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJ_RES_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectBackendContainers(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_BACKEND_CONTAINERS", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectBackendContainers(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_BACKEND_CONTAINERS", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectCalendars(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_CALENDARS_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectCalendars(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_CALENDARS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectCustomFields(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_CUSTOM_FIELDS_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectCustomFields(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_CUSTOM_FIELDS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectFrontEnd(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_FRONT_END_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectFrontEnd(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_FRONT_END_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectLookupTableMasks(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_LOOKUP_TABLE_MASKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectLookupTableMasks(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_LOOKUP_TABLE_MASKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectLookupTableStructures(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_LOOKUP_TABLE_STRUCTURES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectLookupTableStructures(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_LOOKUP_TABLE_STRUCTURES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectLookupTables(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_LOOKUP_TABLES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectLookupTables(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_LOOKUP_TABLES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectResourceBaselines(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_RESOURCE_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectResourceBaselines(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_RESOURCE_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectResources(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECT_RESOURCES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectResources(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECT_RESOURCES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProject(Guid projUid, Guid versionUid, int revNextSeed, int revRank)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@revNextSeed", revNextSeed, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@revRank", revRank, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_PROJECTS_INSERT", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void RestoreProject(ISqlBatchRequest batch, Guid projUid, Guid versionUid, int revNextSeed, int revRank, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@revNextSeed", revNextSeed, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@revRank", revRank, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_PROJECTS_INSERT", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectTaskBaselines(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_TASK_BASELINES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectTaskBaselines(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_TASK_BASELINES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectTaskCustomFieldValues(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_TASK_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectTaskCustomFieldValues(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_TASK_CUSTOM_FIELD_VALUES_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void RestoreProjectTasks(Guid projUid, Guid versionUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RESTORE_TASKS_INSERT", sqlParameter, sqlParameter2);
	}

	public void RestoreProjectTasks(ISqlBatchRequest batch, Guid projUid, Guid versionUid, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_RESTORE_TASKS_INSERT", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public bool CheckProjectHasOwners(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_EXISTS", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_SECURITY_CHECK_PROJECT_HAS_OWNERS", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public void CreateOrUpdateProjectOwnerForSecurity(Guid projUid, Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SECURITY_CREATE_OR_UPDATE_PROJECT_OWNER", sqlParameter, sqlParameter2);
	}

	public void CreateProjectOwnerForSecurity(Guid projUid, Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SECURITY_CREATE_PROJECT_OWNER", sqlParameter, sqlParameter2);
	}

	public void UpdateProjectOwnerForSecurity(Guid projUid, Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SECURITY_UPDATE_PROJECT_OWNER", sqlParameter, sqlParameter2);
	}

	public int SetProjectPublishedDate(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_SET_PROJECT_PUBLISHED_DATE_2", sqlParameter);
	}

	public void SetProjectTimephasedFlags(Guid projectUid, int firstDayOfWeek, short firstWeekOfYear)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@firstWeekOfYear", firstWeekOfYear, SqlDbType.SmallInt, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SetProjectTimephasedFlags", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public DataSet WriteCustomFieldsForGenericResources(Guid projUid, ISet<Guid> guidList, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@REV_COUNTER", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_ADD_CUSTOM_FIELDS_FOR_GENERIC_RESOURCES_2", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet AddEnterpriseCalendars(Guid projUid, ISet<Guid> guidList, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@REV_COUNTER", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_ADD_ENTERPRISE_CALENDARS_2", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet AddEnterpriseResources(Guid projUid, ISet<Guid> uidsTable, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@UIDS_TABLE", DAL.SubDal.IEnumerableToSqlDataRecords(uidsTable, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@REV_COUNTER", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_ADD_ENTERPRISE_RESOURCES_2", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet DeleteProjectEntities(Guid projUid, ISet<Guid> linkGuidList, ISet<Guid> assnGuidList, ISet<Guid> taskGuidList, ISet<Guid> resGuidList, DateTime deletedDate, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@LINK_GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(linkGuidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@ASSN_GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(assnGuidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@TASK_GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(taskGuidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@RES_GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(resGuidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@REV_COUNTER", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_DELETE_ENTITIES_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return dataSet;
	}

	public DataSet GetTaskSubTree(Guid projUid, Guid taskUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TASK_UID", taskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_FIND_TASK_SUBTREE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetTaskSubTree(ISqlBatchRequest batch, Guid projUid, Guid taskUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TASK_UID", taskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_SSP_FIND_TASK_SUBTREE", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetDeletedLinkList(Guid projUid, ISet<Guid> guidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_GET_DELETED_LINKS_FOR_TASKIDS_2", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetDeletedLinkList(ISqlBatchRequest batch, Guid projUid, ISet<Guid> guidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_SSP_GET_DELETED_LINKS_FOR_TASKIDS_2", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetFormulaFieldsForProjects(ISet<Guid> projUids, ISet<Guid> cfUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@PROJ_UIDs", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@CF_UIDs", DAL.SubDal.IEnumerableToSqlDataRecords(cfUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_GET_FORMULA_FIELDS_FOR_PROJECTS_2", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GetEntityNames(Guid projUid, ISet<Guid> guidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_GET_NAMES_2", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GetTaskIdsForNodeConsistency(Guid projUid, ISet<Guid> guidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_GET_TASKIDS_FOR_NODE_CONSISTENCY_2", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetTaskIdsForNodeConsistency(ISqlBatchRequest batch, Guid projUid, ISet<Guid> guidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_SSP_GET_TASKIDS_FOR_NODE_CONSISTENCY_2", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public CalendarUpdatesDataSet GetUpdatedEnterpriseCalendars(Guid projUid)
	{
		CalendarUpdatesDataSet calendarUpdatesDataSet = new CalendarUpdatesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		calendarUpdatesDataSet.EnforceConstraints = false;
		FillTypedDataSet(calendarUpdatesDataSet, new string[1] { "Calendars" }, "MSP_SSP_GET_UPDATED_ENTERPRISE_CALENDARS", sqlParameter);
		return calendarUpdatesDataSet;
	}

	public DataSet GetResourceInfo(Guid projUid, ISet<Guid> guidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_ListLocalResources_2", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public IProjectServerDataReader ReadAssignmentContourData_New(ISet<Guid> guidList)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		return ExecuteStoredProcedureDataReader("MSP_SSP_READ_ASSIGNMENT_CONTOUR_DATA_2", sqlParameter);
	}

	public ProjectDataSet ReadAssignments(Guid projUid, ISet<Guid> guidList)
	{
		ProjectDataSet projectDataSet = new ReadAssignmentsProjectDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@GUID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(guidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[2] { "Assignment", "Task" }, "MSP_SSP_READ_ASSIGNMENT_DATA_2", sqlParameter, sqlParameter2);
		return projectDataSet;
	}

	protected DataSet UpdateAssignmentCustomFieldValues(IEnumerable<AssnCustFieldValuesAddModUdtRecord> additions, IEnumerable<AssnCustFieldValuesAddModUdtRecord> updates, IEnumerable<AssnCustFieldValuesDeleteUdtRecord> deletions, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@additions", AssnCustFieldValuesAddModUdtRecord.ToSqlDataRecords(additions), "AssnCustFieldValuesAddMod");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@updates", AssnCustFieldValuesAddModUdtRecord.ToSqlDataRecords(updates), "AssnCustFieldValuesAddMod");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@deletions", AssnCustFieldValuesDeleteUdtRecord.ToSqlDataRecords(deletions), "AssnCustFieldValuesDelete");
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_UPDATE_ASSIGNMENT_CUSTOM_FIELD_VALUES_TABLE", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return dataSet;
	}

	protected DataSet UpdateAssignmentExternalFieldsDataTable(IEnumerable<AssignmentExternalFieldsUdtRecord> updates, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updates", AssignmentExternalFieldsUdtRecord.ToSqlDataRecords(updates), "AssignmentExternalFields");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_UPDATE_ASSIGNMENT_EXTERNAL_FIELDS_TABLE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> UpdateAssignmentExternalFieldsDataTable(ISqlBatchRequest batch, IEnumerable<AssignmentExternalFieldsUdtRecord> updates, int revCounter, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updates", AssignmentExternalFieldsUdtRecord.ToSqlDataRecords(updates), "AssignmentExternalFields");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_SSP_UPDATE_ASSIGNMENT_EXTERNAL_FIELDS_TABLE", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	protected DataSet UpdateAssignmentNodeConsistencyFieldsDataTable(IEnumerable<AssignmentNodeConsistencyFieldsUdtRecord> updates, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updates", AssignmentNodeConsistencyFieldsUdtRecord.ToSqlDataRecords(updates), "AssignmentNodeConsistencyFields");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_UPDATE_ASSIGNMENT_NODE_CONSISTENCY_FIELDS_TABLE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> UpdateAssignmentNodeConsistencyFieldsDataTable(ISqlBatchRequest batch, IEnumerable<AssignmentNodeConsistencyFieldsUdtRecord> updates, int revCounter, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updates", AssignmentNodeConsistencyFieldsUdtRecord.ToSqlDataRecords(updates), "AssignmentNodeConsistencyFields");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_SSP_UPDATE_ASSIGNMENT_NODE_CONSISTENCY_FIELDS_TABLE", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	[DAL.BuildVersionClassReference(typeof(FixCustomFieldsDeletedAfterSaveDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void UpdateEnterpriseResources_Obsolete(Guid projUid, int revCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@REV_COUNTER", revCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SSP_UPDATE_ENTERPRISE_RESOURCES", sqlParameter, sqlParameter2);
	}

	public void UpdateEnterpriseResources(Guid projUid, int revCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@REV_COUNTER", revCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SSP_UPDATE_ENTERPRISE_RESOURCES2", sqlParameter, sqlParameter2);
	}

	public void UpdateProjectLastSavedDate(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SSP_UPDATE_LAST_SAVED_2", sqlParameter);
	}

	protected DataSet UpdateTaskCustomFieldValues(IEnumerable<TaskCustFieldValuesAddModUdtRecord> additions, IEnumerable<TaskCustFieldValuesAddModUdtRecord> updates, IEnumerable<TaskCustFieldValuesDeleteUdtRecord> deletions, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@additions", TaskCustFieldValuesAddModUdtRecord.ToSqlDataRecords(additions), "TaskCustFieldValuesAddMod");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@updates", TaskCustFieldValuesAddModUdtRecord.ToSqlDataRecords(updates), "TaskCustFieldValuesAddMod");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@deletions", TaskCustFieldValuesDeleteUdtRecord.ToSqlDataRecords(deletions), "TaskCustFieldValuesDelete");
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_UPDATE_TASK_CUSTOM_FIELD_VALUES_TABLE", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return dataSet;
	}

	protected DataSet WriteAssignmentContourDataTable(IEnumerable<AssignmentContourUdtRecord> updates, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updates", AssignmentContourUdtRecord.ToSqlDataRecords(updates), "AssignmentContour");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_WRITE_ASSIGNMENT_CONTOUR_DATA_TABLE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> WriteAssignmentContourDataTable(ISqlBatchRequest batch, IEnumerable<AssignmentContourUdtRecord> updates, int revCounter, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updates", AssignmentContourUdtRecord.ToSqlDataRecords(updates), "AssignmentContour");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_SSP_WRITE_ASSIGNMENT_CONTOUR_DATA_TABLE", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	protected DataSet WriteResourceContourDataTable(IEnumerable<ResourceContourUdtRecord> updates, int revCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updates", ResourceContourUdtRecord.ToSqlDataRecords(updates), "ResourceContour");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_counter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SSP_WRITE_RESOURCE_CONTOUR_DATA_TABLE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public void PublishProjectBackendBinaryCntrsUpdate(Guid projUid, int revCntr)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@revCntr", revCntr, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_UPDATE_BACKEND_BINARY_CONTAINERS", sqlParameter, sqlParameter2);
	}

	public void PublishProjectBackendBinaryCntrsUpdate(ISqlBatchRequest batch, Guid projUid, int revCntr, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@revCntr", revCntr, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_UPDATE_BACKEND_BINARY_CONTAINERS", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void UpdateBackendContainerRecords(Guid projUid, IEnumerable<BackendContainerDataUdtRecord> backendContainerData)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@backendContainerData", BackendContainerDataUdtRecord.ToSqlDataRecords(backendContainerData), "BackendContainerData");
		ExecuteStoredProcedureNoResult("MSP_UPDATE_BACKEND_CONTAINER_RECORDS", sqlParameter, sqlParameter2);
	}

	public void UpdateBackendContainerRecords(ISqlBatchRequest batch, Guid projUid, IEnumerable<BackendContainerDataUdtRecord> backendContainerData, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@backendContainerData", BackendContainerDataUdtRecord.ToSqlDataRecords(backendContainerData), "BackendContainerData");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_UPDATE_BACKEND_CONTAINER_RECORDS", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public void UpdateLastChangeTokenForProject(Guid projUid, string token)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@token", token, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_UPDATE_LAST_CHANGE_TOKEN_FOR_PROJECT", sqlParameter, sqlParameter2);
	}

	public void UpdateProjectRetentionPolicy(Guid projUid, int retentionPolicy)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@retentionPolicy", retentionPolicy, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_UPDATE_PROJ_RETENTION_DELETE", sqlParameter, sqlParameter2);
	}

	public void UpdateProjectRetentionPolicy(ISqlBatchRequest batch, Guid projUid, int retentionPolicy, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@retentionPolicy", retentionPolicy, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_UPDATE_PROJ_RETENTION_DELETE", sqlParameter, sqlParameter2);
		batch.RequestExecuteNonQuery(command, callback);
	}

	protected void UpdateWSSListItemForTasks(Guid projUid, IEnumerable<TaskToWSSListItemsUdtRecord> taskUpdate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@taskUpdate", TaskToWSSListItemsUdtRecord.ToSqlDataRecords(taskUpdate), "TaskToWSSListItems");
		ExecuteStoredProcedureNoResult("MSP_UPDATE_WSSLIST_ITEM_FOR_TASKS", sqlParameter, sqlParameter2);
	}

	public DataSet GetProjDataForIssueListIdCsv(string csv)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CSV", csv, SqlDbType.VarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_PWS_GetProjDataForIssueListIdCsv", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjDataForRiskListIdCsv(string csv)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CSV", csv, SqlDbType.VarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_PWS_GetProjDataForRiskListIdCsv", sqlParameter);
		return dataSet;
	}

	public void UpdatePWSCounters(Guid projUid, int projTotalDocCount, int projActiveIssueCount, int projActiveRiskCount)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TOTAL_DOC_COUNT", projTotalDocCount, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_ACTIVE_ISSUE_COUNT", projActiveIssueCount, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_ACTIVE_RISK_COUNT", projActiveRiskCount, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_PWS_UpdatePWSCounters", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public DataSet PWSGetAllTasks(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_PWSGetAllTasks", sqlParameter);
		return dataSet;
	}

	public DataSet PWSGetMyTasks(Guid projUid, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_PWSGetMyTasks", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet PWSGetTaskDetails(Guid taskUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TASK_UID", taskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_PWSGetTaskDetails", sqlParameter);
		return dataSet;
	}

	public DataSet GetAllProjectsForPWSWebPart(ISet<string> claims, Guid resUid, Guid feaActUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAllProjectsForPWSWebPart", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate)
	{
		DeletedAssignmentsDataSet deletedAssignmentsDataSet = new DeletedAssignmentsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@deletedDate", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		deletedAssignmentsDataSet.EnforceConstraints = false;
		FillTypedDataSet(deletedAssignmentsDataSet, new string[1] { "Assignments" }, "MSP_WEB_SP_QRY_GetDeletedAssignments", sqlParameter);
		return deletedAssignmentsDataSet;
	}

	public DataSet GetMyProjectsForPWSWebPart(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetMyProjectsForPWSWebPart", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectNameFromProjectUid(Guid p0)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetProjectNameFromProjectUid", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectNameFromProjectUidCsv(string csv)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CSV", csv, SqlDbType.VarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetProjectNameFromProjectUidCsv", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectPublishRevCounters(Guid p0)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetProjectPublishRevCounters", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectsForViewResProjID(Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetProjectsForViewResProjID", sqlParameter);
		return dataSet;
	}

	public DataSet GetVisibleGanttStyles(Guid ganttSchemeUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ganttSchemeUID", ganttSchemeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetVisibleGanttStyles", sqlParameter);
		return dataSet;
	}

	public DataSet ProjectViewMainFieldList(Guid viewUid, Guid projectUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@viewUID", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@projectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ProjectViewMainFieldList", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet CheckOutProjects(Guid[] arrayToCheckOut, bool checkOnly)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkout_Projects", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckOut), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckOut.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@current_date", DateTime.UtcNow, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@check_only", checkOnly, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInProjects(Guid[] arrayToCheckIn, Guid spuid, bool force)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkin_Projects", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", spuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckIn), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckIn.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@force", force, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInProjects(Guid[] arrayToCheckIn, bool force)
	{
		return CheckInProjects(arrayToCheckIn, _dal.Context.ResId, force);
	}

	public DataSet VerifyCheckedOutProjects(Guid[] arrayToVerify)
	{
		return ExecuteStoredProcedureDataSet("MSP_VerifyCheckedOut_Projects", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToVerify), DbType.AnsiString, ParameterDirection.Input));
	}

	public void UpdateLink(DataTable table)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@added", LinkDataTableRecords(table, DataRowState.Added), "TVP_Link_Data");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@updated", LinkDataTableRecords(table, DataRowState.Modified), "TVP_Link_Data");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@deleted", LinkKeyTableRecords(table, DataRowState.Deleted), "TVP_Link_Keys");
		ExecuteStoredProcedureNoResult("MSP_UpdateTable_Link", sqlParameter, sqlParameter2, sqlParameter3);
	}

	private IEnumerable<SqlDataRecord> LinkDataTableRecords(DataTable table, DataRowState rowState)
	{
		return DataTableToSqlDataRecords(table, rowState, new SqlMetaData("LINK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RESERVED_DATA", SqlDbType.Char, 1L), new SqlMetaData("LINK_IS_CROSS_PROJ", SqlDbType.Bit), new SqlMetaData("LINK_PRED_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("LINK_SUCC_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("LINK_TYPE", SqlDbType.SmallInt), new SqlMetaData("LINK_LAG_FMT", SqlDbType.SmallInt), new SqlMetaData("LINK_LAG", SqlDbType.Int), new SqlMetaData("LINK_BINARY_DATA", SqlDbType.VarBinary, -1L), new SqlMetaData("CREATED_DATE", SqlDbType.DateTime), new SqlMetaData("MOD_DATE", SqlDbType.DateTime), new SqlMetaData("CREATED_REV_COUNTER", SqlDbType.Int), new SqlMetaData("MOD_REV_COUNTER", SqlDbType.Int), new SqlMetaData("LINK_WINPROJ_UNIQUE_ID", SqlDbType.Int));
	}

	private IEnumerable<SqlDataRecord> LinkKeyTableRecords(DataTable table, DataRowState rowState)
	{
		return DataTableToSqlDataRecords(table, rowState, new SqlMetaData("LINK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier));
	}
}
