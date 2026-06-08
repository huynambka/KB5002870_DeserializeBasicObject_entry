using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPSitesHighVolumeFlagClassifier
{
	internal static void SetSitesHighWriteVolumeFlagByHours(SPContentDatabase db, uint hoursToAnalyze, uint highVolumeThresholdEventCount, uint maxHighWriteVolumeSitePercentile, bool resetExistingSites, out uint totalSiteCount, out uint highWriteVolumeSiteCount, out uint totalEventCount, DateTime? maxLastProcessedTime, int classifyThresholdLatencyMinutes)
	{
		totalSiteCount = 0u;
		highWriteVolumeSiteCount = 0u;
		totalEventCount = 0u;
		if (db == null)
		{
			throw new ArgumentNullException("db");
		}
		if (!db.SupportsSetSitesHVFlag)
		{
			return;
		}
		string uniqueTokenName = SPDocumentChangeProcessingJob.GetUniqueTokenName<SPAntivirusScanningChangeJob>();
		string rewindPosTokenName = SPDocumentChangeProcessingJob.GetRewindPosTokenName(uniqueTokenName);
		DateTime lastProcessedFileDTMForToken = SPDocumentChangeProcessingJob.GetLastProcessedFileDTMForToken(db, uniqueTokenName, DateTime.UtcNow);
		if (classifyThresholdLatencyMinutes > 0)
		{
			TimeSpan timeSpan = DateTime.UtcNow - lastProcessedFileDTMForToken;
			if (timeSpan.TotalMinutes < (double)classifyThresholdLatencyMinutes)
			{
				ULS.SendTraceTag(34420947u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetSitesHighWriteVolumeFlag - Low latency = {0} minutes. Skipping classification.", Convert.ToInt64(timeSpan.TotalMinutes));
				return;
			}
			SPChangeToken currentChangeToken = db.CurrentChangeToken;
			DateTime changeTime = currentChangeToken.ChangeTime;
			timeSpan = changeTime - lastProcessedFileDTMForToken;
			if (timeSpan.TotalMinutes < (double)classifyThresholdLatencyMinutes)
			{
				ULS.SendTraceTag(34420948u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetSitesHighWriteVolumeFlag - Low latency = {0} minutes. Skipping classification.", Convert.ToInt64(timeSpan.TotalMinutes));
				return;
			}
		}
		string uniqueTokenName2 = SPDocumentChangeProcessingJob.GetUniqueTokenName<SPHighVolumeWriteAntivirusIncJob>();
		string rewindPosTokenName2 = SPDocumentChangeProcessingJob.GetRewindPosTokenName(uniqueTokenName2);
		DateTime dateTime = DateTime.UtcNow;
		if (resetExistingSites)
		{
			dateTime = SPDocumentChangeProcessingJob.GetLastProcessedFileDTMForToken(db, uniqueTokenName2, DateTime.UtcNow);
		}
		DateTime dateTime2 = DateTime.UtcNow.AddHours(0L - (long)hoursToAnalyze);
		if (resetExistingSites && dateTime < dateTime2)
		{
			dateTime2 = dateTime;
		}
		else if (!resetExistingSites && lastProcessedFileDTMForToken < dateTime2)
		{
			dateTime2 = lastProcessedFileDTMForToken;
		}
		DateTime value = dateTime2.AddHours(hoursToAnalyze);
		int value2 = (int)Math.Ceiling((double)hoursToAnalyze / 24.0);
		SqlParameter SiteCount;
		SqlParameter HVSiteCount;
		SqlParameter EventCount;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetSitesHighWriteVolumeFlag(value2, lastProcessedFileDTMForToken, rewindPosTokenName, (int)highVolumeThresholdEventCount, (int)maxHighWriteVolumeSitePercentile, dateTime, rewindPosTokenName2, resetExistingSites, out SiteCount, out HVSiteCount, out EventCount, dateTime2, value, maxLastProcessedTime);
		if (!db.SupportsSetHVSitesStartEndTime)
		{
			sPSqlCommand.Parameters.RemoveAt("@EndTime");
			sPSqlCommand.Parameters.RemoveAt("@StartTime");
		}
		if (!db.SupportsAVMaxFileSize)
		{
			sPSqlCommand.Parameters.RemoveAt("@MaxLastProcessedTime");
		}
		db.SqlSession.ExecuteNonQuery(sPSqlCommand);
		totalSiteCount = ((SiteCount.Value != DBNull.Value) ? ((uint)(int)SiteCount.Value) : 0u);
		highWriteVolumeSiteCount = ((HVSiteCount.Value != DBNull.Value) ? ((uint)(int)HVSiteCount.Value) : 0u);
		totalEventCount = ((EventCount.Value != DBNull.Value) ? ((uint)(int)EventCount.Value) : 0u);
		ULS.SendTraceTag(24156059u, ULSCat.msoulscat_WSS_General, (sPSqlCommand.ReturnValue != 0) ? ULSTraceLevel.High : ULSTraceLevel.Medium, "SetSitesHighWriteVolumeFlag - [ReturnValue:{0}][DBName:{1}][SiteCount:{2}][HVSiteCount:{3}][EventCount:{4}]", sPSqlCommand.ReturnValue, db.Name, totalSiteCount, highWriteVolumeSiteCount, totalEventCount);
	}
}
