using System;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class FetchFullItemsAlgorithm : FetchItemsAlgorithm
{
	public static readonly int DefaultTimeSpan = -3;

	internal FetchFullItemsAlgorithm(int batchSize)
		: base(batchSize)
	{
	}

	public override RemoteDataPack FetchTaxonomyItems(DateTime lastReplicationTime, bool isFullProperties)
	{
		ULS.SendTraceTag(18932747u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to fetch items for full replication in remote server. Last replication time: {0}. FullProperties: {1}.", lastReplicationTime.ToString(), isFullProperties);
		CommonUtilities.ConfirmNotNull(termStore, "RemoteTermStore");
		CommonUtilities.ConfirmNotNull(clientContext, "RemoteClientContext");
		CommonUtilities.ConfirmNotNull(specialGroupIds, "SpecialGroupIds");
		CommonUtilities.ConfirmNotNull(specialTermSetIds, "SpecialTermSetIds");
		CommonUtilities.ConfirmNotNull(targetGroupIds, "TargetGroupIds");
		DateTime dateTime = DateTime.UtcNow.AddDays(DefaultTimeSpan);
		lastReplicationTime = ((dateTime > lastReplicationTime) ? dateTime : lastReplicationTime);
		DateTime lastChangedItemTime = GetLastChangedItemTime(lastReplicationTime);
		FetchExistingTaxonomyItems(isFullProperties);
		DateTime lastChangedItemTime2 = GetLastChangedItemTime(lastReplicationTime);
		FetchItemsAlgorithm.ConfirmNoChangesHappened(lastChangedItemTime2, lastChangedItemTime);
		FetchTermProperties();
		ULS.SendTraceTag(18932748u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished fetching items for full replication in remote server.");
		return new RemoteDataPack(groupCollection, termSetCollection, termCollection, termDescriptions, deletedGroupIds, deletedTermSetIds, deletedTermIds, lastChangedItemTime2);
	}

	private void FetchExistingTaxonomyItems(bool fullProperties)
	{
		ULS.SendTraceTag(18932749u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to fetch existing items for full replication in remote server.");
		((ClientRuntimeContext)clientContext).Load<TermStore>(termStore, new Expression<Func<TermStore, object>>[1]
		{
			(TermStore termStore) => ClientObjectQueryableExtension.Include<TermGroup>((IQueryable<TermGroup>)termStore.Groups, new Expression<Func<TermGroup, object>>[6]
			{
				(TermGroup group) => ((TaxonomyItem)group).Name,
				(TermGroup group) => ((TaxonomyItem)group).Id,
				(TermGroup group) => group.IsSystemGroup,
				(TermGroup group) => group.IsSiteCollectionGroup,
				(TermGroup group) => group.Description,
				(TermGroup group) => ClientObjectQueryableExtension.Include<TermSet>((IQueryable<TermSet>)group.TermSets, new Expression<Func<TermSet, object>>[12]
				{
					(TermSet termSet) => ((TaxonomyItem)termSet).Name,
					(TermSet termSet) => termSet.Names,
					(TermSet termSet) => ((TaxonomyItem)termSet).Id,
					(TermSet termSet) => termSet.Description,
					(TermSet termSet) => ((TermSetItem)termSet).CustomProperties,
					(TermSet termSet) => ((TermSetItem)termSet).CustomSortOrder,
					(TermSet termSet) => ((TaxonomyItem)termSet.Group).Id,
					(TermSet termSet) => ((TermSetItem)termSet).Owner,
					(TermSet termSet) => termSet.Stakeholders,
					(TermSet termSet) => termSet.Contact,
					(TermSet termSet) => termSet.IsOpenForTermCreation,
					(TermSet termSet) => ((TermSetItem)termSet).IsAvailableForTagging
				})
			})
		});
		if (fullProperties)
		{
			ULS.SendTraceTag(18932750u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FullProperties! Load group managers and contributors.");
			((ClientRuntimeContext)clientContext).Load<TermStore>(termStore, new Expression<Func<TermStore, object>>[1]
			{
				(TermStore termStore) => ClientObjectQueryableExtension.Include<TermGroup>((IQueryable<TermGroup>)termStore.Groups, new Expression<Func<TermGroup, object>>[2]
				{
					(TermGroup group) => group.GroupManagerPrincipalNames,
					(TermGroup group) => group.ContributorPrincipalNames
				})
			});
		}
		ExecuteQuery(queryNow: true);
		foreach (TermGroup item2 in (ClientObjectCollection<TermGroup>)(object)termStore.Groups)
		{
			if (IsSpecialGroup(((TaxonomyItem)item2).Id) || !IsTargetGroup(((TaxonomyItem)item2).Id))
			{
				continue;
			}
			fetchedGroupIds.Add(((TaxonomyItem)item2).Id);
			groupCollection.Add(item2);
			foreach (TermSet item3 in (ClientObjectCollection<TermSet>)(object)item2.TermSets)
			{
				fetchedTermSetIds.Add(((TaxonomyItem)item3).Id);
				termSetCollection.Add(item3);
				TermCollection allTermsIncludeDeprecated = item3.GetAllTermsIncludeDeprecated();
				((ClientRuntimeContext)clientContext).Load<TermCollection>(allTermsIncludeDeprecated, new Expression<Func<TermCollection, object>>[0]);
				ExecuteQuery(queryNow: true);
				foreach (Term item4 in (ClientObjectCollection<Term>)(object)allTermsIncludeDeprecated)
				{
					Tuple<Guid, Guid> item = new Tuple<Guid, Guid>(((TaxonomyItem)item3).Id, ((TaxonomyItem)item4).Id);
					if (!fetchedTermIds.Contains(item))
					{
						fetchedTermIds.Add(item);
						termCollection.Add(item4);
					}
				}
			}
		}
		ULS.SendTraceTag(18932753u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished fetching existing items for full replication in remote server. Total groups: {0}, total term sets: {1}, total terms: {2}", groupCollection.Count, termSetCollection.Count, termCollection.Count);
	}

	private void FetchTermProperties()
	{
		ULS.SendTraceTag(18932752u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to fetch terms properties.");
		foreach (Term item in termCollection)
		{
			LoadTermExtraProperties(item);
			LoadTermDescription(item);
			ExecuteQuery(queryNow: false);
		}
		ExecuteQuery(queryNow: true);
		ULS.SendTraceTag(19772931u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished fetching terms properties.");
	}
}
