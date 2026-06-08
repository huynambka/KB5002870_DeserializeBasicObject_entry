using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001230 RID: 4656
	internal class SPSolutionResourceUsageLogProcessor
	{
		// Token: 0x0600B889 RID: 47241 RVA: 0x004ADB80 File Offset: 0x004ABD80
		public SPSolutionResourceUsageLogProcessor(SqlSession session)
		{
			this.m_StartId = null;
			this.m_NextBatchStartId = null;
			this.m_SqlSession = session;
			this.m_RecordDict = new Dictionary<SPSolutionResourceUsageDatabaseKey, SPSolutionResourceUsageAggregator>();
			this.m_SitesDict = new Dictionary<Guid, int>();
			this.m_RetentionDays = SPUserCodeService.Local.ResourceUsageRetentionDays;
			this.m_DaysAgo = null;
		}

		// Token: 0x17003743 RID: 14147
		// (get) Token: 0x0600B88A RID: 47242 RVA: 0x004ADC05 File Offset: 0x004ABE05
		protected int RetentionDays
		{
			get
			{
				return this.m_RetentionDays;
			}
		}

		// Token: 0x0600B88B RID: 47243 RVA: 0x004ADC0D File Offset: 0x004ABE0D
		public virtual void Execute()
		{
			this.LoadRecordsFromDatabase();
			this.FlushAggregatedDataToDatabase();
			this.DeleteOldRecords();
		}

		// Token: 0x0600B88C RID: 47244 RVA: 0x004ADC24 File Offset: 0x004ABE24
		private SPSolutionResourceUsageRecord ReadRecord(SqlDataReader reader)
		{
			SPSolutionResourceUsageRecord spsolutionResourceUsageRecord = new SPSolutionResourceUsageRecord();
			spsolutionResourceUsageRecord.SiteId = (Guid)reader[0];
			spsolutionResourceUsageRecord.SolutionId = (Guid)reader[1];
			spsolutionResourceUsageRecord.ResourceId = (Guid)reader[2];
			spsolutionResourceUsageRecord.StartTime = (DateTime)reader[3];
			spsolutionResourceUsageRecord.EndTime = (DateTime)reader[4];
			spsolutionResourceUsageRecord.SampleCount = (int)reader[5];
			spsolutionResourceUsageRecord.ResourceUsage = (double)reader[6];
			long num = (long)reader[7];
			if (this.m_StartId == null)
			{
				this.m_StartId = new long?(num);
			}
			if (this.m_NextBatchStartId == null || this.m_NextBatchStartId > num)
			{
				this.m_NextBatchStartId = new long?(num);
			}
			return spsolutionResourceUsageRecord;
		}

		// Token: 0x0600B88D RID: 47245 RVA: 0x004ADD14 File Offset: 0x004ABF14
		private void ProcessRecord(SPSolutionResourceUsageRecord record)
		{
			SPSolutionResourceUsageDatabaseKey spsolutionResourceUsageDatabaseKey = new SPSolutionResourceUsageDatabaseKey(record);
			SPSolutionResourceUsageAggregator spsolutionResourceUsageAggregator = null;
			if (!this.m_RecordDict.TryGetValue(spsolutionResourceUsageDatabaseKey, out spsolutionResourceUsageAggregator))
			{
				spsolutionResourceUsageAggregator = SPSolutionResourceUsageLog.GetAggregatorForResource(spsolutionResourceUsageDatabaseKey.ResourceId);
				this.m_RecordDict[spsolutionResourceUsageDatabaseKey] = spsolutionResourceUsageAggregator;
			}
			int num = 0;
			if (!this.m_SitesDict.TryGetValue(record.SiteId, out num))
			{
				this.m_SitesDict[record.SiteId] = 1;
			}
			else
			{
				Dictionary<Guid, int> sitesDict;
				Guid siteId;
				(sitesDict = this.m_SitesDict)[siteId = record.SiteId] = sitesDict[siteId] + 1;
			}
			spsolutionResourceUsageAggregator.AggregateRecord(record);
		}

		// Token: 0x0600B88E RID: 47246 RVA: 0x004ADDA7 File Offset: 0x004ABFA7
		protected void LoadRecordsFromDatabase()
		{
			while (this.LoadRecordBatch())
			{
			}
		}

		// Token: 0x0600B88F RID: 47247 RVA: 0x004ADDB4 File Offset: 0x004ABFB4
		private bool LoadRecordBatch()
		{
			bool flag = false;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(this.m_BatchSproc))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.AddWithValue("@IdStart", SPUtility.ObjectOrDbNull(this.m_NextBatchStartId));
					if (this.m_DaysAgo != null)
					{
						sqlCommand.Parameters.AddWithValue("@DaysAgo", SPUtility.ObjectOrDbNull(this.m_DaysAgo));
					}
					using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader != null && sqlDataReader.Read())
						{
							flag = true;
							SPSolutionResourceUsageRecord spsolutionResourceUsageRecord = this.ReadRecord(sqlDataReader);
							this.ProcessRecord(spsolutionResourceUsageRecord);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894212U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when aggregating resource usage information from database. Exception data: \n" + ex.ToString() });
			}
			return flag;
		}

		// Token: 0x0600B890 RID: 47248 RVA: 0x004ADED0 File Offset: 0x004AC0D0
		protected virtual SPSolutionResourceUsageRecord OnAggregatedRecord(SPSolutionResourceUsageRecord record)
		{
			return record;
		}

		// Token: 0x0600B891 RID: 47249 RVA: 0x004ADED4 File Offset: 0x004AC0D4
		protected virtual void FlushAggregatedDataToDatabase()
		{
			try
			{
				int i = 0;
				SPSolutionResourceUsageAggregator[] array = new SPSolutionResourceUsageAggregator[this.m_RecordDict.Count];
				this.m_RecordDict.Values.CopyTo(array, 0);
				for (i = 0; i < array.Length; i += 20)
				{
					using (SqlCommand sqlCommand = new SqlCommand(this.m_UpdateSproc))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.Parameters.AddWithValue("@DaysAgo", SPUtility.ObjectOrDbNull(this.m_DaysAgo));
						int num = 0;
						while (num < 20 && num + i < array.Length)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[] { num + 1 });
							SPSolutionResourceUsageRecord spsolutionResourceUsageRecord = array[num + i].GetAggregatedRecord();
							spsolutionResourceUsageRecord = this.OnAggregatedRecord(spsolutionResourceUsageRecord);
							sqlCommand.Parameters.AddWithValue("@SiteId" + text, spsolutionResourceUsageRecord.SiteId);
							sqlCommand.Parameters.AddWithValue("@SolutionId" + text, spsolutionResourceUsageRecord.SolutionId);
							sqlCommand.Parameters.AddWithValue("@ResourceId" + text, spsolutionResourceUsageRecord.ResourceId);
							sqlCommand.Parameters.AddWithValue("@StartTime" + text, spsolutionResourceUsageRecord.StartTime);
							sqlCommand.Parameters.AddWithValue("@EndTime" + text, spsolutionResourceUsageRecord.EndTime);
							sqlCommand.Parameters.AddWithValue("@SampleCount" + text, spsolutionResourceUsageRecord.SampleCount);
							sqlCommand.Parameters.AddWithValue("@ResourceUsage" + text, spsolutionResourceUsageRecord.ResourceUsage);
							num++;
						}
						this.m_SqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894213U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when flushing aggregated resource usage information to database. Exception data: \n" + ex.ToString() });
			}
		}

		// Token: 0x0600B892 RID: 47250 RVA: 0x004AE130 File Offset: 0x004AC330
		protected void DeleteOldRecords()
		{
			if (this.m_StartId != null)
			{
				try
				{
					using (SqlCommand sqlCommand = new SqlCommand(this.m_DeleteSproc))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.Parameters.AddWithValue("@IdStart", this.m_StartId);
						this.m_SqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(894214U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when deleting old resource usage information from database. Exception data: \n" + ex.ToString() });
				}
			}
		}

		// Token: 0x04006D1E RID: 27934
		protected Dictionary<SPSolutionResourceUsageDatabaseKey, SPSolutionResourceUsageAggregator> m_RecordDict;

		// Token: 0x04006D1F RID: 27935
		protected Dictionary<Guid, int> m_SitesDict;

		// Token: 0x04006D20 RID: 27936
		protected SqlSession m_SqlSession;

		// Token: 0x04006D21 RID: 27937
		protected long? m_StartId;

		// Token: 0x04006D22 RID: 27938
		protected long? m_NextBatchStartId;

		// Token: 0x04006D23 RID: 27939
		protected string m_BatchSproc = "proc_ProcessSolutionResourceUsageLogData";

		// Token: 0x04006D24 RID: 27940
		protected string m_UpdateSproc = "proc_LogSolutionResourceUsageWindowed20";

		// Token: 0x04006D25 RID: 27941
		protected string m_DeleteSproc = "proc_TruncateResourceUsageLog";

		// Token: 0x04006D26 RID: 27942
		protected int m_RetentionDays;

		// Token: 0x04006D27 RID: 27943
		protected int? m_DaysAgo;
	}
}
