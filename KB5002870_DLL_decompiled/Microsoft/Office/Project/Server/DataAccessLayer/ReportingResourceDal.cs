using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingResourceDal : ReportingResourceDalBase
{
	private ReportingCustomFieldValuesDal m_reportingCustomFieldValuesDal;

	internal ReportingResourceDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingResourceDal can only be created on Reporting Store. This is a request to create ReportingResourceDal on " + store);
		}
		m_reportingCustomFieldValuesDal = dal.Reporting.ReportingCustomFieldValues;
	}

	public void SetTimephasedResourceData(ArrayList timeRangeArray, Guid[] resourceUidArray, bool[] validResourceFlagArray, ReportingResourceTimephasedDataSet timephasedResourceData)
	{
		if (resourceUidArray.Length > 0 && timeRangeArray.Count > 0)
		{
			ClearTimephasedResourceData(timeRangeArray, resourceUidArray, validResourceFlagArray);
			decimal oneHourOfCapacity = 600000m;
			TimephasedResourceDataUdtRecord record = new TimephasedResourceDataUdtRecord();
			IEnumerable<TimephasedResourceDataUdtRecord> timephasedResourceData2 = timephasedResourceData.ResourceTimephasedData.Rows.OfType<ReportingResourceTimephasedDataSet.ResourceTimephasedDataRow>().Select(delegate(ReportingResourceTimephasedDataSet.ResourceTimephasedDataRow dr)
			{
				record.ResourceUID = dr.ResourceUID;
				record.TimeByDay = dr.TimeByDay;
				record.Capacity = dr.Capacity / oneHourOfCapacity;
				record.BaseCapacity = dr.BaseCapacity / oneHourOfCapacity;
				return record;
			});
			_dal.Reporting.ReportingResource.SetTimephasedResourceData(timephasedResourceData2);
		}
	}

	public void ClearTimephasedResourceData(ArrayList timeRangeArray, Guid[] resourceUidArray, bool[] validResourceFlagArray)
	{
		if (resourceUidArray.Length <= 0 || timeRangeArray.Count <= 0)
		{
			return;
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DateStart", SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DateEnd", SqlDbType.DateTime, ParameterDirection.Input);
		using SqlCommand sqlCommand = CreateStoredProcedureCommand("MSP_Epm_ClearTimephasedResourceData", sqlParameter, sqlParameter2, sqlParameter3);
		for (int i = 0; i < resourceUidArray.Length; i++)
		{
			if (validResourceFlagArray[i])
			{
				sqlParameter.Value = resourceUidArray[i];
				for (int j = 0; j < timeRangeArray.Count; j++)
				{
					sqlParameter2.Value = ((TimeRange)timeRangeArray[j]).Start;
					sqlParameter3.Value = ((TimeRange)timeRangeArray[j]).End;
					ExecuteSqlCommandNoResult(sqlCommand);
				}
			}
		}
	}

	public TimeRange GetResourceCapacityTimeRange()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceCapacityStart", SqlDbType.DateTime, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceCapacityEnd", SqlDbType.DateTime, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetResourceCapacityTimeRange", sqlParameter, sqlParameter2);
		if (sqlParameter.Value == DBNull.Value || sqlParameter2.Value == DBNull.Value)
		{
			_dal.Context.Error.SendTraceTag(947154541u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] GetResourceCapacityTimeRange did not find the resource capacity time-range saved in RDB"));
			return null;
		}
		DateTime dtStart = (DateTime)sqlParameter.Value;
		DateTime dtEnd = (DateTime)sqlParameter2.Value;
		return new TimeRange(dtStart, dtEnd, 1440);
	}

	public bool ResourceExists(Guid resourceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsKnownResource", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_IsAKnownResource", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public bool TimesheetOwnerExists(Guid timesheetUid, out Guid resourceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@IsKnownResource", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_TS_IsTimesheetOwnerAKnownResource", sqlParameter, sqlParameter2, sqlParameter3);
		resourceUid = (Guid)sqlParameter2.Value;
		return (bool)sqlParameter3.Value;
	}

	public void SaveCapacityTimeRange(TimeRange timeRange)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceCapacityStart", timeRange.Start, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceCapacityEnd", timeRange.End, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetResourceCapacityTimeRange", sqlParameter, sqlParameter2);
	}

	public void SetNonTimePhasedResourceData(NonTimephasedResourceData resourceData)
	{
		TransferDataTableUsingSproc(resourceData.m_resourceDataset.ResourceData, "MSP_Epm_SetResourceData");
		Guid[] array = new Guid[resourceData.m_resourceDataset.ResourceData.Count];
		for (int i = 0; i < array.Length; i++)
		{
			ref Guid reference = ref array[i];
			reference = resourceData.m_resourceDataset.ResourceData[i].ResourceUID;
		}
		m_reportingCustomFieldValuesDal.DeleteCustomFieldValuesForEntities(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), array);
		if (resourceData.m_customFieldValuesCode.CustomFieldCodeData.Count > 0)
		{
			m_reportingCustomFieldValuesDal.TransferCustomFieldCodeData(resourceData.m_customFieldValuesCode);
		}
		if (resourceData.m_customFieldValuesDate.CustomFieldDateTimeData.Count > 0)
		{
			m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resourceData.m_customFieldValuesDate);
		}
		if (resourceData.m_customFieldValuesDuration.CustomFieldDecimalData.Count > 0)
		{
			m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resourceData.m_customFieldValuesDuration);
		}
		if (resourceData.m_customFieldValuesFlag.CustomFieldBooleanData.Count > 0)
		{
			m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resourceData.m_customFieldValuesFlag);
		}
		if (resourceData.m_customFieldValuesNumber.CustomFieldDecimalData.Count > 0)
		{
			m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resourceData.m_customFieldValuesNumber);
		}
		if (resourceData.m_customFieldValuesText.CustomFieldStringData.Count > 0)
		{
			m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resourceData.m_customFieldValuesText);
		}
	}

	public ReportingResourceUIDListDataSet GetEnterpriseResourceUidList()
	{
		ReportingResourceUIDListDataSet reportingResourceUIDListDataSet = new ReportingResourceUIDListDataSet();
		FillTypedDataSet(reportingResourceUIDListDataSet, new string[1] { "ListOfResourceUid" }, "MSP_Epm_GetEnterpriseResourceUidList");
		return reportingResourceUIDListDataSet;
	}

	public ReportingResourceUIDListDataSet GetEnterpriseResourceWithCapacityUidList()
	{
		ReportingResourceUIDListDataSet reportingResourceUIDListDataSet = new ReportingResourceUIDListDataSet();
		FillTypedDataSet(reportingResourceUIDListDataSet, new string[1] { "ListOfResourceUid" }, "MSP_Epm_GetEnterpriseResourceWithCapacityUidList");
		return reportingResourceUIDListDataSet;
	}

	public bool DeleteResource(Guid resourceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		if (ExecuteStoredProcedureReturnVal("MSP_Epm_DeleteResource", sqlParameter) != 0)
		{
			_dal.Context.Error.SendTraceTag(947154542u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Project server reporting system was requested to delete a resource that is not stored in reporting database. Resource UID: '{0}'", resourceUid);
			return false;
		}
		return true;
	}

	public BatchResultForQuery<ReportingResourceCapacityPlanningDataSet> GetResourceWorkForProjects_WorkAround(ISqlBatchRequest batch, ISet<Guid> resUids, int timeUnit, DateTime startTime, DateTime endTime, Action<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>> callback = null)
	{
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                SELECT \r\n                    RU.Item ResourceUID,\r\n                    ER.ResourceName ResourceName,\r\n                    MIN(EEBD.EngagementDate) TimeByDay,\r\n                    ISNULL(SUM(EEBD.CommittedWork), 0) Work,\r\n                    P.PROJ_UID ProjectUID,\r\n                    P.PROJ_NAME ProjectName\r\n                FROM @resUids RU\r\n                    INNER JOIN {0}.MSP_TVF_EpmResource(@siteId) ER ON RU.Item = ER.ResourceUID\r\n                    INNER JOIN {0}.MSP_TVF_EpmEngagementByDay_UserView(@siteId) EEBD ON RU.Item = EEBD.ResourceUID\r\n                    INNER JOIN {0}.MSP_TVF_TimeByDay(@siteId) TBD ON CONVERT(VARCHAR(11),EEBD.EngagementDate, 21) = CONVERT(VARCHAR(11),TBD.TimeByDay, 21)\r\n                    INNER JOIN {1}.MSP_TVF_PROJECTS(@siteId) P ON P.PROJ_UID = EEBD.ProjectUID\r\n                WHERE EEBD.EngagementDate >= @startTime\r\n                    AND EEBD.EngagementDate < @endTime\r\n                GROUP BY\r\n                RU.Item,\r\n                    ER.ResourceName,\r\n                    CASE \r\n                        WHEN @timeUnit = 0 THEN CAST(TBD.TimeByDay AS VARCHAR)\r\n                        WHEN @timeUnit = 1 THEN CAST(TBD.TimeYear AS VARCHAR) + '-' + CAST(TBD.TimeWeekOfTheYear AS VARCHAR)\r\n                        WHEN @timeUnit = 2 THEN CAST(TBD.TimeYear AS VARCHAR) + '-' + CAST(TBD.TimeMonthOfTheYear AS VARCHAR)\r\n                        WHEN @timeUnit = 3 THEN CAST(TBD.TimeYear AS VARCHAR) + '-' + CAST(TBD.TimeQuarter AS VARCHAR)\r\n                        WHEN @timeUnit = 4 THEN CAST(TBD.TimeYear AS VARCHAR)\r\n                        ELSE NULL\r\n                    END,\r\n                    P.PROJ_UID,\r\n                    P.PROJ_NAME\r\n                ORDER BY RU.Item, TimeByDay", new object[2]
		{
			_dal.Reporting.SchemaName,
			_dal.Operational.SchemaName
		});
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = commandText;
		sqlCommand.Parameters.Add(CreateStoredProcedureTableParameter("@resUids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@timeUnit", timeUnit, DbType.Int32, ParameterDirection.Input));
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, DbType.DateTime, ParameterDirection.Input));
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@endTime", endTime, DbType.DateTime, ParameterDirection.Input));
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingResourceCapacityPlanningDataSet>, ReportingResourceCapacityPlanningDataSet>(sqlCommand, new string[1] { "ResourceProjectData" });
	}
}
