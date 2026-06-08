using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200122E RID: 4654
	internal class SPSolutionResourceUsageData
	{
		// Token: 0x0600B884 RID: 47236 RVA: 0x004AD806 File Offset: 0x004ABA06
		public SPSolutionResourceUsageData(Guid siteId)
		{
			this.m_SiteId = siteId;
			this.m_RecordDict = new Dictionary<SPSolutionResourceUsageDataKey, SPSolutionResourceUsageAggregator>();
		}

		// Token: 0x0600B885 RID: 47237 RVA: 0x004AD820 File Offset: 0x004ABA20
		internal bool LogResourceUsage(SPSolutionResourceUsageRecord usageRecord)
		{
			bool flag = false;
			lock (this)
			{
				SPSolutionResourceUsageDataKey spsolutionResourceUsageDataKey = new SPSolutionResourceUsageDataKey(usageRecord);
				SPSolutionResourceUsageAggregator spsolutionResourceUsageAggregator = null;
				if (!this.m_RecordDict.TryGetValue(spsolutionResourceUsageDataKey, out spsolutionResourceUsageAggregator))
				{
					spsolutionResourceUsageAggregator = SPSolutionResourceUsageLog.GetAggregatorForResource(spsolutionResourceUsageDataKey.ResourceId);
					this.m_RecordDict[spsolutionResourceUsageDataKey] = spsolutionResourceUsageAggregator;
				}
				spsolutionResourceUsageAggregator.AggregateRecord(usageRecord);
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600B886 RID: 47238 RVA: 0x004AD898 File Offset: 0x004ABA98
		internal void FlushResourceUsageLog()
		{
			if (this.m_RecordDict.Count > 0)
			{
				try
				{
					using (SPSite spsite = new SPSite(this.m_SiteId, new SPUserToken(null)))
					{
						this.FlushResourceUsageLogToDatabase(spsite.SqlSession);
					}
				}
				catch (Exception ex)
				{
					if (!(ex is FileNotFoundException))
					{
						ULS.SendTraceTag(894210U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when creating SPSite object to flush resource usage information to database. Exception data: \n" + ex.ToString() });
					}
				}
			}
		}

		// Token: 0x0600B887 RID: 47239 RVA: 0x004AD938 File Offset: 0x004ABB38
		private void FlushResourceUsageLogToDatabase(SqlSession sqlSession)
		{
			try
			{
				int num = 0;
				int num2 = 0;
				SPSolutionResourceUsageAggregator[] array = new SPSolutionResourceUsageAggregator[this.m_RecordDict.Count];
				this.m_RecordDict.Values.CopyTo(array, 0);
				while (num + num2 < array.Length)
				{
					using (SqlCommand sqlCommand = new SqlCommand("proc_LogSolutionResourceUsage20"))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.Parameters.AddWithValue("@SiteId", this.m_SiteId);
						while (num < 20 && num + num2 < array.Length)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[] { num + 1 });
							SPSolutionResourceUsageRecord aggregatedRecord = array[num + num2].GetAggregatedRecord();
							sqlCommand.Parameters.AddWithValue("@SolutionId" + text, aggregatedRecord.SolutionId);
							sqlCommand.Parameters.AddWithValue("@ResourceId" + text, aggregatedRecord.ResourceId);
							sqlCommand.Parameters.AddWithValue("@StartTime" + text, aggregatedRecord.StartTime);
							sqlCommand.Parameters.AddWithValue("@EndTime" + text, aggregatedRecord.EndTime);
							sqlCommand.Parameters.AddWithValue("@SampleCount" + text, aggregatedRecord.SampleCount);
							sqlCommand.Parameters.AddWithValue("@ResourceUsage" + text, aggregatedRecord.ResourceUsage);
							num++;
						}
						sqlSession.ExecuteNonQuery(sqlCommand);
					}
					num2 += 20;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894211U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when flushing resource usage information to database. Exception data: \n" + ex.ToString() });
			}
		}

		// Token: 0x04006D19 RID: 27929
		private Guid m_SiteId;

		// Token: 0x04006D1A RID: 27930
		private Dictionary<SPSolutionResourceUsageDataKey, SPSolutionResourceUsageAggregator> m_RecordDict;
	}
}
