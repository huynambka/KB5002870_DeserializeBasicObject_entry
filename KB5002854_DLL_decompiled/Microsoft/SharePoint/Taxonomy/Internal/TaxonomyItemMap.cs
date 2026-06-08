using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class TaxonomyItemMap
{
	private class TermMembershipId : Tuple<Guid, Guid>
	{
		public Guid TermSetId => base.Item1;

		public Guid TermId => base.Item2;

		public TermMembershipId(Term term)
			: this(term.SharedTermSet, term.SharedTerm)
		{
		}

		public TermMembershipId(SharedTermSet sharedTermSet, SharedTerm sharedTerm)
			: base(sharedTermSet.UniqueId, sharedTerm.UniqueId)
		{
		}
	}

	private Dictionary<Guid, Group> groups = new Dictionary<Guid, Group>();

	private Dictionary<Guid, TermSet> termSets = new Dictionary<Guid, TermSet>();

	private Dictionary<TermMembershipId, Term> terms = new Dictionary<TermMembershipId, Term>();

	private Dictionary<Guid, HashSet<TermMembershipId>> termMembershipHashSets = new Dictionary<Guid, HashSet<TermMembershipId>>();

	internal void AddItem(TaxonomyItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "Item");
		switch (item.ItemType)
		{
		case ItemType.Group:
			groups[item.Id] = (Group)item;
			break;
		case ItemType.TermSet:
			termSets[item.Id] = (TermSet)item;
			break;
		case ItemType.Term:
		{
			Term term = (Term)item;
			TermMembershipId termMembershipId = new TermMembershipId(term);
			terms[termMembershipId] = term;
			if (!termMembershipHashSets.TryGetValue(term.Id, out var value))
			{
				value = new HashSet<TermMembershipId>();
				termMembershipHashSets[term.Id] = value;
			}
			value.Add(termMembershipId);
			break;
		}
		default:
			throw new NotSupportedException();
		}
	}

	public bool TryGetTerm(SharedTerm sharedTerm, SharedTermSet sharedTermSet, out Term term)
	{
		TermMembershipId key = new TermMembershipId(sharedTermSet, sharedTerm);
		return terms.TryGetValue(key, out term);
	}

	internal bool TryGetTermSet(SharedTermSet sharedTermSet, out TermSet termSet)
	{
		return termSets.TryGetValue(sharedTermSet.UniqueId, out termSet);
	}

	internal bool TryGetGroup(SharedGroup sharedGroup, out Group group)
	{
		return groups.TryGetValue(sharedGroup.UniqueId, out group);
	}

	internal void InvalidateItem(SharedItem item)
	{
		switch (item.ItemType)
		{
		case ItemType.Group:
		{
			if (groups.TryGetValue(item.UniqueId, out var value2))
			{
				groups.Remove(item.UniqueId);
				value2.IsInvalid = true;
			}
			break;
		}
		case ItemType.TermSet:
		{
			if (termSets.TryGetValue(item.UniqueId, out var value3))
			{
				termSets.Remove(item.UniqueId);
				value3.IsInvalid = true;
			}
			break;
		}
		case ItemType.Term:
		{
			if (!termMembershipHashSets.TryGetValue(item.UniqueId, out var value))
			{
				break;
			}
			termMembershipHashSets.Remove(item.UniqueId);
			{
				foreach (TermMembershipId item2 in value)
				{
					Term term = terms[item2];
					term.IsInvalid = true;
					terms.Remove(item2);
				}
				break;
			}
		}
		default:
			throw new NotSupportedException();
		}
	}

	internal void InvalidateExtraTermMemberships(SharedTerm sharedTerm, HashSet<Guid> validMembershipTermSetIds)
	{
		if (!termMembershipHashSets.TryGetValue(sharedTerm.UniqueId, out var value))
		{
			return;
		}
		TermMembershipId[] array = value.ToArray();
		foreach (TermMembershipId termMembershipId in array)
		{
			if (!validMembershipTermSetIds.Contains(termMembershipId.TermSetId))
			{
				Term term = terms[termMembershipId];
				term.IsInvalid = true;
				value.Remove(termMembershipId);
			}
		}
	}
}
