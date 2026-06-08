using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPSolutionResourceUsageData
{
	private Guid m_SiteId;

	private Dictionary<SPSolutionResourceUsageDataKey, SPSolutionResourceUsageAggregator> m_RecordDict;

	public SPSolutionResourceUsageData(Guid siteId)
	{
		m_SiteId = siteId;
		m_RecordDict = new Dictionary<SPSolutionResourceUsageDataKey, SPSolutionResourceUsageAggregator>();
	}

	internal bool LogResourceUsage(SPSolutionResourceUsageRecord usageRecord)
	{
		bool flag = false;
		lock (this)
		{
			SPSolutionResourceUsageDataKey key = new SPSolutionResourceUsageDataKey(usageRecord);
			SPSolutionResourceUsageAggregator value = null;
			if (!m_RecordDict.TryGetValue(key, out value))
			{
				value = SPSolutionResourceUsageLog.GetAggregatorForResource(key.ResourceId);
				m_RecordDict[key] = value;
			}
			value.AggregateRecord(usageRecord);
			return true;
		}
	}

	internal void FlushResourceUsageLog()
	{
		if (m_RecordDict.Count <= 0)
		{
			return;
		}
		try
		{
			using SPSite sPSite = new SPSite(m_SiteId, new SPUserToken(null));
			FlushResourceUsageLogToDatabase(sPSite.SqlSession);
		}
		catch (Exception ex)
		{
			if (!(ex is FileNotFoundException))
			{
				ULS.SendTraceTag(894210u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when creating SPSite object to flush resource usage information to database. Exception data: \n" + ex.ToString());
			}
		}
	}

	private void FlushResourceUsageLogToDatabase(SqlSession sqlSession)
	{
		try
		{
			int i = 0;
			int j = 0;
			SPSolutionResourceUsageAggregator[] array = new SPSolutionResourceUsageAggregator[m_RecordDict.Count];
			m_RecordDict.Values.CopyTo(array, 0);
			for (; i + j < array.Length; j += 20)
			{
				using SqlCommand sqlCommand = new SqlCommand("proc_LogSolutionResourceUsage20");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@SiteId", m_SiteId);
				for (; i < 20 && i + j < array.Length; i++)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[1] { i + 1 });
					SPSolutionResourceUsageRecord aggregatedRecord = array[i + j].GetAggregatedRecord();
					sqlCommand.Parameters.AddWithValue("@SolutionId" + text, aggregatedRecord.SolutionId);
					sqlCommand.Parameters.AddWithValue("@ResourceId" + text, aggregatedRecord.ResourceId);
					sqlCommand.Parameters.AddWithValue("@StartTime" + text, aggregatedRecord.StartTime);
					sqlCommand.Parameters.AddWithValue("@EndTime" + text, aggregatedRecord.EndTime);
					sqlCommand.Parameters.AddWithValue("@SampleCount" + text, aggregatedRecord.SampleCount);
					sqlCommand.Parameters.AddWithValue("@ResourceUsage" + text, aggregatedRecord.ResourceUsage);
				}
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894211u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when flushing resource usage information to database. Exception data: \n" + ex.ToString());
		}
	}
}
