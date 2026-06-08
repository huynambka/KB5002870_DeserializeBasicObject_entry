using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

public abstract class ScheduledQueryJobBase : ScheduledTenantLevelJobBase
{
	public static readonly string[] SiteGroups = new string[2] { "(SiteGroup:SharePoint)", "(SiteGroup:OneDrive)" };

	private readonly string JobName;

	protected abstract ICollection<Query> GetQueries(SPSiteSubscription sub, SPWeb rootWeb, SPWebApplication webApplication);

	protected abstract void WorkOnResult(Query query, ResultTableCollection resultTable, SPSiteSubscription subscriber, string sitegroup);

	protected ScheduledQueryJobBase(string jobName)
		: base(jobName)
	{
		JobName = jobName;
	}

	protected ScheduledQueryJobBase(string jobName, SPService service)
		: base(jobName, service)
	{
		JobName = jobName;
	}

	protected override void ProcessSubscription(SPSiteSubscription sub, SPWebApplication app)
	{
		SPWeb rootWeb = GetRootWeb(sub, app);
		try
		{
			if (rootWeb != null)
			{
				ICollection<Query> queries = GetQueries(sub, rootWeb, app);
				if (queries == null)
				{
					ULS.SendTraceTag(23875796u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:could not generate queries and is skipping tenant {1}", JobName, SPComplianceUtility.GetTenantId(sub));
				}
				else if (queries.Count == 0)
				{
					ULS.SendTraceTag(23875797u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:generated 0 queries for tenant {1}", JobName, SPComplianceUtility.GetTenantId(sub));
				}
				else
				{
					ExecuteInsightQueries(queries, sub);
				}
			}
		}
		finally
		{
			((IDisposable)rootWeb)?.Dispose();
		}
	}

	private void ExecuteInsightQueries(ICollection<Query> queries, SPSiteSubscription subscriber)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ULS.SendTraceTag(23875801u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:executing queries", JobName);
		SearchExecutor val = new SearchExecutor();
		foreach (Query query in queries)
		{
			Query val2 = query;
			try
			{
				string text = Array.Find(SiteGroups, (string s) => query.QueryText.Contains(s));
				ULS.SendTraceTag(23875802u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:executing query for : {1}", JobName, query.QueryText);
				try
				{
					ResultTableCollection val3 = val.ExecuteQuery(query);
					if (val3 == null)
					{
						ULS.SendTraceTag(23875803u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:null search result", JobName);
					}
					else
					{
						WorkOnResult(query, val3, subscriber, text);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23875804u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:error on execute queries for query on {1}, subscription {2} : {3}", JobName, text, SPComplianceUtility.GetTenantId(subscriber), ex.ToString());
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}
}
