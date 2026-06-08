using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class FetchIncrementalItemsAlgorithm : FetchItemsAlgorithm
{
	private HashSet<Guid> localTermSetIds;

	public HashSet<Guid> LocalTermSetIds
	{
		set
		{
			localTermSetIds = value;
		}
	}

	internal FetchIncrementalItemsAlgorithm(int batchSize)
		: base(batchSize)
	{
	}

	public override RemoteDataPack FetchTaxonomyItems(DateTime lastReplicationTime, bool fullProperties)
	{
		ULS.SendTraceTag(18932754u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to fetch items for incremental replication in remote server. Last replication time: {0}. FullProperties: {1}.", lastReplicationTime.ToString(), fullProperties);
		CommonUtilities.ConfirmNotNull(termStore, "RemoteTermStore");
		CommonUtilities.ConfirmNotNull(clientContext, "RemoteClientContext");
		CommonUtilities.ConfirmNotNull(specialGroupIds, "SpecialGroupIds");
		CommonUtilities.ConfirmNotNull(specialTermSetIds, "SpecialTermSetIds");
		CommonUtilities.ConfirmNotNull(localTermSetIds, "LocalTermSetIds");
		DateTime lastChangedItemTime = GetLastChangedItemTime(lastReplicationTime);
		FetchTaxonomyGroups();
		FetchTaxonomyTermSets();
		FetchTaxonomyTerms();
		DateTime lastChangedItemTime2 = GetLastChangedItemTime(lastReplicationTime);
		FetchItemsAlgorithm.ConfirmNoChangesHappened(lastChangedItemTime2, lastChangedItemTime);
		ULS.SendTraceTag(18932755u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished fetching items for incremental replication in remote server.");
		return new RemoteDataPack(groupCollection, termSetCollection, termCollection, termDescriptions, deletedGroupIds, deletedTermSetIds, deletedTermIds, lastChangedItemTime2);
	}

	private void FetchTaxonomyGroups()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		ULS.SendTraceTag(18932756u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to fetching groups.");
		Dictionary<Guid, TermGroup> dictionary = new Dictionary<Guid, TermGroup>();
		IEnumerable<ChangedItem> enumerable = changedItemCollection.Where((ChangedItem changedGroup) => (int)changedGroup.ItemType == 3);
		ULS.SendTraceTag(18932757u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Changed group collection count: {0}.", enumerable.Count());
		foreach (ChangedGroup item in enumerable)
		{
			ChangedGroup val = item;
			if (!fetchedGroupIds.Contains(((ChangedItem)val).Id) && !IsSpecialGroup(((ChangedItem)val).Id))
			{
				fetchedGroupIds.Add(((ChangedItem)val).Id);
				TermGroup val2 = termStore.GetGroup(((ChangedItem)val).Id);
				((ClientRuntimeContext)clientContext).Load<TermGroup>(val2, new Expression<Func<TermGroup, object>>[3]
				{
					(TermGroup g) => ((TaxonomyItem)g).Name,
					(TermGroup g) => ((TaxonomyItem)g).Id,
					(TermGroup g) => g.Description
				});
				ExecuteQuery(queryNow: false);
				dictionary.Add(((ChangedItem)val).Id, val2);
			}
		}
		ExecuteQuery(queryNow: true);
		deletedGroupIds.AddRange(from groupCache in dictionary
			where ((ClientObject)groupCache.Value).ServerObjectIsNull.Value
			select groupCache.Key);
		groupCollection.AddRange(from groupCache in dictionary
			where !((ClientObject)groupCache.Value).ServerObjectIsNull.Value
			select groupCache.Value);
		ULS.SendTraceTag(18932758u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished fetching groups. Total changed groups: {0}, total deleted groups: {1}.", groupCollection.Count, deletedGroupIds.Count);
	}

	private void FetchTaxonomyTermSets()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between Unknown and I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(18932759u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to fetching term sets.");
		Dictionary<Guid, TermSet> dictionary = new Dictionary<Guid, TermSet>();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		HashSet<Guid> hashSet2 = new HashSet<Guid>();
		IEnumerable<ChangedItem> enumerable = changedItemCollection.Where((ChangedItem changedTermSet) => (int)changedTermSet.ItemType == 2);
		ULS.SendTraceTag(18932760u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Changed term set collection count: {0}.", enumerable.Count());
		foreach (ChangedTermSet item in enumerable)
		{
			ChangedTermSet val = item;
			if ((int)((ChangedItem)val).Operation == 4 || (int)((ChangedItem)val).Operation == 5)
			{
				hashSet.Add(((ChangedItem)val).Id);
			}
			if (!fetchedTermSetIds.Contains(((ChangedItem)val).Id) && !IsSpecialTermSet(((ChangedItem)val).Id))
			{
				fetchedTermSetIds.Add(((ChangedItem)val).Id);
				if ((int)((ChangedItem)val).Operation == 2)
				{
					hashSet2.Add(((ChangedItem)val).Id);
				}
				TermSet termSet = termStore.GetTermSet(((ChangedItem)val).Id);
				((ClientRuntimeContext)clientContext).Load<TermSet>(termSet, new Expression<Func<TermSet, object>>[2]
				{
					(TermSet ts) => (object)ts,
					(TermSet ts) => ((TaxonomyItem)ts.Group).Id
				});
				ExecuteQuery(queryNow: false);
				dictionary.Add(((ChangedItem)val).Id, termSet);
			}
		}
		ExecuteQuery(queryNow: true);
		foreach (KeyValuePair<Guid, TermSet> item2 in dictionary)
		{
			if (((ClientObject)item2.Value).ServerObjectIsNull.Value || IsSpecialGroup(((TaxonomyItem)item2.Value.Group).Id))
			{
				deletedTermSetIds.Add(item2.Key);
				continue;
			}
			termSetCollection.Add(item2.Value);
			if (hashSet.Contains(item2.Key) || (hashSet2.Contains(item2.Key) && !localTermSetIds.Contains(item2.Key)))
			{
				FetchTermSetChildren(item2.Value);
			}
		}
		ULS.SendTraceTag(18932761u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished fetching term sets. Total changed term sets: {0}, total deleted term sets: {1}.", termSetCollection.Count, deletedTermSetIds.Count);
	}

	private void FetchTaxonomyTerms()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		ULS.SendTraceTag(18932762u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to fetching terms.");
		IEnumerable<ChangedItem> enumerable = changedItemCollection.Where((ChangedItem changedTerm) => (int)changedTerm.ItemType == 1);
		ULS.SendTraceTag(19772932u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Changed term collection count: {0}.", enumerable.Count());
		Hashtable hashtable = new Hashtable();
		foreach (ChangedTerm item2 in enumerable)
		{
			ChangedTerm val = item2;
			if (!hashtable.ContainsKey(((ChangedItem)val).Id))
			{
				Term term = termStore.GetTerm(((ChangedItem)val).Id);
				LoadTermProperties(term);
				LoadTermReusedTerms(term);
				ExecuteQuery(queryNow: false);
				hashtable.Add(((ChangedItem)val).Id, term);
			}
		}
		ExecuteQuery(queryNow: true);
		foreach (object key in hashtable.Keys)
		{
			object obj = hashtable[key];
			Term val2 = (Term)((obj is Term) ? obj : null);
			if (((ClientObject)val2).ServerObjectIsNull == false)
			{
				LoadTermDescription(val2);
				ExecuteQuery(queryNow: false);
				AddTermsToTermCollection(val2);
			}
		}
		ExecuteQuery(queryNow: true);
		foreach (ChangedTerm item3 in enumerable)
		{
			ChangedTerm val3 = item3;
			Tuple<Guid, Guid> item = new Tuple<Guid, Guid>(val3.TermSetId, ((ChangedItem)val3).Id);
			if (!fetchedTermIds.Contains(item))
			{
				fetchedTermIds.Add(item);
				deletedTermIds.Add(item);
			}
		}
		ULS.SendTraceTag(18932763u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished fetching terms. Total changed terms: {0}, total deleted terms: {1}.", termCollection.Count, deletedTermIds.Count);
	}

	private void FetchTermSetChildren(TermSet termSet)
	{
		if (((ClientObject)termSet).ServerObjectIsNull.Value)
		{
			return;
		}
		ULS.SendTraceTag(18932764u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to fetch children of term set. Name: {0}, guid: {1}", ((TaxonomyItem)termSet).Name, ((TaxonomyItem)termSet).Id.ToString());
		TermCollection allTermsIncludeDeprecated = termSet.GetAllTermsIncludeDeprecated();
		((ClientRuntimeContext)clientContext).Load<TermCollection>(allTermsIncludeDeprecated, new Expression<Func<TermCollection, object>>[0]);
		ExecuteQuery(queryNow: true);
		List<Term> list = new List<Term>();
		foreach (Term item in (ClientObjectCollection<Term>)(object)allTermsIncludeDeprecated)
		{
			LoadTermReusedTerms(item);
			LoadTermExtraProperties(item);
			LoadTermDescription(item);
			ExecuteQuery(queryNow: false);
			list.Add(item);
		}
		ExecuteQuery(queryNow: true);
		foreach (Term item2 in list)
		{
			AddTermsToTermCollection(item2);
		}
		ULS.SendTraceTag(18932766u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finish fetching children of term set. Name: {0}, guid: {1}", ((TaxonomyItem)termSet).Name, ((TaxonomyItem)termSet).Id.ToString());
	}
}
