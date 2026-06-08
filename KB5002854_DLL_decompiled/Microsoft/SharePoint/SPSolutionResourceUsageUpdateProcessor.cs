using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPSolutionResourceUsageUpdateProcessor : SPSolutionResourceUsageLogProcessor
{
	protected string m_DailyUpdateSproc = "proc_LogSolutionResourceUsageDaily20";

	private Dictionary<SPSolutionResourceUsageKey, List<SPSolutionResourceUsageRecord>> m_OutputRecords;

	protected SPResourceMeasure m_ResourceCount;

	public SPSolutionResourceUsageUpdateProcessor(SqlSession session)
		: base(session)
	{
		m_BatchSproc = "proc_ProcessSolutionResourceUsageWindowedData";
		m_UpdateSproc = "proc_LogSolutionResourceUsageWindowed20";
		m_DeleteSproc = "proc_TruncateResourceUsageWindowed";
		m_OutputRecords = new Dictionary<SPSolutionResourceUsageKey, List<SPSolutionResourceUsageRecord>>();
		m_ResourceCount = SPUserCodeService.Local.ResourceMeasures[SPResourceMeasureConstants.InvocationCount];
	}

	public override void Execute()
	{
		InitializeDaysAgo();
		LoadRecordsFromDatabase();
		DeleteOldRecords();
		FlushAggregatedDataToDatabase();
		FlushAggregatedDailyDataToDatabase();
		UpdateSolutionsTable();
		UpdateSitesResourceUsage();
		EnumResourceWarningSites();
	}

	protected override SPSolutionResourceUsageRecord OnAggregatedRecord(SPSolutionResourceUsageRecord record)
	{
		SPSolutionResourceUsageKey key = new SPSolutionResourceUsageKey(record);
		List<SPSolutionResourceUsageRecord> value = null;
		if (!m_OutputRecords.TryGetValue(key, out value))
		{
			value = new List<SPSolutionResourceUsageRecord>();
			m_OutputRecords[key] = value;
		}
		value.Add(record);
		return record;
	}

	private void InitializeDaysAgo()
	{
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSolutionResourceUsageDailyOrdinal();
			using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader != null && sqlDataReader.Read())
			{
				m_DaysAgo = (int)sqlDataReader[0];
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894215u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when retrieving daily ordinal number information from database. Exception data: \n" + ex.ToString());
			throw;
		}
	}

	protected void EnumResourceWarningSites()
	{
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumResourceWarningSites();
			using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader != null && sqlDataReader.Read())
			{
				ProcessSiteForWarning(new SPSiteResourceUsageWarningRecord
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
		catch (Exception ex)
		{
			ULS.SendTraceTag(894216u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when enumerating sitecollection resource usage warning information from database. Exception data: \n" + ex.ToString());
		}
	}

	private void ProcessSiteForWarning(SPSiteResourceUsageWarningRecord record)
	{
		using SPSite sPSite = new SPSite(record.SiteId);
		SPUser owner = sPSite.Owner;
		SPUser secondaryContact = sPSite.SecondaryContact;
		sPSite.Request.SendResourceUsageWarningMail(sPSite.Url, owner?.Email, secondaryContact?.Email, record.CurrentResourceUsage, record.AverageResourceUsage, record.ResourceUsageWarning, record.ResourceUsageMaximum);
		SPSite.BitField flags;
		if (record.CurrentResourceUsage >= record.ResourceUsageMaximum)
		{
			flags = SPSite.BitField.resourceMaxSent;
			ULS.PerfmonIncrement(PCID.ResourceQuotaCheckFailures, 1L);
			ULS.SendTraceTag(5575110u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Site collection (url: {0}, id: {1}) has exceeded its daily Sandbox Solution resource quota. An alert email has been sent to the site collection administrator.", sPSite.Url, sPSite.ID);
		}
		else
		{
			flags = SPSite.BitField.resourceWarnSent;
			ULS.PerfmonIncrement(PCID.ResourceQuotaCheckWarnings, 1L);
			ULS.SendTraceTag(5575111u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Site collection (url: {0}, id: {1}) is getting close to exceeding its daily Sandbox Solution resource quota. A warning email has been sent to the site collection administrator.", sPSite.Url, sPSite.ID);
		}
		sPSite.SetFlags(flags);
	}

	protected void FlushAggregatedDailyDataToDatabase()
	{
		try
		{
			int num = 0;
			int num2 = 0;
			SPSolutionResourceUsageAggregator[] array = new SPSolutionResourceUsageAggregator[m_RecordDict.Count];
			m_RecordDict.Values.CopyTo(array, 0);
			for (num2 = 0; num2 < array.Length; num2 += 20)
			{
				using SqlCommand sqlCommand = new SqlCommand(m_DailyUpdateSproc);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				for (num = 0; num < 20 && num + num2 < array.Length; num++)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "{0:D2}", new object[1] { num + 1 });
					SPSolutionResourceUsageRecord aggregatedRecord = array[num + num2].GetAggregatedRecord();
					aggregatedRecord = OnAggregatedRecord(aggregatedRecord);
					sqlCommand.Parameters.AddWithValue("@SiteId" + text, aggregatedRecord.SiteId);
					sqlCommand.Parameters.AddWithValue("@SolutionId" + text, aggregatedRecord.SolutionId);
					sqlCommand.Parameters.AddWithValue("@ResourceId" + text, aggregatedRecord.ResourceId);
					sqlCommand.Parameters.AddWithValue("@SampleCount" + text, aggregatedRecord.SampleCount);
					sqlCommand.Parameters.AddWithValue("@ResourceUsage" + text, aggregatedRecord.ResourceUsage);
				}
				m_SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894217u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when flushing aggregated daily resource usage information to database. Exception data: \n" + ex.ToString());
		}
	}

	protected void UpdateSolutionsTable()
	{
		try
		{
			List<SPSolutionResourceUsageRecord>[] array = new List<SPSolutionResourceUsageRecord>[m_OutputRecords.Count];
			m_OutputRecords.Values.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				double num = 0.0;
				int num2 = 0;
				string maxResourceMeasureName = null;
				for (int j = 0; j < array[i].Count; j++)
				{
					SPSolutionResourceUsageRecord sPSolutionResourceUsageRecord = array[i][j];
					double resourceUsage = sPSolutionResourceUsageRecord.ResourceUsage;
					double? weightForResource = SPSolutionResourceUsageLog.GetWeightForResource(sPSolutionResourceUsageRecord.ResourceId);
					if (weightForResource.HasValue)
					{
						resourceUsage *= weightForResource.Value;
						SPResourceMeasure sPResourceMeasure = SPUserCodeService.Local.ResourceMeasures[sPSolutionResourceUsageRecord.ResourceId];
						if (sPResourceMeasure != null && sPResourceMeasure.Name == SPResourceMeasureConstants.InvocationCount)
						{
							num2 = sPSolutionResourceUsageRecord.SampleCount;
						}
						else if (resourceUsage > num)
						{
							maxResourceMeasureName = ((!(null != sPResourceMeasure)) ? null : sPResourceMeasure.Name);
							num = resourceUsage;
						}
					}
				}
				SPUsageSolutionSandboxResourceMeasureEntry.LogSolutionSandboxResourceMeasureEntry(array[i][0].SiteId, array[i][0].SolutionId, maxResourceMeasureName, num, num2, onActivation: false);
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSolutionResourceUsage(array[i][0].SiteId, array[i][0].SolutionId, num, num2);
				m_SqlSession.ExecuteNonQuery(sPSqlCommand);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894218u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when update solution  resource usage information in database. Exception data: \n" + ex.ToString());
		}
	}

	protected void UpdateSitesResourceUsage()
	{
		try
		{
			Guid[] array = new Guid[m_SitesDict.Count];
			m_SitesDict.Keys.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				UpdateSiteResourceUsage(array[i]);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(894219u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "{0}", "Unexpected exception when update solution  resource usage information in database. Exception data: \n" + ex.ToString());
		}
	}

	private void UpdateSiteResourceUsage(Guid siteId)
	{
		double maxWeightedResourceUsage = 0.0;
		string resourceMeasureName = null;
		double avgWeightedResourceUsage = 0.0;
		string resourceMeasureName2 = null;
		GetCurrentResourceUsage(siteId, out maxWeightedResourceUsage, out resourceMeasureName);
		GetAverageResourceUsage(siteId, out avgWeightedResourceUsage, out resourceMeasureName2);
		SPUsageSiteSandboxResourceMeasureEntry.LogSiteSandboxResourceMeasureEntry(siteId, resourceMeasureName, maxWeightedResourceUsage, resourceMeasureName2, avgWeightedResourceUsage);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSiteResourceUsage(siteId, maxWeightedResourceUsage, avgWeightedResourceUsage);
		m_SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	private void GetCurrentResourceUsage(Guid siteId, out double maxWeightedResourceUsage, out string resourceMeasureName)
	{
		maxWeightedResourceUsage = 0.0;
		resourceMeasureName = null;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAllResourceUsageForSiteToday(siteId);
		using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		while (sqlDataReader != null && sqlDataReader.Read())
		{
			Guid guid = (Guid)sqlDataReader[0];
			double num = (double)sqlDataReader[1];
			double num2 = num;
			double? weightForResource = SPSolutionResourceUsageLog.GetWeightForResource(guid);
			if (!weightForResource.HasValue)
			{
				continue;
			}
			num2 *= weightForResource.Value;
			if (guid == m_ResourceCount.Id)
			{
				continue;
			}
			SPResourceMeasure sPResourceMeasure = SPUserCodeService.Local.ResourceMeasures[guid];
			if (num2 > maxWeightedResourceUsage)
			{
				if (null != sPResourceMeasure)
				{
					resourceMeasureName = sPResourceMeasure.Name;
				}
				else
				{
					resourceMeasureName = null;
				}
				maxWeightedResourceUsage = num2;
			}
		}
	}

	private void GetAverageResourceUsage(Guid siteId, out double avgWeightedResourceUsage, out string resourceMeasureName)
	{
		avgWeightedResourceUsage = 0.0;
		resourceMeasureName = null;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAverageDailyResourceUsageForSite(siteId, base.RetentionDays);
		using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		while (sqlDataReader != null && sqlDataReader.Read())
		{
			Guid guid = (Guid)sqlDataReader[0];
			double num = (double)sqlDataReader[1];
			double num2 = num;
			double? weightForResource = SPSolutionResourceUsageLog.GetWeightForResource(guid);
			if (!weightForResource.HasValue)
			{
				continue;
			}
			num2 *= weightForResource.Value;
			if (guid == m_ResourceCount.Id)
			{
				continue;
			}
			SPResourceMeasure sPResourceMeasure = SPUserCodeService.Local.ResourceMeasures[guid];
			if (num2 > avgWeightedResourceUsage)
			{
				if (null != sPResourceMeasure)
				{
					resourceMeasureName = sPResourceMeasure.Name;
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
