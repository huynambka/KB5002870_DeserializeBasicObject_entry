using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class SecurityDalBase : DAL.SubDal
{
	public class SPGroupSummaryUdtRecord
	{
		internal int WSEC_GRP_SPGROUPID;

		internal string WSEC_GRP_NAME;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<SPGroupSummaryUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("WSEC_GRP_SPGROUPID", SqlDbType.Int), new SqlMetaData("WSEC_GRP_NAME", SqlDbType.NVarChar, 1000L));
			foreach (SPGroupSummaryUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.WSEC_GRP_SPGROUPID, udtRecord.WSEC_GRP_NAME);
				yield return sqlRecord;
			}
		}
	}

	public class SPGroupMembersUdtRecord
	{
		internal int WSEC_GRP_SPGROUPID;

		internal string ENCODED_CLAIM;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<SPGroupMembersUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("WSEC_GRP_SPGROUPID", SqlDbType.Int), new SqlMetaData("ENCODED_CLAIM", SqlDbType.NVarChar, 1000L));
			foreach (SPGroupMembersUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.WSEC_GRP_SPGROUPID, udtRecord.ENCODED_CLAIM);
				yield return sqlRecord;
			}
		}
	}

	public class SPGroupLinkInfoUdtRecord
	{
		internal Guid WSEC_GRP_UID;

		internal int WSEC_GRP_SPGROUPID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<SPGroupLinkInfoUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("WSEC_GRP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("WSEC_GRP_SPGROUPID", SqlDbType.Int));
			foreach (SPGroupLinkInfoUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.WSEC_GRP_UID, udtRecord.WSEC_GRP_SPGROUPID);
				yield return sqlRecord;
			}
		}
	}

	public class ProjectSiteSPGroupAssociationsUdtRecord
	{
		internal Guid WEB_ID;

		internal int? OWNER_SPGROUPID;

		internal int? MEMBER_SPGROUPID;

		internal int? VISITOR_SPGROUPID;

		internal Guid CAT_UID;

		internal Guid? OWNER_REL_UID;

		internal Guid? MEMBER_REL_UID;

		internal Guid? VISITOR_REL_UID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<ProjectSiteSPGroupAssociationsUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("WEB_ID", SqlDbType.UniqueIdentifier), new SqlMetaData("OWNER_SPGROUPID", SqlDbType.Int), new SqlMetaData("MEMBER_SPGROUPID", SqlDbType.Int), new SqlMetaData("VISITOR_SPGROUPID", SqlDbType.Int), new SqlMetaData("CAT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("OWNER_REL_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MEMBER_REL_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("VISITOR_REL_UID", SqlDbType.UniqueIdentifier));
			foreach (ProjectSiteSPGroupAssociationsUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.WEB_ID, udtRecord.OWNER_SPGROUPID, udtRecord.MEMBER_SPGROUPID, udtRecord.VISITOR_SPGROUPID, udtRecord.CAT_UID, udtRecord.OWNER_REL_UID, udtRecord.MEMBER_REL_UID, udtRecord.VISITOR_REL_UID);
				yield return sqlRecord;
			}
		}
	}

	public class SPGroupCategoryRelationUdtRecord
	{
		internal int SPGROUPID;

		internal Guid CAT_UID;

		internal Guid REL_UID;

		internal int RELATION_TYPE;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<SPGroupCategoryRelationUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("SPGROUPID", SqlDbType.Int), new SqlMetaData("CAT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("REL_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RELATION_TYPE", SqlDbType.Int));
			foreach (SPGroupCategoryRelationUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.SPGROUPID, udtRecord.CAT_UID, udtRecord.REL_UID, udtRecord.RELATION_TYPE);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class ReadProjectOwnerListProjectDataSet : ProjectDataSet, ISerializable
	{
		public ReadProjectOwnerListProjectDataSet()
		{
			DataColumnCollection columns = base.Project.Columns;
			columns.Remove("PROJ_NAME");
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
	private class GetAllResourcesResCanViewResourceDataSet : ResourceDataSet, ISerializable
	{
		public GetAllResourcesResCanViewResourceDataSet()
		{
			DataColumnCollection columns = base.Resources.Columns;
			columns.Remove("RES_ID");
			columns.Remove("RES_HAS_NOTES");
			columns.Remove("RES_CAN_LEVEL");
			columns.Remove("RES_ACCRUE_AT");
			columns.Remove("RES_BOOKING_TYPE");
			columns.Remove("RES_INITIALS");
			columns.Remove("RES_PHONETICS");
			columns.Remove("RES_MATERIAL_LABEL");
			columns.Remove("RES_RTF_NOTES");
			columns.Remove("WRES_ACCOUNT");
			columns.Remove("RES_IS_WINDOWS_USER");
			columns.Remove("WRES_EMAIL_LANGUAGE");
			columns.Remove("RES_CHECKOUTBY");
			columns.Remove("RES_CHECKOUTDATE");
			columns.Remove("RES_HYPERLINK_FRIENDLY_NAME");
			columns.Remove("RES_HYPERLINK_ADDRESS");
			columns.Remove("RES_HYPERLINK_SUB_ADDRESS");
			columns.Remove("RES_CODE");
			columns.Remove("RES_GROUP");
			columns.Remove("RES_EXTERNAL_ID");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("RES_DEF_ASSN_OWNER");
			columns.Remove("RES_HIRE_DATE");
			columns.Remove("RES_TERMINATION_DATE");
			columns.Remove("RES_IS_TEAM");
			columns.Remove("RES_EXCHANGE_SYNC");
			columns.Remove("RES_EXCHANGE_EWS_URL");
			columns.Remove("RES_CAL_OOF_EXCHANGE_SYNC");
			columns.Remove("RES_COST_CENTER");
			columns.Remove("RES_NOTES");
			columns.Remove("BaseCalendarUniqueId");
			columns.Remove("RES_REQUIRES_ENGAGEMENTS");
			columns.Remove("CREATED_DATE");
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetProjectObjEnterpriseCustomFieldAccessInfoSecurityObjectFacDataSet : SecurityObjectFacDataSet, ISerializable
	{
		public GetProjectObjEnterpriseCustomFieldAccessInfoSecurityObjectFacDataSet()
		{
			DataColumnCollection columns = base.EnterpriseCustomFieldAccess.Columns;
			columns.Remove("WSEC_CAT_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(SecurityObjectFacDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetResourceObjEnterpriseCustomFieldAccessInfoSecurityObjectFacDataSet : SecurityObjectFacDataSet, ISerializable
	{
		public GetResourceObjEnterpriseCustomFieldAccessInfoSecurityObjectFacDataSet()
		{
			DataColumnCollection columns = base.EnterpriseCustomFieldAccess.Columns;
			columns.Remove("WSEC_CAT_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(SecurityObjectFacDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal SecurityDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public bool CheckGroupGlobalPermission(Guid grpUid, Guid wsecActUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@grp_uid", grpUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@wsec_act_uid", wsecActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@allow", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ADMIN_CheckGroupGlobalPermission", sqlParameter, sqlParameter2, sqlParameter3);
		return (bool)sqlParameter3.Value;
	}

	public DataSet AuthenticateUserByAccount(ISet<string> claims, string account)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@account", account, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_AUTH_AuthenticateUserByAccount", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "AUTHN";
		dataSet.Tables[1].TableName = "AUTHZ_GLOBAL";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> AuthenticateUserByAccount(ISqlBatchRequest batch, ISet<string> claims, string account, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@account", account, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		string[] tableNames = new string[2] { "AUTHN", "AUTHZ_GLOBAL" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_AUTH_AuthenticateUserByAccount", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, tableNames, null, callback);
	}

	[DAL.BuildVersionClassReference(typeof(AuthUserByAccountStatsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet AuthenticateUserByAccountWithNoUpdate_Obsolete(ISet<string> claims, string account)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@account", account, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_AUTH_AuthenticateUserByAccountWithNoUpdate", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "AUTHN";
		dataSet.Tables[1].TableName = "AUTHZ_GLOBAL";
		return dataSet;
	}

	[DAL.BuildVersionClassReference(typeof(AuthUserByAccountStatsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<DataSet> AuthenticateUserByAccountWithNoUpdate_Obsolete(ISqlBatchRequest batch, ISet<string> claims, string account, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@account", account, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		string[] tableNames = new string[2] { "AUTHN", "AUTHZ_GLOBAL" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_AUTH_AuthenticateUserByAccountWithNoUpdate", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, tableNames, null, callback);
	}

	public DataSet AuthenticateUserByAccountWithNoUpdate2(ISet<string> claims, string account)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@account", account, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_AUTH_AuthenticateUserByAccountWithNoUpdate2", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "AUTHN";
		dataSet.Tables[1].TableName = "AUTHZ_GLOBAL";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> AuthenticateUserByAccountWithNoUpdate2(ISqlBatchRequest batch, ISet<string> claims, string account, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@account", account, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		string[] tableNames = new string[2] { "AUTHN", "AUTHZ_GLOBAL" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_AUTH_AuthenticateUserByAccountWithNoUpdate2", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, tableNames, null, callback);
	}

	[DAL.BuildVersionClassReference(typeof(ExportSecurityChangesDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet ExportSecurityData_Obsolete(Guid resourceUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportSecurityData", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["SecurityUID"] };
		dataSet.Tables[0].TableName = "SecurityData";
		dataSet.Tables[1].TableName = "GroupData";
		dataSet.Tables[2].TableName = "CategoryData";
		dataSet.Tables[3].TableName = "PermissionData";
		return dataSet;
	}

	public DataSet ExportSecurityData(Guid resourceUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportSecurityData2", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ResourceUID"] };
		dataSet.Tables[0].TableName = "ResourceData";
		dataSet.Tables[1].TableName = "GroupData";
		dataSet.Tables[2].TableName = "CategoryData";
		dataSet.Tables[3].TableName = "ParentPermissionData";
		dataSet.Tables[4].TableName = "PermissionData";
		return dataSet;
	}

	public void InsertDefaultOOBSecurityObjs()
	{
		ExecuteStoredProcedureNoResult("MSP_OOBSECURITYOBJS_INSERT_DEFAULTS");
	}

	public DataSet ReadProjectOwner(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_SECURITY_ReadProjectOwner", sqlParameter);
		return dataSet;
	}

	public ProjectDataSet ReadProjectOwnerList()
	{
		ProjectDataSet projectDataSet = new ReadProjectOwnerListProjectDataSet();
		projectDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectDataSet, new string[1] { "Project" }, "MSP_SECURITY_ReadProjectOwnerList");
		return projectDataSet;
	}

	public BatchResultForQuery<ProjectDataSet> ReadProjectOwnerList(ISqlBatchRequest batch, Action<BatchResultForQuery<ProjectDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "Project" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_SECURITY_ReadProjectOwnerList");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNames, callback);
	}

	public void RemoveProjectFromOwnersTable(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_SECURITY_REMOVE_PROJECT_FROM_PROJECT_OWNER", sqlParameter);
	}

	public DataSet GetUserAccountsByResUid(ISet<Guid> resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_FN_SEC_GetUserAccountsByResUid", sqlParameter);
		return dataSet;
	}

	public DataSet GetEnterpriseProjIDsFromWProjIDs(string p0)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetEnterpriseProjIDsFromWProjIDs", sqlParameter);
		return dataSet;
	}

	public DataSet CheckAssignmentAccess(Guid resid, Guid assnid, int isforreading)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@assnid", assnid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@isforreading", isforreading, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_Sec_CheckAssignmentAccess", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet CheckOnProjectTeam(Guid resid, Guid projid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@projid", projid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_Sec_CheckOnProjectTeam", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet CheckTaskAccess(Guid resid, Guid taskid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@taskid", taskid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_Sec_CheckTaskAccess", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet CheckTransactionAccess(Guid resid, Guid transid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resid", resid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@transid", transid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_Statusing_Sec_CheckTransactionAccess", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public void ClearSecurityForSecurityModeTransition()
	{
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_ClearSecurityForSecurityModeTransition");
	}

	public void CreateUserAuthorizations(ISet<Guid> resUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_CreateUserAuthorizations", sqlParameter);
	}

	public DataSet GetTimingDataForAllObjectsUserCanViewByViewId(ISet<string> claims, Guid resUid, Guid objTypeUid, Guid feaActUid, Guid viewUid, Guid correlationUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@obj_type_uid", objTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@correlationUid", correlationUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_GetAllObjectsUserCanViewByViewID_Instrumented", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return dataSet;
	}

	public DataSet GetAllProjectsResCanViewByViewID(ISet<string> claims, Guid resUid, Guid feaActUid, Guid? viewUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid.HasValue ? ((object)viewUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_GetAllProjectsResCanViewByViewID", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return dataSet;
	}

	public ResourceDataSet GetAllResourcesResCanView(ISet<string> claims, Guid resUid, Guid feaActUid)
	{
		ResourceDataSet resourceDataSet = new GetAllResourcesResCanViewResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_WEB_SP_SEC_GetAllResourcesResCanView", sqlParameter, sqlParameter2, sqlParameter3);
		return resourceDataSet;
	}

	public DataSet GetAllResourcesResCanViewByViewID(ISet<string> claims, Guid resUid, Guid feaActUid, Guid viewUid, int fEntOnly)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@fEntOnly", fEntOnly, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_GetAllResourcesResCanViewByViewID", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return dataSet;
	}

	public SecurityObjectFacDataSet GetProjectObjEnterpriseCustomFieldAccessInfo(Guid resUid, Guid feaActUid, Guid viewId, Guid projUid)
	{
		SecurityObjectFacDataSet securityObjectFacDataSet = new GetProjectObjEnterpriseCustomFieldAccessInfoSecurityObjectFacDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@view_id", viewId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityObjectFacDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityObjectFacDataSet, new string[1] { "EnterpriseCustomFieldAccess" }, "MSP_WEB_SP_SEC_GetProjectObjEnterpriseCustomFieldAccessInfo", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return securityObjectFacDataSet;
	}

	public SecurityObjectFacDataSet GetResourceObjEnterpriseCustomFieldAccessInfo(Guid resUid, Guid feaActUid, Guid viewId, Guid resourceUid)
	{
		SecurityObjectFacDataSet securityObjectFacDataSet = new GetResourceObjEnterpriseCustomFieldAccessInfoSecurityObjectFacDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@view_id", viewId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@resource_uid", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		securityObjectFacDataSet.EnforceConstraints = false;
		FillTypedDataSet(securityObjectFacDataSet, new string[1] { "EnterpriseCustomFieldAccess" }, "MSP_WEB_SP_SEC_GetResourceObjEnterpriseCustomFieldAccessInfo", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return securityObjectFacDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ApplyReaderCategoryPermissionDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public Guid PSPermSyncCaptureCategoryPermissionState_Obsolete(ISet<Guid> resUids, ISet<Guid> projUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@stateUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_CaptureCategoryPermissionState2", sqlParameter, sqlParameter2, sqlParameter3);
		return (Guid)sqlParameter3.Value;
	}

	public Guid PSPermSyncCaptureCategoryPermissionState3(ISet<Guid> resUids, ISet<Guid> projUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@stateUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_CaptureCategoryPermissionState3", sqlParameter, sqlParameter2, sqlParameter3);
		return (Guid)sqlParameter3.Value;
	}

	public Guid PSPermSyncCaptureGlobalPermissionState(ISet<Guid> resUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@stateUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_CaptureGlobalPermissionState", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	[DAL.BuildVersionClassReference(typeof(ApplyReaderCategoryPermissionDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public Guid PSPermSyncComputeCategoryPermissionDifferenceForProject_Obsolete(ISet<Guid> projUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@diffStateUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ComputeCategoryPermissionDifferenceForProject2", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	public Guid PSPermSyncComputeCategoryPermissionDifferenceForProject3(ISet<Guid> projUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@diffStateUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ComputeCategoryPermissionDifferenceForProject3", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	[DAL.BuildVersionClassReference(typeof(UserSyncLastRev4DatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public int PSPermSyncComputeCategoryPermissionDifferenceForProjectSinceLastRevision3_Obsolete(ISet<Guid> projUids, int revCounter)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@revCounter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resourceDifference", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ComputeCategoryPermissionDifferenceForProjectSinceLastRevision3", sqlParameter, sqlParameter2, sqlParameter3);
		return (int)sqlParameter3.Value;
	}

	public int PSPermSyncComputeCategoryPermissionDifferenceForProjectSinceLastRevision4(ISet<Guid> projUids, int revCounter)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@revCounter", revCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resourceDifference", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ComputeCategoryPermissionDifferenceForProjectSinceLastRevision4", sqlParameter, sqlParameter2, sqlParameter3);
		return (int)sqlParameter3.Value;
	}

	[DAL.BuildVersionClassReference(typeof(ApplyReaderCategoryPermissionDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public Guid PSPermSyncComputeCategoryPermissionDifferenceWithBaselineState_Obsolete(Guid baselineStateUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@baselineStateUid", baselineStateUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@diffStateUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ComputeCategoryPermissionDifferenceWithBaselineState2", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	public Guid PSPermSyncComputeCategoryPermissionDifferenceWithBaselineState3(Guid baselineStateUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@baselineStateUid", baselineStateUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@diffStateUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ComputeCategoryPermissionDifferenceWithBaselineState3", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	public Guid PSPermSyncComputeGlobalPermissionDifferenceWithBaselineState(Guid baselineStateUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@baselineStateUid", baselineStateUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@diffStateUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ComputeGlobalPermissionDifferenceWithBaselineState", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	public void PSPermSyncDeleteAllOldPermissionStates()
	{
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_DeleteAllOldPermissionStates");
	}

	public void PSPermSyncDeleteAllPermissionStates()
	{
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_DeleteAllPermissionStates");
	}

	public void PSPermSyncDeleteAllPermissionStatesForProjects(ISet<Guid> projUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_DeleteAllPermissionStatesForProjects", sqlParameter);
	}

	public void PSPermSyncDeletePermissionState(Guid stateUid, Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@stateUid", stateUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_DeletePermissionState", sqlParameter, sqlParameter2);
	}

	public DataSet PSPermSyncReadAffectedProjects(Guid stateUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@stateUid", stateUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ReadAffectedProjects", sqlParameter);
		return dataSet;
	}

	public DataSet PSPermSyncReadAffectedResources(Guid stateUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@stateUid", stateUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ReadAffectedResources", sqlParameter);
		return dataSet;
	}

	public DataSet PSPermSyncReadPermissionState(Guid stateUid, Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@stateUid", stateUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_PSMODE_PERM_SYNC_ReadPermissionState", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet ReadGrantedCategoryPermissionsForUserOnObjects(ISet<string> claims, Guid resUid, Guid objTypeUid, ISet<Guid> objUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@obj_type_uid", objTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@obj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(objUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_ReadGrantedCategoryPermissionsForUserOnObjects", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return dataSet;
	}

	[DAL.BuildVersionClassReference(typeof(AuthUserByAccountStatsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet ReadGrantedGlobalPermissionsForUser_Obsolete(ISet<string> claims, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_ReadGrantedGlobalPermissionsForUser", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "Permissions";
		return dataSet;
	}

	public DataSet ReadGrantedGlobalPermissionsForUser2(ISet<string> claims, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_ReadGrantedGlobalPermissionsForUser2", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "Permissions";
		return dataSet;
	}

	public DataSet ReadProjectSiteSPGroupAssociations()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_ReadProjectSiteSPGroupAssociations");
		dataSet.Tables[0].TableName = "GROUP_ASSOCIATIONS";
		return dataSet;
	}

	public DataSet ReadSPGroupLinkInfo(int? groupId, bool includeMembers)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@groupId", groupId.HasValue ? ((object)groupId.Value) : DBNull.Value, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@includeMembers", includeMembers, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_ReadSPGroupLinkInfo", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "GROUPS";
		dataSet.Tables[1].TableName = "GROUP_MEMBERS";
		return dataSet;
	}

	public DataSet ReadUserEffectiveRightsWithCategoryPermissions_NONCLAIMSCOMPLIANT(Guid resUid, Guid wsecObjTypeUid, Guid wsecObjUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@wsec_obj_type_uid", wsecObjTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@wsec_obj_uid", wsecObjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_ReadUserEffectiveRightsWithCategoryPermissions_NONCLAIMSCOMPLIANT2", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet ReadUserEffectiveRightsWithGlobalPermissions_NONCLAIMSCOMPLIANT(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_ReadUserEffectiveRightsWithGlobalPermissions_NONCLAIMSCOMPLIANT2", sqlParameter);
		return dataSet;
	}

	public DataSet ReadUserEffectiveRightsWithViews_NONCLAIMSCOMPLIANT(Guid resUid, int wviewType)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@wview_type", wviewType, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_SEC_ReadUserEffectiveRightsWithViews_NONCLAIMSCOMPLIANT", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public IProjectServerDataReader ReadUserLoginsFromResUIDs(string resUids)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uids", resUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_WEB_SP_SEC_ReadUserLoginsFromResUIDs", sqlParameter);
	}

	public void SetGroupLinksToSPGroups(IEnumerable<SPGroupLinkInfoUdtRecord> linkInfo)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@linkInfo", SPGroupLinkInfoUdtRecord.ToSqlDataRecords(linkInfo), "SPGroupLinkInfo");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_SetGroupLinksToSPGroups", sqlParameter);
	}

	public void UpdateGlobalPermissionsForSPGroupsAssociatedWithProjectSites(ISet<int> newlyAssociatedGroups, ISet<int> newlyDisassociatedGroups)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@newlyAssociatedGroups", DAL.SubDal.IEnumerableToSqlDataRecords(newlyAssociatedGroups, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@newlyDisassociatedGroups", DAL.SubDal.IEnumerableToSqlDataRecords(newlyDisassociatedGroups, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_UpdateGlobalPermissionsForSPGroupsAssociatedWithProjectSites", sqlParameter, sqlParameter2);
	}

	public void UpdateProjectSiteSPGroupAssociations(IEnumerable<ProjectSiteSPGroupAssociationsUdtRecord> associationsToAddOrUpdate, ISet<Guid> associationsToRemove, IEnumerable<SPGroupCategoryRelationUdtRecord> relationsToAdd, ISet<Guid> relationsToRemove)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@associationsToAddOrUpdate", ProjectSiteSPGroupAssociationsUdtRecord.ToSqlDataRecords(associationsToAddOrUpdate), "ProjectSiteSPGroupAssociations");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@associationsToRemove", DAL.SubDal.IEnumerableToSqlDataRecords(associationsToRemove, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@relationsToAdd", SPGroupCategoryRelationUdtRecord.ToSqlDataRecords(relationsToAdd), "SPGroupCategoryRelation");
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@relationsToRemove", DAL.SubDal.IEnumerableToSqlDataRecords(relationsToRemove, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_UpdateProjectSiteSPGroupAssociations", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void UpdateSPGroupLinkInfo(IEnumerable<SPGroupSummaryUdtRecord> groupsToAdd, ISet<int> groupsToRemove, IEnumerable<SPGroupMembersUdtRecord> membersToAdd, IEnumerable<SPGroupMembersUdtRecord> membersToRemove)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@groupsToAdd", SPGroupSummaryUdtRecord.ToSqlDataRecords(groupsToAdd), "SPGroupSummary");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@groupsToRemove", DAL.SubDal.IEnumerableToSqlDataRecords(groupsToRemove, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@membersToAdd", SPGroupMembersUdtRecord.ToSqlDataRecords(membersToAdd), "SPGroupMembers");
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@membersToRemove", SPGroupMembersUdtRecord.ToSqlDataRecords(membersToRemove), "SPGroupMembers");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_SEC_UpdateSPGroupLinkInfo", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}
}
