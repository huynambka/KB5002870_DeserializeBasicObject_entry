using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("7CE1F687-34F4-4C3E-BB06-0127B3A56342")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPFilteredSitesJobDefinition : SPContentDatabaseJobDefinition
{
	protected abstract Guid FeatureId { get; }

	protected SPFilteredSitesJobDefinition()
	{
	}

	protected SPFilteredSitesJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (contentDatabase == null)
		{
			throw new ArgumentException("contentDatabase");
		}
		if (jobState == null)
		{
			throw new ArgumentException("jobState");
		}
		int num = 0;
		object obj = jobState["LastFeatureQueryResultBatch"];
		if (obj != null)
		{
			num = (int)obj;
		}
		bool flag = false;
		bool flag2;
		do
		{
			using SPFeatureQueryResultCollection features = QueryFeatures(contentDatabase, num);
			if (ProcessFeatures(features, jobState, out var featuresProcessed))
			{
				jobState["LastFeatureQueryResultBatch"] = num;
				num++;
				flag = featuresProcessed != 500;
				flag2 = jobState.ShouldStop;
			}
			else
			{
				flag2 = true;
			}
		}
		while (!flag && !flag2);
		if (flag)
		{
			jobState.Remove("LastFeatureQueryResultBatch");
		}
	}

	private bool ProcessFeatures(SPFeatureQueryResultCollection features, SPJobState jobState, out int featuresProcessed)
	{
		featuresProcessed = 0;
		foreach (SPFeature feature in features)
		{
			ULS.ShipAssertTag(4761299u, ULSCat.msoulscat_WSS_Timer, feature != null);
			if (feature != null)
			{
				try
				{
					using (new SPMonitoredScope($"{Name} Job: Processing {feature.ParentName}"))
					{
						ULS.ShipAssertTag(4761300u, ULSCat.msoulscat_WSS_Timer, feature.Scope == SPFeatureScope.Site || feature.Scope == SPFeatureScope.Web);
						ULS.ShipAssertTag(4761301u, ULSCat.msoulscat_WSS_Timer, feature.Parent != null);
						switch (feature.Scope)
						{
						case SPFeatureScope.Site:
							ProcessSite((SPSite)feature.Parent, jobState);
							break;
						case SPFeatureScope.Web:
							ProcessWeb((SPWeb)feature.Parent, jobState);
							break;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4761302u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "{0} Job: Error while processing {1}. {2}", Name, feature.ParentName, ex.ToString());
				}
			}
			featuresProcessed++;
			if (jobState.ShouldStop)
			{
				ULS.SendTraceTag(20268362u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0} Job: Pausing job after processing {1} features.", Name, featuresProcessed);
				return false;
			}
		}
		ULS.SendTraceTag(20268363u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0} Job: Finished processing a batch of {1} features.", Name, featuresProcessed);
		return true;
	}

	protected virtual SPFeatureQueryResultCollection QueryFeatures(SPContentDatabase contentDatabase)
	{
		return QueryFeatures(contentDatabase, -1);
	}

	protected virtual SPFeatureQueryResultCollection QueryFeatures(SPContentDatabase contentDatabase, int pagingToken)
	{
		if (contentDatabase == null)
		{
			throw new ArgumentException("contentDatabase");
		}
		ULS.SendTraceTag(20268364u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0} Job: Fetching a batch of features to process. Paging token: {1}", Name, pagingToken);
		return contentDatabase.QueryFeatures(FeatureId, pagingToken);
	}

	public virtual void ProcessSite(SPSite site, SPJobState jobState)
	{
		throw new NotImplementedException();
	}

	public virtual void ProcessWeb(SPWeb web, SPJobState jobState)
	{
		throw new NotImplementedException();
	}
}
