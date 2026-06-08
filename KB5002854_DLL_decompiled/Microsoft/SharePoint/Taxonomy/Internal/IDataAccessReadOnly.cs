using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[ServiceContract(Namespace = "http://schemas.microsoft.com/sharepoint/taxonomy/soap/")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IDataAccessReadOnly
{
	[OperationContract]
	string GetSessionData(Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordsTermsetName, string keywordsTermsetDescription, string orphanedTermsTermsetName, string orphaneedTermsTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription);

	[OperationContract(Name = "GetSessionDataWithTermStoreId")]
	string GetSessionData(out Guid termStoreId, Guid rawPartitionId, int lcid, string systemGroupName, string systemGroupDescription, string keywordsTermsetName, string keywordsTermsetDescription, string orphanedTermsTermsetName, string orphaneedTermsTermsetDescription, string hashtagsTermsetName, string hashtagsTermsetDescription);

	[OperationContract]
	string GetGroupByGuid(Guid rawPartitionId, Guid groupGuid);

	[OperationContract]
	string GetGroups(Guid rawPartitionId, List<int> groupIds);

	[OperationContract]
	string GetTerm(Guid rawPartitionId, Guid termGuid, int termSetId);

	[OperationContract(Name = "GetTermsInternal")]
	string GetTerms(Guid rawPartitionId, ICollection<int> termIds);

	[OperationContract]
	string GetTerms(Guid rawPartitionId, ICollection<Guid> termGuids);

	[OperationContract]
	string GetTermSets(Guid rawPartitionId, ICollection<Guid> termSetGuids);

	[OperationContract(Name = "GetTermSetsInternal")]
	string GetTermSets(Guid rawPartitionId, ICollection<int> termSetIds);

	[OperationContract]
	string GetSortedChildTermIds(Guid rawPartitionId, int termSetId, int parentTermId, int locale);

	[OperationContract(Name = "GetTermSetWithAllTermsLimitedMembership")]
	string GetTermSetWithAllTerms(Guid rawPartitionId, Guid termSetGuid, bool includeDeprecated, bool limitMembership);

	[OperationContract]
	string GetTermSetWithAllTerms(Guid rawPartitionId, Guid termSetGuid, bool includeDeprecated);

	[OperationContract]
	string GetTermSetWithAllTermsForDatabase(Guid contentDatabaseId, Guid termSetGuid, bool includeDeprecated, bool limitMembership);

	[OperationContract]
	string GetDescendentTerms(Guid rawPartitionId, int termSetId, int termId);

	[OperationContract]
	string GetChangesForListSync(DateTime sinceTime, Guid webAppId);

	[OperationContract]
	string GetChangesForListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime, Guid webAppId);

	[OperationContract]
	string GetChangesForFullListSync(DateTime sinceTime);

	[OperationContract]
	string GetChangesForFullListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime);

	[OperationContract]
	string GetChanges(Guid? rawPartitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType);

	[OperationContract(Name = "GetChanges2")]
	string GetChanges(Guid? rawPartitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUpdate);

	[OperationContract]
	string GetChangesOverInterval(Guid rawPartitionId, TimeSpan sinceTimeAgo);

	[OperationContract]
	string GetChangesForDatabase(Guid contentDatabaseId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUpdate);

	[OperationContract]
	string GetChangeTime(Guid rawPartitionId, Guid? groupGuid, Guid? termSetGuid);

	[OperationContract]
	string GetChangeTimeForDatabase(Guid contentDatabaseId, Guid? groupGuid, Guid? termSetGuid);

	[OperationContract]
	string SearchTermByLabel(Guid rawPartitionId, int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, bool isOptimized, bool getAllLocalTermSets, int? siteGroupId);

	[OperationContract]
	string SearchTermSetByName(Guid rawPartitionId, string termSetName, int lcid);

	[OperationContract]
	string GetTermSetsByLabel(Guid rawPartitionId, string[] labels, int? lcid);

	[OperationContract]
	string SearchTermSetsByProperty(Guid rawPartitionId, int? groupId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize);

	[OperationContract]
	string SearchTermByProperty(Guid rawPartitionId, int? termSetId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize);

	[OperationContract]
	string GetSitesContainingTerms(Guid rawPartitionId, Dictionary<Guid, List<Guid>> termSetIdMappings);

	[OperationContract]
	string GetChangedTermSets(DateTime sinceTime, string propertyName, string propertyValue);

	[OperationContract]
	string GetChangedTermSetsForDatabase(Guid contentDatabaseId, DateTime sinceTime, string propertyName, string propertyValue);

	[OperationContract]
	string SearchAllTermSetsByProperty(string propertyName, string propertyValue, int resultSize, int startId, Guid? partitionId);
}
