using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Discovery;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.REST;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

public abstract class ScheduledTenantLevelJobBase : SPFirstAvailableServiceJobDefinition
{
	protected const string SizeRefiner = "Size";

	protected const bool TestingInTDS = false;

	private readonly string JobName;

	private static readonly string[] E3PlusLicences = new string[1] { "SPO_Enterprise" };

	protected virtual bool IsJobEnabled => true;

	protected virtual int StaggeringWindowSizeInDays => 0;

	protected abstract void ProcessSubscription(SPSiteSubscription sub, SPWebApplication app);

	protected virtual bool ShouldProcessSPSiteSubscription(Guid farmId, SPSiteSubscription subscription)
	{
		Guid guid = SPComplianceUtility.GetTenantId(subscription) ?? Guid.Empty;
		if (StaggeringWindowSizeInDays > 1)
		{
			return Math.Abs(guid.GetHashCode() % StaggeringWindowSizeInDays) == (int)(DateTime.UtcNow - DateTime.MinValue).TotalDays % StaggeringWindowSizeInDays;
		}
		return true;
	}

	protected ScheduledTenantLevelJobBase(string jobName)
	{
		JobName = jobName;
	}

	protected ScheduledTenantLevelJobBase(string jobName, SPService service)
		: base(jobName, service)
	{
		JobName = jobName;
	}

	public override void Execute(SPJobState jobState)
	{
		try
		{
			if (IsJobEnabled)
			{
				RunJob();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24397985u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:error when running timer. Error: {1}", JobName, ex.ToString());
		}
	}

	public void RunJob()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		ULS.SendTraceTag(24397986u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:has started.", JobName);
		DateTime utcNow = DateTime.UtcNow;
		SPWebServiceCollection val = new SPWebServiceCollection(SPFarm.Local);
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				if (item2.IsAdministrationWebApplication)
				{
					continue;
				}
				Guid id = ((SPPersistedObject)((SPPersistedObject)item2).Farm).Id;
				foreach (SPSiteSubscription item3 in (SPBaseCollection)item2.SiteSubscriptions)
				{
					SPSiteSubscription val2 = item3;
					try
					{
						if (val2 != null && ShouldProcessSPSiteSubscription(id, val2))
						{
							ULS.SendTraceTag(24397987u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:is processing a tenant", JobName);
							ProcessSubscription(val2, item2);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24398017u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:error when evaluating subscription {1}. Error: {2}", JobName, SPComplianceUtility.GetTenantId(val2), ex.ToString());
					}
				}
			}
		}
		ULS.SendTraceTag(24398018u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:completed duration: {1}", JobName, (DateTime.UtcNow - utcNow).ToString());
	}

	protected SPWeb GetRootWeb(SPSiteSubscription sub, SPWebApplication webApplication)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		string text;
		try
		{
			text = SPComplianceUtility.GetPolicyCenterUrlForSiteSubscription(sub, webApplication);
		}
		catch (SqlException)
		{
			text = null;
		}
		if (text == null || text == string.Empty)
		{
			ULS.SendTraceTag(24398019u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:could not find a policy center url for tenant {1}", JobName, SPComplianceUtility.GetTenantId(sub));
			return null;
		}
		SPSite val;
		try
		{
			val = new SPSite(text);
		}
		catch (FileNotFoundException)
		{
			val = null;
		}
		if (val != null)
		{
			return val.RootWeb;
		}
		ULS.SendTraceTag(24398020u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:could not construct SPSite for tenant {1} using url {2}", JobName, SPComplianceUtility.GetTenantId(sub), text);
		return null;
	}

	protected void GetCountAndSize(ResultTableCollection resultTableCollection, out int count, out ulong size)
	{
		Guid localSharePointSourceGuid = Source.LocalSharePointSourceGuid;
		Dictionary<string, ResultTableCollection> dictionary = new Dictionary<string, ResultTableCollection>();
		dictionary.Add(localSharePointSourceGuid.ToString(), resultTableCollection);
		DiscoveryHelper.GetStatisticsFromResultsCollection(dictionary, localSharePointSourceGuid, Guid.Empty, out count, out size);
	}

	protected void GetCountAndSize(Query query, out int count, out ulong size)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SearchExecutor val = new SearchExecutor();
		ResultTableCollection val2 = val.ExecuteQuery(query);
		if (val2 != null)
		{
			GetCountAndSize(val2, out count, out size);
			return;
		}
		ULS.SendTraceTag(24398021u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:null search result", JobName);
		throw new ArgumentException("The query result is null");
	}

	protected Query CreateQuery(string KqlQuery, string refiner, SPSiteSubscription sub, SPWeb rootWeb)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		KeywordQuery val = new KeywordQuery(rootWeb);
		((Query)val).QueryText = KqlQuery;
		((Query)val).RowLimit = 0;
		((Query)val).SourceId = Source.LocalSharePointSourceGuid;
		((Query)val).PartitionId = sub.Id.Id;
		val.Refiners = refiner;
		((Query)val).EnableQueryRules = false;
		((Query)val).TrimDuplicates = false;
		((Query)val).BypassResultTypes = true;
		((Query)val).ProcessBestBets = false;
		((Query)val).EnableInterleaving = false;
		return (Query)(object)val;
	}

	protected bool IsTenantE3OrGreater(SPSiteSubscription subscription)
	{
		try
		{
			return SPTenantAdmin.CheckTenantLicenses(subscription, E3PlusLicences);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24933702u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "{0}:error when retrieving license information for subscription {1}. Error: {2}", JobName, SPComplianceUtility.GetTenantId(subscription), ex.ToString());
			return true;
		}
	}

	protected KeyValuePair<string, long>[] RetrieveRefinerCounts(ResultTableCollection resultTable, string refinerName)
	{
		SearchResult val = ResultMapper.Map(resultTable);
		if (val == null || val.PrimaryQueryResult == null || val.PrimaryQueryResult.RefinementResults == null || val.PrimaryQueryResult.RefinementResults.Refiners == null)
		{
			ULS.SendTraceTag(36763277u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:unable to get refiners from search result", JobName);
			return new KeyValuePair<string, long>[0];
		}
		foreach (Refiner refiner in val.PrimaryQueryResult.RefinementResults.Refiners)
		{
			if (refiner != null && refiner.Name == refinerName)
			{
				List<RefinerEntry> entries = refiner.Entries;
				if (entries == null)
				{
					ULS.SendTraceTag(36763278u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:null entries for refiner {1}", JobName, refinerName);
					return new KeyValuePair<string, long>[0];
				}
				KeyValuePair<string, long>[] array = new KeyValuePair<string, long>[entries.Count];
				for (int i = 0; i < entries.Count; i++)
				{
					RefinerEntry val2 = entries[i];
					ref KeyValuePair<string, long> reference = ref array[i];
					reference = new KeyValuePair<string, long>(val2.RefinementName, val2.RefinementCount);
				}
				return array;
			}
		}
		ULS.SendTraceTag(36763279u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:could not find Compliance tag refiner", JobName);
		return new KeyValuePair<string, long>[0];
	}

	protected Dictionary<string, long> GetRefinerDictionary(ResultTableCollection resultTable, string refinerName)
	{
		KeyValuePair<string, long>[] array = RetrieveRefinerCounts(resultTable, refinerName);
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		if (array != null)
		{
			KeyValuePair<string, long>[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				KeyValuePair<string, long> keyValuePair = array2[i];
				dictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}
		return dictionary;
	}
}
