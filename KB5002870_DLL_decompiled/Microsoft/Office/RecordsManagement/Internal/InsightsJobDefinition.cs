using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

public class InsightsJobDefinition : ScheduledQueryJobBase
{
	private const string JobName = "InsightsProcessing";

	public override string DisplayName => "Insights of Tenant Data Type and Age";

	public override string Description => "Determines metrics for last modified date of documents in SharePoint and OneDrive.";

	protected override bool IsJobEnabled => false;

	public InsightsJobDefinition()
		: base("InsightsProcessing")
	{
	}

	public InsightsJobDefinition(SPService service)
		: base("InsightsProcessing", service)
	{
	}

	protected override void WorkOnResult(Query query, ResultTableCollection resultTable, SPSiteSubscription subscriber, string sitegroup)
	{
	}

	protected override ICollection<Query> GetQueries(SPSiteSubscription sub, SPWeb rootWeb, SPWebApplication webApplication)
	{
		return new List<Query>();
	}
}
