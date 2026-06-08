using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ABE RID: 2750
	internal class SPSitesHighVolumeFlagClassifier
	{
		// Token: 0x0600748C RID: 29836 RVA: 0x0035A020 File Offset: 0x00358220
		internal static void SetSitesHighWriteVolumeFlagByHours(SPContentDatabase db, uint hoursToAnalyze, uint highVolumeThresholdEventCount, uint maxHighWriteVolumeSitePercentile, bool resetExistingSites, out uint totalSiteCount, out uint highWriteVolumeSiteCount, out uint totalEventCount, DateTime? maxLastProcessedTime, int classifyThresholdLatencyMinutes)
		{
			totalSiteCount = 0U;
			highWriteVolumeSiteCount = 0U;
			totalEventCount = 0U;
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
					ULS.SendTraceTag(34420947U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetSitesHighWriteVolumeFlag - Low latency = {0} minutes. Skipping classification.", new object[] { Convert.ToInt64(timeSpan.TotalMinutes) });
					return;
				}
				SPChangeToken currentChangeToken = db.CurrentChangeToken;
				DateTime changeTime = currentChangeToken.ChangeTime;
				timeSpan = changeTime - lastProcessedFileDTMForToken;
				if (timeSpan.TotalMinutes < (double)classifyThresholdLatencyMinutes)
				{
					ULS.SendTraceTag(34420948U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetSitesHighWriteVolumeFlag - Low latency = {0} minutes. Skipping classification.", new object[] { Convert.ToInt64(timeSpan.TotalMinutes) });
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
			DateTime dateTime2 = DateTime.UtcNow.AddHours((double)(-(double)((ulong)hoursToAnalyze)));
			if (resetExistingSites && dateTime < dateTime2)
			{
				dateTime2 = dateTime;
			}
			else if (!resetExistingSites && lastProcessedFileDTMForToken < dateTime2)
			{
				dateTime2 = lastProcessedFileDTMForToken;
			}
			DateTime dateTime3 = dateTime2.AddHours(hoursToAnalyze);
			int num = (int)Math.Ceiling(hoursToAnalyze / 24.0);
			SqlParameter sqlParameter;
			SqlParameter sqlParameter2;
			SqlParameter sqlParameter3;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSitesHighWriteVolumeFlag(new int?(num), new DateTime?(lastProcessedFileDTMForToken), rewindPosTokenName, new int?((int)highVolumeThresholdEventCount), new int?((int)maxHighWriteVolumeSitePercentile), new DateTime?(dateTime), rewindPosTokenName2, new bool?(resetExistingSites), out sqlParameter, out sqlParameter2, out sqlParameter3, new DateTime?(dateTime2), new DateTime?(dateTime3), maxLastProcessedTime))
			{
				if (!db.SupportsSetHVSitesStartEndTime)
				{
					spsqlCommand.Parameters.RemoveAt("@EndTime");
					spsqlCommand.Parameters.RemoveAt("@StartTime");
				}
				if (!db.SupportsAVMaxFileSize)
				{
					spsqlCommand.Parameters.RemoveAt("@MaxLastProcessedTime");
				}
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
				totalSiteCount = (uint)((sqlParameter.Value != DBNull.Value) ? ((int)sqlParameter.Value) : 0);
				highWriteVolumeSiteCount = (uint)((sqlParameter2.Value != DBNull.Value) ? ((int)sqlParameter2.Value) : 0);
				totalEventCount = (uint)((sqlParameter3.Value != DBNull.Value) ? ((int)sqlParameter3.Value) : 0);
				ULS.SendTraceTag(24156059U, ULSCat.msoulscat_WSS_General, (spsqlCommand.ReturnValue != 0) ? ULSTraceLevel.High : ULSTraceLevel.Medium, "SetSitesHighWriteVolumeFlag - [ReturnValue:{0}][DBName:{1}][SiteCount:{2}][HVSiteCount:{3}][EventCount:{4}]", new object[] { spsqlCommand.ReturnValue, db.Name, totalSiteCount, highWriteVolumeSiteCount, totalEventCount });
			}
		}
	}
}
