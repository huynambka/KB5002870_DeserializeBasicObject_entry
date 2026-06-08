using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.RecordsManagement.Internal;

public class ScheduledComplianceTagActionInsightsJob : ScheduledTenantLevelJobBase
{
	private const string JobName = "ScheduledComplianceTagActionInsightsJob";

	private string ComplianceTagRefiner = "ComplianceTag";

	public override string DisplayName => "Scheduled retrieval of complicance tag type insights";

	public override string Description => "Retrieves insight into the compliance tag usage.";

	protected override int StaggeringWindowSizeInDays => 7;

	public ScheduledComplianceTagActionInsightsJob()
		: base("ScheduledComplianceTagActionInsightsJob")
	{
	}

	public ScheduledComplianceTagActionInsightsJob(SPService service)
		: base("ScheduledComplianceTagActionInsightsJob", service)
	{
	}

	protected override bool ShouldProcessSPSiteSubscription(Guid farmId, SPSiteSubscription subscription)
	{
		if (base.ShouldProcessSPSiteSubscription(farmId, subscription) && SPComplianceUtility.IsFlightEnabledForTenant(subscription, farmId, ExpFeatureId.IPScheduledComplianceTagActionInsights))
		{
			return IsTenantE3OrGreater(subscription);
		}
		return false;
	}

	protected override void ProcessSubscription(SPSiteSubscription sub, SPWebApplication app)
	{
		SPWeb rootWeb = GetRootWeb(sub, app);
		try
		{
			if (rootWeb == null)
			{
				return;
			}
			Dictionary<string, Tuple<long, long>> dictionary;
			try
			{
				dictionary = QueryComplianceTagRefiner(sub, rootWeb);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36763274u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}: QueryComplianceTagRefiner error {1}", "ScheduledComplianceTagActionInsightsJob", ex.Message);
				dictionary = new Dictionary<string, Tuple<long, long>>();
			}
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(rootWeb);
			List<SPComplianceTag> list = (sPPolicyStore.GetComplianceTags() ?? new List<SPComplianceTag>()).ToList();
			foreach (SPComplianceTag item in list)
			{
				if (item != null)
				{
					if (!dictionary.TryGetValue(item.TagName, out var value))
					{
						value = new Tuple<long, long>(0L, 0L);
					}
					ComplianceTagWorkloadInfoLog.WriteLog(SPComplianceUtility.GetTenantId(sub).Value, item.TagId, item.TagName, "SPO", value.Item1);
					ComplianceTagWorkloadInfoLog.WriteLog(SPComplianceUtility.GetTenantId(sub).Value, item.TagId, item.TagName, "ODB", value.Item2);
					ScheduledComplianceTagActionInsightsLog.WriteLog(SPComplianceUtility.GetTenantId(sub).Value, item.TagId, item.TagName, item.AutoDelete, item.BlockDelete, item.BlockEdit, item.TagDuration, item.ReviewerEmail);
				}
			}
		}
		finally
		{
			((IDisposable)rootWeb)?.Dispose();
		}
	}

	private Dictionary<string, Tuple<long, long>> QueryComplianceTagRefiner(SPSiteSubscription sub, SPWeb rootWeb)
	{
		string kqlQuery = "(SiteGroup:SharePoint)";
		string kqlQuery2 = "(SiteGroup:OneDrive)";
		Query val = CreateQuery(kqlQuery, ComplianceTagRefiner, sub, rootWeb);
		Dictionary<string, long> refinerDictionary;
		try
		{
			ResultTableCollection resultTable = ExecuteQuery(val, sub);
			refinerDictionary = GetRefinerDictionary(resultTable, ComplianceTagRefiner);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Query val2 = CreateQuery(kqlQuery2, ComplianceTagRefiner, sub, rootWeb);
		Dictionary<string, long> refinerDictionary2;
		try
		{
			ResultTableCollection resultTable2 = ExecuteQuery(val2, sub);
			refinerDictionary2 = GetRefinerDictionary(resultTable2, ComplianceTagRefiner);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return JoinDictionaries(refinerDictionary, refinerDictionary2);
	}

	private ResultTableCollection ExecuteQuery(Query query, SPSiteSubscription sub)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		ResultTableCollection val = null;
		SearchExecutor val2 = new SearchExecutor();
		try
		{
			val = val2.ExecuteQuery(query);
			if (val != null)
			{
				return val;
			}
			ULS.SendTraceTag(36763275u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:null search result for query {1}", "ScheduledComplianceTagActionInsightsJob", query);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36763276u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:error on execute queries for query on {1}, subscription {2} : {3}", "ScheduledComplianceTagActionInsightsJob", query.QueryText, SPComplianceUtility.GetTenantId(sub), ex.ToString());
		}
		return val;
	}

	private Dictionary<string, Tuple<long, long>> JoinDictionaries(Dictionary<string, long> dictOne, Dictionary<string, long> dictTwo)
	{
		Dictionary<string, Tuple<long, long>> dictionary = new Dictionary<string, Tuple<long, long>>();
		dictOne = ((dictOne == null) ? new Dictionary<string, long>() : dictOne);
		dictTwo = ((dictTwo == null) ? new Dictionary<string, long>() : dictTwo);
		foreach (string key in dictOne.Keys)
		{
			dictionary.Add(key, new Tuple<long, long>(dictOne[key], 0L));
		}
		foreach (string key2 in dictTwo.Keys)
		{
			Tuple<long, long> value = (dictionary[key2] = ((!dictionary.TryGetValue(key2, out value)) ? new Tuple<long, long>(0L, dictTwo[key2]) : new Tuple<long, long>(value.Item1, dictTwo[key2])));
		}
		return dictionary;
	}
}
