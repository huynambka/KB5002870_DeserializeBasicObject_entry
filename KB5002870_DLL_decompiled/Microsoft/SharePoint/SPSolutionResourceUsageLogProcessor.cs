using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPSolutionResourceUsageLogProcessor
{
	protected Dictionary<SPSolutionResourceUsageDatabaseKey, SPSolutionResourceUsageAggregator> m_RecordDict;

	protected Dictionary<Guid, int> m_SitesDict;

	protected SqlSession m_SqlSession;

	protected long? m_StartId;

	protected long? m_NextBatchStartId;

	protected string m_BatchSproc = "proc_ProcessSolutionResourceUsageLogData";

	protected string m_UpdateSproc = "proc_LogSolutionResourceUsageWindowed20";

	protected string m_DeleteSproc = "proc_TruncateResourceUsageLog";

	protected int m_RetentionDays;

	protected int? m_DaysAgo;

	protected int RetentionDays => m_RetentionDays;

	public SPSolutionResourceUsageLogProcessor(SqlSession session)
	{
		m_StartId = null;
		m_NextBatchStartId = null;
		m_SqlSession = session;
		m_RecordDict = new Dictionary<SPSolutionResourceUsageDatabaseKey, SPSolutionResourceUsageAggregator>();
		m_SitesDict = new Dictionary<Guid, int>();
		m_RetentionDays = SPUserCodeService.Local.ResourceUsageRetentionDays;
		m_DaysAgo = null;
	}

	public virtual void Execute()
	{
		LoadRecordsFromDatabase();
		FlushAggregatedDataToDatabase();
		DeleteOldRecords();
	}

	private SPSolutionResourceUsageRecord ReadRecord(SqlDataReader reader)
	{
		SPSolutionResourceUsageRecord sPSolutionResourceUsageRecord = new SPSolutionResourceUsageRecord();
		sPSolutionResourceUsageRecord.SiteId = (Guid)reader[0];
		sPSolutionResourceUsageRecord.SolutionId = (Guid)reader[1];
		sPSolutionResourceUsageRecord.ResourceId = (Guid)reader[2];
		sPSolutionResourceUsageRecord.StartTime = (DateTime)reader[3];
		sPSolutionResourceUsageRecord.EndTime = (DateTime)reader[4];
		sPSolutionResourceUsageRecord.SampleCount = (int)reader[5];
		sPSolutionResourceUsageRecord.ResourceUsage = (double)reader[6];
		long num = (long)reader[7];
		if (!m_StartId.HasValue)
		{
			m_StartId = num;
		}
		if (!m_NextBatchStartId.HasValue || m_NextBatchStartId > num)
		{
			m_NextBatchStartId = num;
		}
		return sPSolutionResourceUsageRecord;
	}

	private void ProcessRecord(SPSolutionResourceUsageRecord record)
	{
		SPSolutionResourceUsageDatabaseKey key = new SPSolutionResourceUsageDatabaseKey(record);
		SPSolutionResourceUsageAggregator value = null;
		if (!m_RecordDict.TryGetValue(key, out value))
		{
			value = SPSolutionResourceUsageLog.GetAggregatorForResource(key.ResourceId);
			m_RecordDict[key] = value;
		}
		int value2 = 0;
		if (!m_SitesDict.TryGetValue(record.SiteId, out value2))
		{
			m_SitesDict[record.SiteId] = 1;
		}
		else
		{
			m_SitesDict[record.SiteId]++;
		}
		value.AggregateRecord(record);
	}

	protected void LoadRecordsFromDatabase()
	{
		while (LoadRecordBatch())
		{
		}
	}

	private bool LoadRecordBatch()
	{
		bool result = false;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(m_BatchSproc);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddWithValue("@IdStart", SPUtility.ObjectOrDbNull(m_NextBatchStartId));
			if (m_DaysAgo.HasValue)
			{
				sqlCommand.Parameters.AddWithValue("@DaysAgo", SPUtility.ObjectOrDbNull(m_DaysAgo));
			}
			using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader != null && sqlDataReader.Read())
			{
				result = true;
				SPSolutionResourceUsageRecord record = ReadRecord(sqlDataReader);
				ProcessRecord(record);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894212u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when aggregating resource usage information from database. Exception data: \n" + ex.ToString());
		}
		return result;
	}

	protected virtual SPSolutionResourceUsageRecord OnAggregatedRecord(SPSolutionResourceUsageRecord record)
	{
		return record;
	}

	protected virtual void FlushAggregatedDataToDatabase()
	{
		try
		{
			int num = 0;
			int num2 = 0;
			SPSolutionResourceUsageAggregator[] array = new SPSolutionResourceUsageAggregator[m_RecordDict.Count];
			m_RecordDict.Values.CopyTo(array, 0);
			for (num2 = 0; num2 < array.Length; num2 += 20)
			{
				using SqlCommand sqlCommand = new SqlCommand(m_UpdateSproc);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@DaysAgo", SPUtility.ObjectOrDbNull(m_DaysAgo));
				for (num = 0; num < 20 && num + num2 < array.Length; num++)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[1] { num + 1 });
					SPSolutionResourceUsageRecord aggregatedRecord = array[num + num2].GetAggregatedRecord();
					aggregatedRecord = OnAggregatedRecord(aggregatedRecord);
					sqlCommand.Parameters.AddWithValue("@SiteId" + text, aggregatedRecord.SiteId);
					sqlCommand.Parameters.AddWithValue("@SolutionId" + text, aggregatedRecord.SolutionId);
					sqlCommand.Parameters.AddWithValue("@ResourceId" + text, aggregatedRecord.ResourceId);
					sqlCommand.Parameters.AddWithValue("@StartTime" + text, aggregatedRecord.StartTime);
					sqlCommand.Parameters.AddWithValue("@EndTime" + text, aggregatedRecord.EndTime);
					sqlCommand.Parameters.AddWithValue("@SampleCount" + text, aggregatedRecord.SampleCount);
					sqlCommand.Parameters.AddWithValue("@ResourceUsage" + text, aggregatedRecord.ResourceUsage);
				}
				m_SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894213u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when flushing aggregated resource usage information to database. Exception data: \n" + ex.ToString());
		}
	}

	protected void DeleteOldRecords()
	{
		if (!m_StartId.HasValue)
		{
			return;
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(m_DeleteSproc);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddWithValue("@IdStart", m_StartId);
			m_SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894214u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when deleting old resource usage information from database. Exception data: \n" + ex.ToString());
		}
	}
}
