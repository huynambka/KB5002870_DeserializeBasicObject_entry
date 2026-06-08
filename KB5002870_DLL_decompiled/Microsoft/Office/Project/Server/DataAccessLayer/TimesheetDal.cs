using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class TimesheetDal : TimesheetDalBase
{
	private static TableInfo _TimesheetLinesStatusUpdateTableInfo;

	internal TimesheetDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		_TimesheetLinesStatusUpdateTableInfo = new TableInfo2("TimesheetLines", "MSP_TIMESHEET_LINES", new string[6] { "TS_LINE_UID", "TS_LINE_STATUS", "TS_LINE_APPROVER_UID", "TS_LINE_CACHED_APPROVER_RES_NAME", "TS_LINE_COMMENT", "MOD_DATE" }, new string[1] { "TS_LINE_UID" }, hasShadowTable: false, hasTimestamps: false, IsModifiedDateDatabaseUpgradeInstalled(_dal) ? true : false);
	}

	internal bool TimesheetExists(Guid timesheetUid)
	{
		DataSet dataSet = TimesheetExistsInternal(new Guid[1] { timesheetUid }.ToSet());
		return dataSet.Tables[0].AsEnumerable().Any((DataRow r) => r.Field<Guid>("TS_UID") == timesheetUid);
	}

	public NonProjectTimesheetLinesDataSet GetNonProjectTimesheetLineByResUID(Guid resUid)
	{
		NonProjectTimesheetLinesDataSet nonProjectTimesheetLinesDataSet = new NonProjectTimesheetLinesDataSet();
		FillTypedDataSet(nonProjectTimesheetLinesDataSet, new string[1] { "NonProjectTimesheetLines" }, CreateStoredProcedureCommand("MSP_WEB_SP_QRY_GetNonProjectTimesheetLineByResUID", DAL.SubDal.CreateStoredProcedureParameter("@ResUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input)));
		return nonProjectTimesheetLinesDataSet;
	}

	public void GetCustomFieldDataValuesTyped(Guid timesheetUid, TimesheetCustomFieldData data)
	{
		ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("TimeSheet:GetCustomFieldDataValuesTyped");
		BatchResultForQuery<ReportingCustomFieldCodeDataSet> batchResultForQuery = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldCodeDataSet>, ReportingCustomFieldCodeDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_TIMESHEET_CF_CODE_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldCodeData" });
		BatchResultForQuery<ReportingCustomFieldDateTimeDataSet> batchResultForQuery2 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldDateTimeDataSet>, ReportingCustomFieldDateTimeDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_TIMESHEET_CF_DATE_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldDateTimeData" });
		BatchResultForQuery<ReportingCustomFieldDecimalDataSet> batchResultForQuery3 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldDecimalDataSet>, ReportingCustomFieldDecimalDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_TIMESHEET_CF_DURATION_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldDecimalData" });
		BatchResultForQuery<ReportingCustomFieldBooleanDataSet> batchResultForQuery4 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldBooleanDataSet>, ReportingCustomFieldBooleanDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_TIMESHEET_CF_FLAG_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldBooleanData" });
		BatchResultForQuery<ReportingCustomFieldDecimalDataSet> batchResultForQuery5 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldDecimalDataSet>, ReportingCustomFieldDecimalDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_TIMESHEET_CF_NUMBER_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldDecimalData" });
		BatchResultForQuery<ReportingCustomFieldStringDataSet> batchResultForQuery6 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldStringDataSet>, ReportingCustomFieldStringDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_TIMESHEET_CF_TEXT_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldStringData" });
		sqlBatchRequest.ProcessRequests();
		data.CustomFieldValuesCode = batchResultForQuery.DataSet;
		data.CustomFieldValuesDate = batchResultForQuery2.DataSet;
		data.CustomFieldValuesDuration = batchResultForQuery3.DataSet;
		data.CustomFieldValuesFlag = batchResultForQuery4.DataSet;
		data.CustomFieldValuesNumber = batchResultForQuery5.DataSet;
		data.CustomFieldValuesText = batchResultForQuery6.DataSet;
	}

	public void UpdateTimesheetLineStatus(DataTable dt)
	{
		UpdateDataTable(_TimesheetLinesStatusUpdateTableInfo, dt);
	}

	public TimeSheetSettingsAndPeriodDataSet ReadTimeSheetSettingsAndPeriodData(Guid? requestedTimeSheetUid, Guid? requestedTimePeriodUid, DateTime? requestedDate, Guid resourceUid)
	{
		TimeSheetSettingsAndPeriodDataSet timeSheetSettingsAndPeriodDataSet = new TimeSheetSettingsAndPeriodDataSet();
		FillTypedDataSet(timeSheetSettingsAndPeriodDataSet, new string[2] { "TimeSheetSettings", "TimeSheetPeriod" }, "MSP_WEB_SP_QRY_TimeSheetSettingsAndPeriodInformation", DAL.SubDal.CreateStoredProcedureParameter("@requestedTimeSheetUid", requestedTimeSheetUid.HasValue ? ((object)requestedTimeSheetUid.Value) : DBNull.Value, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@requestedTimePeriodUid", requestedTimePeriodUid.HasValue ? ((object)requestedTimePeriodUid.Value) : DBNull.Value, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@requestedDate", requestedDate.HasValue ? ((object)requestedDate.Value) : DBNull.Value, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@resourceUid", resourceUid, DbType.Guid, ParameterDirection.Input));
		return timeSheetSettingsAndPeriodDataSet;
	}

	public DataTable PendingTimeSheetLinesForDeletedProject(Guid deletedProjectUid)
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[1] { "PendingLines" }, "MSP_WEB_SP_QRY_PendingTimeSheetLinesForDeletedProject", DAL.SubDal.CreateStoredProcedureParameter("@DeletedProjectUid", deletedProjectUid, DbType.Guid, ParameterDirection.Input));
		return dataSet.Tables["PendingLines"];
	}

	public void SaveTimesheet(Guid timesheetUid, Guid resUid, TimesheetDataSet tsDs, ISet<Guid> removedLineUids, ISet<Guid> removedAssignmentUids)
	{
		SaveTimesheet(timesheetUid, resUid, ToTimesheetHeaderUdtEnumerable(tsDs.Headers), ToTimesheetLineUdtEnumerable3(tsDs.Lines, tsDs.Actuals, timesheetUid), ToTimesheetActualUdtEnumerable(tsDs.Actuals), ToTimesheetAuditUdtEnumerable(tsDs.Audits), ToTimesheetCustomFieldUdtEnumerable(tsDs.CustomFields), removedLineUids, removedAssignmentUids);
	}

	private IEnumerable<TimesheetHeaderUdtRecord> ToTimesheetHeaderUdtEnumerable(TimesheetDataSet.HeadersDataTable headers)
	{
		return from row in headers.OfType<TimesheetDataSet.HeadersRow>()
			where row.RowState != DataRowState.Unchanged
			select new TimesheetHeaderUdtRecord
			{
				TS_COMMENTS = row.TS_COMMENTS,
				TS_NAME = row.TS_NAME,
				TS_STATUS_ENUM = row.TS_STATUS_ENUM
			};
	}

	private IEnumerable<TimesheetLine2UdtRecord> ToTimesheetLineUdtEnumerable2(TimesheetDataSet.LinesDataTable lines, TimesheetDataSet.ActualsDataTable actuals, Guid timesheetUid)
	{
		HashSet<Guid> changedActualsGuids = (from row in actuals.OfType<TimesheetDataSet.ActualsRow>()
			where row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified
			select row.TS_LINE_UID).ToSet();
		IEnumerable<TimesheetDataSet.LinesRow> source = from row in lines.OfType<TimesheetDataSet.LinesRow>()
			where row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified || (row.RowState == DataRowState.Unchanged && changedActualsGuids.Contains(row.TS_LINE_UID))
			select row;
		_dal.Context.Error.SendTraceTag(19801038u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Saving TimesheetLines : {0} in Timesheet : {1}", PSDBUtility.GuidArrayToCommaDelimitedString((from row in source.OfType<TimesheetDataSet.LinesRow>()
			select row.TS_LINE_UID).ToArray()), timesheetUid);
		return source.Select((TimesheetDataSet.LinesRow row) => new TimesheetLine2UdtRecord
		{
			ASSN_UID = row.ASSN_UID,
			PROJ_UID = row.PROJ_UID,
			TASK_UID = row.TASK_UID,
			TS_LINE_CACHED_ASSIGN_NAME = row.TS_LINE_CACHED_ASSIGN_NAME,
			TS_LINE_CACHED_PROJ_NAME = row.TS_LINE_CACHED_PROJ_NAME,
			TS_LINE_CLASS_UID = row.TS_LINE_CLASS_UID,
			TS_LINE_COMMENT = row.TS_LINE_COMMENT,
			TS_LINE_STATUS = row.TS_LINE_STATUS,
			TS_LINE_UID = row.TS_LINE_UID,
			TS_LINE_VALIDATION_TYPE = row.TS_LINE_VALIDATION_TYPE,
			ASSN_TRANS_UID = ((!row.IsASSN_TRANS_UIDNull()) ? new Guid?(row.ASSN_TRANS_UID) : ((Guid?)null))
		});
	}

	private IEnumerable<TimesheetLine3UdtRecord> ToTimesheetLineUdtEnumerable3(TimesheetDataSet.LinesDataTable lines, TimesheetDataSet.ActualsDataTable actuals, Guid timesheetUid)
	{
		HashSet<Guid> changedActualsGuids = (from row in actuals.OfType<TimesheetDataSet.ActualsRow>()
			where row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified
			select row.TS_LINE_UID).ToSet();
		IEnumerable<TimesheetDataSet.LinesRow> source = from row in lines.OfType<TimesheetDataSet.LinesRow>()
			where row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified || (row.RowState == DataRowState.Unchanged && changedActualsGuids.Contains(row.TS_LINE_UID))
			select row;
		_dal.Context.Error.SendTraceTag(21292037u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Saving TimesheetLines : {0} in Timesheet : {1}", PSDBUtility.GuidArrayToCommaDelimitedString((from row in source.OfType<TimesheetDataSet.LinesRow>()
			select row.TS_LINE_UID).ToArray()), timesheetUid);
		return source.Select((TimesheetDataSet.LinesRow row) => new TimesheetLine3UdtRecord
		{
			ASSN_UID = row.ASSN_UID,
			PROJ_UID = row.PROJ_UID,
			TASK_UID = row.TASK_UID,
			TS_LINE_CACHED_ASSIGN_NAME = row.TS_LINE_CACHED_ASSIGN_NAME,
			TS_LINE_CACHED_PROJ_NAME = row.TS_LINE_CACHED_PROJ_NAME,
			TS_LINE_CLASS_UID = row.TS_LINE_CLASS_UID,
			TS_LINE_COMMENT = row.TS_LINE_COMMENT,
			TS_LINE_STATUS = row.TS_LINE_STATUS,
			TS_LINE_UID = row.TS_LINE_UID,
			TS_LINE_VALIDATION_TYPE = row.TS_LINE_VALIDATION_TYPE,
			ASSN_TRANS_UID = ((!row.IsASSN_TRANS_UIDNull()) ? new Guid?(row.ASSN_TRANS_UID) : ((Guid?)null)),
			TS_LINE_ADDED_IN_TS = (!row.IsTS_LINE_ADDED_IN_TSNull() && row.TS_LINE_ADDED_IN_TS)
		});
	}

	private IEnumerable<TimesheetActualUdtRecord> ToTimesheetActualUdtEnumerable(TimesheetDataSet.ActualsDataTable actuals)
	{
		return from row in actuals.OfType<TimesheetDataSet.ActualsRow>()
			where row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified
			select new TimesheetActualUdtRecord
			{
				TS_ACT_COMMENT = row.Field<string>("TS_ACT_COMMENT"),
				TS_ACT_FINISH_DATE = row.TS_ACT_FINISH_DATE,
				TS_ACT_NON_BILLABLE_OVT_VALUE = row.TS_ACT_NON_BILLABLE_OVT_VALUE,
				TS_ACT_NON_BILLABLE_VALUE = row.TS_ACT_NON_BILLABLE_VALUE,
				TS_ACT_OVT_VALUE = row.TS_ACT_OVT_VALUE,
				TS_ACT_PLAN_VALUE = row.TS_ACT_PLAN_VALUE,
				TS_ACT_START_DATE = row.TS_ACT_START_DATE,
				TS_ACT_VALUE = row.TS_ACT_VALUE,
				TS_LINE_UID = row.TS_LINE_UID
			};
	}

	private IEnumerable<TimesheetAuditUdtRecord> ToTimesheetAuditUdtEnumerable(TimesheetDataSet.AuditsDataTable audits)
	{
		return from row in audits.OfType<TimesheetDataSet.AuditsRow>()
			where row.RowState != DataRowState.Unchanged
			select new TimesheetAuditUdtRecord
			{
				RES_UID = row.RES_UID,
				TS_ACT_AUD_CACHED_RES_NAME = row.TS_ACT_AUD_CACHED_RES_NAME,
				TS_ACT_AUD_DELTA_VALUE = row.TS_ACT_AUD_DELTA_VALUE,
				TS_ACT_AUD_NONBILL_DELTA_VALUE = row.TS_ACT_AUD_NONBILL_DELTA_VALUE,
				TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE = row.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE,
				TS_ACT_AUD_OPERATION_ENUM = row.TS_ACT_AUD_OPERATION_ENUM,
				TS_ACT_AUD_OVT_DELTA_VALUE = row.TS_ACT_AUD_OVT_DELTA_VALUE,
				TS_ACT_AUD_PLAN_DELTA_VALUE = row.TS_ACT_AUD_PLAN_DELTA_VALUE,
				TS_ACT_AUD_RES_ROLE = row.TS_ACT_AUD_RES_ROLE,
				TS_ACT_AUD_UID = row.TS_ACT_AUD_UID,
				TS_ACT_FINISH_DATE = row.TS_ACT_FINISH_DATE,
				TS_ACT_START_DATE = row.TS_ACT_START_DATE,
				TS_LINE_UID = row.TS_LINE_UID
			};
	}

	private IEnumerable<TimesheetCustomFieldUdtRecord> ToTimesheetCustomFieldUdtEnumerable(TimesheetDataSet.CustomFieldsDataTable customFields)
	{
		return from row in customFields.OfType<TimesheetDataSet.CustomFieldsRow>()
			where row.RowState != DataRowState.Unchanged
			select new TimesheetCustomFieldUdtRecord
			{
				CODE_VALUE = row.Field<Guid?>("CODE_VALUE"),
				CUSTOM_FIELD_UID = row.CUSTOM_FIELD_UID,
				DATE_VALUE = row.Field<DateTime?>("DATE_VALUE"),
				DUR_FMT = row.Field<byte?>("DUR_FMT"),
				DUR_VALUE = row.Field<int?>("DUR_VALUE"),
				FIELD_TYPE_ENUM = row.FIELD_TYPE_ENUM,
				FLAG_VALUE = row.Field<bool?>("FLAG_VALUE"),
				INDICATOR_VALUE = row.Field<int?>("INDICATOR_VALUE"),
				MD_PROP_ID = row.MD_PROP_ID,
				MD_PROP_UID = row.MD_PROP_UID,
				NUM_VALUE = row.Field<decimal?>("NUM_VALUE"),
				TEXT_VALUE = row.Field<string>("TEXT_VALUE"),
				TS_LINE_UID = row.TS_LINE_UID
			};
	}

	public new DataSet ExportUserTimesheetList(Guid resUid)
	{
		if (SplitUserDataForExportDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportUserTimesheetList(resUid);
		}
		string cmdText = "\r\n    DECLARE @TimesheetList pjpub.UniqueGuidArray\r\n    \r\n    CREATE TABLE #TempTimesheets\r\n    (\r\n        TS_UID uniqueIdentifier NOT NULL,\r\n        WPRD_START_DATE datetime\r\n    )\r\n    \r\n    CREATE CLUSTERED INDEX IX_TempTimesheets ON #TempTimesheets (TS_UID,WPRD_START_DATE)\r\n\r\n    INSERT INTO #TempTimesheets (TS_UID, WPRD_START_DATE)\r\n    SELECT\r\n        T.TS_UID, P.WPRD_START_DATE\r\n    FROM\r\n        pjpub.MSP_TVF_TIMESHEETS_#NOLOCK(@siteId) as T\r\n    INNER JOIN pjpub.MSP_TVF_WEB_TIME_PERIODS_#NOLOCK(@siteId) P\r\n        ON P.WPRD_UID = T.WPRD_UID\r\n    WHERE \r\n        T.RES_UID=@res_uid \r\n        OR T.TS_CREATOR_RES_UID=@res_uid\r\n    UNION\r\n    SELECT\r\n        T.TS_UID, P.WPRD_START_DATE\r\n    FROM\r\n        pjpub.MSP_TVF_TIMESHEETS_#NOLOCK(@siteId) as T\r\n    INNER JOIN\r\n        pjpub.MSP_TVF_WEB_TIME_PERIODS_#NOLOCK(@siteId) P ON P.WPRD_UID = T.WPRD_UID\r\n    INNER JOIN\r\n        pjpub.MSP_TVF_TIMESHEET_ACTIONS_#NOLOCK(@siteId) A\r\n            ON (T.TS_UID = A.TS_UID AND A.TS_LINE_UID IS NULL AND A.TS_ACTION_IS_HISTORY = 1 AND A.RES_UID = @res_uid )\r\n\r\n    INSERT INTO @TimesheetList (Item)\r\n    SELECT\r\n       TS_UID\r\n    FROM #TempTimesheets\r\n    ORDER BY WPRD_START_DATE\r\n\r\n    SELECT Item From @TimesheetList\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		return dataSet;
	}

	public new DataSet ExportUserTimesheetDataDetails(ISet<Guid> timesheetList)
	{
		if (SplitUserDataForExportDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportUserTimesheetDataDetails(timesheetList);
		}
		string cmdText = "\r\n    SELECT \r\n        T.TS_UID as TimesheetUID, \r\n        T.TS_NAME as TimesheetName, \r\n        T.RES_UID as TimesheetOwnerId,\r\n        T.TS_CACHED_RES_NAME as TimesheetOwner,\r\n        T.TS_STATUS_ENUM as StatusID,\r\n        TS.Description as Status,\r\n        P.WPRD_NAME as PeriodName,\r\n        P.WPRD_START_DATE as StartDate,\r\n        P.WPRD_FINISH_DATE as EndDate,\r\n        P.WPRD_UID as PeriodUID,\r\n        P.WPRD_STATE_ENUM As PeriodStatusID,\r\n        TPS.Description as PeriodStatus,\r\n        T.TS_COMMENTS as Comment,\r\n        T.MOD_DATE as ModifiedDate ,\r\n        T.CREATED_DATE as CreatedDate\r\n    FROM \r\n        pjpub.MSP_TVF_TIMESHEETS_#NOLOCK(@siteId) as T\r\n    INNER JOIN @TimesheetList TT ON T.TS_UID=TT.Item\r\n    INNER JOIN \r\n        pjpub.MSP_TVF_WEB_TIME_PERIODS_#NOLOCK(@siteId) as P ON T.WPRD_UID = P.WPRD_UID\r\n    LEFT JOIN \r\n        pjrep.MSP_TVF_TimesheetStatus_#NOLOCK(@siteId) AS TS ON T.TS_STATUS_ENUM=TS.TimesheetStatusID  \r\n    LEFT JOIN \r\n        pjrep.MSP_TVF_TimesheetPeriodStatus_#NOLOCK(@siteId) AS TPS ON P.WPRD_STATE_ENUM=TPS.PeriodStatusID\r\n\r\n    SELECT \r\n        TL.TS_UID as TimesheetUID,\r\n        TL.TS_LINE_UID as TimesheetLineId,\r\n        TL.ASSN_UID AssignmentUID,\r\n        TL.TS_LINE_ASSN_LAST_WORK as LastSavedWork,\r\n        TL.CREATED_DATE as CreatedDate,\r\n        TL.MOD_DATE as ModifiedDate,\r\n        TL.PROJ_UID as ProjectId,\r\n        TL.TS_LINE_CACHED_PROJ_NAME as ProjectName,\r\n        TL.TASK_PUBLISHED_UID as TaskId,\r\n        TL.TS_LINE_CACHED_ASSIGN_NAME as TaskName,\r\n        TL.TS_LINE_APPROVER_UID as TimesheetApproverResourceId,\r\n        TL.TS_LINE_CACHED_APPROVER_RES_NAME as TimesheetApproverResourceName,\r\n        TC.TS_LINE_CLASS_DESC as TimesheetClassDescription,\r\n        TL.TS_LINE_CLASS_UID as TimesheetClassId,\r\n        TC.TS_LINE_CLASS_NAME TimesheetClassName,\r\n        TC.TS_LINE_CLASS_TYPE as TimesheetClassType,\r\n        TL.TS_LINE_COMMENT as TimesheetLineComment,\r\n        TLS.Description AS TimesheetLineStatus,\r\n        TL.TS_LINE_STATUS as TimesheetLineStatusId\r\n    FROM  \r\n        pjpub.MSP_TVF_TIMESHEET_LINES_#NOLOCK(@siteId) as TL \r\n    INNER JOIN @TimesheetList TS ON TL.TS_UID=TS.Item\r\n    INNER JOIN \r\n        pjpub.MSP_TVF_TIMESHEET_CLASSES_#NOLOCK(@siteId) as TC on TC.TS_LINE_CLASS_UID=TL.TS_LINE_CLASS_UID\r\n    LEFT JOIN \r\n        pjrep.MSP_TVF_TimesheetLineStatus_#NOLOCK(@siteId) AS TLS ON TL.TS_LINE_STATUS=TLS.TimesheetLineStatusID\r\n\r\n    SELECT \r\n        TL.TS_UID as TimesheetUID,\r\n        TL.TS_LINE_UID as TimesheetLineId,\r\n        TA.TS_ACT_OVT_VALUE/60000 as ActualOvertimeWorkBillable,\r\n        TA.TS_ACT_NON_BILLABLE_VALUE/60000 as ActualOvertimeWorkNonBillable,\r\n        TA.TS_ACT_VALUE/60000 as ActualWorkBillable,\r\n        TA.TS_ACT_NON_BILLABLE_VALUE/60000 as ActualWorkNonBillable,\r\n        TA.TS_ACT_COMMENT as Comment,\r\n        TA.CREATED_DATE as CreatedDate,\r\n        TA.TS_ACT_PLAN_VALUE/60000 as PlannedWork,\r\n        TA.TS_ACT_START_DATE as StartDate,\r\n        TA.TS_ACT_FINISH_DATE as EndDate,\r\n        TA.MOD_DATE as TimesheetLineModifiedDate\r\n    FROM \r\n        pjpub.MSP_TVF_TIMESHEET_ACTUALS_#NOLOCK(@siteId) as TA \r\n    INNER JOIN \r\n        pjpub.MSP_TVF_TIMESHEET_LINES_#NOLOCK(@siteId) as TL on TA.TS_LINE_UID=TL.TS_LINE_UID\r\n    INNER JOIN @TimesheetList TS ON TL.TS_UID=TS.Item\r\n\r\n    SELECT \r\n        TCFV.TS_LINE_UID as TimesheetLineId,\r\n        TCFV.TS_UID as TimesheetUID,\r\n        TCFV.CUSTOM_FIELD_UID as CustomFieldUid,\r\n        TCF.MD_PROP_NAME as CustomFieldName,\r\n    CASE \r\n       WHEN TCFV.FIELD_TYPE_ENUM = 4 THEN CAST(TCFV.DATE_VALUE as sql_variant)\r\n       WHEN TCFV.FIELD_TYPE_ENUM = 6 THEN CAST(TCFV.DUR_VALUE / 600.0 as sql_variant)\r\n       WHEN TCFV.FIELD_TYPE_ENUM = 17 THEN CAST(TCFV.FLAG_VALUE as sql_variant)\r\n       WHEN TCFV.FIELD_TYPE_ENUM = 15 THEN CAST(TCFV.NUM_VALUE as sql_variant)\r\n       WHEN TCFV.FIELD_TYPE_ENUM = 9 THEN CAST(TCFV.NUM_VALUE / 100.0 as sql_variant)\r\n       WHEN TCFV.FIELD_TYPE_ENUM = 21 THEN CAST(TCFV.TEXT_VALUE as sql_variant)\r\n    END \r\n        as CustomFieldValue\r\n    FROM\r\n        pjpub.MSP_TVF_TIMESHEET_CUSTOM_FIELD_VALUES_#NOLOCK(@siteId) AS TCFV\r\n    INNER JOIN @TimesheetList TS ON TCFV.TS_UID=TS.Item\r\n    INNER JOIN \r\n        pjpub.MSP_TVF_TIMESHEET_CUSTOM_FIELD_DEFINITION_#NOLOCK(@siteId) AS TCF ON TCFV.TS_UID=TCF.TS_UID AND TCF.MD_PROP_UID_SECONDARY = TCFV.MD_PROP_UID\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(CreateStoredProcedureTableParameter("@TimesheetList", DAL.SubDal.IEnumerableToSqlDataRecords(timesheetList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["TimesheetUID"] };
		dataSet.Tables[1].PrimaryKey = new DataColumn[2]
		{
			dataSet.Tables[1].Columns["TimesheetUID"],
			dataSet.Tables[1].Columns["TimesheetLineId"]
		};
		dataSet.Tables[0].TableName = "Timesheets";
		dataSet.Tables[1].TableName = "Lines";
		dataSet.Tables[2].TableName = "Actuals";
		dataSet.Tables[3].TableName = "CustomFields";
		return dataSet;
	}

	internal static bool IsModifiedDateDatabaseUpgradeInstalled(DAL dal)
	{
		if (UpdateModifiedDateWithTimesheetStatusDatabaseUpgrade.IsInstalled(dal))
		{
			return SaveTimesheetAddModifiedDateDatabaseUpgrade.IsInstalled(dal);
		}
		return false;
	}
}
