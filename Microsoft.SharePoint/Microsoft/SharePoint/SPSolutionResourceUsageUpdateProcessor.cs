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
	// Token: 0x02001233 RID: 4659
	internal class SPSolutionResourceUsageUpdateProcessor : SPSolutionResourceUsageLogProcessor
	{
		// Token: 0x0600B894 RID: 47252 RVA: 0x004AE200 File Offset: 0x004AC400
		public SPSolutionResourceUsageUpdateProcessor(SqlSession session)
			: base(session)
		{
			this.m_BatchSproc = "proc_ProcessSolutionResourceUsageWindowedData";
			this.m_UpdateSproc = "proc_LogSolutionResourceUsageWindowed20";
			this.m_DeleteSproc = "proc_TruncateResourceUsageWindowed";
			this.m_OutputRecords = new Dictionary<SPSolutionResourceUsageKey, List<SPSolutionResourceUsageRecord>>();
			this.m_ResourceCount = SPUserCodeService.Local.ResourceMeasures[SPResourceMeasureConstants.InvocationCount];
		}

		// Token: 0x0600B895 RID: 47253 RVA: 0x004AE265 File Offset: 0x004AC465
		public override void Execute()
		{
			this.InitializeDaysAgo();
			base.LoadRecordsFromDatabase();
			base.DeleteOldRecords();
			this.FlushAggregatedDataToDatabase();
			this.FlushAggregatedDailyDataToDatabase();
			this.UpdateSolutionsTable();
			this.UpdateSitesResourceUsage();
			this.EnumResourceWarningSites();
		}

		// Token: 0x0600B896 RID: 47254 RVA: 0x004AE298 File Offset: 0x004AC498
		protected override SPSolutionResourceUsageRecord OnAggregatedRecord(SPSolutionResourceUsageRecord record)
		{
			SPSolutionResourceUsageKey spsolutionResourceUsageKey = new SPSolutionResourceUsageKey(record);
			List<SPSolutionResourceUsageRecord> list = null;
			if (!this.m_OutputRecords.TryGetValue(spsolutionResourceUsageKey, out list))
			{
				list = new List<SPSolutionResourceUsageRecord>();
				this.m_OutputRecords[spsolutionResourceUsageKey] = list;
			}
			list.Add(record);
			return record;
		}

		// Token: 0x0600B897 RID: 47255 RVA: 0x004AE2DC File Offset: 0x004AC4DC
		private void InitializeDaysAgo()
		{
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSolutionResourceUsageDailyOrdinal())
				{
					using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader != null && sqlDataReader.Read())
						{
							this.m_DaysAgo = new int?((int)sqlDataReader[0]);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894215U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when retrieving daily ordinal number information from database. Exception data: \n" + ex.ToString() });
				throw;
			}
		}

		// Token: 0x0600B898 RID: 47256 RVA: 0x004AE3A0 File Offset: 0x004AC5A0
		protected void EnumResourceWarningSites()
		{
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumResourceWarningSites())
				{
					using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader != null && sqlDataReader.Read())
						{
							this.ProcessSiteForWarning(new SPSiteResourceUsageWarningRecord
							{
								SiteId = (Guid)sqlDataReader[0],
								Flags = (int)sqlDataReader[1],
								CurrentResourceUsage = (double)sqlDataReader[2],
								AverageResourceUsage = (double)sqlDataReader[3],
								ResourceUsageWarning = (double)sqlDataReader[4],
								ResourceUsageMaximum = (double)sqlDataReader[5]
							});
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894216U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when enumerating sitecollection resource usage warning information from database. Exception data: \n" + ex.ToString() });
			}
		}

		// Token: 0x0600B899 RID: 47257 RVA: 0x004AE4D4 File Offset: 0x004AC6D4
		private void ProcessSiteForWarning(SPSiteResourceUsageWarningRecord record)
		{
			using (SPSite spsite = new SPSite(record.SiteId))
			{
				SPUser owner = spsite.Owner;
				SPUser secondaryContact = spsite.SecondaryContact;
				spsite.Request.SendResourceUsageWarningMail(spsite.Url, (owner != null) ? owner.Email : null, (secondaryContact != null) ? secondaryContact.Email : null, record.CurrentResourceUsage, record.AverageResourceUsage, record.ResourceUsageWarning, record.ResourceUsageMaximum);
				SPSite.BitField bitField;
				if (record.CurrentResourceUsage >= record.ResourceUsageMaximum)
				{
					bitField = SPSite.BitField.resourceMaxSent;
					ULS.PerfmonIncrement(PCID.ResourceQuotaCheckFailures, 1L);
					ULS.SendTraceTag(5575110U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Site collection (url: {0}, id: {1}) has exceeded its daily Sandbox Solution resource quota. An alert email has been sent to the site collection administrator.", new object[] { spsite.Url, spsite.ID });
				}
				else
				{
					bitField = SPSite.BitField.resourceWarnSent;
					ULS.PerfmonIncrement(PCID.ResourceQuotaCheckWarnings, 1L);
					ULS.SendTraceTag(5575111U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Site collection (url: {0}, id: {1}) is getting close to exceeding its daily Sandbox Solution resource quota. A warning email has been sent to the site collection administrator.", new object[] { spsite.Url, spsite.ID });
				}
				spsite.SetFlags(bitField);
			}
		}

		// Token: 0x0600B89A RID: 47258 RVA: 0x004AE618 File Offset: 0x004AC818
		protected void FlushAggregatedDailyDataToDatabase()
		{
			try
			{
				int i = 0;
				SPSolutionResourceUsageAggregator[] array = new SPSolutionResourceUsageAggregator[this.m_RecordDict.Count];
				this.m_RecordDict.Values.CopyTo(array, 0);
				for (i = 0; i < array.Length; i += 20)
				{
					using (SqlCommand sqlCommand = new SqlCommand(this.m_DailyUpdateSproc))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						int num = 0;
						while (num < 20 && num + i < array.Length)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[] { num + 1 });
							SPSolutionResourceUsageRecord spsolutionResourceUsageRecord = array[num + i].GetAggregatedRecord();
							spsolutionResourceUsageRecord = this.OnAggregatedRecord(spsolutionResourceUsageRecord);
							sqlCommand.Parameters.AddWithValue("@SiteId" + text, spsolutionResourceUsageRecord.SiteId);
							sqlCommand.Parameters.AddWithValue("@SolutionId" + text, spsolutionResourceUsageRecord.SolutionId);
							sqlCommand.Parameters.AddWithValue("@ResourceId" + text, spsolutionResourceUsageRecord.ResourceId);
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
				ULS.SendTraceTag(894217U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when flushing aggregated daily resource usage information to database. Exception data: \n" + ex.ToString() });
			}
		}

		// Token: 0x0600B89B RID: 47259 RVA: 0x004AE808 File Offset: 0x004ACA08
		protected void UpdateSolutionsTable()
		{
			try
			{
				List<SPSolutionResourceUsageRecord>[] array = new List<SPSolutionResourceUsageRecord>[this.m_OutputRecords.Count];
				this.m_OutputRecords.Values.CopyTo(array, 0);
				for (int i = 0; i < array.Length; i++)
				{
					double num = 0.0;
					int num2 = 0;
					string text = null;
					for (int j = 0; j < array[i].Count; j++)
					{
						SPSolutionResourceUsageRecord spsolutionResourceUsageRecord = array[i][j];
						double num3 = spsolutionResourceUsageRecord.ResourceUsage;
						double? weightForResource = SPSolutionResourceUsageLog.GetWeightForResource(spsolutionResourceUsageRecord.ResourceId);
						if (weightForResource != null)
						{
							num3 *= weightForResource.Value;
							SPResourceMeasure spresourceMeasure = SPUserCodeService.Local.ResourceMeasures[spsolutionResourceUsageRecord.ResourceId];
							if (spresourceMeasure != null && spresourceMeasure.Name == SPResourceMeasureConstants.InvocationCount)
							{
								num2 = spsolutionResourceUsageRecord.SampleCount;
							}
							else if (num3 > num)
							{
								if (null != spresourceMeasure)
								{
									text = spresourceMeasure.Name;
								}
								else
								{
									text = null;
								}
								num = num3;
							}
						}
					}
					SPUsageSolutionSandboxResourceMeasureEntry.LogSolutionSandboxResourceMeasureEntry(array[i][0].SiteId, array[i][0].SolutionId, text, num, num2, false);
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSolutionResourceUsage(new Guid?(array[i][0].SiteId), new Guid?(array[i][0].SolutionId), new double?(num), new int?(num2)))
					{
						this.m_SqlSession.ExecuteNonQuery(spsqlCommand);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894218U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when update solution  resource usage information in database. Exception data: \n" + ex.ToString() });
			}
		}

		// Token: 0x0600B89C RID: 47260 RVA: 0x004AEA00 File Offset: 0x004ACC00
		protected void UpdateSitesResourceUsage()
		{
			try
			{
				Guid[] array = new Guid[this.m_SitesDict.Count];
				this.m_SitesDict.Keys.CopyTo(array, 0);
				for (int i = 0; i < array.Length; i++)
				{
					this.UpdateSiteResourceUsage(array[i]);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894219U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected exception when update solution  resource usage information in database. Exception data: \n" + ex.ToString() });
			}
		}

		// Token: 0x0600B89D RID: 47261 RVA: 0x004AEA98 File Offset: 0x004ACC98
		private void UpdateSiteResourceUsage(Guid siteId)
		{
			double num = 0.0;
			string text = null;
			double num2 = 0.0;
			string text2 = null;
			this.GetCurrentResourceUsage(siteId, out num, out text);
			this.GetAverageResourceUsage(siteId, out num2, out text2);
			SPUsageSiteSandboxResourceMeasureEntry.LogSiteSandboxResourceMeasureEntry(siteId, text, num, text2, num2);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSiteResourceUsage(new Guid?(siteId), new double?(num), new double?(num2)))
			{
				this.m_SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600B89E RID: 47262 RVA: 0x004AEB28 File Offset: 0x004ACD28
		private void GetCurrentResourceUsage(Guid siteId, out double maxWeightedResourceUsage, out string resourceMeasureName)
		{
			maxWeightedResourceUsage = 0.0;
			resourceMeasureName = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAllResourceUsageForSiteToday(new Guid?(siteId)))
			{
				using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader != null && sqlDataReader.Read())
					{
						Guid guid = (Guid)sqlDataReader[0];
						double num = (double)sqlDataReader[1];
						double num2 = num;
						double? weightForResource = SPSolutionResourceUsageLog.GetWeightForResource(guid);
						if (weightForResource != null)
						{
							num2 *= weightForResource.Value;
							if (!(guid == this.m_ResourceCount.Id))
							{
								SPResourceMeasure spresourceMeasure = SPUserCodeService.Local.ResourceMeasures[guid];
								if (num2 > maxWeightedResourceUsage)
								{
									if (null != spresourceMeasure)
									{
										resourceMeasureName = spresourceMeasure.Name;
									}
									else
									{
										resourceMeasureName = null;
									}
									maxWeightedResourceUsage = num2;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600B89F RID: 47263 RVA: 0x004AEC2C File Offset: 0x004ACE2C
		private void GetAverageResourceUsage(Guid siteId, out double avgWeightedResourceUsage, out string resourceMeasureName)
		{
			avgWeightedResourceUsage = 0.0;
			resourceMeasureName = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAverageDailyResourceUsageForSite(new Guid?(siteId), new int?(base.RetentionDays)))
			{
				using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader != null && sqlDataReader.Read())
					{
						Guid guid = (Guid)sqlDataReader[0];
						double num = (double)sqlDataReader[1];
						double num2 = num;
						double? weightForResource = SPSolutionResourceUsageLog.GetWeightForResource(guid);
						if (weightForResource != null)
						{
							num2 *= weightForResource.Value;
							if (!(guid == this.m_ResourceCount.Id))
							{
								SPResourceMeasure spresourceMeasure = SPUserCodeService.Local.ResourceMeasures[guid];
								if (num2 > avgWeightedResourceUsage)
								{
									if (null != spresourceMeasure)
									{
										resourceMeasureName = spresourceMeasure.Name;
									}
									else
									{
										resourceMeasureName = null;
									}
									avgWeightedResourceUsage = num2;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x04006D30 RID: 27952
		protected string m_DailyUpdateSproc = "proc_LogSolutionResourceUsageDaily20";

		// Token: 0x04006D31 RID: 27953
		private Dictionary<SPSolutionResourceUsageKey, List<SPSolutionResourceUsageRecord>> m_OutputRecords;

		// Token: 0x04006D32 RID: 27954
		protected SPResourceMeasure m_ResourceCount;
	}
}
