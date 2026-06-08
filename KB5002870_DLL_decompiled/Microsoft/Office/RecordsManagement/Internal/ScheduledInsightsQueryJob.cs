using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

public class ScheduledInsightsQueryJob : ScheduledQueryJobBase
{
	private const string JobName = "ScheduledInsightsQueryJob";

	protected override bool IsJobEnabled => false;

	public override string DisplayName => "Scheduled Insights analysis of the Data Insights retrieval";

	public override string Description => "Determines metrics for documents in SharePoint and OneDrive.";

	public ScheduledInsightsQueryJob()
		: base("ScheduledInsightsQueryJob")
	{
	}

	public ScheduledInsightsQueryJob(SPService service)
		: base("ScheduledInsightsQueryJob", service)
	{
	}

	protected override ICollection<Query> GetQueries(SPSiteSubscription sub, SPWeb rootWeb, SPWebApplication webApplication)
	{
		return new List<Query>();
	}

	protected override void WorkOnResult(Query query, ResultTableCollection resultTable, SPSiteSubscription subscriber, string sitegroup)
	{
	}
}
