using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class TimesheetDalBase : DAL.SubDal
{
	protected class TimesheetHeaderUdtRecord
	{
		internal string TS_COMMENTS;

		internal string TS_NAME;

		internal int TS_STATUS_ENUM;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TimesheetHeaderUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TS_COMMENTS", SqlDbType.NVarChar, -1L), new SqlMetaData("TS_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("TS_STATUS_ENUM", SqlDbType.Int));
			foreach (TimesheetHeaderUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TS_COMMENTS, udtRecord.TS_NAME, udtRecord.TS_STATUS_ENUM);
				yield return sqlRecord;
			}
		}
	}

	protected class TimesheetLine2UdtRecord
	{
		internal Guid TS_LINE_UID;

		internal Guid ASSN_UID;

		internal Guid TASK_UID;

		internal Guid PROJ_UID;

		internal Guid TS_LINE_CLASS_UID;

		internal string TS_LINE_COMMENT;

		internal string TS_LINE_CACHED_ASSIGN_NAME;

		internal string TS_LINE_CACHED_PROJ_NAME;

		internal int? TS_LINE_STATUS;

		internal int TS_LINE_VALIDATION_TYPE;

		internal Guid? ASSN_TRANS_UID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TimesheetLine2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TS_LINE_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_LINE_CLASS_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_LINE_COMMENT", SqlDbType.NVarChar, 255L), new SqlMetaData("TS_LINE_CACHED_ASSIGN_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("TS_LINE_CACHED_PROJ_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("TS_LINE_STATUS", SqlDbType.Int), new SqlMetaData("TS_LINE_VALIDATION_TYPE", SqlDbType.Int), new SqlMetaData("ASSN_TRANS_UID", SqlDbType.UniqueIdentifier));
			foreach (TimesheetLine2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TS_LINE_UID, udtRecord.ASSN_UID, udtRecord.TASK_UID, udtRecord.PROJ_UID, udtRecord.TS_LINE_CLASS_UID, udtRecord.TS_LINE_COMMENT, udtRecord.TS_LINE_CACHED_ASSIGN_NAME, udtRecord.TS_LINE_CACHED_PROJ_NAME, udtRecord.TS_LINE_STATUS, udtRecord.TS_LINE_VALIDATION_TYPE, udtRecord.ASSN_TRANS_UID);
				yield return sqlRecord;
			}
		}
	}

	protected class TimesheetLine3UdtRecord
	{
		internal Guid TS_LINE_UID;

		internal Guid ASSN_UID;

		internal Guid TASK_UID;

		internal Guid PROJ_UID;

		internal Guid TS_LINE_CLASS_UID;

		internal string TS_LINE_COMMENT;

		internal string TS_LINE_CACHED_ASSIGN_NAME;

		internal string TS_LINE_CACHED_PROJ_NAME;

		internal int? TS_LINE_STATUS;

		internal int TS_LINE_VALIDATION_TYPE;

		internal Guid? ASSN_TRANS_UID;

		internal bool TS_LINE_ADDED_IN_TS;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TimesheetLine3UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TS_LINE_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_LINE_CLASS_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_LINE_COMMENT", SqlDbType.NVarChar, 255L), new SqlMetaData("TS_LINE_CACHED_ASSIGN_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("TS_LINE_CACHED_PROJ_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("TS_LINE_STATUS", SqlDbType.Int), new SqlMetaData("TS_LINE_VALIDATION_TYPE", SqlDbType.Int), new SqlMetaData("ASSN_TRANS_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_LINE_ADDED_IN_TS", SqlDbType.Bit));
			foreach (TimesheetLine3UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TS_LINE_UID, udtRecord.ASSN_UID, udtRecord.TASK_UID, udtRecord.PROJ_UID, udtRecord.TS_LINE_CLASS_UID, udtRecord.TS_LINE_COMMENT, udtRecord.TS_LINE_CACHED_ASSIGN_NAME, udtRecord.TS_LINE_CACHED_PROJ_NAME, udtRecord.TS_LINE_STATUS, udtRecord.TS_LINE_VALIDATION_TYPE, udtRecord.ASSN_TRANS_UID, udtRecord.TS_LINE_ADDED_IN_TS);
				yield return sqlRecord;
			}
		}
	}

	protected class TimesheetActualUdtRecord
	{
		internal Guid TS_LINE_UID;

		internal DateTime TS_ACT_START_DATE;

		internal DateTime TS_ACT_FINISH_DATE;

		internal string TS_ACT_COMMENT;

		internal decimal TS_ACT_PLAN_VALUE;

		internal decimal TS_ACT_VALUE;

		internal decimal TS_ACT_OVT_VALUE;

		internal decimal TS_ACT_NON_BILLABLE_VALUE;

		internal decimal TS_ACT_NON_BILLABLE_OVT_VALUE;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TimesheetActualUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TS_LINE_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_ACT_START_DATE", SqlDbType.DateTime), new SqlMetaData("TS_ACT_FINISH_DATE", SqlDbType.DateTime), new SqlMetaData("TS_ACT_COMMENT", SqlDbType.NVarChar, -1L), new SqlMetaData("TS_ACT_PLAN_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("TS_ACT_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("TS_ACT_OVT_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("TS_ACT_NON_BILLABLE_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("TS_ACT_NON_BILLABLE_OVT_VALUE", SqlDbType.Decimal, 25, 6));
			foreach (TimesheetActualUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TS_LINE_UID, udtRecord.TS_ACT_START_DATE, udtRecord.TS_ACT_FINISH_DATE, udtRecord.TS_ACT_COMMENT, udtRecord.TS_ACT_PLAN_VALUE, udtRecord.TS_ACT_VALUE, udtRecord.TS_ACT_OVT_VALUE, udtRecord.TS_ACT_NON_BILLABLE_VALUE, udtRecord.TS_ACT_NON_BILLABLE_OVT_VALUE);
				yield return sqlRecord;
			}
		}
	}

	protected class TimesheetAuditUdtRecord
	{
		internal Guid TS_ACT_AUD_UID;

		internal int TS_ACT_AUD_OPERATION_ENUM;

		internal Guid TS_LINE_UID;

		internal DateTime TS_ACT_START_DATE;

		internal DateTime TS_ACT_FINISH_DATE;

		internal Guid RES_UID;

		internal decimal TS_ACT_AUD_DELTA_VALUE;

		internal decimal TS_ACT_AUD_OVT_DELTA_VALUE;

		internal decimal TS_ACT_AUD_NONBILL_DELTA_VALUE;

		internal decimal TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE;

		internal string TS_ACT_AUD_CACHED_RES_NAME;

		internal int TS_ACT_AUD_RES_ROLE;

		internal decimal TS_ACT_AUD_PLAN_DELTA_VALUE;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TimesheetAuditUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("TS_ACT_AUD_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_ACT_AUD_OPERATION_ENUM", SqlDbType.Int), new SqlMetaData("TS_LINE_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_ACT_START_DATE", SqlDbType.DateTime), new SqlMetaData("TS_ACT_FINISH_DATE", SqlDbType.DateTime), new SqlMetaData("RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_ACT_AUD_DELTA_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("TS_ACT_AUD_OVT_DELTA_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("TS_ACT_AUD_NONBILL_DELTA_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("TS_ACT_AUD_CACHED_RES_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("TS_ACT_AUD_RES_ROLE", SqlDbType.Int), new SqlMetaData("TS_ACT_AUD_PLAN_DELTA_VALUE", SqlDbType.Decimal, 25, 6));
			foreach (TimesheetAuditUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.TS_ACT_AUD_UID, udtRecord.TS_ACT_AUD_OPERATION_ENUM, udtRecord.TS_LINE_UID, udtRecord.TS_ACT_START_DATE, udtRecord.TS_ACT_FINISH_DATE, udtRecord.RES_UID, udtRecord.TS_ACT_AUD_DELTA_VALUE, udtRecord.TS_ACT_AUD_OVT_DELTA_VALUE, udtRecord.TS_ACT_AUD_NONBILL_DELTA_VALUE, udtRecord.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE, udtRecord.TS_ACT_AUD_CACHED_RES_NAME, udtRecord.TS_ACT_AUD_RES_ROLE, udtRecord.TS_ACT_AUD_PLAN_DELTA_VALUE);
				yield return sqlRecord;
			}
		}
	}

	protected class TimesheetCustomFieldUdtRecord
	{
		internal Guid CUSTOM_FIELD_UID;

		internal Guid TS_LINE_UID;

		internal Guid MD_PROP_UID;

		internal int MD_PROP_ID;

		internal int FIELD_TYPE_ENUM;

		internal bool? FLAG_VALUE;

		internal string TEXT_VALUE;

		internal DateTime? DATE_VALUE;

		internal Guid? CODE_VALUE;

		internal int? DUR_VALUE;

		internal decimal? NUM_VALUE;

		internal int? DUR_FMT;

		internal int? INDICATOR_VALUE;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TimesheetCustomFieldUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("CUSTOM_FIELD_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TS_LINE_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_ID", SqlDbType.Int), new SqlMetaData("FIELD_TYPE_ENUM", SqlDbType.Int), new SqlMetaData("FLAG_VALUE", SqlDbType.Bit), new SqlMetaData("TEXT_VALUE", SqlDbType.NVarChar, 255L), new SqlMetaData("DATE_VALUE", SqlDbType.DateTime), new SqlMetaData("CODE_VALUE", SqlDbType.UniqueIdentifier), new SqlMetaData("DUR_VALUE", SqlDbType.Int), new SqlMetaData("NUM_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("DUR_FMT", SqlDbType.Int), new SqlMetaData("INDICATOR_VALUE", SqlDbType.Int));
			foreach (TimesheetCustomFieldUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.CUSTOM_FIELD_UID, udtRecord.TS_LINE_UID, udtRecord.MD_PROP_UID, udtRecord.MD_PROP_ID, udtRecord.FIELD_TYPE_ENUM, udtRecord.FLAG_VALUE, udtRecord.TEXT_VALUE, udtRecord.DATE_VALUE, udtRecord.CODE_VALUE, udtRecord.DUR_VALUE, udtRecord.NUM_VALUE, udtRecord.DUR_FMT, udtRecord.INDICATOR_VALUE);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class GetTimesheetAdjustmentDataReportingTimesheetAdjustDataSet : ReportingTimesheetAdjustDataSet, ISerializable
	{
		public GetTimesheetAdjustmentDataReportingTimesheetAdjustDataSet()
		{
			DataColumnCollection columns = base.TimesheetAdjustActualsData.Columns;
			columns.Remove("TimeByDay_DayOfWeek");
			columns.Remove("TimeByDay_DayOfMonth");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingTimesheetAdjustDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadNonExistentTimesheetTimesheetDataSet : TimesheetDataSet, ISerializable
	{
		public ReadNonExistentTimesheetTimesheetDataSet()
		{
			DataColumnCollection columns = base.Lines.Columns;
			columns.Remove("TS_LINE_ASSN_LAST_WORK");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTimesheetByTsUidTimesheetDataSet : TimesheetDataSet, ISerializable
	{
		public ReadTimesheetByTsUidTimesheetDataSet()
		{
			DataColumnCollection columns = base.Lines.Columns;
			columns.Remove("TS_LINE_ASSN_LAST_WORK");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ExportTimesheetAuditTimesheetAuditExportDataSet : TimesheetAuditExportDataSet, ISerializable
	{
		public ExportTimesheetAuditTimesheetAuditExportDataSet()
		{
			DataColumnCollection columns = base.AuditExports.Columns;
			columns.Remove("TS_ACT_AUD_PLAN_DELTA_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetAuditExportDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTimesheetApproversResourceDataSet : ResourceDataSet, ISerializable
	{
		public ReadTimesheetApproversResourceDataSet()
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
	private class ReadLateTimesheetsTimesheetListDataSet : TimesheetListDataSet, ISerializable
	{
		public ReadLateTimesheetsTimesheetListDataSet()
		{
			DataColumnCollection columns = base.Timesheets.Columns;
			columns.Remove("TS_CREATOR_RES_UID");
			columns.Remove("TLastActionComment");
			columns.Remove("TLastActionCachedResName");
			columns.Remove("TS_CACHED_RES_NAME");
			columns.Remove("TS_TOTAL_ACT_VALUE");
			columns.Remove("TS_TOTAL_ACT_OVT_VALUE");
			columns.Remove("TS_TOTAL_ACT_NON_BILLABLE_VALUE");
			columns.Remove("TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE");
			columns.Remove("TS_GRAND_TOTAL_ACT_VALUE");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("TS_QUEUE_COUNTER");
			columns.Remove("TS_JOB_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetListDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResourceLateTimesheetsTimesheetListDataSet : TimesheetListDataSet, ISerializable
	{
		public ReadResourceLateTimesheetsTimesheetListDataSet()
		{
			DataColumnCollection columns = base.Timesheets.Columns;
			columns.Remove("TS_CREATOR_RES_UID");
			columns.Remove("TLastActionComment");
			columns.Remove("TLastActionCachedResName");
			columns.Remove("TS_CACHED_RES_NAME");
			columns.Remove("TS_TOTAL_ACT_VALUE");
			columns.Remove("TS_TOTAL_ACT_OVT_VALUE");
			columns.Remove("TS_TOTAL_ACT_NON_BILLABLE_VALUE");
			columns.Remove("TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE");
			columns.Remove("TS_GRAND_TOTAL_ACT_VALUE");
			columns.Remove("TS_QUEUE_COUNTER");
			columns.Remove("TS_JOB_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetListDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTimeSheetsBetweenDatesTimesheetListDataSet : TimesheetListDataSet, ISerializable
	{
		public ReadTimeSheetsBetweenDatesTimesheetListDataSet()
		{
			DataColumnCollection columns = base.Timesheets.Columns;
			columns.Remove("TS_CREATOR_RES_UID");
			columns.Remove("TLastActionComment");
			columns.Remove("TLastActionCachedResName");
			columns.Remove("TS_CACHED_RES_NAME");
			columns.Remove("TS_TOTAL_ACT_VALUE");
			columns.Remove("TS_TOTAL_ACT_OVT_VALUE");
			columns.Remove("TS_TOTAL_ACT_NON_BILLABLE_VALUE");
			columns.Remove("TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE");
			columns.Remove("RES_TIMESHEET_MGR_UID");
			columns.Remove("TS_QUEUE_COUNTER");
			columns.Remove("TS_JOB_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetListDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectTimesheetLinesProjectTimesheetLinesDataSet : ProjectTimesheetLinesDataSet, ISerializable
	{
		public ReadProjectTimesheetLinesProjectTimesheetLinesDataSet()
		{
			DataColumnCollection columns = base.ProjectTimesheetLines.Columns;
			columns.Remove("TS_LINE_ASSN_LAST_WORK");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ProjectTimesheetLinesDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadReviewedTimesheetsTimesheetListDataSet : TimesheetListDataSet, ISerializable
	{
		public ReadReviewedTimesheetsTimesheetListDataSet()
		{
			DataColumnCollection columns = base.Timesheets.Columns;
			columns.Remove("TLastActionComment");
			columns.Remove("TLastActionCachedResName");
			columns.Remove("TS_QUEUE_COUNTER");
			columns.Remove("TS_JOB_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetListDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTimesheetsPendingApprovalTimesheetListDataSet : TimesheetListDataSet, ISerializable
	{
		public ReadTimesheetsPendingApprovalTimesheetListDataSet()
		{
			DataColumnCollection columns = base.Timesheets.Columns;
			columns.Remove("TLastActionComment");
			columns.Remove("TLastActionCachedResName");
			columns.Remove("TS_QUEUE_COUNTER");
			columns.Remove("TS_JOB_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetListDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadTimesheetsToAdjustTimesheetListDataSet : TimesheetListDataSet, ISerializable
	{
		public ReadTimesheetsToAdjustTimesheetListDataSet()
		{
			DataColumnCollection columns = base.Timesheets.Columns;
			columns.Remove("TLastActionComment");
			columns.Remove("TLastActionCachedResName");
			columns.Remove("TS_QUEUE_COUNTER");
			columns.Remove("TS_JOB_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(TimesheetListDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetAllWorkResourcesResCanViewResourceDataSet : ResourceDataSet, ISerializable
	{
		public GetAllWorkResourcesResCanViewResourceDataSet()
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

	internal TimesheetDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet ExportUserTimesheetDataDetails(ISet<Guid> timesheetList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@TimesheetList", DAL.SubDal.IEnumerableToSqlDataRecords(timesheetList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserTimesheetDataDetails", sqlParameter);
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

	public DataSet ExportUserTimesheetList(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserTimesheetList", sqlParameter);
		return dataSet;
	}

	public ReportingTimesheetClassDataSet GetReportingAllTimesheetClasses()
	{
		ReportingTimesheetClassDataSet reportingTimesheetClassDataSet = new ReportingTimesheetClassDataSet();
		reportingTimesheetClassDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetClassDataSet, new string[1] { "TimesheetClassData" }, "MSP_GetReportingAllTimesheetClasses");
		return reportingTimesheetClassDataSet;
	}

	public ReportingTimesheetLineDataSet GetReportingAllTimesheetLines(Guid timesheetUid)
	{
		ReportingTimesheetLineDataSet reportingTimesheetLineDataSet = new ReportingTimesheetLineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetLineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetLineDataSet, new string[1] { "TimesheetLineData" }, "MSP_GetReportingAllTimesheetLines", sqlParameter);
		return reportingTimesheetLineDataSet;
	}

	public ReportingTimesheetPeriodDataSet GetReportingAllTimesheetPeriods()
	{
		ReportingTimesheetPeriodDataSet reportingTimesheetPeriodDataSet = new ReportingTimesheetPeriodDataSet();
		reportingTimesheetPeriodDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetPeriodDataSet, new string[1] { "TimesheetPeriodData" }, "MSP_GetReportingAllTimesheetPeriods");
		return reportingTimesheetPeriodDataSet;
	}

	public ReportingTimesheetDataSet GetReportingAllTimesheets()
	{
		ReportingTimesheetDataSet reportingTimesheetDataSet = new ReportingTimesheetDataSet();
		reportingTimesheetDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetDataSet, new string[1] { "TimesheetData" }, "MSP_GetReportingAllTimesheets");
		return reportingTimesheetDataSet;
	}

	public ReportingTimesheetActualDataSet GetReportingTimesheetActual2(Guid timesheetUid)
	{
		ReportingTimesheetActualDataSet reportingTimesheetActualDataSet = new ReportingTimesheetActualDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetActualDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetActualDataSet, new string[1] { "TimesheetActualData" }, "MSP_GetReportingTimesheetActual2", sqlParameter);
		return reportingTimesheetActualDataSet;
	}

	public ReportingTimesheetAdjustmentDataSet GetReportingTimesheetAdjustment2(Guid timesheetUid)
	{
		ReportingTimesheetAdjustmentDataSet reportingTimesheetAdjustmentDataSet = new ReportingTimesheetAdjustmentDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetAdjustmentDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetAdjustmentDataSet, new string[1] { "TimesheetAdjustmentData" }, "MSP_GetReportingTimesheetAdjustment2", sqlParameter);
		return reportingTimesheetAdjustmentDataSet;
	}

	public IProjectServerDataReader GetTimesheetCustomFieldValues(Guid timesheetUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_GetTimesheetCustomFieldValues", sqlParameter);
	}

	public ReportingTimesheetAdjustDataSet GetTimesheetAdjustmentData(Guid timesheetUid)
	{
		ReportingTimesheetAdjustDataSet reportingTimesheetAdjustDataSet = new GetTimesheetAdjustmentDataReportingTimesheetAdjustDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetAdjustDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetAdjustDataSet, new string[2] { "TimesheetLineData", "TimesheetAdjustActualsData" }, "MSP_REPORTING_TS_GET_ADJUSTMENT_DATA", sqlParameter);
		return reportingTimesheetAdjustDataSet;
	}

	public ReportingTimesheetSaveDataSet GetTimesheetData(Guid timesheetUid)
	{
		ReportingTimesheetSaveDataSet reportingTimesheetSaveDataSet = new ReportingTimesheetSaveDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetSaveDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetSaveDataSet, new string[3] { "TimesheetData", "TimesheetLineData", "TimesheetActualsData" }, "MSP_REPORTING_TS_GET_TIMESHEET_DATA", sqlParameter);
		return reportingTimesheetSaveDataSet;
	}

	public ReportingTimesheetCustomFieldMetadataDataSet GetTimesheetCustomFieldMetadata(Guid timesheetUid)
	{
		ReportingTimesheetCustomFieldMetadataDataSet reportingTimesheetCustomFieldMetadataDataSet = new ReportingTimesheetCustomFieldMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_REPORTING_TS_GetTimesheetCustomFieldMetadata", sqlParameter);
		return reportingTimesheetCustomFieldMetadataDataSet;
	}

	public ReportingTimesheetCustomFieldMetadataDataSet GetSpecificTimesheetCustomFieldMetadata(Guid timesheetCustomFieldUid)
	{
		ReportingTimesheetCustomFieldMetadataDataSet reportingTimesheetCustomFieldMetadataDataSet = new ReportingTimesheetCustomFieldMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetCustomFieldUID", timesheetCustomFieldUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_REPORTING_TS_GetTimesheetCustomFieldMetadataByCustomFieldUID", sqlParameter);
		return reportingTimesheetCustomFieldMetadataDataSet;
	}

	public void DeleteTimesheets(ISet<Guid> tsUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@tsUids", DAL.SubDal.IEnumerableToSqlDataRecords(tsUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_Timesheet_DeleteTimesheets", sqlParameter);
	}

	protected DataSet TimesheetExistsInternal(ISet<Guid> tsUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ts_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(tsUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_Timesheet_Exists", sqlParameter);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> TimesheetExistsInternal(ISqlBatchRequest batch, ISet<Guid> tsUidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@ts_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(tsUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Timesheet_Exists", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetAssignmentsToAddToTimesheetByPeriod(Guid resUid, Guid periodUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@periodUid", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_Timesheet_GetAssignmentsToAddToTimesheetByPeriod", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "Assignments";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetAssignmentsToAddToTimesheetByPeriod(ISqlBatchRequest batch, Guid resUid, Guid periodUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@periodUid", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Assignments" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Timesheet_GetAssignmentsToAddToTimesheetByPeriod", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, tableNames, null, callback);
	}

	public DataSet ReadCustomFieldsForAssignments(ISet<Guid> assignmentUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentUids", DAL.SubDal.IEnumerableToSqlDataRecords(assignmentUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_Timesheet_ReadCustomFieldsForAssignments", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[2]
		{
			dataSet.Tables[0].Columns["ASSN_UID"],
			dataSet.Tables[0].Columns["MD_PROP_UID"]
		};
		dataSet.Tables[0].TableName = "CustomFields";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> ReadCustomFieldsForAssignments(ISqlBatchRequest batch, ISet<Guid> assignmentUids, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@assignmentUids", DAL.SubDal.IEnumerableToSqlDataRecords(assignmentUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "CustomFields" };
		string[][] primaryKeys = new string[1][] { new string[2] { "ASSN_UID", "MD_PROP_UID" } };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Timesheet_ReadCustomFieldsForAssignments", sqlParameter);
		return batch.RequestExecuteDataSet(command, tableNames, primaryKeys, callback);
	}

	public DataSet ReadMinimalTimesheets(ISet<Guid> tsUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@tsUids", DAL.SubDal.IEnumerableToSqlDataRecords(tsUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_Timesheet_ReadMinimalTimeSheetsByTsUids", sqlParameter);
		dataSet.Tables[0].TableName = "Timesheets";
		dataSet.Tables[1].TableName = "Actions";
		return dataSet;
	}

	public TimesheetDataSet ReadNonExistentTimesheet(Guid periodUid, Guid viewUid, Guid resUid, Guid creatorResUid, ISet<Guid> assnUids)
	{
		TimesheetDataSet timesheetDataSet = new ReadNonExistentTimesheetTimesheetDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@periodUid", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@viewUid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@creatorResUid", creatorResUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@assnUids", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		timesheetDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetDataSet, new string[15]
		{
			"Headers", "Lines", "Actuals", "CustomFields", "Actions", "Periods", "CFDefinition", "Admin", "LineClass", "Managers",
			"Auditor", "LineApprovalAuthority", "Assignments", "Tasks", "NewAssignments"
		}, "MSP_Timesheet_ReadNonExistentTimesheetByPeriodUid", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return timesheetDataSet;
	}

	public BatchResultForQuery<TimesheetDataSet> ReadNonExistentTimesheet(ISqlBatchRequest batch, Guid periodUid, Guid viewUid, Guid resUid, Guid creatorResUid, ISet<Guid> assnUids, Action<BatchResultForQuery<TimesheetDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@periodUid", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@viewUid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@creatorResUid", creatorResUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@assnUids", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[15]
		{
			"Headers", "Lines", "Actuals", "CustomFields", "Actions", "Periods", "CFDefinition", "Admin", "LineClass", "Managers",
			"Auditor", "LineApprovalAuthority", "Assignments", "Tasks", "NewAssignments"
		};
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Timesheet_ReadNonExistentTimesheetByPeriodUid", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<TimesheetDataSet>, TimesheetDataSet>(command, tableNames, callback);
	}

	public TimesheetDataSet ReadTimesheetByTsUid(Guid resUid, Guid tsUid, Guid auditorUid, ISet<Guid> assnUids, bool loadingForGrid)
	{
		TimesheetDataSet timesheetDataSet = new ReadTimesheetByTsUidTimesheetDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@auditorUid", auditorUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@assnUids", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@loadingForGrid", loadingForGrid, SqlDbType.Bit, ParameterDirection.Input);
		timesheetDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetDataSet, new string[15]
		{
			"Headers", "Lines", "Actuals", "CustomFields", "Actions", "Periods", "CFDefinition", "Admin", "LineClass", "Managers",
			"Auditor", "LineApprovalAuthority", "Assignments", "Tasks", "NewAssignments"
		}, "MSP_Timesheet_ReadTimesheetByTsUid", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return timesheetDataSet;
	}

	public BatchResultForQuery<TimesheetDataSet> ReadTimesheetByTsUid(ISqlBatchRequest batch, Guid resUid, Guid tsUid, Guid auditorUid, ISet<Guid> assnUids, bool loadingForGrid, Action<BatchResultForQuery<TimesheetDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@auditorUid", auditorUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@assnUids", DAL.SubDal.IEnumerableToSqlDataRecords(assnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@loadingForGrid", loadingForGrid, SqlDbType.Bit, ParameterDirection.Input);
		string[] tableNames = new string[15]
		{
			"Headers", "Lines", "Actuals", "CustomFields", "Actions", "Periods", "CFDefinition", "Admin", "LineClass", "Managers",
			"Auditor", "LineApprovalAuthority", "Assignments", "Tasks", "NewAssignments"
		};
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Timesheet_ReadTimesheetByTsUid", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<TimesheetDataSet>, TimesheetDataSet>(command, tableNames, callback);
	}

	public DataSet ReadTimesheetLines(Guid tsUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_Timesheet_ReadTimesheetLinesByTsUid", sqlParameter);
		dataSet.Tables[0].TableName = "Lines";
		return dataSet;
	}

	public TimesheetManagersDataSet ReadTimesheetManagers()
	{
		TimesheetManagersDataSet timesheetManagersDataSet = new TimesheetManagersDataSet();
		timesheetManagersDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetManagersDataSet, new string[1] { "TimesheetManagers" }, "MSP_Timesheet_ReadTimesheetManagers");
		return timesheetManagersDataSet;
	}

	public BatchResultForQuery<TimesheetManagersDataSet> ReadTimesheetManagers(ISqlBatchRequest batch, Action<BatchResultForQuery<TimesheetManagersDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "TimesheetManagers" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Timesheet_ReadTimesheetManagers");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<TimesheetManagersDataSet>, TimesheetManagersDataSet>(command, tableNames, callback);
	}

	public TimesheetDataSet ReadTimesheetSettings()
	{
		TimesheetDataSet timesheetDataSet = new TimesheetDataSet();
		timesheetDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetDataSet, new string[1] { "Admin" }, "MSP_Timesheet_ReadTimesheetSettings");
		return timesheetDataSet;
	}

	public BatchResultForQuery<TimesheetDataSet> ReadTimesheetSettings(ISqlBatchRequest batch, Action<BatchResultForQuery<TimesheetDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "Admin" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Timesheet_ReadTimesheetSettings");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<TimesheetDataSet>, TimesheetDataSet>(command, tableNames, callback);
	}

	public DataSet ReadTimeSheetUidsByLineUids(ISet<Guid> lineUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@lineUids", DAL.SubDal.IEnumerableToSqlDataRecords(lineUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_Timesheet_ReadTimeSheetUidsByLineUids", sqlParameter);
		return dataSet;
	}

	public DataSet ReadTSLinesToAutoApproveForProject(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_TIMESHEET_ReadTSLinesToAutoApproveForProject", sqlParameter);
		return dataSet;
	}

	public DataSet ReadTSLinesToAutoApproveNonAdmin()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_TIMESHEET_ReadTSLinesToAutoApproveNonAdmin");
		return dataSet;
	}

	public void ReviewTimesheet(Guid tsUid, Guid approverUid, byte statusEnum, byte actionEnum, string comment, bool clearActions)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@approverUid", approverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@statusEnum", statusEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@actionEnum", actionEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@clearActions", clearActions, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Timesheet_ReviewTimesheet", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
	}

	public void ReviewTimesheet(ISqlBatchRequest batch, Guid tsUid, Guid approverUid, byte statusEnum, byte actionEnum, string comment, bool clearActions, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@approverUid", approverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@statusEnum", statusEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@actionEnum", actionEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@clearActions", clearActions, SqlDbType.Bit, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Timesheet_ReviewTimesheet", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		batch.RequestExecuteNonQuery(command, callback);
	}

	protected void SaveTimesheet(Guid tsUid, Guid resUid, IEnumerable<TimesheetHeaderUdtRecord> header, IEnumerable<TimesheetLine3UdtRecord> lines, IEnumerable<TimesheetActualUdtRecord> actuals, IEnumerable<TimesheetAuditUdtRecord> audits, IEnumerable<TimesheetCustomFieldUdtRecord> customFields, ISet<Guid> removedLineUids, ISet<Guid> removedAssnUids)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@header", TimesheetHeaderUdtRecord.ToSqlDataRecords(header), "TimesheetHeader");
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@lines", TimesheetLine3UdtRecord.ToSqlDataRecords(lines), "TimesheetLine3");
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@actuals", TimesheetActualUdtRecord.ToSqlDataRecords(actuals), "TimesheetActual");
		SqlParameter sqlParameter6 = CreateStoredProcedureTableParameter("@audits", TimesheetAuditUdtRecord.ToSqlDataRecords(audits), "TimesheetAudit");
		SqlParameter sqlParameter7 = CreateStoredProcedureTableParameter("@customFields", TimesheetCustomFieldUdtRecord.ToSqlDataRecords(customFields), "TimesheetCustomField");
		SqlParameter sqlParameter8 = CreateStoredProcedureTableParameter("@removedLineUids", DAL.SubDal.IEnumerableToSqlDataRecords(removedLineUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter9 = CreateStoredProcedureTableParameter("@removedAssnUids", DAL.SubDal.IEnumerableToSqlDataRecords(removedAssnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_Timesheet_SaveTimesheet3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9);
	}

	public void SubmitLines(Guid tsUid, Guid resUid, Guid managerUid, string comment, ISet<Guid> lineUids)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@managerUid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@lineUids", DAL.SubDal.IEnumerableToSqlDataRecords(lineUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_Timesheet_SubmitLines", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public void SubmitTimesheet(Guid tsUid, Guid resUid, Guid approverUid, byte statusEnum, string comment)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@approverUid", approverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@statusEnum", statusEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Timesheet_SubmitTimesheet", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public void UpdateLineTransactions(Guid tsUid, ISet<Guid> tsLineUids, Guid resUid, byte actionEnum, string comment)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@tsLineUids", DAL.SubDal.IEnumerableToSqlDataRecords(tsLineUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@actionEnum", actionEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Timesheet_UpdateLineTransactions", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public void UpdateTimesheetManagers(ISet<Guid> managerUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@managerUids", DAL.SubDal.IEnumerableToSqlDataRecords(managerUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		ExecuteStoredProcedureNoResult("MSP_Timesheet_UpdateTimesheetManagers", sqlParameter);
	}

	public DataSet CheckProjectManagerResourceTimeOffPermissions(ISet<string> mgrClaims, Guid mgrUid, Guid resUid, DateTime startDate, DateTime finishDate)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@mgrClaims", DAL.SubDal.IEnumerableToSqlDataRecords(mgrClaims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@mgrUID", mgrUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@startDate", startDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@finishDate", finishDate, SqlDbType.DateTime, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_CheckProjectManagerResourceTimeOffPermissions", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return dataSet;
	}

	public DataSet CheckProjectTimesheetLinesPermissions(ISet<string> claims, Guid resUid, Guid tsUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_CheckProjectTimesheetLinesPermissions", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public void CleanupUnusedAdminTimeLines(Guid tsUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CleanupUnusedAdminTimeLines", sqlParameter);
	}

	public DataSet CountProjectTimesheetLines(Guid tsUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_CountProjectTimesheetLines", sqlParameter);
		return dataSet;
	}

	public DataSet CreateTimesheet(Guid tsUid, string tsName, string comment, Guid creatorResUid, Guid resUid, Guid periodUid, byte entryMode, byte preloadType)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@tsName", tsName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@creatorResUID", creatorResUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@entryMode", entryMode, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@preloadType", preloadType, SqlDbType.TinyInt, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_CreateTimesheet", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["TS_UID"] };
		dataSet.Tables[0].TableName = "TimesheetUID";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> CreateTimesheet(ISqlBatchRequest batch, Guid tsUid, string tsName, string comment, Guid creatorResUid, Guid resUid, Guid periodUid, byte entryMode, byte preloadType, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@tsName", tsName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@creatorResUID", creatorResUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@entryMode", entryMode, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@preloadType", preloadType, SqlDbType.TinyInt, ParameterDirection.Input);
		string[] tableNames = new string[1] { "TimesheetUID" };
		string[][] primaryKeys = new string[1][] { new string[1] { "TS_UID" } };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_CreateTimesheet", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8);
		return batch.RequestExecuteDataSet(command, tableNames, primaryKeys, callback);
	}

	public void CreateTimesheetAction(Guid tsUid, Guid? tsLineUid, Guid resUid, byte actionEnum, DateTime actionDate, string comment, int level, bool isHistory)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@tsLineUID", tsLineUid.HasValue ? ((object)tsLineUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@actionEnum", actionEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@actionDate", actionDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@level", level, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@isHistory", isHistory, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CreateTimesheetAction", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8);
	}

	public void CreateTimesheetAction(ISqlBatchRequest batch, Guid tsUid, Guid? tsLineUid, Guid resUid, byte actionEnum, DateTime actionDate, string comment, int level, bool isHistory, Action callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@tsLineUID", tsLineUid.HasValue ? ((object)tsLineUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@actionEnum", actionEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@actionDate", actionDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@comment", comment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@level", level, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@isHistory", isHistory, SqlDbType.Bit, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_CreateTimesheetAction", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8);
		batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet DeleteTimesheetActionByTsResUID(Guid tsUid, Guid? tsLineUid, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@tsLineUID", tsLineUid.HasValue ? ((object)tsLineUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_DeleteTimesheetActionByTsResUID", sqlParameter, sqlParameter2, sqlParameter3);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["TS_ACTION_LEVEL"] };
		dataSet.Tables[0].TableName = "Levels";
		return dataSet;
	}

	public TimesheetAuditExportDataSet ExportTimesheetAudit(DateTime auditStart, DateTime auditFinish, DateTime periodStart, DateTime periodFinish, int auditType)
	{
		TimesheetAuditExportDataSet timesheetAuditExportDataSet = new ExportTimesheetAuditTimesheetAuditExportDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@auditStart", auditStart, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@auditFinish", auditFinish, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@periodStart", periodStart, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@periodFinish", periodFinish, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@auditType", auditType, SqlDbType.Int, ParameterDirection.Input);
		timesheetAuditExportDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetAuditExportDataSet, new string[1] { "AuditExports" }, "MSP_WEB_SP_QRY_ExportTimesheetAudit", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return timesheetAuditExportDataSet;
	}

	public ResourceDataSet ReadTimesheetApprovers(Guid tsUid)
	{
		ResourceDataSet resourceDataSet = new ReadTimesheetApproversResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_WEB_SP_QRY_GetApproverList", sqlParameter);
		return resourceDataSet;
	}

	public DataSet GetAssignment(Guid assignmentUid, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@assignmentUID", assignmentUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAssignment", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_UID"] };
		dataSet.Tables[0].TableName = "Assignment";
		return dataSet;
	}

	public DataSet GetAssignmentToAddToTimesheetByResUid(Guid resUid, Guid timesheetUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timesheetUid", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAssignmentToAddToTimesheet_ByResUid", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_UID"] };
		dataSet.Tables[0].TableName = "Assignments";
		return dataSet;
	}

	public DataSet GetAssnToAddToTimesheetByResUid(Guid resUid, Guid timesheetUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timesheetUid", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAssnToAddToTimesheet_ByResUid", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["ASSN_UID"] };
		dataSet.Tables[0].TableName = "Assignments";
		return dataSet;
	}

	public TimePeriodDataSet GetCurrentOpenPeriod(DateTime date)
	{
		TimePeriodDataSet timePeriodDataSet = new TimePeriodDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@date", date, SqlDbType.DateTime, ParameterDirection.Input);
		timePeriodDataSet.EnforceConstraints = false;
		FillTypedDataSet(timePeriodDataSet, new string[1] { "TimePeriods" }, "MSP_WEB_SP_QRY_GetCurrentOpenPeriod", sqlParameter);
		return timePeriodDataSet;
	}

	public DataSet GetEligibleProjectsToPopulateTimesheet(Guid resUid, Guid periodUid, int allProjects)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@allProjects", allProjects, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetEligibleProjectsToPopulateTimesheet", sqlParameter, sqlParameter2, sqlParameter3);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["PROJ_UID"] };
		dataSet.Tables[0].TableName = "Projects";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetEligibleProjectsToPopulateTimesheet(ISqlBatchRequest batch, Guid resUid, Guid periodUid, int allProjects, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@allProjects", allProjects, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Projects" };
		string[][] primaryKeys = new string[1][] { new string[1] { "PROJ_UID" } };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_GetEligibleProjectsToPopulateTimesheet", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteDataSet(command, tableNames, primaryKeys, callback);
	}

	public DataSet GetEligibleProjectsToPopulateTS(Guid resUid, Guid periodUid, int allProjects)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@allProjects", allProjects, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetEligibleProjectsToPopulateTS", sqlParameter, sqlParameter2, sqlParameter3);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["PROJ_UID"] };
		dataSet.Tables[0].TableName = "Projects";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetEligibleProjectsToPopulateTS(ISqlBatchRequest batch, Guid resUid, Guid periodUid, int allProjects, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@allProjects", allProjects, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "Projects" };
		string[][] primaryKeys = new string[1][] { new string[1] { "PROJ_UID" } };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_GetEligibleProjectsToPopulateTS", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteDataSet(command, tableNames, primaryKeys, callback);
	}

	public DataSet GetResourceLateTimesheetCount(Guid resUid, DateTime today)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@today", today, SqlDbType.DateTime, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetMyResourceLateTimesheetCount", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "T";
		return dataSet;
	}

	public DataSet GetOneResource(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetOneResource", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["RES_UID"] };
		dataSet.Tables[0].TableName = "MSP_RESOURCE";
		return dataSet;
	}

	public DataSet GetProject(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetProject", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["PROJ_UID"] };
		dataSet.Tables[0].TableName = "Project";
		return dataSet;
	}

	public DataSet GetResourceTimesheetMgr(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetResourceTimesheetMgr", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["RES_UID"] };
		dataSet.Tables[0].TableName = "MSP_RESOURCE";
		return dataSet;
	}

	public DataSet GetTimesheetActualsByTSUID(Guid tsUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetTimesheetActualsByTSUID", sqlParameter);
		return dataSet;
	}

	public DataSet GetTimesheetsToCleanUp(DateTime start, DateTime finish)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@start", start, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@finish", finish, SqlDbType.DateTime, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetTimesheetsToCleanUp", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["TS_UID"] };
		return dataSet;
	}

	public TimesheetListDataSet ReadLateTimesheets(Guid resUid, DateTime today)
	{
		TimesheetListDataSet timesheetListDataSet = new ReadLateTimesheetsTimesheetListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@today", today, SqlDbType.DateTime, ParameterDirection.Input);
		timesheetListDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetListDataSet, new string[1] { "Timesheets" }, "MSP_WEB_SP_QRY_ReadMyLateTimesheets", sqlParameter, sqlParameter2);
		return timesheetListDataSet;
	}

	public TimesheetListDataSet ReadResourceLateTimesheets(Guid resUid, DateTime today)
	{
		TimesheetListDataSet timesheetListDataSet = new ReadResourceLateTimesheetsTimesheetListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@today", today, SqlDbType.DateTime, ParameterDirection.Input);
		timesheetListDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetListDataSet, new string[1] { "Timesheets" }, "MSP_WEB_SP_QRY_ReadMyResourceLateTimesheets", sqlParameter, sqlParameter2);
		return timesheetListDataSet;
	}

	public TimesheetListDataSet ReadTimeSheetsBetweenDates(Guid resUid, DateTime startDate, DateTime finishDate, int listSelect)
	{
		TimesheetListDataSet timesheetListDataSet = new ReadTimeSheetsBetweenDatesTimesheetListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@startDate", startDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@finishDate", finishDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@listSelect", listSelect, SqlDbType.Int, ParameterDirection.Input);
		timesheetListDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetListDataSet, new string[1] { "Timesheets" }, "MSP_WEB_SP_QRY_ReadMyTimeSheetsBetweenDates", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return timesheetListDataSet;
	}

	public ProjectTimesheetLinesDataSet ReadProjectTimesheetLines(ISet<string> claims, Guid resUid, int langId, Guid periodUid, int mode)
	{
		ProjectTimesheetLinesDataSet projectTimesheetLinesDataSet = new ReadProjectTimesheetLinesProjectTimesheetLinesDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@langID", langId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@mode", mode, SqlDbType.Int, ParameterDirection.Input);
		projectTimesheetLinesDataSet.EnforceConstraints = false;
		FillTypedDataSet(projectTimesheetLinesDataSet, new string[3] { "ProjectTimesheetLines", "Actuals", "CustomFields" }, "MSP_WEB_SP_QRY_ReadProjectTimesheetLines", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return projectTimesheetLinesDataSet;
	}

	public DataSet GetTimesheetLinesForApprovalsByAssnUIDs(ISet<Guid> acceptedAssnUids, ISet<Guid> rejectedAssnUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@acceptedAssnUIDs", DAL.SubDal.IEnumerableToSqlDataRecords(acceptedAssnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@rejectedAssnUIDs", DAL.SubDal.IEnumerableToSqlDataRecords(rejectedAssnUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadProjectTimesheetLinesForApprovalsByAssnUIDs", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public TimesheetListDataSet ReadReviewedTimesheets(Guid managerUid, DateTime start, DateTime finish, ISet<Guid> resUids, bool dontFilter)
	{
		TimesheetListDataSet timesheetListDataSet = new ReadReviewedTimesheetsTimesheetListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@managerUID", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@start", start, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@finish", finish, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@resUIDs", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@dontFilter", dontFilter, SqlDbType.Bit, ParameterDirection.Input);
		timesheetListDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetListDataSet, new string[1] { "Timesheets" }, "MSP_WEB_SP_QRY_ReadReviewedTimesheets", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return timesheetListDataSet;
	}

	public TimesheetListDataSet ReadTimesheetsPendingApproval(Guid managerUid, DateTime start, DateTime finish, ISet<Guid> resUids, bool dontFilter)
	{
		TimesheetListDataSet timesheetListDataSet = new ReadTimesheetsPendingApprovalTimesheetListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@managerUID", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@start", start, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@finish", finish, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@resUIDs", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@dontFilter", dontFilter, SqlDbType.Bit, ParameterDirection.Input);
		timesheetListDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetListDataSet, new string[1] { "Timesheets" }, "MSP_WEB_SP_QRY_ReadTimesheetsPendingApproval", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return timesheetListDataSet;
	}

	public TimesheetListDataSet ReadTimesheetsToAdjust(ISet<string> managerClaims, Guid managerUid, DateTime start, DateTime finish, ISet<Guid> resUids, bool dontFilter)
	{
		TimesheetListDataSet timesheetListDataSet = new ReadTimesheetsToAdjustTimesheetListDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@managerClaims", DAL.SubDal.IEnumerableToSqlDataRecords(managerClaims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@managerUID", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@start", start, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@finish", finish, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@resUIDs", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@dontFilter", dontFilter, SqlDbType.Bit, ParameterDirection.Input);
		timesheetListDataSet.EnforceConstraints = false;
		FillTypedDataSet(timesheetListDataSet, new string[1] { "Timesheets" }, "MSP_WEB_SP_QRY_ReadTimesheetsToAdjust", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return timesheetListDataSet;
	}

	public DataSet ReadTimeSheetUidByResPeriodUID(Guid resUid, Guid periodUid, int select)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@select", select, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadTimeSheetUidByResPeriodUID", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> ReadTimeSheetUidByResPeriodUID(ISqlBatchRequest batch, Guid resUid, Guid periodUid, int select, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@periodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@select", select, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_ReadTimeSheetUidByResPeriodUID", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	[DAL.BuildVersionClassReference(typeof(UpdateCurrentTimesheetViewSetDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public Guid UpdateCurrentTimesheetViewSet_Obsolete()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@newViewUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateCurrentTimesheetViewSet2", sqlParameter);
		return (Guid)sqlParameter.Value;
	}

	public Guid UpdateCurrentTimesheetViewSet()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@newViewUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateCurrentTimesheetViewSet3", sqlParameter);
		return (Guid)sqlParameter.Value;
	}

	public void UpdateTimesheetComment(Guid timesheetUid, string timesheetComment)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@timesheetUid", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timesheetComment", timesheetComment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateTimesheetComment", sqlParameter, sqlParameter2);
	}

	public void UpdateTimesheetStatus(Guid tsUid, byte statusEnum, bool controlledByOwner)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@tsUID", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@statusEnum", statusEnum, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@controlledByOwner", controlledByOwner, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_UpdateTimesheetStatus", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public ResourceDataSet GetAllWorkResourcesResCanView(ISet<string> claims, Guid resUid, Guid feaActUid)
	{
		ResourceDataSet resourceDataSet = new GetAllWorkResourcesResCanViewResourceDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@fea_act_uid", feaActUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		resourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_WEB_SP_SEC_GetAllWorkResourcesResCanView", sqlParameter, sqlParameter2, sqlParameter3);
		return resourceDataSet;
	}
}
