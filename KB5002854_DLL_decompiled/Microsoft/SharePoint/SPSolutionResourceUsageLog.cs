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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionResourceUsageLog
{
	private static SPVolatileCache<Guid, SiteResourceUsageInfo> s_ResourceUsageCache = new SPVolatileCache<Guid, SiteResourceUsageInfo>("Site Id Resource Usage Cache");

	private static int s_MaxLogWindowSeconds = 60;

	private static int s_iFlushScheduled;

	private static RegisteredWaitHandle s_flushHandle;

	internal SPSolutionResourceUsageLog()
	{
	}

	public static void LogResourceUsage(SPSolutionResourceUsageRecord resourceUsageRecord)
	{
		LogResourceUsage(resourceUsageRecord, forceFlush: false);
	}

	public static void LogResourceUsage(SPSolutionResourceUsageRecord resourceUsageRecord, bool forceFlush)
	{
		if (resourceUsageRecord == null)
		{
			throw SPUtility.GetStandardArgumentException("record");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(894208u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Logging resource usage record {0}", resourceUsageRecord.ToString());
		}
		Guid siteId = resourceUsageRecord.SiteId;
		SiteResourceUsageInfo siteResourceUsageInfo = s_ResourceUsageCache[siteId];
		if (siteResourceUsageInfo == null)
		{
			siteResourceUsageInfo = new SiteResourceUsageInfo();
			s_ResourceUsageCache[siteId] = siteResourceUsageInfo;
		}
		SPSolutionResourceUsageData resourceUsageData = siteResourceUsageInfo.ResourceUsageData;
		if (resourceUsageData == null)
		{
			lock (siteResourceUsageInfo)
			{
				resourceUsageData = siteResourceUsageInfo.ResourceUsageData;
				if (resourceUsageData == null)
				{
					siteResourceUsageInfo.ResourceUsageData = new SPSolutionResourceUsageData(siteId);
					resourceUsageData = siteResourceUsageInfo.ResourceUsageData;
				}
			}
		}
		resourceUsageData.LogResourceUsage(resourceUsageRecord);
		if (forceFlush)
		{
			lock (siteResourceUsageInfo)
			{
				siteResourceUsageInfo.ResourceUsageData = null;
			}
			resourceUsageData.FlushResourceUsageLog();
		}
		else
		{
			ScheduleFlushIfNecessary();
		}
	}

	public static ICollection<SPSiteSolutionDailyResourceUsageRecord> GetSiteSolutionResourceUsage(Guid siteId, int? daysAgo)
	{
		List<SPSiteSolutionDailyResourceUsageRecord> list = new List<SPSiteSolutionDailyResourceUsageRecord>();
		using (SPSite sPSite = new SPSite(siteId, new SPUserToken(null)))
		{
			SqlSession sqlSession = sPSite.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteSolutionResourceUsage(siteId, daysAgo);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader != null && sqlDataReader.Read())
			{
				SPSiteSolutionDailyResourceUsageRecord sPSiteSolutionDailyResourceUsageRecord = new SPSiteSolutionDailyResourceUsageRecord();
				sPSiteSolutionDailyResourceUsageRecord.SolutionId = (Guid)sqlDataReader[0];
				sPSiteSolutionDailyResourceUsageRecord.ResourceId = (Guid)sqlDataReader[1];
				sPSiteSolutionDailyResourceUsageRecord.DaysAgo = (int)sqlDataReader[2];
				sPSiteSolutionDailyResourceUsageRecord.SampleCount = (int)sqlDataReader[3];
				sPSiteSolutionDailyResourceUsageRecord.ResourceUsage = (double)sqlDataReader[4];
				list.Add(sPSiteSolutionDailyResourceUsageRecord);
			}
		}
		return list;
	}

	public static ICollection<SPSiteSolutionDailyResourceUsageRecord> GetSolutionResourceUsage(Guid siteId, Guid solutionId, int? daysAgo)
	{
		List<SPSiteSolutionDailyResourceUsageRecord> list = new List<SPSiteSolutionDailyResourceUsageRecord>();
		using (SPSite sPSite = new SPSite(siteId, new SPUserToken(null)))
		{
			SqlSession sqlSession = sPSite.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSolutionResourceUsage(siteId, solutionId, daysAgo);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader != null && sqlDataReader.Read())
			{
				SPSiteSolutionDailyResourceUsageRecord sPSiteSolutionDailyResourceUsageRecord = new SPSiteSolutionDailyResourceUsageRecord();
				sPSiteSolutionDailyResourceUsageRecord.SolutionId = (Guid)sqlDataReader[0];
				sPSiteSolutionDailyResourceUsageRecord.ResourceId = (Guid)sqlDataReader[1];
				sPSiteSolutionDailyResourceUsageRecord.DaysAgo = (int)sqlDataReader[2];
				sPSiteSolutionDailyResourceUsageRecord.SampleCount = (int)sqlDataReader[3];
				sPSiteSolutionDailyResourceUsageRecord.ResourceUsage = (double)sqlDataReader[4];
				list.Add(sPSiteSolutionDailyResourceUsageRecord);
			}
		}
		return list;
	}

	public static SPSiteSolutionResourceUsageQuotaRecord GetSolutionResourceQuota(Guid siteId, Guid solutionId)
	{
		SPSiteSolutionResourceUsageQuotaRecord result = null;
		using (SPSite sPSite = new SPSite(siteId, new SPUserToken(null)))
		{
			SqlSession sqlSession = sPSite.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSolutionResourceQuota(siteId, solutionId);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader != null && sqlDataReader.Read())
			{
				double resourceQuota = (double)sqlDataReader[0];
				int recentInvocations = (int)sqlDataReader[1];
				bool resourceQuotaExceeded = (((int)sqlDataReader[2] != 0) ? true : false);
				result = new SPSiteSolutionResourceUsageQuotaRecord(resourceQuota, recentInvocations, resourceQuotaExceeded);
			}
		}
		return result;
	}

	private static void ScheduleFlushIfNecessary()
	{
		if (s_iFlushScheduled == 0)
		{
			int num = Interlocked.CompareExchange(ref s_iFlushScheduled, 1, 0);
			SPUserCodeService local = SPUserCodeService.Local;
			TimeSpan timeout = ((!(local != null)) ? new TimeSpan(0, 0, s_MaxLogWindowSeconds) : new TimeSpan(0, 0, local.DataAggregationInterval));
			if (num == 0)
			{
				s_flushHandle = ThreadPool.RegisterWaitForSingleObject(new AutoResetEvent(initialState: false), ResourceLogFlushProc, null, timeout, executeOnlyOnce: true);
			}
		}
	}

	internal static void ResourceLogFlushProc(object state, bool timedOut)
	{
		ClearResourceUsageCache();
		Interlocked.CompareExchange(ref s_iFlushScheduled, 0, 1);
	}

	internal static bool ClearResourceUsageCacheEntry(Guid siteId)
	{
		bool flag = false;
		SiteResourceUsageInfo value = null;
		flag = s_ResourceUsageCache.Remove(siteId, out value);
		if (flag)
		{
			value?.ResourceUsageData?.FlushResourceUsageLog();
		}
		return flag;
	}

	internal static void ClearResourceUsageCache()
	{
		SiteResourceUsageInfo[] allValuesAndClear = s_ResourceUsageCache.GetAllValuesAndClear();
		for (int i = 0; i < allValuesAndClear.Length; i++)
		{
			allValuesAndClear[i].ResourceUsageData?.FlushResourceUsageLog();
		}
	}

	internal static SPSolutionResourceUsageAggregator GetAggregatorForResource(Guid resourceId)
	{
		SPSolutionResourceUsageAggregator sPSolutionResourceUsageAggregator = null;
		SPUserCodeService local = SPUserCodeService.Local;
		if (!(local == null))
		{
			SPResourceMeasureCollection resourceMeasures = local.ResourceMeasures;
			if (resourceMeasures != null)
			{
				SPResourceMeasure sPResourceMeasure = resourceMeasures[resourceId];
				if (!(sPResourceMeasure == null))
				{
					sPSolutionResourceUsageAggregator = sPResourceMeasure.CreateAggregator();
				}
			}
		}
		if (sPSolutionResourceUsageAggregator == null)
		{
			sPSolutionResourceUsageAggregator = new SPSolutionResourceUsageAggregatorMean();
		}
		return sPSolutionResourceUsageAggregator;
	}

	internal static double? GetWeightForResource(Guid resourceId)
	{
		double? result = null;
		SPResourceMeasure sPResourceMeasure = SPUserCodeService.Local.ResourceMeasures[resourceId];
		if (!(sPResourceMeasure == null) && sPResourceMeasure.ResourcesPerPoint != 0.0)
		{
			result = 1.0 / sPResourceMeasure.ResourcesPerPoint;
		}
		return result;
	}

	internal static void UpdateResourceUsageForSolution(Guid siteId, Guid solutionId)
	{
		try
		{
			SPUserCodeService local = SPUserCodeService.Local;
			if (local == null)
			{
				return;
			}
			SPResourceMeasureCollection resourceMeasures = local.ResourceMeasures;
			if (resourceMeasures == null)
			{
				return;
			}
			ICollection<SPSiteSolutionDailyResourceUsageRecord> solutionResourceUsage = GetSolutionResourceUsage(siteId, solutionId, 0);
			double num = 0.0;
			int num2 = 0;
			string maxResourceMeasureName = null;
			foreach (SPSiteSolutionDailyResourceUsageRecord item in solutionResourceUsage)
			{
				double resourceUsage = item.ResourceUsage;
				double? weightForResource = GetWeightForResource(item.ResourceId);
				if (weightForResource.HasValue)
				{
					resourceUsage *= weightForResource.Value;
					SPResourceMeasure sPResourceMeasure = resourceMeasures[item.ResourceId];
					if (sPResourceMeasure != null && sPResourceMeasure.Name == SPResourceMeasureConstants.InvocationCount)
					{
						num2 = item.SampleCount;
					}
					else if (resourceUsage > num)
					{
						maxResourceMeasureName = ((!(null != sPResourceMeasure)) ? null : sPResourceMeasure.Name);
						num = resourceUsage;
					}
				}
			}
			SPUsageSolutionSandboxResourceMeasureEntry.LogSolutionSandboxResourceMeasureEntry(siteId, solutionId, maxResourceMeasureName, num, num2, onActivation: true);
			using SPSite sPSite = new SPSite(siteId, new SPUserToken(null));
			SqlSession sqlSession = sPSite.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSolutionResourceUsage(siteId, solutionId, num, num2);
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894209u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when updating solution resource usage information to database for site ID {1}, solution ID {2} Exception data: \n" + ex.ToString(), siteId.ToString(), solutionId.ToString());
		}
	}
}
