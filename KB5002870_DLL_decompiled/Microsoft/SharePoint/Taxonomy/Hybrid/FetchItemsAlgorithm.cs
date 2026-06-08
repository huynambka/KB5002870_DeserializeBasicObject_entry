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

internal abstract class FetchItemsAlgorithm : IFetchItemsAlgorithm
{
	protected const bool QueryNow = true;

	protected const bool QueryIfNecessary = false;

	private int currentBatch;

	private readonly int BatchSize = 256;

	protected HashSet<Guid> specialGroupIds;

	protected HashSet<Guid> specialTermSetIds;

	protected HashSet<Guid> fetchedGroupIds;

	protected HashSet<Guid> fetchedTermSetIds;

	protected HashSet<Tuple<Guid, Guid>> fetchedTermIds;

	protected TermStore termStore;

	protected ClientContext clientContext;

	protected List<TermGroup> groupCollection;

	protected List<TermSet> termSetCollection;

	protected List<Term> termCollection;

	protected Hashtable termDescriptions;

	protected List<Guid> deletedGroupIds;

	protected List<Guid> deletedTermSetIds;

	protected List<Tuple<Guid, Guid>> deletedTermIds;

	protected List<ChangedItem> changedItemCollection;

	protected HashSet<Guid> targetGroupIds;

	public TermStore RemoteTermStore
	{
		set
		{
			termStore = value;
			ref ClientContext reference = ref clientContext;
			ClientRuntimeContext context = ((ClientObject)termStore).Context;
			reference = (ClientContext)(object)((context is ClientContext) ? context : null);
		}
	}

	public HashSet<Guid> SpecialGroupIds
	{
		set
		{
			specialGroupIds = value;
		}
	}

	public HashSet<Guid> SpecialTermSetIds
	{
		set
		{
			specialTermSetIds = value;
		}
	}

	public HashSet<Guid> TargetGroupIds
	{
		set
		{
			targetGroupIds = value;
		}
	}

	internal FetchItemsAlgorithm(int batchSize)
	{
		BatchSize = batchSize;
		fetchedGroupIds = new HashSet<Guid>();
		fetchedTermSetIds = new HashSet<Guid>();
		fetchedTermIds = new HashSet<Tuple<Guid, Guid>>();
		deletedGroupIds = new List<Guid>();
		deletedTermSetIds = new List<Guid>();
		deletedTermIds = new List<Tuple<Guid, Guid>>();
		groupCollection = new List<TermGroup>();
		termSetCollection = new List<TermSet>();
		termCollection = new List<Term>();
		termDescriptions = new Hashtable();
		specialGroupIds = null;
		specialTermSetIds = null;
		targetGroupIds = null;
		termStore = null;
		clientContext = null;
	}

	public abstract RemoteDataPack FetchTaxonomyItems(DateTime lastReplicationTime, bool fullProperties);

	protected bool IsTargetGroup(Guid groupId)
	{
		return targetGroupIds.Contains(groupId);
	}

	protected void AddTermsToTermCollection(Term term)
	{
		ULS.SendTraceTag(18932767u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding terms. Term name: {0}, term guid: {1}.", ((TaxonomyItem)term).Name, ((TaxonomyItem)term).Id.ToString());
		if (((ClientObject)term).ServerObjectIsNull != false)
		{
			return;
		}
		List<Term> list = new List<Term>();
		list.Add(term);
		list.AddRange((IEnumerable<Term>)term.ReusedTerms);
		foreach (Term item2 in list)
		{
			Tuple<Guid, Guid> item = new Tuple<Guid, Guid>(((TaxonomyItem)item2.TermSet).Id, ((TaxonomyItem)item2).Id);
			if (!fetchedTermIds.Contains(item) && !IsSpecialGroup(((TaxonomyItem)item2.TermSet.Group).Id))
			{
				fetchedTermIds.Add(item);
				termCollection.Add(item2);
			}
		}
	}

	protected bool IsSpecialGroup(Guid groupId)
	{
		return specialGroupIds.Contains(groupId);
	}

	protected bool IsSpecialTermSet(Guid termSetId)
	{
		return specialTermSetIds.Contains(termSetId);
	}

	protected void LoadTermProperties(Term term)
	{
		((ClientRuntimeContext)clientContext).Load<Term>(term, new Expression<Func<Term, object>>[19]
		{
			(Term t) => ((TaxonomyItem)t).Name,
			(Term t) => ((TaxonomyItem)t).Id,
			(Term t) => t.Description,
			(Term t) => t.IsReused,
			(Term t) => t.IsPinned,
			(Term t) => ((TermSetItem)t).IsAvailableForTagging,
			(Term t) => ((TermSetItem)t).CustomProperties,
			(Term t) => ((TermSetItem)t).CustomSortOrder,
			(Term t) => t.IsDeprecated,
			(Term t) => t.IsPinnedRoot,
			(Term t) => t.IsSourceTerm,
			(Term t) => t.LocalCustomProperties,
			(Term t) => t.MergedTermIds,
			(Term t) => ((TermSetItem)t).Owner,
			(Term t) => t.Labels,
			(Term t) => ((TaxonomyItem)t.Parent).Id,
			(Term t) => ((TaxonomyItem)t.TermSet).Id,
			(Term t) => ((TaxonomyItem)t.TermSet.Group).Id,
			(Term t) => ((TaxonomyItem)t.PinSourceTermSet).Id
		});
	}

	protected void LoadTermExtraProperties(Term term)
	{
		((ClientRuntimeContext)clientContext).Load<Term>(term, new Expression<Func<Term, object>>[5]
		{
			(Term t) => t.Labels,
			(Term t) => ((TaxonomyItem)t.Parent).Id,
			(Term t) => ((TaxonomyItem)t.TermSet).Id,
			(Term t) => ((TaxonomyItem)t.TermSet.Group).Id,
			(Term t) => ((TaxonomyItem)t.PinSourceTermSet).Id
		});
	}

	protected void LoadTermReusedTerms(Term term)
	{
		((ClientRuntimeContext)clientContext).Load<Term>(term, new Expression<Func<Term, object>>[1]
		{
			(Term t) => ClientObjectQueryableExtension.Include<Term>((IQueryable<Term>)t.ReusedTerms, new Expression<Func<Term, object>>[19]
			{
				(Term child) => ((TaxonomyItem)child).Name,
				(Term child) => child.Labels,
				(Term child) => ((TaxonomyItem)child).Id,
				(Term child) => child.Description,
				(Term child) => ((TaxonomyItem)child.Parent).Id,
				(Term child) => ((TaxonomyItem)child.TermSet).Id,
				(Term child) => ((TaxonomyItem)child.TermSet.Group).Id,
				(Term child) => child.IsReused,
				(Term child) => child.IsSourceTerm,
				(Term child) => child.IsPinnedRoot,
				(Term child) => child.IsPinned,
				(Term child) => ((TermSetItem)child).Owner,
				(Term child) => child.MergedTermIds,
				(Term child) => ((TaxonomyItem)child.PinSourceTermSet).Id,
				(Term child) => child.IsDeprecated,
				(Term child) => ((TermSetItem)child).IsAvailableForTagging,
				(Term child) => ((TermSetItem)child).CustomSortOrder,
				(Term child) => ((TermSetItem)child).CustomProperties,
				(Term child) => child.LocalCustomProperties
			})
		});
	}

	protected void LoadTermDescription(Term term)
	{
		if (termDescriptions.ContainsKey(((TaxonomyItem)term).Id) || ((ClientObject)term).ServerObjectIsNull != false)
		{
			return;
		}
		Dictionary<int, ClientResult<string>> dictionary = new Dictionary<int, ClientResult<string>>();
		foreach (int language in termStore.Languages)
		{
			dictionary.Add(language, term.GetDescription(language));
		}
		termDescriptions.Add(((TaxonomyItem)term).Id, dictionary);
	}

	protected void ExecuteQuery(bool queryNow)
	{
		currentBatch = checked(currentBatch + 1) % BatchSize;
		if (queryNow || currentBatch == 0)
		{
			((ClientRuntimeContext)clientContext).ExecuteQuery();
			currentBatch = 0;
		}
	}

	private List<ChangedItem> FetchChangedItemCollection(DateTime startTime)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(18932768u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Fetching ChangedItemCollection. StartTime is {0}.", startTime.ToString());
		ChangeInformation val = new ChangeInformation((ClientRuntimeContext)(object)clientContext);
		val.StartTime = startTime;
		ChangedItemCollection changes = termStore.GetChanges(val);
		((ClientRuntimeContext)clientContext).Load<ChangedItemCollection>(changes, new Expression<Func<ChangedItemCollection, object>>[0]);
		ExecuteQuery(queryNow: true);
		HashSet<Guid> hashSet = new HashSet<Guid>();
		Guid guid = Guid.Empty;
		foreach (TermGroup item in (ClientObjectCollection<TermGroup>)(object)termStore.Groups)
		{
			hashSet.Add(((TaxonomyItem)item).Id);
			if (item.IsSystemGroup)
			{
				guid = ((TaxonomyItem)item).Id;
			}
		}
		foreach (ChangedItem item2 in (ClientObjectCollection<ChangedItem>)(object)changes)
		{
			if ((int)item2.ItemType == 3 && (int)item2.Operation == 3)
			{
				hashSet.Add(item2.Id);
			}
		}
		ChangedTerm val2 = null;
		ChangedTermSet val3 = null;
		ChangedGroup val4 = null;
		List<ChangedItem> list = new List<ChangedItem>();
		foreach (ChangedItem item3 in (ClientObjectCollection<ChangedItem>)(object)changes)
		{
			if ((val4 = (ChangedGroup)(object)((item3 is ChangedGroup) ? item3 : null)) != null && !IsSpecialGroup(((ChangedItem)val4).Id))
			{
				list.Add((ChangedItem)(object)val4);
			}
			else if ((val3 = (ChangedTermSet)(object)((item3 is ChangedTermSet) ? item3 : null)) != null && !IsSpecialTermSet(((ChangedItem)val3).Id) && hashSet.Contains(val3.GroupId))
			{
				list.Add((ChangedItem)(object)val3);
			}
			else if ((val2 = (ChangedTerm)(object)((item3 is ChangedTerm) ? item3 : null)) != null && val2.GroupId != guid && hashSet.Contains(val2.GroupId))
			{
				list.Add((ChangedItem)(object)val2);
			}
		}
		ULS.SendTraceTag(18932769u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished fetching ChangedItemCollection. The number of changed items is {0}.", list.Count);
		return list;
	}

	protected static void ConfirmNoChangesHappened(DateTime lastChangedItemTimeAfterFetchingItems, DateTime lastChangedItemTimeBeforeFetchingItems)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (lastChangedItemTimeAfterFetchingItems != lastChangedItemTimeBeforeFetchingItems)
		{
			ULS.SendTraceTag(18932770u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "There were some changes in remote server while fetching remote items");
			throw new SPException(Resources.GetString("ReplicationSomeChangesHappenedError"), -11);
		}
	}

	protected DateTime GetLastChangedItemTime(DateTime lastReplicationTime)
	{
		ULS.SendTraceTag(18932771u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to get the time of last changed item.");
		changedItemCollection = FetchChangedItemCollection(lastReplicationTime);
		DateTime result = ((changedItemCollection.Count == 0) ? lastReplicationTime : changedItemCollection.Max((ChangedItem item) => item.ChangedTime).AddSeconds(-1.0));
		ULS.SendTraceTag(18932800u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Last changed item time is {0}.", result.ToString());
		ULS.SendTraceTag(18932801u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished getting the time of last changed item.");
		return result;
	}
}
