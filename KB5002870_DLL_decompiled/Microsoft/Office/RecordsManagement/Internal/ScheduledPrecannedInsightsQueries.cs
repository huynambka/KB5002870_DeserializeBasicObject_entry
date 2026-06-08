using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.RecordsManagement.Internal;

public class ScheduledPrecannedInsightsQueries : ScheduledQueryJobBase
{
	private const string JobName = "ScheduledPrecannedInsightsQueries";

	protected override int StaggeringWindowSizeInDays => 30;

	public override string DisplayName => "Scheduled Insights analysis of the Data Insights retrieval";

	public override string Description => "Determines metrics for documents in SharePoint and OneDrive.";

	public ScheduledPrecannedInsightsQueries()
		: base("ScheduledPrecannedInsightsQueries")
	{
	}

	public ScheduledPrecannedInsightsQueries(SPService service)
		: base("ScheduledPrecannedInsightsQueries", service)
	{
	}

	protected override ICollection<Query> GetQueries(SPSiteSubscription sub, SPWeb rootWeb, SPWebApplication webApplication)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		List<Query> list = new List<Query>();
		foreach (KeyValuePair<string, string> query in ScheduledInsightsQueryList.QueryList)
		{
			string[] siteGroups = ScheduledQueryJobBase.SiteGroups;
			foreach (string text in siteGroups)
			{
				try
				{
					Query val = CreateQuery(string.Format(CultureInfo.InvariantCulture, query.Value, new object[1] { text }), "Size", sub, rootWeb);
					QueryInfo val2 = new QueryInfo();
					val2.Title = query.Key;
					val.QueryInfo = val2;
					list.Add(val);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24508441u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:could not create a keyword query for {1} using query {2}. Error: {3}", "ScheduledPrecannedInsightsQueries", text, query.Key, ex.Message);
				}
			}
		}
		return list;
	}

	protected override bool ShouldProcessSPSiteSubscription(Guid farmId, SPSiteSubscription subscription)
	{
		if (base.ShouldProcessSPSiteSubscription(farmId, subscription) && SPComplianceUtility.IsFlightEnabledForTenant(subscription, farmId, ExpFeatureId.IPScheduledInsightsQuery))
		{
			return IsTenantE3OrGreater(subscription);
		}
		return false;
	}

	protected override void WorkOnResult(Query query, ResultTableCollection resultTable, SPSiteSubscription subscriber, string sitegroup)
	{
		GetCountAndSize(resultTable, out var count, out var size);
		ScheduledInsightsQueryLog.WriteLog(SPComplianceUtility.GetTenantId(subscriber).Value, query.QueryInfo.Title, sitegroup, count, (long)size);
	}
}
