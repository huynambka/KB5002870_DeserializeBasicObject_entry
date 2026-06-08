using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class TaxonomyProxyAccess : IDataAccessReadWrite, IDataAccessReadOnly
{
	private MetadataWebServiceApplicationProxy proxy;

	internal static int DefaultECMChangeLogCleanUpRuns = 10;

	internal TaxonomyProxyAccess(MetadataWebServiceApplicationProxy proxy)
	{
		this.proxy = proxy;
	}

	public string GetSessionData(Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordsTermsetName, string keywordsTermsetDescription, string orphanedTermsTermsetName, string orphanedTermsTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetSessionData(rawPartitionId, lcid, systemGroupName, systemGroupDescription, keywordsTermsetName, keywordsTermsetDescription, orphanedTermsTermsetName, orphanedTermsTermsetDescription, hashtagsTermsetName, hashtagsTermsetDescription);
		}, "GetSessionData", 0.33333333);
		return result;
	}

	public string GetSessionData(out Guid termStoreId, Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordsTermsetName, string keywordsTermsetDescription, string orphanedTermsTermsetName, string orphanedTermsTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription)
	{
		string result = null;
		Guid storeId = Guid.Empty;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			ULS.PerfmonIncrement(PCID.TaxonomyGetSessionDataStart, 1L);
			result = serviceApplication.GetSessionData(out storeId, rawPartitionId, lcid, systemGroupName, systemGroupDescription, keywordsTermsetName, keywordsTermsetDescription, orphanedTermsTermsetName, orphanedTermsTermsetDescription, hashtagsTermsetName, hashtagsTermsetDescription);
			ULS.PerfmonIncrement(PCID.TaxonomyGetSessionDataSuccess, 1L);
		}, "GetSessionDataWithTermStoreId", 0.33333333);
		termStoreId = storeId;
		return result;
	}

	public string GetGroupByGuid(Guid rawPartitionId, Guid groupGuid)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetGroupByGuid(rawPartitionId, groupGuid);
		}, "GetGroupByGuid");
		return result;
	}

	public string GetGroups(Guid rawPartitionId, List<int> groupIds)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetGroups(rawPartitionId, groupIds);
		}, "GetGroups");
		return result;
	}

	public string GetTerm(Guid rawPartitionId, Guid termGuid, int termSetId)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetTerm(rawPartitionId, termGuid, termSetId);
		}, "GetTerm");
		return result;
	}

	public string GetTerms(Guid rawPartitionId, ICollection<int> termIds)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetTerms(rawPartitionId, termIds);
		}, "GetTerms");
		return result;
	}

	public string GetTerms(Guid rawPartitionId, ICollection<Guid> termGuids)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetTerms(rawPartitionId, termGuids);
		}, "GetTermsByGuids");
		return result;
	}

	public string GetTermSets(Guid rawPartitionId, ICollection<Guid> termSetGuids)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetTermSets(rawPartitionId, termSetGuids);
		}, "GetTermSetsByGuids");
		return result;
	}

	public string GetTermSets(Guid rawPartitionId, ICollection<int> termSetIds)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetTermSets(rawPartitionId, termSetIds);
		}, "GetTermSets");
		return result;
	}

	public string GetSortedChildTermIds(Guid rawPartitionId, int termSetId, int parentTermId, int locale)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetSortedChildTermIds(rawPartitionId, termSetId, parentTermId, locale);
		}, "GetSortedChildTermIds");
		return result;
	}

	public string GetTermSetWithAllTerms(Guid rawPartitionId, Guid termSetGuid, bool includeDeprecated)
	{
		return GetTermSetWithAllTerms(rawPartitionId, termSetGuid, includeDeprecated, limitMembership: false);
	}

	public string GetTermSetWithAllTerms(Guid rawPartitionId, Guid termSetGuid, bool includeDeprecated, bool limitMembership)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetTermSetWithAllTerms(rawPartitionId, termSetGuid, includeDeprecated, limitMembership);
		}, "GetTermSetWithAllTerms");
		return result;
	}

	public string GetTermSetWithAllTermsForDatabase(Guid contentDatabaseId, Guid termSetGuid, bool includeDeprecated, bool limitMembership)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetTermSetWithAllTermsForDatabase(contentDatabaseId, termSetGuid, includeDeprecated, limitMembership);
		}, "GetTermSetWithAllTermsForDatabase");
		return result;
	}

	public string GetDescendentTerms(Guid rawPartitionId, int termSetId, int termId)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetDescendentTerms(rawPartitionId, termSetId, termId);
		}, "GetDescendentTerms");
		return result;
	}

	public string GetChanges(Guid? rawPartitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChanges(rawPartitionId, sinceTime, groupId, termSetId, changedItemType, changedOperationType);
		}, "GetChanges");
		return result;
	}

	public string GetChanges(Guid? rawPartitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUPdate)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChanges(rawPartitionId, sinceTime, groupId, termSetId, changedItemType, changedOperationType, enforceUPdate);
		}, "GetChangesWithEnforceUpdate");
		return result;
	}

	public string GetChangesForDatabase(Guid contentDatabaseId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUPdate)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangesForDatabase(contentDatabaseId, sinceTime, groupId, termSetId, changedItemType, changedOperationType, enforceUPdate);
		}, "GetChangesForDatabase");
		return result;
	}

	public string GetChangesForListSync(DateTime sinceTime, Guid webAppId)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangesForListSync(sinceTime, webAppId);
		}, "GetChangesForListSync", 5.0);
		return result;
	}

	public string GetChangesForListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime, Guid webAppId)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangesForListSyncForDatabase(contentDatabaseId, sinceTime, webAppId);
		}, "GetChangesForListSyncForDatabase");
		return result;
	}

	public string GetChangesForFullListSync(DateTime sinceTime)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangesForFullListSync(sinceTime);
		}, "GetChangesForFullListSync", 5.0);
		return result;
	}

	public string GetChangesForFullListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangesForFullListSyncForDatabase(contentDatabaseId, sinceTime);
		}, "GetChangesForFullListSyncForDatabase", 5.0);
		return result;
	}

	public string GetChangesOverInterval(Guid rawPartitionId, TimeSpan sinceTimeAgo)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangesOverInterval(rawPartitionId, sinceTimeAgo);
		}, "GetChangesOverInterval");
		return result;
	}

	public string GetChangeTime(Guid rawPartitionId, Guid? groupGuid, Guid? termSetGuid)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangeTime(rawPartitionId, groupGuid, termSetGuid);
		}, "GetChangeTime");
		return result;
	}

	public string GetChangeTimeForDatabase(Guid contentDatabaseId, Guid? groupGuid, Guid? termSetGuid)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangeTimeForDatabase(contentDatabaseId, groupGuid, termSetGuid);
		}, "GetChangeTimeForDatabase");
		return result;
	}

	public string SearchTermByLabel(Guid rawPartitionId, int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, bool isOptimized, bool getAllLocalTermSets, int? siteGroupId)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.SearchTermByLabel(rawPartitionId, termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize, getFullPath, defaultLcid, isOptimized, getAllLocalTermSets, siteGroupId);
		}, "SearchTermByLabel");
		return result;
	}

	public string SearchTermSetByName(Guid rawPartitionId, string termSetName, int lcid)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.SearchTermSetByName(rawPartitionId, termSetName, lcid);
		}, "SearchTermSetByName");
		return result;
	}

	public string SearchTermSetsByProperty(Guid rawPartitionId, int? groupId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.SearchTermSetsByProperty(rawPartitionId, groupId, propertyName, propertyValue, stringMatchOption, resultCollectionSize);
		}, "SearchTermSetsByProperty");
		return result;
	}

	public string SearchAllTermSetsByProperty(string propertyName, string propertyValue, int resultSize, int startId, Guid? partitionId)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.SearchAllTermSetsByProperty(propertyName, propertyValue, resultSize, startId, partitionId);
		}, "SearchAllTermSetsByProperty");
		return result;
	}

	public string GetChangedTermSets(DateTime sinceTime, string propertyName, string propertyValue)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangedTermSets(sinceTime, propertyName, propertyValue);
		}, "GetChangedTermSets");
		return result;
	}

	public string GetChangedTermSetsForDatabase(Guid contentDatabaseId, DateTime sinceTime, string propertyName, string propertyValue)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetChangedTermSetsForDatabase(contentDatabaseId, sinceTime, propertyName, propertyValue);
		}, "GetChangedTermSetsForDatabase");
		return result;
	}

	public string GetTermSetsByLabel(Guid rawPartitionId, string[] labels, int? lcid)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetTermSetsByLabel(rawPartitionId, labels, lcid);
		}, "GetTermSetsByLabel");
		return result;
	}

	public string SearchTermByProperty(Guid rawPartitionId, int? termSetId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.SearchTermByProperty(rawPartitionId, termSetId, propertyName, propertyValue, stringMatchOption, resultCollectionSize);
		}, "SearchTermByProperty");
		return result;
	}

	public string GetSitesContainingTerms(Guid rawPartitionId, Dictionary<Guid, List<Guid>> termSetIdMappings)
	{
		string result = null;
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			result = serviceApplication.GetSitesContainingTerms(rawPartitionId, termSetIdMappings);
		}, "GetSitesContainingTerms");
		return result;
	}

	public void Write(string data)
	{
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.Write(data);
		}, "Write");
	}

	public void WriteUsedTerm(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, Guid termSetId, Guid termId)
	{
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.WriteUsedTerm(rawPartitionId, webAppId, contentDatabaseId, siteId, termSetId, termId);
		}, "WriteUsedTerm");
	}

	public void WriteUsedTerms(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, List<Guid> termSetIds, List<Guid> termIds)
	{
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.WriteUsedTerms(rawPartitionId, webAppId, contentDatabaseId, siteId, termSetIds, termIds);
		}, "WriteUsedTerms");
	}

	public void WriteClearUsedTerms(Guid rawPartitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId)
	{
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.WriteClearUsedTerms(rawPartitionId, webAppId, contentDatabaseId, siteId);
		}, "WriteClearUsedTerms");
	}

	public void RemoveUsedTermSet(Guid rawPartitionId, Guid termSetId)
	{
		proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
		{
			serviceApplication.RemoveUsedTermSet(rawPartitionId, termSetId);
		}, "RemoveUsedTermSet");
	}

	public void CleanUpECMChangeLog()
	{
		for (int i = 0; i < DefaultECMChangeLogCleanUpRuns; i = checked(i + 1))
		{
			proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
			{
				serviceApplication.CleanUpECMChangeLog();
			}, "CleanUpECMChangeLog", 10.0);
			Thread.Sleep(500);
		}
	}

	public void CleanUpECMChangeLogForDatabase(Guid contentDatabaseId)
	{
		for (int i = 0; i < DefaultECMChangeLogCleanUpRuns; i = checked(i + 1))
		{
			proxy.RunOnChannel(delegate(IMetadataWebServiceApplication serviceApplication)
			{
				serviceApplication.CleanUpECMChangeLogForDatabase(contentDatabaseId);
			}, "CleanUpECMChangeLogForDatabase");
			Thread.Sleep(50);
		}
	}
}
