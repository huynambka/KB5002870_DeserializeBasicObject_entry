using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200122C RID: 4652
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSolutionResourceUsageLog
	{
		// Token: 0x0600B875 RID: 47221 RVA: 0x004ACFC4 File Offset: 0x004AB1C4
		internal SPSolutionResourceUsageLog()
		{
		}

		// Token: 0x0600B876 RID: 47222 RVA: 0x004ACFCC File Offset: 0x004AB1CC
		public static void LogResourceUsage(SPSolutionResourceUsageRecord resourceUsageRecord)
		{
			SPSolutionResourceUsageLog.LogResourceUsage(resourceUsageRecord, false);
		}

		// Token: 0x0600B877 RID: 47223 RVA: 0x004ACFD8 File Offset: 0x004AB1D8
		public static void LogResourceUsage(SPSolutionResourceUsageRecord resourceUsageRecord, bool forceFlush)
		{
			if (resourceUsageRecord == null)
			{
				throw SPUtility.GetStandardArgumentException("record");
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(894208U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Logging resource usage record {0}", new object[] { resourceUsageRecord.ToString() });
			}
			Guid siteId = resourceUsageRecord.SiteId;
			SiteResourceUsageInfo siteResourceUsageInfo = SPSolutionResourceUsageLog.s_ResourceUsageCache[siteId];
			if (siteResourceUsageInfo == null)
			{
				siteResourceUsageInfo = new SiteResourceUsageInfo();
				SPSolutionResourceUsageLog.s_ResourceUsageCache[siteId] = siteResourceUsageInfo;
			}
			SPSolutionResourceUsageData spsolutionResourceUsageData = siteResourceUsageInfo.ResourceUsageData;
			if (spsolutionResourceUsageData == null)
			{
				lock (siteResourceUsageInfo)
				{
					spsolutionResourceUsageData = siteResourceUsageInfo.ResourceUsageData;
					if (spsolutionResourceUsageData == null)
					{
						siteResourceUsageInfo.ResourceUsageData = new SPSolutionResourceUsageData(siteId);
						spsolutionResourceUsageData = siteResourceUsageInfo.ResourceUsageData;
					}
				}
			}
			spsolutionResourceUsageData.LogResourceUsage(resourceUsageRecord);
			if (forceFlush)
			{
				lock (siteResourceUsageInfo)
				{
					siteResourceUsageInfo.ResourceUsageData = null;
				}
				spsolutionResourceUsageData.FlushResourceUsageLog();
				return;
			}
			SPSolutionResourceUsageLog.ScheduleFlushIfNecessary();
		}

		// Token: 0x0600B878 RID: 47224 RVA: 0x004AD0EC File Offset: 0x004AB2EC
		public static ICollection<SPSiteSolutionDailyResourceUsageRecord> GetSiteSolutionResourceUsage(Guid siteId, int? daysAgo)
		{
			List<SPSiteSolutionDailyResourceUsageRecord> list = new List<SPSiteSolutionDailyResourceUsageRecord>();
			using (SPSite spsite = new SPSite(siteId, new SPUserToken(null)))
			{
				SqlSession sqlSession = spsite.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteSolutionResourceUsage(new Guid?(siteId), daysAgo))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader != null && sqlDataReader.Read())
						{
							list.Add(new SPSiteSolutionDailyResourceUsageRecord
							{
								SolutionId = (Guid)sqlDataReader[0],
								ResourceId = (Guid)sqlDataReader[1],
								DaysAgo = (int)sqlDataReader[2],
								SampleCount = (int)sqlDataReader[3],
								ResourceUsage = (double)sqlDataReader[4]
							});
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600B879 RID: 47225 RVA: 0x004AD204 File Offset: 0x004AB404
		public static ICollection<SPSiteSolutionDailyResourceUsageRecord> GetSolutionResourceUsage(Guid siteId, Guid solutionId, int? daysAgo)
		{
			List<SPSiteSolutionDailyResourceUsageRecord> list = new List<SPSiteSolutionDailyResourceUsageRecord>();
			using (SPSite spsite = new SPSite(siteId, new SPUserToken(null)))
			{
				SqlSession sqlSession = spsite.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSolutionResourceUsage(new Guid?(siteId), new Guid?(solutionId), daysAgo))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader != null && sqlDataReader.Read())
						{
							list.Add(new SPSiteSolutionDailyResourceUsageRecord
							{
								SolutionId = (Guid)sqlDataReader[0],
								ResourceId = (Guid)sqlDataReader[1],
								DaysAgo = (int)sqlDataReader[2],
								SampleCount = (int)sqlDataReader[3],
								ResourceUsage = (double)sqlDataReader[4]
							});
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600B87A RID: 47226 RVA: 0x004AD320 File Offset: 0x004AB520
		public static SPSiteSolutionResourceUsageQuotaRecord GetSolutionResourceQuota(Guid siteId, Guid solutionId)
		{
			SPSiteSolutionResourceUsageQuotaRecord spsiteSolutionResourceUsageQuotaRecord = null;
			using (SPSite spsite = new SPSite(siteId, new SPUserToken(null)))
			{
				SqlSession sqlSession = spsite.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSolutionResourceQuota(new Guid?(siteId), new Guid?(solutionId)))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader != null && sqlDataReader.Read())
						{
							double num = (double)sqlDataReader[0];
							int num2 = (int)sqlDataReader[1];
							bool flag = (int)sqlDataReader[2] != 0;
							spsiteSolutionResourceUsageQuotaRecord = new SPSiteSolutionResourceUsageQuotaRecord(num, num2, flag);
						}
					}
				}
			}
			return spsiteSolutionResourceUsageQuotaRecord;
		}

		// Token: 0x0600B87B RID: 47227 RVA: 0x004AD404 File Offset: 0x004AB604
		private static void ScheduleFlushIfNecessary()
		{
			if (SPSolutionResourceUsageLog.s_iFlushScheduled == 0)
			{
				int num = Interlocked.CompareExchange(ref SPSolutionResourceUsageLog.s_iFlushScheduled, 1, 0);
				SPUserCodeService local = SPUserCodeService.Local;
				TimeSpan timeSpan;
				if (local != null)
				{
					timeSpan = new TimeSpan(0, 0, local.DataAggregationInterval);
				}
				else
				{
					timeSpan = new TimeSpan(0, 0, SPSolutionResourceUsageLog.s_MaxLogWindowSeconds);
				}
				if (num == 0)
				{
					SPSolutionResourceUsageLog.s_flushHandle = ThreadPool.RegisterWaitForSingleObject(new AutoResetEvent(false), new WaitOrTimerCallback(SPSolutionResourceUsageLog.ResourceLogFlushProc), null, timeSpan, true);
				}
			}
		}

		// Token: 0x0600B87C RID: 47228 RVA: 0x004AD475 File Offset: 0x004AB675
		internal static void ResourceLogFlushProc(object state, bool timedOut)
		{
			SPSolutionResourceUsageLog.ClearResourceUsageCache();
			Interlocked.CompareExchange(ref SPSolutionResourceUsageLog.s_iFlushScheduled, 0, 1);
		}

		// Token: 0x0600B87D RID: 47229 RVA: 0x004AD48C File Offset: 0x004AB68C
		internal static bool ClearResourceUsageCacheEntry(Guid siteId)
		{
			SiteResourceUsageInfo siteResourceUsageInfo = null;
			bool flag = SPSolutionResourceUsageLog.s_ResourceUsageCache.Remove(siteId, out siteResourceUsageInfo);
			if (flag && siteResourceUsageInfo != null)
			{
				SPSolutionResourceUsageData resourceUsageData = siteResourceUsageInfo.ResourceUsageData;
				if (resourceUsageData != null)
				{
					resourceUsageData.FlushResourceUsageLog();
				}
			}
			return flag;
		}

		// Token: 0x0600B87E RID: 47230 RVA: 0x004AD4C4 File Offset: 0x004AB6C4
		internal static void ClearResourceUsageCache()
		{
			SiteResourceUsageInfo[] allValuesAndClear = SPSolutionResourceUsageLog.s_ResourceUsageCache.GetAllValuesAndClear();
			for (int i = 0; i < allValuesAndClear.Length; i++)
			{
				SPSolutionResourceUsageData resourceUsageData = allValuesAndClear[i].ResourceUsageData;
				if (resourceUsageData != null)
				{
					resourceUsageData.FlushResourceUsageLog();
				}
			}
		}

		// Token: 0x0600B87F RID: 47231 RVA: 0x004AD4FC File Offset: 0x004AB6FC
		internal static SPSolutionResourceUsageAggregator GetAggregatorForResource(Guid resourceId)
		{
			SPSolutionResourceUsageAggregator spsolutionResourceUsageAggregator = null;
			SPUserCodeService local = SPUserCodeService.Local;
			if (!(local == null))
			{
				SPResourceMeasureCollection resourceMeasures = local.ResourceMeasures;
				if (resourceMeasures != null)
				{
					SPResourceMeasure spresourceMeasure = resourceMeasures[resourceId];
					if (!(spresourceMeasure == null))
					{
						spsolutionResourceUsageAggregator = spresourceMeasure.CreateAggregator();
					}
				}
			}
			if (spsolutionResourceUsageAggregator == null)
			{
				spsolutionResourceUsageAggregator = new SPSolutionResourceUsageAggregatorMean();
			}
			return spsolutionResourceUsageAggregator;
		}

		// Token: 0x0600B880 RID: 47232 RVA: 0x004AD548 File Offset: 0x004AB748
		internal static double? GetWeightForResource(Guid resourceId)
		{
			double? num = null;
			SPResourceMeasure spresourceMeasure = SPUserCodeService.Local.ResourceMeasures[resourceId];
			if (!(spresourceMeasure == null) && spresourceMeasure.ResourcesPerPoint != 0.0)
			{
				num = new double?(1.0 / spresourceMeasure.ResourcesPerPoint);
			}
			return num;
		}

		// Token: 0x0600B881 RID: 47233 RVA: 0x004AD5A0 File Offset: 0x004AB7A0
		internal static void UpdateResourceUsageForSolution(Guid siteId, Guid solutionId)
		{
			try
			{
				SPUserCodeService local = SPUserCodeService.Local;
				if (!(local == null))
				{
					SPResourceMeasureCollection resourceMeasures = local.ResourceMeasures;
					if (resourceMeasures != null)
					{
						ICollection<SPSiteSolutionDailyResourceUsageRecord> solutionResourceUsage = SPSolutionResourceUsageLog.GetSolutionResourceUsage(siteId, solutionId, new int?(0));
						double num = 0.0;
						int num2 = 0;
						string text = null;
						foreach (SPSiteSolutionDailyResourceUsageRecord spsiteSolutionDailyResourceUsageRecord in solutionResourceUsage)
						{
							double num3 = spsiteSolutionDailyResourceUsageRecord.ResourceUsage;
							double? weightForResource = SPSolutionResourceUsageLog.GetWeightForResource(spsiteSolutionDailyResourceUsageRecord.ResourceId);
							if (weightForResource != null)
							{
								num3 *= weightForResource.Value;
								SPResourceMeasure spresourceMeasure = resourceMeasures[spsiteSolutionDailyResourceUsageRecord.ResourceId];
								if (spresourceMeasure != null && spresourceMeasure.Name == SPResourceMeasureConstants.InvocationCount)
								{
									num2 = spsiteSolutionDailyResourceUsageRecord.SampleCount;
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
						SPUsageSolutionSandboxResourceMeasureEntry.LogSolutionSandboxResourceMeasureEntry(siteId, solutionId, text, num, num2, true);
						using (SPSite spsite = new SPSite(siteId, new SPUserToken(null)))
						{
							SqlSession sqlSession = spsite.SqlSession;
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSolutionResourceUsage(new Guid?(siteId), new Guid?(solutionId), new double?(num), new int?(num2)))
							{
								sqlSession.ExecuteNonQuery(spsqlCommand);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894209U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", new object[]
				{
					"Unexpected exception when updating solution resource usage information to database for site ID {1}, solution ID {2} Exception data: \n" + ex.ToString(),
					siteId.ToString(),
					solutionId.ToString()
				});
			}
		}

		// Token: 0x04006D13 RID: 27923
		private static SPVolatileCache<Guid, SiteResourceUsageInfo> s_ResourceUsageCache = new SPVolatileCache<Guid, SiteResourceUsageInfo>("Site Id Resource Usage Cache");

		// Token: 0x04006D14 RID: 27924
		private static int s_MaxLogWindowSeconds = 60;

		// Token: 0x04006D15 RID: 27925
		private static int s_iFlushScheduled;

		// Token: 0x04006D16 RID: 27926
		private static RegisteredWaitHandle s_flushHandle;
	}
}
