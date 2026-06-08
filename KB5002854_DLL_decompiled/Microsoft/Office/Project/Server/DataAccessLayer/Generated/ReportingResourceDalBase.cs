using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ReportingResourceDalBase : DAL.SubDal
{
	protected class TimephasedResourceDataUdtRecord
	{
		internal Guid ResourceUID;

		internal DateTime TimeByDay;

		internal decimal Capacity;

		internal decimal BaseCapacity;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TimephasedResourceDataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("ResourceUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TimeByDay", SqlDbType.DateTime), new SqlMetaData("Capacity", SqlDbType.Decimal, 25, 6), new SqlMetaData("BaseCapacity", SqlDbType.Decimal, 25, 6));
			foreach (TimephasedResourceDataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.ResourceUID, udtRecord.TimeByDay, udtRecord.Capacity, udtRecord.BaseCapacity);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class ExportReportingResourceDataReportingResourceDataSet : ReportingResourceDataSet, ISerializable
	{
		public ExportReportingResourceDataReportingResourceDataSet()
		{
			DataColumnCollection columns = base.ResourceData.Columns;
			columns.Remove("ResourceStatusUID");
			columns.Remove("ResourceMaterialLabel");
			columns.Remove("ResourceHyperlink");
			columns.Remove("ResourceIsActive");
			columns.Remove("ResourceIsGeneric");
			columns.Remove("ResourceClientUniqueId");
			columns.Remove("ResourceCreatedRevisionCounter");
			columns.Remove("ResourceModifiedRevisionCounter");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingResourceDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal ReportingResourceDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	[DAL.BuildVersionClassReference(typeof(FilterInactiveTasksInCapacityPlanningDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ReportingResourceCapacityPlanningDataSet GetAssignmentByProject3_Obsolete(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "AssignmentByProjectData" }, "MSP_Epm_AssignmentByProject3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(FilterInactiveTasksInCapacityPlanningDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetAssignmentByProject3_Obsolete(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "AssignmentByProjectData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_AssignmentByProject3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	public ReportingResourceCapacityPlanningDataSet GetAssignmentByProject4(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "AssignmentByProjectData" }, "MSP_Epm_AssignmentByProject4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetAssignmentByProject4(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "AssignmentByProjectData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_AssignmentByProject4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	[DAL.BuildVersionClassReference(typeof(FilterInactiveTasksInCapacityPlanningDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ReportingResourceCapacityPlanningDataSet GetAssignmentByResource3_Obsolete(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "AssignmentByResourceData" }, "MSP_Epm_AssignmentByResource3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(FilterInactiveTasksInCapacityPlanningDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetAssignmentByResource3_Obsolete(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "AssignmentByResourceData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_AssignmentByResource3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	public ReportingResourceCapacityPlanningDataSet GetAssignmentByResource4(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "AssignmentByResourceData" }, "MSP_Epm_AssignmentByResource4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetAssignmentByResource4(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "AssignmentByResourceData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_AssignmentByResource4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	public ReportingResourceCapacityPlanningDataSet GetCapacitySum2(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "CapacitySumData" }, "MSP_Epm_CapacitySum2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return reportingResourceCapacityPlanningDataSet;
	}

	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetCapacitySum2(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "CapacitySumData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_CapacitySum2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	public ReportingItemsListDataSet GetExistingResourcesList()
	{
		ReportingItemsListDataSet reportingItemsListDataSet = new ReportingItemsListDataSet();
		reportingItemsListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingItemsListDataSet, new string[1] { "ItemsList" }, "MSP_Epm_GetExistingResourcesList");
		return reportingItemsListDataSet;
	}

	public ReportingResourceDataSet GetReportingAllResourcesData()
	{
		ReportingResourceDataSet reportingResourceDataSet = new ReportingResourceDataSet();
		reportingResourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceDataSet, new string[1] { "ResourceData" }, "MSP_Epm_GetReportingAllResourcesData");
		return reportingResourceDataSet;
	}

	public ReportingResourceTimephasedDataSet GetResourceCapacityData(Guid resourceUid)
	{
		ReportingResourceTimephasedDataSet reportingResourceTimephasedDataSet = new ReportingResourceTimephasedDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingResourceTimephasedDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceTimephasedDataSet, new string[1] { "ResourceTimephasedData" }, "MSP_Epm_GetReportingResourceCapacityData", sqlParameter);
		return reportingResourceTimephasedDataSet;
	}

	public ReportingCustomFieldVariantDataSet GetResourceCustomFieldValues(Guid resourceUid)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingCustomFieldVariantDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldVariantDataSet, new string[1] { "CustomFieldValueData" }, "MSP_Epm_GetReportingResourceCustomFieldValues", sqlParameter);
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingResourceDataSet GetReportingResourceData(Guid resourceUid)
	{
		ReportingResourceDataSet reportingResourceDataSet = new ReportingResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingResourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceDataSet, new string[1] { "ResourceData" }, "MSP_Epm_GetReportingResourceData", sqlParameter);
		return reportingResourceDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(FilterInactiveTasksInCapacityPlanningDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ReportingResourceCapacityPlanningDataSet GetAssignmentsForResources3_Obsolete(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "ResourceAssignmentData" }, "MSP_Epm_ResourceAssignmentData3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(FilterInactiveTasksInCapacityPlanningDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetAssignmentsForResources3_Obsolete(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "ResourceAssignmentData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_ResourceAssignmentData3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	public ReportingResourceCapacityPlanningDataSet GetAssignmentsForResources4(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "ResourceAssignmentData" }, "MSP_Epm_ResourceAssignmentData4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetAssignmentsForResources4(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "ResourceAssignmentData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_ResourceAssignmentData4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	public ReportingResourceCapacityPlanningDataSet GetCapacityForResources2(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "CapacityData" }, "MSP_Epm_ResourceCapacityData2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return reportingResourceCapacityPlanningDataSet;
	}

	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetCapacityForResources2(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "CapacityData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_ResourceCapacityData2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	[DAL.BuildVersionClassReference(typeof(ShowCompleteTSDataInCapacityPlanningDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ReportingResourceCapacityPlanningDataSet GetTimesheetsForResources2_Obsolete(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "TimesheetData" }, "MSP_Epm_ResourceTimesheetData2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return reportingResourceCapacityPlanningDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ShowCompleteTSDataInCapacityPlanningDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetTimesheetsForResources2_Obsolete(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "TimesheetData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_ResourceTimesheetData2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	public ReportingResourceCapacityPlanningDataSet GetTimesheetsForResources3(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "TimesheetData" }, "MSP_Epm_ResourceTimesheetData3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return reportingResourceCapacityPlanningDataSet;
	}

	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetTimesheetsForResources3(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "TimesheetData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_ResourceTimesheetData3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	public ReportingResourceCapacityPlanningDataSet GetResourceWorkForProjects3(ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek)
	{
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = new ReportingResourceCapacityPlanningDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		reportingResourceCapacityPlanningDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceCapacityPlanningDataSet, new string[1] { "ResourceProjectData" }, "MSP_Epm_ResourceWorkForProjects3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return reportingResourceCapacityPlanningDataSet;
	}

	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetResourceWorkForProjects3(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, bool includeProposedBookings, int firstDayOfWeek, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@includeProposedBookings", includeProposedBookings, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@firstDayOfWeek", firstDayOfWeek, SqlDbType.Int, ParameterDirection.Input);
		string[] tableNames = new string[1] { "ResourceProjectData" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Epm_ResourceWorkForProjects3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(command, tableNames, callback);
	}

	protected void SetTimephasedResourceData(IEnumerable<TimephasedResourceDataUdtRecord> timephasedData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@timephasedData", TimephasedResourceDataUdtRecord.ToSqlDataRecords(timephasedData), "TimephasedResourceData");
		ExecuteStoredProcedureNoResult("MSP_Epm_SetTimephasedResourceData", sqlParameter);
	}

	public ReportingResourceDataSet ExportReportingResourceData(Guid resourceUid)
	{
		ReportingResourceDataSet reportingResourceDataSet = new ExportReportingResourceDataReportingResourceDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingResourceDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingResourceDataSet, new string[3] { "ResourceData", "CustomFields", "ResourceCapacityData" }, "MSP_ExportReportingResourceData", sqlParameter);
		return reportingResourceDataSet;
	}
}
