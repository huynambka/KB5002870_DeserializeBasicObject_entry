using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "AC6D0DA8-9769-4425-A395-6413A9A0367E", CollectionChildItemType = typeof(Term), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TermCollection : TaxonomyItemCollection<Term>
{
	private IList<Guid> allItemIds;

	private int pagingIndex;

	private int pagingLimit;

	private SharedTermSet pagingTermSet;

	private TermStore pagingTermStore;

	public int PagingLimit
	{
		get
		{
			ULS.SendTraceTag(845510500u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: get TermCollection.PagingLimit");
			int result = pagingLimit;
			ULS.SendTraceTag(845510501u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: get TermCollection.PagingLimit");
			return result;
		}
	}

	internal static TermCollection CreateTermCollection(List<SharedTerm> sharedTerms, SharedTermSet sharedTermSet, TermStore termStore, bool shouldSort)
	{
		CommonUtilities.ConfirmNotNull(sharedTermSet, "sharedTermSet");
		CommonUtilities.ConfirmNotNull(termStore, "termStore");
		Collection<Term> collection = new Collection<Term>();
		if (sharedTerms != null)
		{
			foreach (SharedTerm sharedTerm in sharedTerms)
			{
				Term term = Term.TryCreateTerm(sharedTerm, sharedTermSet, termStore);
				if (term != null)
				{
					collection.Add(term);
				}
			}
		}
		List<Guid> customSortOrder = null;
		if (shouldSort)
		{
			customSortOrder = CommonUtilities.GetCustomSortOrder(sharedTermSet.CustomSortOrder);
		}
		return new TermCollection(collection, shouldSort, customSortOrder);
	}

	internal static TermCollection CreateTermCollection(List<SharedTerm> sharedTerms, SharedTermSet sharedTermSet, TermStore termStore)
	{
		return CreateTermCollection(sharedTerms, sharedTermSet, termStore, shouldSort: true);
	}

	private TermCollection()
	{
	}

	internal TermCollection(Collection<Term> collection)
		: base(collection)
	{
	}

	internal bool Contains(string defaultLabel)
	{
		using (IEnumerator<Term> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Term current = enumerator.Current;
				if (current.Name.ToUpperInvariant() == defaultLabel.ToUpperInvariant())
				{
					return true;
				}
			}
		}
		return false;
	}

	internal TermCollection(Collection<Term> collection, bool shouldSort)
		: base(collection, shouldSort)
	{
	}

	internal TermCollection(Collection<Term> collection, bool shouldSort, List<Guid> customSortOrder)
		: base(collection, shouldSort)
	{
		if (!shouldSort || customSortOrder == null)
		{
			return;
		}
		int num = 0;
		foreach (Guid item2 in customSortOrder)
		{
			Term item = GetItem(item2);
			if (item != null)
			{
				base.InternalCollection.Remove(item);
				base.InternalCollection.Insert(checked(num++), item);
			}
		}
	}

	internal TermCollection(IList<Guid> termIds, int pagingLimit, SharedTermSet sharedTermSet, TermStore termStore)
		: base(new Collection<Term>())
	{
		allItemIds = termIds;
		this.pagingLimit = pagingLimit;
		pagingTermSet = sharedTermSet;
		pagingTermStore = termStore;
		MoveNext();
	}

	public bool MoveNext()
	{
		ULS.SendTraceTag(845510498u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TermCollection.MoveNext()");
		if (pagingLimit == 0)
		{
			return false;
		}
		Collection<Guid> collection = new Collection<Guid>();
		int num = 0;
		checked
		{
			while (num < pagingLimit && pagingIndex < allItemIds.Count)
			{
				collection.Add(allItemIds[pagingIndex]);
				num++;
				pagingIndex++;
			}
			bool flag = false;
			if (collection.Count > 0)
			{
				flag = true;
				List<SharedTerm> terms = pagingTermStore.ObjectManager.GetTerms(collection);
				Collection<Term> collection2 = new Collection<Term>();
				if (terms != null)
				{
					foreach (SharedTerm item in terms)
					{
						Term term = Term.TryCreateTerm(item, pagingTermSet, pagingTermStore);
						if (term != null)
						{
							collection2.Add(term);
						}
					}
				}
				UpdatePagedCollection(collection2);
			}
			else
			{
				flag = false;
			}
			ULS.SendTraceTag(845510499u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TermCollection.MoveNext()");
			return flag;
		}
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal Term GetById(Guid index)
	{
		return base[index];
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal Term GetByName(string index)
	{
		return base[index];
	}

	internal override Guid GetGuidIndex(Term collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.Id;
	}

	internal override string GetStringIndex(Term collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.GetDefaultLabel(collectionMember.TermStore.DefaultLanguage);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal override void PopulateGuidIndexDictionary()
	{
		guidIndexDictionary = new Dictionary<Guid, Term>();
		foreach (Term item in base.InternalCollection)
		{
			guidIndexDictionary.Add(GetGuidIndex(item), item);
			foreach (Guid mergedTermId in item.MergedTermIds)
			{
				guidIndexDictionary.Add(mergedTermId, item);
			}
		}
	}
}
