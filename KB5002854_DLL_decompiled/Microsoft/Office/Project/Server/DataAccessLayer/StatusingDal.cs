using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class StatusingDal : StatusingDalBase
{
	private const string LookupTableTreesLookupTableTreesConstraint = "LookupTableTreesLookupTableTrees";

	private const string PARAM_MinDate = "min_date";

	private const string PARAM_MaxDate = "max_date";

	private const int MaxSqlRetries = 5;

	private const int SqlErrorNumberDeadlock = 1205;

	private const int SqlRetryInterval = 10;

	private static readonly TableInfo _StatusingExchangeCacheTableInfo = new TableInfo("MSP_EXCHANGECACHE", new string[5] { "ASSN_UID", "PROJ_UID", "RES_UID", "EWS_ID", "EWS_PARENT_FOLDERID" }, new string[1] { "ASSN_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo _StatusingExchangeTempCacheTableInfo = new TableInfo("MSP_ASSIGNMENTS_SAVED", new string[7] { "ASSN_UID", "PROJ_UID", "EWS_ID", "TASK_NAME", "ASSN_START_DATE", "ASSN_FINISH_DATE", "ASSN_PCT_WORK_COMPLETE" }, new string[1] { "ASSN_UID" }, hasShadowTable: false, hasTimestamps: false);

	internal StatusingDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public StatusApprovalDataSet ReadStatusApprovalHistoryTyped(Guid project_uid, Guid manager_uid, int assn_trans_state_enum1, int assn_trans_state_enum2, bool manager_only, DateTime? startDate, DateTime? endDate, int lcid)
	{
		StatusApprovalDataSet statusApprovalDataSet = ReadStatusApprovalHistory(project_uid, manager_uid, (short)assn_trans_state_enum1, (short)assn_trans_state_enum2, manager_only, startDate, endDate);
		statusApprovalDataSet.StatusApprovals.ASSN_ERROR_TOOLTIPColumn.ReadOnly = false;
		statusApprovalDataSet.StatusApprovals.Columns.Add(statusApprovalDataSet.StatusApprovals.ASSN_ERROR_TOOLTIPColumn);
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(lcid);
		Dictionary<byte, string> dictionary = new Dictionary<byte, string>();
		dictionary.Add(1, PSResourceManager.Administration.GetString("PSSQL_MSP_CONVERSIONS_STATUSAPPROVALERROR_1", cultureInfo));
		dictionary.Add(2, PSResourceManager.Administration.GetString("PSSQL_MSP_CONVERSIONS_STATUSAPPROVALERROR_2", cultureInfo));
		dictionary.Add(3, PSResourceManager.Administration.GetString("PSSQL_MSP_CONVERSIONS_STATUSAPPROVALERROR_3", cultureInfo));
		dictionary.Add(4, PSResourceManager.Administration.GetString("PSSQL_MSP_CONVERSIONS_STATUSAPPROVALERROR_4", cultureInfo));
		dictionary.Add(5, PSResourceManager.Administration.GetString("PSSQL_MSP_CONVERSIONS_STATUSAPPROVALERROR_5", cultureInfo));
		Dictionary<byte, string> dictionary2 = dictionary;
		foreach (DataRow row in statusApprovalDataSet.StatusApprovals.Rows)
		{
			if (dictionary2.TryGetValue(row.Field<byte>("ASSN_TRANS_ERROR_ENUM"), out var value))
			{
				row.SetField("ASSN_ERROR_TOOLTIP", value);
			}
		}
		statusApprovalDataSet.StatusApprovals.ASSN_ERROR_TOOLTIPColumn.ReadOnly = true;
		statusApprovalDataSet.StatusApprovals.Columns.Remove("ASSN_TRANS_ERROR_ENUM");
		statusApprovalDataSet.AcceptChanges();
		return statusApprovalDataSet;
	}

	public StatusApprovalDataSet ReadStatusApprovalsNoTasksTyped(string uid_list)
	{
		StatusApprovalDataSet statusApprovalDataSet = null;
		statusApprovalDataSet = new StatusApprovalDataSet();
		statusApprovalDataSet.StatusApprovals.Constraints.Clear();
		FillTypedDataSet(statusApprovalDataSet, new string[1] { "StatusApprovals" }, "MSP_WEB_SP_QRY_ReadStatusApprovalsNoTasks", DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uid_list, DbType.String, ParameterDirection.Input));
		return statusApprovalDataSet;
	}

	public void DeleteStatusApprovalHistories(Guid[] historyUids, Guid managerUid)
	{
		if (historyUids.Length > 0)
		{
			DeleteStatusApprovalHistories(DAL.SubDal.GuidArrayToDbStringList(historyUids), managerUid);
		}
	}

	public LookupTableDataSet ReadLookupTableForEnterpriseCustomFieldTyped(Guid RES_UID, Guid PROJ_UID, Guid MD_PROP_UID, int LCID)
	{
		LookupTableDataSet lookupTableDataSet = null;
		lookupTableDataSet = new LookupTableDataSet();
		lookupTableDataSet.LookupTableTrees.Constraints.Remove("LookupTableTreesLookupTableTrees");
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_WEB_SP_QRY_Statusing_ReadLookupTableForEnterpriseCustomField", DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", RES_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MD_PROP_UID", MD_PROP_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@LCID", LCID, DbType.Int32, ParameterDirection.Input));
		return lookupTableDataSet;
	}

	public LookupTableDataSet ReadLookupTableForProjectCustomFieldTyped(Guid RES_UID, Guid PROJ_UID, Guid MD_PROP_UID)
	{
		LookupTableDataSet lookupTableDataSet = null;
		lookupTableDataSet = new LookupTableDataSet();
		lookupTableDataSet.LookupTableTrees.Constraints.Remove("LookupTableTreesLookupTableTrees");
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_WEB_SP_QRY_Statusing_ReadLookupTableForProjectCustomField", DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", RES_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MD_PROP_UID", MD_PROP_UID, DbType.Guid, ParameterDirection.Input));
		return lookupTableDataSet;
	}

	public StatusingDataSet ReadStatusTyped(Guid residForSecurity, ISet<Guid> residsForStatus, Guid assnid, int filter, int filterCompleted, DateTime mindate, DateTime maxdate, int lcid, bool getAllCustomFields, string entTaskCustomFields, string entResCustomFields, string entAssnCustomFields, string localTaskCustomFields, string localResCustomFields, string localAssnCustomFields)
	{
		return ReadStatusTyped(residForSecurity, residsForStatus, assnid, filter, filterCompleted, mindate, maxdate, lcid, getAllCustomFields, entTaskCustomFields, entResCustomFields, entAssnCustomFields, localTaskCustomFields, localResCustomFields, localAssnCustomFields, useProjectResources: false);
	}

	public StatusingDataSet ReadStatusTyped(Guid residForSecurity, ISet<Guid> residsForStatus, Guid assnid, int filter, int filterCompleted, DateTime mindate, DateTime maxdate, int lcid, bool getAllCustomFields, string entTaskCustomFields, string entResCustomFields, string entAssnCustomFields, string localTaskCustomFields, string localResCustomFields, string localAssnCustomFields, bool useProjectResources)
	{
		StatusingDataSet statusingDataSet = null;
		statusingDataSet = new StatusingDataSet();
		List<string> list = new List<string>(15);
		list.Add("Assignments");
		list.Add("Tasks");
		list.Add("Projects");
		list.Add("Resources");
		list.Add("Calendars");
		list.Add("LocalBaseCalendars");
		int num = (getAllCustomFields ? 1 : 0);
		int num2 = 0;
		if (getAllCustomFields || (entTaskCustomFields != null && 0 < entTaskCustomFields.Trim().Length))
		{
			num2 |= 1;
		}
		if (getAllCustomFields || (localTaskCustomFields != null && 0 < localTaskCustomFields.Trim().Length))
		{
			num2 |= 8;
		}
		if (getAllCustomFields || (entResCustomFields != null && 0 < entResCustomFields.Trim().Length))
		{
			num2 |= 2;
		}
		if (getAllCustomFields || (localResCustomFields != null && 0 < localResCustomFields.Trim().Length))
		{
			num2 |= 0x10;
		}
		if (getAllCustomFields || (entAssnCustomFields != null && 0 < entAssnCustomFields.Trim().Length))
		{
			num2 |= 4;
		}
		if (getAllCustomFields || (localAssnCustomFields != null && 0 < localAssnCustomFields.Trim().Length))
		{
			num2 |= 0x20;
		}
		if (num2 != 0)
		{
			num = (getAllCustomFields ? 1 : 2);
			if ((num2 & 1) != 0)
			{
				list.Add("TaskCustomFields");
			}
			if ((num2 & 8) != 0)
			{
				list.Add("TaskLocalCustomFields");
			}
			if ((num2 & 4) != 0)
			{
				list.Add("AssnCustomFields");
			}
			if ((num2 & 0x20) != 0)
			{
				list.Add("AssnLocalCustomFields");
			}
			if ((num2 & 2) != 0)
			{
				list.Add("ResourceCustomFields");
			}
			if ((num2 & 8) != 0 || (num2 & 0x20) != 0 || (num2 & 0x10) != 0)
			{
				list.Add("LocalCustomFieldMetadata");
			}
			if ((num2 & 1) != 0 || (num2 & 4) != 0 || (num2 & 2) != 0)
			{
				list.Add("EnterpriseCustomFieldMetadata");
			}
		}
		list.Add("GroupedFieldAccessInfo");
		list.Add("EnterpriseCustomFieldAccessInfo");
		if (useProjectResources)
		{
			statusingDataSet.Resources.Constraints.Clear();
		}
		statusingDataSet.Assignments.MOD_DATEColumn.DefaultValue = DateTime.MinValue;
		FillTypedDataSet(statusingDataSet, list.ToArray(), "MSP_WEB_SP_QRY_Statusing_ReadStatus", DAL.SubDal.CreateStoredProcedureParameter("@residForSecurity", residForSecurity, DbType.Guid, ParameterDirection.Input), CreateStoredProcedureTableParameter("@residsForStatus", DAL.SubDal.IEnumerableToSqlDataRecords(residsForStatus, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"), DAL.SubDal.CreateStoredProcedureParameter("@assnid", assnid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@filter", filter, DbType.Byte, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@filterCompleted", filterCompleted, DbType.Byte, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@mindate", mindate, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@maxdate", maxdate, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@customFields", (byte)num, DbType.Byte, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@entTaskCustomFields", entTaskCustomFields, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@entResCustomFields", entResCustomFields, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@entAssnCustomFields", entAssnCustomFields, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@localTaskCustomFields", localTaskCustomFields, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@localResCustomFields", localResCustomFields, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@localAssnCustomFields", localAssnCustomFields, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@useProjectResources", useProjectResources, DbType.Boolean, ParameterDirection.Input));
		if (num2 != 0)
		{
			Dictionary<Guid, Dictionary<Guid, object>> dictionary = new Dictionary<Guid, Dictionary<Guid, object>>();
			for (int i = 0; i < statusingDataSet.TaskCustomFields.Count; i++)
			{
				StatusingDataSet.TaskCustomFieldsRow taskCustomFieldsRow = (StatusingDataSet.TaskCustomFieldsRow)statusingDataSet.TaskCustomFields.Rows[i];
				if (taskCustomFieldsRow.IsCODE_VALUENull())
				{
					continue;
				}
				if (!dictionary.ContainsKey(taskCustomFieldsRow.MD_PROP_UID))
				{
					dictionary[taskCustomFieldsRow.MD_PROP_UID] = new Dictionary<Guid, object>();
				}
				Dictionary<Guid, object> dictionary2 = dictionary[taskCustomFieldsRow.MD_PROP_UID];
				if (!dictionary2.ContainsKey(taskCustomFieldsRow.CODE_VALUE))
				{
					dictionary2[taskCustomFieldsRow.CODE_VALUE] = null;
					StatusingDataSet.EnterpriseLookupTableFullValuesRow enterpriseLookupTableFullValuesRow = statusingDataSet.EnterpriseLookupTableFullValues.NewEnterpriseLookupTableFullValuesRow();
					enterpriseLookupTableFullValuesRow.MD_PROP_UID = taskCustomFieldsRow.MD_PROP_UID;
					enterpriseLookupTableFullValuesRow.CODE_VALUE = taskCustomFieldsRow.CODE_VALUE;
					if (!taskCustomFieldsRow.IsNull("LT_VALUE_DATE"))
					{
						enterpriseLookupTableFullValuesRow.LT_VALUE_DATE = (DateTime)taskCustomFieldsRow["LT_VALUE_DATE"];
					}
					if (!taskCustomFieldsRow.IsNull("LT_VALUE_DUR"))
					{
						enterpriseLookupTableFullValuesRow.LT_VALUE_DUR = (int)taskCustomFieldsRow["LT_VALUE_DUR"];
					}
					if (!taskCustomFieldsRow.IsNull("LT_VALUE_FULL"))
					{
						enterpriseLookupTableFullValuesRow.LT_VALUE_FULL = (string)taskCustomFieldsRow["LT_VALUE_FULL"];
					}
					if (!taskCustomFieldsRow.IsNull("LT_VALUE_NUM"))
					{
						enterpriseLookupTableFullValuesRow.LT_VALUE_NUM = (decimal)taskCustomFieldsRow["LT_VALUE_NUM"];
					}
					statusingDataSet.EnterpriseLookupTableFullValues.AddEnterpriseLookupTableFullValuesRow(enterpriseLookupTableFullValuesRow);
				}
			}
			if (statusingDataSet.TaskCustomFields.Columns.Contains("LT_VALUE_DATE"))
			{
				statusingDataSet.TaskCustomFields.Columns.Remove("LT_VALUE_DATE");
			}
			if (statusingDataSet.TaskCustomFields.Columns.Contains("LT_VALUE_DUR"))
			{
				statusingDataSet.TaskCustomFields.Columns.Remove("LT_VALUE_DUR");
			}
			if (statusingDataSet.TaskCustomFields.Columns.Contains("LT_VALUE_FULL"))
			{
				statusingDataSet.TaskCustomFields.Columns.Remove("LT_VALUE_FULL");
			}
			if (statusingDataSet.TaskCustomFields.Columns.Contains("LT_VALUE_NUM"))
			{
				statusingDataSet.TaskCustomFields.Columns.Remove("LT_VALUE_NUM");
			}
			for (int j = 0; j < statusingDataSet.AssnCustomFields.Count; j++)
			{
				StatusingDataSet.AssnCustomFieldsRow assnCustomFieldsRow = (StatusingDataSet.AssnCustomFieldsRow)statusingDataSet.AssnCustomFields.Rows[j];
				if (assnCustomFieldsRow.IsCODE_VALUENull())
				{
					continue;
				}
				if (!dictionary.ContainsKey(assnCustomFieldsRow.MD_PROP_UID))
				{
					dictionary[assnCustomFieldsRow.MD_PROP_UID] = new Dictionary<Guid, object>();
				}
				Dictionary<Guid, object> dictionary3 = dictionary[assnCustomFieldsRow.MD_PROP_UID];
				if (!dictionary3.ContainsKey(assnCustomFieldsRow.CODE_VALUE))
				{
					dictionary3[assnCustomFieldsRow.CODE_VALUE] = null;
					StatusingDataSet.EnterpriseLookupTableFullValuesRow enterpriseLookupTableFullValuesRow2 = statusingDataSet.EnterpriseLookupTableFullValues.NewEnterpriseLookupTableFullValuesRow();
					enterpriseLookupTableFullValuesRow2.MD_PROP_UID = assnCustomFieldsRow.MD_PROP_UID;
					enterpriseLookupTableFullValuesRow2.CODE_VALUE = assnCustomFieldsRow.CODE_VALUE;
					if (!assnCustomFieldsRow.IsNull("LT_VALUE_DATE"))
					{
						enterpriseLookupTableFullValuesRow2.LT_VALUE_DATE = (DateTime)assnCustomFieldsRow["LT_VALUE_DATE"];
					}
					if (!assnCustomFieldsRow.IsNull("LT_VALUE_DUR"))
					{
						enterpriseLookupTableFullValuesRow2.LT_VALUE_DUR = (int)assnCustomFieldsRow["LT_VALUE_DUR"];
					}
					if (!assnCustomFieldsRow.IsNull("LT_VALUE_FULL"))
					{
						enterpriseLookupTableFullValuesRow2.LT_VALUE_FULL = (string)assnCustomFieldsRow["LT_VALUE_FULL"];
					}
					if (!assnCustomFieldsRow.IsNull("LT_VALUE_NUM"))
					{
						enterpriseLookupTableFullValuesRow2.LT_VALUE_NUM = (decimal)assnCustomFieldsRow["LT_VALUE_NUM"];
					}
					statusingDataSet.EnterpriseLookupTableFullValues.AddEnterpriseLookupTableFullValuesRow(enterpriseLookupTableFullValuesRow2);
				}
			}
			if (statusingDataSet.AssnCustomFields.Columns.Contains("LT_VALUE_DATE"))
			{
				statusingDataSet.AssnCustomFields.Columns.Remove("LT_VALUE_DATE");
			}
			if (statusingDataSet.AssnCustomFields.Columns.Contains("LT_VALUE_DUR"))
			{
				statusingDataSet.AssnCustomFields.Columns.Remove("LT_VALUE_DUR");
			}
			if (statusingDataSet.AssnCustomFields.Columns.Contains("LT_VALUE_FULL"))
			{
				statusingDataSet.AssnCustomFields.Columns.Remove("LT_VALUE_FULL");
			}
			if (statusingDataSet.AssnCustomFields.Columns.Contains("LT_VALUE_NUM"))
			{
				statusingDataSet.AssnCustomFields.Columns.Remove("LT_VALUE_NUM");
			}
			for (int k = 0; k < statusingDataSet.ResourceCustomFields.Count; k++)
			{
				StatusingDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow = (StatusingDataSet.ResourceCustomFieldsRow)statusingDataSet.ResourceCustomFields.Rows[k];
				if (resourceCustomFieldsRow.IsCODE_VALUENull())
				{
					continue;
				}
				if (!dictionary.ContainsKey(resourceCustomFieldsRow.MD_PROP_UID))
				{
					dictionary[resourceCustomFieldsRow.MD_PROP_UID] = new Dictionary<Guid, object>();
				}
				Dictionary<Guid, object> dictionary4 = dictionary[resourceCustomFieldsRow.MD_PROP_UID];
				if (!dictionary4.ContainsKey(resourceCustomFieldsRow.CODE_VALUE))
				{
					dictionary4[resourceCustomFieldsRow.CODE_VALUE] = null;
					StatusingDataSet.EnterpriseLookupTableFullValuesRow enterpriseLookupTableFullValuesRow3 = statusingDataSet.EnterpriseLookupTableFullValues.NewEnterpriseLookupTableFullValuesRow();
					enterpriseLookupTableFullValuesRow3.MD_PROP_UID = resourceCustomFieldsRow.MD_PROP_UID;
					enterpriseLookupTableFullValuesRow3.CODE_VALUE = resourceCustomFieldsRow.CODE_VALUE;
					if (!resourceCustomFieldsRow.IsNull("LT_VALUE_DATE"))
					{
						enterpriseLookupTableFullValuesRow3.LT_VALUE_DATE = (DateTime)resourceCustomFieldsRow["LT_VALUE_DATE"];
					}
					if (!resourceCustomFieldsRow.IsNull("LT_VALUE_DUR"))
					{
						enterpriseLookupTableFullValuesRow3.LT_VALUE_DUR = (int)resourceCustomFieldsRow["LT_VALUE_DUR"];
					}
					if (!resourceCustomFieldsRow.IsNull("LT_VALUE_FULL"))
					{
						enterpriseLookupTableFullValuesRow3.LT_VALUE_FULL = (string)resourceCustomFieldsRow["LT_VALUE_FULL"];
					}
					if (!resourceCustomFieldsRow.IsNull("LT_VALUE_NUM"))
					{
						enterpriseLookupTableFullValuesRow3.LT_VALUE_NUM = (decimal)resourceCustomFieldsRow["LT_VALUE_NUM"];
					}
					statusingDataSet.EnterpriseLookupTableFullValues.AddEnterpriseLookupTableFullValuesRow(enterpriseLookupTableFullValuesRow3);
				}
			}
			if (statusingDataSet.ResourceCustomFields.Columns.Contains("LT_VALUE_DATE"))
			{
				statusingDataSet.ResourceCustomFields.Columns.Remove("LT_VALUE_DATE");
			}
			if (statusingDataSet.ResourceCustomFields.Columns.Contains("LT_VALUE_DUR"))
			{
				statusingDataSet.ResourceCustomFields.Columns.Remove("LT_VALUE_DUR");
			}
			if (statusingDataSet.ResourceCustomFields.Columns.Contains("LT_VALUE_FULL"))
			{
				statusingDataSet.ResourceCustomFields.Columns.Remove("LT_VALUE_FULL");
			}
			if (statusingDataSet.ResourceCustomFields.Columns.Contains("LT_VALUE_NUM"))
			{
				statusingDataSet.ResourceCustomFields.Columns.Remove("LT_VALUE_NUM");
			}
			Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, object>>> dictionary5 = new Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, object>>>();
			DataTable dataTable = statusingDataSet.Tables["TaskLocalCustomFields"];
			if (dataTable != null)
			{
				if (dataTable.Rows != null)
				{
					for (int l = 0; l < dataTable.Rows.Count; l++)
					{
						DataRow dataRow = dataTable.Rows[l];
						StatusingDataSet.TaskCustomFieldsRow taskCustomFieldsRow2 = statusingDataSet.TaskCustomFields.NewTaskCustomFieldsRow();
						taskCustomFieldsRow2.CUSTOM_FIELD_UID = (Guid)dataRow["CUSTOM_FIELD_UID"];
						if (!dataRow.IsNull("CODE_VALUE"))
						{
							taskCustomFieldsRow2.CODE_VALUE = (Guid)dataRow["CODE_VALUE"];
						}
						if (!dataRow.IsNull("DATE_VALUE"))
						{
							taskCustomFieldsRow2.DATE_VALUE = (DateTime)dataRow["DATE_VALUE"];
						}
						if (!dataRow.IsNull("DUR_FMT"))
						{
							taskCustomFieldsRow2.DUR_FMT = (byte)dataRow["DUR_FMT"];
						}
						if (!dataRow.IsNull("DUR_VALUE"))
						{
							taskCustomFieldsRow2.DUR_VALUE = (int)dataRow["DUR_VALUE"];
						}
						taskCustomFieldsRow2.FIELD_TYPE_ENUM = (byte)dataRow["FIELD_TYPE_ENUM"];
						if (!dataRow.IsNull("FLAG_VALUE"))
						{
							taskCustomFieldsRow2.FLAG_VALUE = (bool)dataRow["FLAG_VALUE"];
						}
						if (!dataRow.IsNull("INDICATOR_VALUE"))
						{
							taskCustomFieldsRow2.INDICATOR_VALUE = (int)dataRow["INDICATOR_VALUE"];
						}
						taskCustomFieldsRow2.MD_PROP_ID = (int)dataRow["MD_PROP_ID"];
						taskCustomFieldsRow2.MD_PROP_UID = (Guid)dataRow["MD_PROP_UID"];
						if (!dataRow.IsNull("NUM_VALUE"))
						{
							taskCustomFieldsRow2.NUM_VALUE = (decimal)dataRow["NUM_VALUE"];
						}
						taskCustomFieldsRow2.PROJ_UID = (Guid)dataRow["PROJ_UID"];
						taskCustomFieldsRow2.TASK_UID = (Guid)dataRow["TASK_UID"];
						if (!dataRow.IsNull("TEXT_VALUE"))
						{
							taskCustomFieldsRow2.TEXT_VALUE = (string)dataRow["TEXT_VALUE"];
						}
						statusingDataSet.TaskCustomFields.AddTaskCustomFieldsRow(taskCustomFieldsRow2);
						if (taskCustomFieldsRow2.IsCODE_VALUENull())
						{
							continue;
						}
						if (!dictionary5.ContainsKey(taskCustomFieldsRow2.PROJ_UID))
						{
							dictionary5[taskCustomFieldsRow2.PROJ_UID] = new Dictionary<Guid, Dictionary<Guid, object>>();
						}
						Dictionary<Guid, Dictionary<Guid, object>> dictionary6 = dictionary5[taskCustomFieldsRow2.PROJ_UID];
						if (!dictionary6.ContainsKey(taskCustomFieldsRow2.MD_PROP_UID))
						{
							dictionary6[taskCustomFieldsRow2.MD_PROP_UID] = new Dictionary<Guid, object>();
						}
						Dictionary<Guid, object> dictionary7 = dictionary6[taskCustomFieldsRow2.MD_PROP_UID];
						if (!dictionary7.ContainsKey(taskCustomFieldsRow2.CODE_VALUE))
						{
							dictionary7[taskCustomFieldsRow2.CODE_VALUE] = null;
							StatusingDataSet.LocalLookupTableFullValuesRow localLookupTableFullValuesRow = statusingDataSet.LocalLookupTableFullValues.NewLocalLookupTableFullValuesRow();
							localLookupTableFullValuesRow.MD_PROP_UID = taskCustomFieldsRow2.MD_PROP_UID;
							localLookupTableFullValuesRow.CODE_VALUE = taskCustomFieldsRow2.CODE_VALUE;
							localLookupTableFullValuesRow.PROJ_UID = taskCustomFieldsRow2.PROJ_UID;
							if (!dataRow.IsNull("LT_VALUE_DATE"))
							{
								localLookupTableFullValuesRow.LT_VALUE_DATE = (DateTime)dataRow["LT_VALUE_DATE"];
							}
							if (!dataRow.IsNull("LT_VALUE_DUR"))
							{
								localLookupTableFullValuesRow.LT_VALUE_DUR = (int)dataRow["LT_VALUE_DUR"];
							}
							if (!dataRow.IsNull("LT_VALUE_FULL"))
							{
								localLookupTableFullValuesRow.LT_VALUE_FULL = (string)dataRow["LT_VALUE_FULL"];
							}
							if (!dataRow.IsNull("LT_VALUE_NUM"))
							{
								localLookupTableFullValuesRow.LT_VALUE_NUM = (decimal)dataRow["LT_VALUE_NUM"];
							}
							statusingDataSet.LocalLookupTableFullValues.AddLocalLookupTableFullValuesRow(localLookupTableFullValuesRow);
						}
					}
				}
				statusingDataSet.Tables.Remove(dataTable);
			}
			dataTable = statusingDataSet.Tables["AssnLocalCustomFields"];
			if (dataTable != null)
			{
				if (dataTable.Rows != null)
				{
					for (int m = 0; m < dataTable.Rows.Count; m++)
					{
						DataRow dataRow2 = dataTable.Rows[m];
						StatusingDataSet.AssnCustomFieldsRow assnCustomFieldsRow2 = statusingDataSet.AssnCustomFields.NewAssnCustomFieldsRow();
						assnCustomFieldsRow2.CUSTOM_FIELD_UID = (Guid)dataRow2["CUSTOM_FIELD_UID"];
						if (!dataRow2.IsNull("CODE_VALUE"))
						{
							assnCustomFieldsRow2.CODE_VALUE = (Guid)dataRow2["CODE_VALUE"];
						}
						if (!dataRow2.IsNull("DATE_VALUE"))
						{
							assnCustomFieldsRow2.DATE_VALUE = (DateTime)dataRow2["DATE_VALUE"];
						}
						if (!dataRow2.IsNull("DUR_FMT"))
						{
							assnCustomFieldsRow2.DUR_FMT = (byte)dataRow2["DUR_FMT"];
						}
						if (!dataRow2.IsNull("DUR_VALUE"))
						{
							assnCustomFieldsRow2.DUR_VALUE = (int)dataRow2["DUR_VALUE"];
						}
						assnCustomFieldsRow2.FIELD_TYPE_ENUM = (byte)dataRow2["FIELD_TYPE_ENUM"];
						if (!dataRow2.IsNull("FLAG_VALUE"))
						{
							assnCustomFieldsRow2.FLAG_VALUE = (bool)dataRow2["FLAG_VALUE"];
						}
						if (!dataRow2.IsNull("INDICATOR_VALUE"))
						{
							assnCustomFieldsRow2.INDICATOR_VALUE = (int)dataRow2["INDICATOR_VALUE"];
						}
						assnCustomFieldsRow2.MD_PROP_ID = (int)dataRow2["MD_PROP_ID"];
						assnCustomFieldsRow2.MD_PROP_UID = (Guid)dataRow2["MD_PROP_UID"];
						if (!dataRow2.IsNull("NUM_VALUE"))
						{
							assnCustomFieldsRow2.NUM_VALUE = (decimal)dataRow2["NUM_VALUE"];
						}
						assnCustomFieldsRow2.PROJ_UID = (Guid)dataRow2["PROJ_UID"];
						assnCustomFieldsRow2.ASSN_UID = (Guid)dataRow2["ASSN_UID"];
						if (!dataRow2.IsNull("TEXT_VALUE"))
						{
							assnCustomFieldsRow2.TEXT_VALUE = (string)dataRow2["TEXT_VALUE"];
						}
						statusingDataSet.AssnCustomFields.AddAssnCustomFieldsRow(assnCustomFieldsRow2);
						if (assnCustomFieldsRow2.IsCODE_VALUENull())
						{
							continue;
						}
						if (!dictionary5.ContainsKey(assnCustomFieldsRow2.PROJ_UID))
						{
							dictionary5[assnCustomFieldsRow2.PROJ_UID] = new Dictionary<Guid, Dictionary<Guid, object>>();
						}
						Dictionary<Guid, Dictionary<Guid, object>> dictionary8 = dictionary5[assnCustomFieldsRow2.PROJ_UID];
						if (!dictionary8.ContainsKey(assnCustomFieldsRow2.MD_PROP_UID))
						{
							dictionary8[assnCustomFieldsRow2.MD_PROP_UID] = new Dictionary<Guid, object>();
						}
						Dictionary<Guid, object> dictionary9 = dictionary8[assnCustomFieldsRow2.MD_PROP_UID];
						if (!dictionary9.ContainsKey(assnCustomFieldsRow2.CODE_VALUE))
						{
							dictionary9[assnCustomFieldsRow2.CODE_VALUE] = null;
							StatusingDataSet.LocalLookupTableFullValuesRow localLookupTableFullValuesRow2 = statusingDataSet.LocalLookupTableFullValues.NewLocalLookupTableFullValuesRow();
							localLookupTableFullValuesRow2.MD_PROP_UID = assnCustomFieldsRow2.MD_PROP_UID;
							localLookupTableFullValuesRow2.CODE_VALUE = assnCustomFieldsRow2.CODE_VALUE;
							localLookupTableFullValuesRow2.PROJ_UID = assnCustomFieldsRow2.PROJ_UID;
							if (!dataRow2.IsNull("LT_VALUE_DATE"))
							{
								localLookupTableFullValuesRow2.LT_VALUE_DATE = (DateTime)dataRow2["LT_VALUE_DATE"];
							}
							if (!dataRow2.IsNull("LT_VALUE_DUR"))
							{
								localLookupTableFullValuesRow2.LT_VALUE_DUR = (int)dataRow2["LT_VALUE_DUR"];
							}
							if (!dataRow2.IsNull("LT_VALUE_FULL"))
							{
								localLookupTableFullValuesRow2.LT_VALUE_FULL = (string)dataRow2["LT_VALUE_FULL"];
							}
							if (!dataRow2.IsNull("LT_VALUE_NUM"))
							{
								localLookupTableFullValuesRow2.LT_VALUE_NUM = (decimal)dataRow2["LT_VALUE_NUM"];
							}
							statusingDataSet.LocalLookupTableFullValues.AddLocalLookupTableFullValuesRow(localLookupTableFullValuesRow2);
						}
					}
				}
				statusingDataSet.Tables.Remove(dataTable);
			}
			statusingDataSet.AcceptChanges();
		}
		return statusingDataSet;
	}

	private static bool HasDeadlockError(SqlException ex)
	{
		foreach (SqlError error in ex.Errors)
		{
			if (1205 == error.Number)
			{
				return true;
			}
		}
		return false;
	}

	internal StatusApprovalDataSet ReadAllStatusApprovalsForManagerTypedWithRetry(Guid manager_uid, Guid project_uid, short filter_approval, int max_depth)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				return ReadAllStatusApprovalsForManager(manager_uid, project_uid, filter_approval, max_depth);
			}
			catch (SqlException ex)
			{
				if (i >= 4 || !HasDeadlockError(ex))
				{
					throw;
				}
				Thread.Sleep(10);
			}
		}
		return null;
	}

	internal StatusApprovalDataSet ReadAllStatusApprovalsForManagerNoTasksTypedWithRetry(Guid manager_uid, Guid project_uid, short filter_approval)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				return ReadAllStatusApprovalsForManagerNoTasks(manager_uid, project_uid, filter_approval);
			}
			catch (SqlException ex)
			{
				if (i >= 4 || !HasDeadlockError(ex))
				{
					throw;
				}
				Thread.Sleep(10);
			}
		}
		return null;
	}

	internal int StatusApprovalSetPendingWithRetry(string uid_list, Guid job_uid, Guid res_uid, string ASSN_TRANS_COMMENT)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				return StatusApprovalSetPending(uid_list, job_uid, res_uid, ASSN_TRANS_COMMENT);
			}
			catch (SqlException ex)
			{
				if (i >= 4 || !HasDeadlockError(ex))
				{
					throw;
				}
				Thread.Sleep(10);
			}
		}
		return -1;
	}

	internal DataSet ReadDelegatedAssignmentsForRejection(string assn_uids)
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadDelegatedAssignmentsForRejection", DAL.SubDal.CreateStoredProcedureParameter("@assn_uids", assn_uids, DbType.String, ParameterDirection.Input));
		return dataSet;
	}

	internal int UpdateStatusApprovalForManagerWithRetry(Guid MANAGER_UID, Guid ASSN_UID, Guid ASSN_TRANS_UID, short ASSN_TRANS_ACTION_ENUM)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				return UpdateStatusApprovalForManager(MANAGER_UID, ASSN_UID, ASSN_TRANS_UID, ASSN_TRANS_ACTION_ENUM);
			}
			catch (SqlException ex)
			{
				if (i >= 4 || !HasDeadlockError(ex))
				{
					throw;
				}
				Thread.Sleep(10);
			}
		}
		return -1;
	}

	internal StatusApprovalDataSet ReadStatusApprovalHistoryTypedWithRetry(Guid project_uid, Guid manager_uid, int assn_trans_state_enum1, int assn_trans_state_enum2, bool manager_only, DateTime? start_date, DateTime? end_date, int lcid)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				return ReadStatusApprovalHistoryTyped(project_uid, manager_uid, assn_trans_state_enum1, assn_trans_state_enum2, manager_only, start_date, end_date, lcid);
			}
			catch (SqlException ex)
			{
				if (i >= 4 || !HasDeadlockError(ex))
				{
					throw;
				}
				Thread.Sleep(10);
			}
		}
		return null;
	}

	internal void SubmitAssignmentNoResultWithRetry(Guid p0, Guid p1, Guid p2, byte[] p3, byte[] p4, string p5)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				SubmitAssignment(p0, p1, p2, p3, p4, p5);
				break;
			}
			catch (SqlException ex)
			{
				if (i >= 4 || !HasDeadlockError(ex))
				{
					throw;
				}
				Thread.Sleep(10);
			}
		}
	}

	internal void GetTemporalGroupingDataRange(DateTime referenceTime, out DateTime afterCurrentPeriod, out DateTime afterNearFuture)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ReferenceTime", referenceTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@AfterCurrentPeriod", SqlDbType.DateTime, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@AfterNearFuture", SqlDbType.DateTime, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_GetTemporalGroupingDataRange", sqlParameter, sqlParameter2, sqlParameter3);
		if (sqlParameter2.Value != DBNull.Value)
		{
			afterCurrentPeriod = (DateTime)sqlParameter2.Value;
		}
		else
		{
			afterCurrentPeriod = DateTime.MinValue;
		}
		if (sqlParameter3.Value != DBNull.Value)
		{
			afterNearFuture = (DateTime)sqlParameter3.Value;
		}
		else
		{
			afterNearFuture = DateTime.MinValue;
		}
	}

	internal ExchangeProfileDataSet ReadUsersExchangeProfile(Guid[] resGuids)
	{
		ExchangeProfileDataSet exchangeProfileDataSet = null;
		exchangeProfileDataSet = new ExchangeProfileDataSet();
		string objectValue = PSDBUtility.GuidArrayToCommaDelimitedString(resGuids);
		FillTypedDataSet(exchangeProfileDataSet, new string[1] { "Profile" }, "MSP_ExchangeSync_ReadUsersExchangeProfile", DAL.SubDal.CreateStoredProcedureParameter("@res_uids", objectValue, DbType.String, ParameterDirection.Input));
		return exchangeProfileDataSet;
	}

	internal ExchangeSyncDataSet ReadUserTasksForExchangeSync(Guid resGuid)
	{
		ExchangeSyncDataSet exchangeSyncDataSet = null;
		exchangeSyncDataSet = new ExchangeSyncDataSet();
		FillTypedDataSet(exchangeSyncDataSet, new string[5] { "Projects", "Assignments", "ExchangeCache", "ExchangeSubscription", "AssignmentTransactionComments" }, "MSP_ExchangeSync_ReadTasksWithTransactionComments", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resGuid, DbType.Guid, ParameterDirection.Input));
		return exchangeSyncDataSet;
	}

	internal ExchangeSyncDataSet ReadUserTasksForExchangeSyncByAssnUids(List<Guid> assnUids)
	{
		ExchangeSyncDataSet exchangeSyncDataSet = new ExchangeSyncDataSet();
		StringBuilder sbQueryArg = new StringBuilder();
		int i = 0;
		assnUids.ForEach(delegate(Guid assnUid)
		{
			if (0 < i)
			{
				sbQueryArg.Append(",");
			}
			i++;
			sbQueryArg.Append(assnUid);
		});
		FillTypedDataSet(exchangeSyncDataSet, new string[5] { "Projects", "Assignments", "ExchangeCache", "ExchangeSubscription", "AssignmentTransactionComments" }, "MSP_ExchangeSync_ReadTasksByAssnIds", DAL.SubDal.CreateStoredProcedureParameter("@assnIds", sbQueryArg.ToString(), DbType.String, ParameterDirection.Input));
		return exchangeSyncDataSet;
	}

	internal ExchangeCacheDataSet ReadMsxCacheByAssnUids(List<Guid> assnUids)
	{
		ExchangeCacheDataSet exchangeCacheDataSet = new ExchangeCacheDataSet();
		StringBuilder sbQueryArg = new StringBuilder();
		int i = 0;
		assnUids.ForEach(delegate(Guid assnUid)
		{
			if (0 < i)
			{
				sbQueryArg.Append(",");
			}
			i++;
			sbQueryArg.Append(assnUid);
		});
		FillTypedDataSet(exchangeCacheDataSet, new string[1] { "ExchangeCache" }, "MSP_ExchangeSync_ReadCacheByAssnUids", DAL.SubDal.CreateStoredProcedureParameter("@assnUids", sbQueryArg.ToString(), DbType.String, ParameterDirection.Input));
		return exchangeCacheDataSet;
	}

	internal void DisableExchangeSyncForResources(List<Guid> resourceUids)
	{
		StringBuilder sbQueryArg = new StringBuilder();
		int i = 0;
		resourceUids.ForEach(delegate(Guid resourceUid)
		{
			if (0 < i)
			{
				sbQueryArg.Append(",");
			}
			i++;
			sbQueryArg.Append(resourceUid);
		});
		ExecuteStoredProcedureNoResult("MSP_ExchangeSync_DisableExchangeSyncForResources", DAL.SubDal.CreateStoredProcedureParameter("@resourceUids", sbQueryArg.ToString(), DbType.String, ParameterDirection.Input));
	}

	internal void DeleteExchangeCacheEntriesLocal(ExchangeCacheDataSet cacheDataSet)
	{
		StringBuilder sbQueryArg = new StringBuilder();
		int i = 0;
		(from row in cacheDataSet.ExchangeCache.Rows.OfType<ExchangeCacheDataSet.ExchangeCacheRow>()
			select new { row.ASSN_UID }).ToList().ForEach(assnUid =>
		{
			if (0 < i)
			{
				sbQueryArg.Append(",");
			}
			i++;
			sbQueryArg.AppendFormat("{0}", assnUid);
		});
		ExecuteStoredProcedureNoResult("MSP_ExchangeSync_DeleteExchangeCacheEntries", DAL.SubDal.CreateStoredProcedureParameter("@assnUids", sbQueryArg.ToString(), DbType.String, ParameterDirection.Input));
	}

	internal int UpdateExchangeSyncSubscription(Guid resGuid, string subscriptionId, string exchangeUrl, string subscriptionRootFolder, string watermark)
	{
		return ExecuteStoredProcedureNoResult("MSP_ExchangeSync_UpdateExchangeSyncSubscription", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@subscription_id", subscriptionId, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@exchange_url", exchangeUrl, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@subscription_root_folder", subscriptionRootFolder, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@watermark", watermark, DbType.String, ParameterDirection.Input));
	}

	internal DataSet ReadExchangeSyncSubscription(string subscriptionId)
	{
		return ExecuteStoredProcedureDataSet("MSP_ExchangeSync_ReadExchangeSyncSubscription", DAL.SubDal.CreateStoredProcedureParameter("@subscription_id", subscriptionId, DbType.String, ParameterDirection.Input));
	}

	internal DataSet GetUsersForPublishSyncing(Guid projGuid)
	{
		return ExecuteStoredProcedureDataSet("MSP_ExchangeSync_GetUsersForPublishSyncing", DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projGuid, DbType.Guid, ParameterDirection.Input));
	}

	internal ExchangePullTasksDataSet ReadUserTasksForExchangePull(Guid resGuid)
	{
		ExchangePullTasksDataSet exchangePullTasksDataSet = null;
		exchangePullTasksDataSet = new ExchangePullTasksDataSet();
		FillTypedDataSet(exchangePullTasksDataSet, new string[1] { "PullTasks" }, "MSP_ExchangeSync_PullTasks", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resGuid, DbType.Guid, ParameterDirection.Input));
		return exchangePullTasksDataSet;
	}

	internal ExchangePullTasksDataSet UpdateSavedAssignmentWithMsxID(Guid assnUid, string ewsId)
	{
		ExchangePullTasksDataSet exchangePullTasksDataSet = null;
		exchangePullTasksDataSet = new ExchangePullTasksDataSet();
		FillTypedDataSet(exchangePullTasksDataSet, new string[1] { "PullTasks" }, "MSP_ExchangeSync_UpdateAssignmentsSavedWithMsxId", DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", assnUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("ews_id", ewsId, DbType.String, ParameterDirection.Input));
		return exchangePullTasksDataSet;
	}

	internal ExchangeCacheDataSet GetOrphanedExchangeIds(Guid resGuid)
	{
		ExchangeCacheDataSet exchangeCacheDataSet = null;
		exchangeCacheDataSet = new ExchangeCacheDataSet();
		FillTypedDataSet(exchangeCacheDataSet, new string[1] { "ExchangeCache" }, "MSP_ExchangeSync_GetOrphanedExchangeIds", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resGuid, DbType.Guid, ParameterDirection.Input));
		return exchangeCacheDataSet;
	}

	internal ExchangeCacheDataSet GetAssignmentDataByAssnUid(Guid assnUid)
	{
		ExchangeCacheDataSet exchangeCacheDataSet = null;
		exchangeCacheDataSet = new ExchangeCacheDataSet();
		FillTypedDataSet(exchangeCacheDataSet, new string[1] { "ExchangeCache" }, "MSP_ExchangeSync_GetAssignmentDataByAssnUid", DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", assnUid, DbType.Guid, ParameterDirection.Input));
		return exchangeCacheDataSet;
	}

	internal ExchangeCacheDataSet GetAssignmentDataByResourceUid(Guid resourceUid)
	{
		ExchangeCacheDataSet exchangeCacheDataSet = null;
		exchangeCacheDataSet = new ExchangeCacheDataSet();
		FillTypedDataSet(exchangeCacheDataSet, new string[2] { "ExchangeCache", "ExchangeSubscription" }, "MSP_ExchangeSync_GetAssignmentDataByResUid", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resourceUid, DbType.Guid, ParameterDirection.Input));
		return exchangeCacheDataSet;
	}

	internal int UpdateUserExchangeServer(Guid resGuid, string serverUrl)
	{
		return ExecuteStoredProcedureNoResult("MSP_ExchangeSync_UpdateUserExchangeServer", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@server_url", (serverUrl == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)serverUrl), DbType.String, ParameterDirection.Input));
	}

	internal int MarkAssignmentsForExchange(List<Guid> assnUids, bool needSync)
	{
		if (assnUids.Count == 0)
		{
			return 0;
		}
		StringBuilder sbQueryArg = new StringBuilder();
		int i = 0;
		assnUids.ForEach(delegate(Guid assnUid)
		{
			if (0 < i)
			{
				sbQueryArg.Append(",");
			}
			i++;
			sbQueryArg.AppendFormat("{0}", assnUid);
		});
		return ExecuteStoredProcedureNoResult("MSP_ExchangeSync_MarkAssignmentsForExchange", DAL.SubDal.CreateStoredProcedureParameter("@assn_uids", sbQueryArg.ToString(), DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@ews_sync_value", needSync ? 1 : 0, DbType.Int32, ParameterDirection.Input));
	}

	internal int MarkAssignmentsForExchangeByResource(Guid resourceUid, bool needSync)
	{
		return ExecuteStoredProcedureNoResult("MSP_ExchangeSync_MarkAssignmentsForExchangeByResource", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resourceUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@ews_sync_value", needSync ? 1 : 0, DbType.Int32, ParameterDirection.Input));
	}

	internal List<TaskItemAndParentFolderId> GetEwsIdsForExchangePull(List<Guid> assnUids)
	{
		List<TaskItemAndParentFolderId> list = new List<TaskItemAndParentFolderId>();
		if (assnUids.Count == 0)
		{
			return list;
		}
		StringBuilder sbQueryArg = new StringBuilder();
		int i = 0;
		assnUids.ForEach(delegate(Guid assnUid)
		{
			if (0 < i)
			{
				sbQueryArg.Append(",");
			}
			i++;
			sbQueryArg.AppendFormat("{0}", assnUid);
		});
		IProjectServerDataReader projectServerDataReader = null;
		try
		{
			projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_ExchangeSync_GetEwsIdsByAssnUids", DAL.SubDal.CreateStoredProcedureParameter("@assnUids", sbQueryArg.ToString(), DbType.String, ParameterDirection.Input));
			while (projectServerDataReader.Read())
			{
				TaskItemAndParentFolderId taskItemAndParentFolderId = new TaskItemAndParentFolderId();
				taskItemAndParentFolderId.SyncDirection = SyncDirection.ToExchange;
				taskItemAndParentFolderId.TaskItemId = (projectServerDataReader.IsDBNull(0) ? string.Empty : projectServerDataReader.GetString(0));
				taskItemAndParentFolderId.FolderId = (projectServerDataReader.IsDBNull(1) ? string.Empty : projectServerDataReader.GetString(1));
				taskItemAndParentFolderId.ItemUpdate = ItemUpdate.Irrelevant;
				taskItemAndParentFolderId.SubscriptionId = string.Empty;
				taskItemAndParentFolderId.Watermark = string.Empty;
				taskItemAndParentFolderId.AssnUid = projectServerDataReader.GetGuid(2);
				TaskItemAndParentFolderId item = taskItemAndParentFolderId;
				list.Add(item);
			}
			return list;
		}
		finally
		{
			projectServerDataReader.Dispose();
		}
	}

	internal ExchangeSyncDataSet ReadMissingProjectInformation(List<Guid> projectUids)
	{
		if (projectUids.Count == 0)
		{
			return null;
		}
		StringBuilder sbQueryArg = new StringBuilder();
		int i = 0;
		projectUids.ForEach(delegate(Guid projectUid)
		{
			if (0 < i)
			{
				sbQueryArg.Append(",");
			}
			i++;
			sbQueryArg.AppendFormat("{0}", projectUid);
		});
		ExchangeSyncDataSet exchangeSyncDataSet = new ExchangeSyncDataSet();
		FillTypedDataSet(exchangeSyncDataSet, new string[1] { "Projects" }, "MSP_ExchangeSync_ReadProjectInfo", DAL.SubDal.CreateStoredProcedureParameter("@projUids", sbQueryArg.ToString(), DbType.String, ParameterDirection.Input));
		return exchangeSyncDataSet;
	}

	internal void UpdateTempStatusingExchangeCache(ExchangeSyncDataSet ds)
	{
		if (ds.Assignments.Count > 0)
		{
			UpdateDataTable(_StatusingExchangeTempCacheTableInfo, ds.Assignments);
		}
	}

	internal void UpdateStatusingExchangeCache(ExchangeCacheDataSet ds)
	{
		if (ds.ExchangeCache.Rows.Count > 0)
		{
			UpdateDataTable(_StatusingExchangeCacheTableInfo, ds.ExchangeCache);
		}
	}

	internal int RemoveExchangeIdMapping(Guid assnUid)
	{
		return ExecuteStoredProcedureNoResult("MSP_ExchangeSync_RemoveExchangeIdMapping", DAL.SubDal.CreateStoredProcedureParameter("@assn_uid", assnUid, DbType.Guid, ParameterDirection.Input));
	}

	internal int RemoveExchangeIdMappings(string assnUids)
	{
		return ExecuteStoredProcedureNoResult("MSP_ExchangeSync_RemoveExchangeIdMappings", DAL.SubDal.CreateStoredProcedureParameter("@assn_uids", assnUids, DbType.String, ParameterDirection.Input));
	}

	internal void DeleteExchangeSubscription(Guid resourceUid)
	{
		if (!(Guid.Empty == resourceUid))
		{
			ExecuteStoredProcedureNoResult("MSP_ExchangeSync_DeleteExchangeSubscription", DAL.SubDal.CreateStoredProcedureParameter("@resourceUid", resourceUid, DbType.Guid, ParameterDirection.Input));
		}
	}

	internal void DeleteExchangeSubscriptionsAndCacheEntriesByResourceUid(Guid resourceUid)
	{
		if (!(Guid.Empty == resourceUid))
		{
			ExecuteStoredProcedureNoResult("MSP_ExchangeSync_DeleteExchangeSubscriptionsByResourceUid", DAL.SubDal.CreateStoredProcedureParameter("@resourceUid", resourceUid, DbType.Guid, ParameterDirection.Input));
		}
	}

	internal void DeleteExchangeSubscriptionByRootFolderId(string folderId)
	{
		ExecuteStoredProcedureNoResult("MSP_ExchangeSync_DeleteExchangeSubscriptionByRootFolder", DAL.SubDal.CreateStoredProcedureParameter("@subscription_root_folder", folderId, DbType.String, ParameterDirection.Input));
	}

	internal ExchangeSyncDataSet ReadExchangeSubscriptionByResourceAndUrl(Guid resourceUid, string ewsUrl)
	{
		ExchangeSyncDataSet exchangeSyncDataSet = new ExchangeSyncDataSet();
		FillTypedDataSet(exchangeSyncDataSet, new string[1] { "ExchangeSubscription" }, "MSP_ExchangeSync_ReadExchangeSubscriptionByResourceAndUrl", DAL.SubDal.CreateStoredProcedureParameter("@resourceUid", resourceUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("ewsUrl", ewsUrl, DbType.String, ParameterDirection.Input));
		return exchangeSyncDataSet;
	}

	internal Dictionary<string, Guid> ReadTaskIdToAssnUidMap(Guid resUid)
	{
		IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_ExchangeSync_ReadTaskIdToAssnUidMap", DAL.SubDal.CreateStoredProcedureParameter("res_uid", resUid, DbType.Guid, ParameterDirection.Input));
		Dictionary<string, Guid> dictionary = new Dictionary<string, Guid>();
		try
		{
			while (projectServerDataReader.Read())
			{
				dictionary.Add((string)projectServerDataReader["EWS_ID"], (Guid)projectServerDataReader["ASSN_UID"]);
			}
			return dictionary;
		}
		finally
		{
			projectServerDataReader.Dispose();
		}
	}

	internal void UpdateExchangeResourceEWSUrl(ResourceDataSet resources)
	{
		if (resources == null || resources.Resources == null || resources.Resources.Rows.Count == 0)
		{
			return;
		}
		foreach (ResourceDataSet.ResourcesRow resource in resources.Resources)
		{
			if (DataRowState.Modified == resource.RowState)
			{
				ExecuteStoredProcedureNoResult("MSP_ExchangeSync_UpdateResourceEWSUrl", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resource.RES_UID, DbType.Guid, ParameterDirection.Input), (!resource.IsRES_EXCHANGE_EWS_URLNull()) ? DAL.SubDal.CreateStoredProcedureParameter("@res_exchange_ews_url", resource.RES_EXCHANGE_EWS_URL, DbType.String, ParameterDirection.Input) : DAL.SubDal.CreateStoredProcedureParameter("@res_exchange_ews_url", DBNull.Value, DbType.String, ParameterDirection.Input));
			}
		}
	}

	public DataSet ReadStatusIncremental(ExistingAssignmentInfo[] assignments, Guid resId)
	{
		return ReadStatusIncremental(ToIncrementalAssignmentUdtRecordEnumerable(assignments), resId);
	}

	private IEnumerable<IncrementalAssignmentUdtRecord> ToIncrementalAssignmentUdtRecordEnumerable(ExistingAssignmentInfo[] assignments)
	{
		IncrementalAssignmentUdtRecord incrementalAssignmentUdt = new IncrementalAssignmentUdtRecord();
		try
		{
			foreach (ExistingAssignmentInfo existingAssignment in assignments)
			{
				incrementalAssignmentUdt.AssignmentUID = existingAssignment.AssignmentUid;
				incrementalAssignmentUdt.LastProjectRevision = existingAssignment.LastProjectRevision;
				incrementalAssignmentUdt.LastStatusRevision = existingAssignment.LastStatusingRevision;
				yield return incrementalAssignmentUdt;
			}
		}
		finally
		{
		}
	}

	internal ResourceDataSet ReadResourcesForUrlRefresh()
	{
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_ExchangeSync_ReadResourcesForUrlRefresh");
		return resourceDataSet;
	}

	internal ExchangeSyncDataSet ReadExchangeSubscriptions()
	{
		ExchangeSyncDataSet exchangeSyncDataSet = null;
		exchangeSyncDataSet = new ExchangeSyncDataSet();
		FillTypedDataSet((DataSet)exchangeSyncDataSet, new string[1] { "ExchangeSubscription" }, "MSP_ExchangeSync_ReadSubscriptions", (SqlParameter[])null);
		return exchangeSyncDataSet;
	}

	internal int UpdateExchangeSubscriptionWatermark(string subscripionId, string watermark)
	{
		return ExecuteStoredProcedureNoResult("MSP_ExchangeSync_UpdateSubscriptionWatermark", DAL.SubDal.CreateStoredProcedureParameter("@subscriptionId", subscripionId, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@watermark", watermark, DbType.String, ParameterDirection.Input));
	}

	internal ExchangeCacheDataSet ReadCacheByProjectUid(Guid projectUid)
	{
		ExchangeCacheDataSet exchangeCacheDataSet = null;
		exchangeCacheDataSet = new ExchangeCacheDataSet();
		FillTypedDataSet(exchangeCacheDataSet, new string[1] { "ExchangeCache" }, "MSP_ExchangeSync_ReadCacheByProjectUid", DAL.SubDal.CreateStoredProcedureParameter("@projectUid", projectUid, DbType.Guid, ParameterDirection.Input));
		return exchangeCacheDataSet;
	}

	internal Guid ReadProjectUidForMsxFolderId(string exchangeFolderId)
	{
		if (string.IsNullOrEmpty(exchangeFolderId))
		{
			return Guid.Empty;
		}
		Guid result = Guid.Empty;
		IProjectServerDataReader projectServerDataReader = null;
		try
		{
			projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_ExchangeSync_GetProjectUidForMsxFolderId", DAL.SubDal.CreateStoredProcedureParameter("@ews_folderid", exchangeFolderId, DbType.String, ParameterDirection.Input));
			while (projectServerDataReader.Read())
			{
				result = projectServerDataReader.GetGuid(0);
			}
			return result;
		}
		finally
		{
			projectServerDataReader.Dispose();
		}
	}

	internal void BuildTaskHierarchy(Guid projectUid, Guid taskUid)
	{
		List<SqlParameter> list = new List<SqlParameter>();
		list.Add(DAL.SubDal.CreateStoredProcedureParameter("@ProjectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
		if (taskUid != Guid.Empty)
		{
			list.Add(DAL.SubDal.CreateStoredProcedureParameter("@TaskUid", taskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
		}
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_Statusing_BuildTaskHierarchy", list.ToArray());
	}

	internal string ReadResourceAccount(Guid resourceUid)
	{
		if (resourceUid == Guid.Empty)
		{
			throw new ArgumentNullException("resourceUid");
		}
		return (string)ExecuteStoredProcedureScalar("MSP_ExchangeSync_ReadResourceAccount", DAL.SubDal.CreateStoredProcedureParameter("@resourceUid", resourceUid, DbType.Guid, ParameterDirection.Input));
	}

	internal StatusTransactionDataSet ReadTransactionsByAssnUids(ISet<Guid> assignmentUids, IEnumerable<int> assignmentTransState = null)
	{
		StatusTransactionDataSet statusTransactionDataSet = new StatusTransactionDataSet();
		HashSet<int> hashSet = new HashSet<int>();
		hashSet = ((assignmentTransState == null || assignmentTransState.Count() <= 0) ? new HashSet<int>() : assignmentTransState.ToSet());
		return ReadTransactions(assignmentUids, hashSet);
	}

	public new DataSet ExportAssignmentsHistoryUserDataList(Guid resUid)
	{
		if (SplitUserDataForExportDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportAssignmentsHistoryUserDataList(resUid);
		}
		string cmdText = "\r\n    DECLARE @transactionList pjpub.UniqueGuidArray\r\n    INSERT INTO @transactionList(Item)\r\n    SELECT \r\n        TR.ASSN_TRANS_UID\r\n    FROM \r\n        pjpub.MSP_TVF_ASSIGNMENT_TRANSACTIONS_#NOLOCK(@siteId) as TR\r\n    WHERE\r\n        TR.ASSN_TRANS_APPROVER_RES_UID=@res_uid \r\n        OR TR.ASSN_TRANS_DELEGATEE_RES_UID=@res_uid\r\n        OR TR.ASSN_TRANS_SUBMITTER_RES_UID=@res_uid\r\n    ORDER BY\r\n        TR.CREATED_DATE\r\n        \r\n    SELECT Item FROM @transactionList\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		return dataSet;
	}

	public new DataSet ExportAssignmentsHistoryUserDataDetails(ISet<Guid> transactionList)
	{
		if (SplitUserDataForExportDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportAssignmentsHistoryUserDataDetails(transactionList);
		}
		string cmdText = "\r\n    SELECT\r\n    TR.ASSN_TRANS_UID as TransactionUid,\r\n    CASE \r\n        WHEN TR.ASSN_TRANS_STATE_ENUM = 0 THEN 'Saved'\r\n        WHEN TR.ASSN_TRANS_STATE_ENUM = 1 THEN 'Submitted'\r\n        WHEN TR.ASSN_TRANS_STATE_ENUM = 2 THEN 'InProgress'\r\n        WHEN TR.ASSN_TRANS_STATE_ENUM = 3 THEN 'ApplySuccessful'\r\n        WHEN TR.ASSN_TRANS_STATE_ENUM = 4 THEN 'ApplyFailed'\r\n    END as State,\r\n    TR.ASSN_TRANS_TYPE_ENUM,\r\n    CASE \r\n        WHEN TR.ASSN_TRANS_TYPE_ENUM = 0 THEN 'Update'\r\n        WHEN TR.ASSN_TRANS_TYPE_ENUM = 1 THEN 'Decline'\r\n        WHEN TR.ASSN_TRANS_TYPE_ENUM = 2 THEN 'CreateTask'\r\n        WHEN TR.ASSN_TRANS_TYPE_ENUM = 3 THEN 'Delegate'\r\n        WHEN TR.ASSN_TRANS_TYPE_ENUM = 4 THEN 'CreateAssignment'\r\n        WHEN TR.ASSN_TRANS_TYPE_ENUM = 5 THEN 'TeamDelegate'\r\n        WHEN TR.ASSN_TRANS_TYPE_ENUM = 6 THEN 'DeleteTask' \r\n        WHEN TR.ASSN_TRANS_TYPE_ENUM = 7 THEN 'DeleteAssignment'\r\n    END as UpdateType, \r\n    CASE \r\n        WHEN TR.ASSN_TRANS_ACTION_ENUM = 0 THEN 'None'\r\n        WHEN TR.ASSN_TRANS_ACTION_ENUM = 1 THEN 'Approved'\r\n        WHEN TR.ASSN_TRANS_ACTION_ENUM = 2 THEN 'Rejected'\r\n    END as ApprovalType ,\r\n    CASE \r\n        WHEN TR.ASSN_TRANS_ERROR_ENUM = 0 THEN 'Applied'\r\n        WHEN TR.ASSN_TRANS_ERROR_ENUM = 1 THEN 'Undefined'\r\n        WHEN TR.ASSN_TRANS_ERROR_ENUM = 2 THEN 'Conflict'\r\n        WHEN TR.ASSN_TRANS_ERROR_ENUM = 3 THEN 'ProjectDeleted'\r\n        WHEN TR.ASSN_TRANS_ERROR_ENUM = 4 THEN 'InvalidUpdate'\r\n        WHEN TR.ASSN_TRANS_ERROR_ENUM = 5 THEN 'InternalError'\r\n        WHEN TR.ASSN_TRANS_ERROR_ENUM = 10 THEN 'IgnorableErrorStart' \r\n        WHEN TR.ASSN_TRANS_ERROR_ENUM = 11 THEN 'SchedulingError'\r\n    END as ErrorStatus,\r\n    TR.ASSN_TRANS_DELEGATEE_RES_UID as DelegateeUid,\r\n    R1.RES_NAME AS DelegateeName,\r\n    TR.ASSN_TRANS_SUBMITTER_RES_UID as SubmitterUid,\r\n    R.RES_NAME as SubmitterName,\r\n    TR.ASSN_TRANS_APPROVER_RES_UID as ApproverUid,\r\n    R.RES_NAME as ApproverName,\r\n    TR.ASSN_TRANS_DELEGATE_DATE as ReassignDate,\r\n    TR.ASSN_TRANS_UPDATE_DATE as UpdateDate,\r\n    TR.ASSN_TRANS_SUBMIT_DATE as SubmittedDate,\r\n    TR.CREATED_DATE as CreatedDate,\r\n    TR.MOD_DATE as ModifiedDate,\r\n    TR.ASSN_UID as AssignmentUid,\r\n    TR.TASK_UID as StatusAssignmentTaskUid,\r\n    TR.PROJ_UID as ProjectUid,\r\n    P.PROJ_NAME as ProjectName,\r\n    TR.TASK_PUBLISHED_UID as TaskUid,\r\n    TSAV.TASK_NAME as TaskName,\r\n    TR.ASSN_CHANGE_DATA,\r\n    TR.TASK_CHANGE_DATA\r\n    FROM \r\n        pjpub.MSP_TVF_ASSIGNMENT_TRANSACTIONS_#NOLOCK(@siteId) TR\r\n    INNER JOIN @transactionList T \r\n        ON TR.ASSN_TRANS_UID=T.Item\r\n    LEFT OUTER JOIN pjpub.MSP_TVF_TASKS_SAVED_#NOLOCK(@siteId) TSAV \r\n        ON TR.TASK_PUBLISHED_UID= TSAV.TASK_PUBLISHED_UID AND TR.PROJ_UID=TSAV.PROJ_UID AND TSAV.TASK_UID=TSAV.TASK_PUBLISHED_UID\r\n    LEFT OUTER JOIN pjpub.MSP_TVF_PROJECTS_#NOLOCK(@siteId) P\r\n        ON TR.PROJ_UID=P.PROJ_UID\r\n    LEFT OUTER JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) R\r\n        ON TR.ASSN_TRANS_SUBMITTER_RES_UID = R.RES_UID\r\n    LEFT OUTER JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) R1\r\n        ON TR.ASSN_TRANS_DELEGATEE_RES_UID = R1.RES_UID\r\n    LEFT OUTER JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) R2\r\n        ON TR.ASSN_TRANS_APPROVER_RES_UID = R2.RES_UID\r\n\r\n    SELECT TC.ASSN_TRANS_COMMENT_UID as CommentUid,\r\n    TC.ASSN_TRANS_UID as TransactionUid,\r\n    CASE \r\n        WHEN TC.ASSN_TRANS_COMMENT_TYPE_ENUM = 0 THEN 'Submitted'\r\n        WHEN TC.ASSN_TRANS_COMMENT_TYPE_ENUM = 1 THEN 'Approved'\r\n        WHEN TC.ASSN_TRANS_COMMENT_TYPE_ENUM = 2 THEN 'Rejected'\r\n    END as CommentType,\r\n    TC.ASSN_TRANS_AUTHOR_RES_UID as AuthorUid,\r\n    R.RES_NAME as AuthorName,\r\n    TC.ASSN_TRANS_COMMENT as Comment,\r\n    TC.ASSN_TRANS_DATE_ENTERED as DateEntered,\r\n    TC.CREATED_DATE as CommentCreatedDate,\r\n    TC.MOD_DATE as CommentModifiedDate\r\n    FROM \r\n        pjpub.MSP_TVF_ASSIGNMENT_TRANSACTIONS_COMMENTS_#NOLOCK(@siteId) TC\r\n    INNER JOIN @transactionList T ON TC.ASSN_TRANS_UID = T.Item\r\n    LEFT OUTER JOIN \r\n        pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) R ON TC.ASSN_TRANS_AUTHOR_RES_UID = R.RES_UID\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(CreateStoredProcedureTableParameter("@transactionList", DAL.SubDal.IEnumerableToSqlDataRecords(transactionList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		dataSet.Tables[0].TableName = "Transactions";
		dataSet.Tables[1].TableName = "TransactionsComments";
		return dataSet;
	}
}
