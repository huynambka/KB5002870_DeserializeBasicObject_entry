using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Translation;

internal abstract class TranslatableTermSetItem
{
	private abstract class LanguageSpecificStringCache
	{
		internal int Lcid { get; private set; }

		protected HashSet<string> Entries { get; set; }

		protected LanguageSpecificStringCache(int lcid)
		{
			Lcid = lcid;
			Entries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		}

		internal bool ContainsEntry(string entry)
		{
			return Entries.Contains(entry);
		}

		internal void UpdateEntry(string oldEntry, string newEntry)
		{
			Entries.Remove(oldEntry);
			if (!string.IsNullOrWhiteSpace(newEntry))
			{
				Entries.Add(newEntry);
			}
		}
	}

	private class DefaultLabelCache : LanguageSpecificStringCache
	{
		internal DefaultLabelCache(int lcid, TranslatableTermSetItem parent)
			: base(lcid)
		{
			foreach (TranslatableTerm childTerm in parent.ChildTerms)
			{
				string effectiveDefaultLabel = childTerm.TaxonomyTerm.GetEffectiveDefaultLabel(base.Lcid);
				base.Entries.Add(effectiveDefaultLabel);
			}
		}
	}

	private class FriendlyUrlSegmentCache : LanguageSpecificStringCache
	{
		internal FriendlyUrlSegmentCache(int lcid, TranslatableTermSetItem parent)
			: base(lcid)
		{
			foreach (TranslatableTerm childTerm in parent.ChildTerms)
			{
				if (childTerm.NavigationTerm != null)
				{
					string value = childTerm.NavigationTerm.FriendlyUrlSegment.Value;
					if (!string.IsNullOrWhiteSpace(value))
					{
						base.Entries.Add(value);
					}
				}
			}
		}
	}

	private DefaultLabelCache childDefaultLabelCache;

	private FriendlyUrlSegmentCache childFriendlyUrlSegmentCache;

	private ReadOnlyCollection<TranslatableTerm> childTerms;

	private TranslatableTermSet termSet;

	internal TermSetItem TaxonomyTermSetItem { get; private set; }

	internal abstract TranslatableTermSetItem Parent { get; }

	internal ReadOnlyCollection<TranslatableTerm> ChildTerms
	{
		get
		{
			if (childTerms == null)
			{
				List<TranslatableTerm> list = new List<TranslatableTerm>();
				foreach (Term term in TaxonomyTermSetItem.Terms)
				{
					list.Add(TranslatableTerm.GetTranslatableTerm(term, TermSet, Records));
				}
				childTerms = new ReadOnlyCollection<TranslatableTerm>(list);
			}
			return childTerms;
		}
	}

	internal RecordCollection Records { get; set; }

	protected TaxonomyPropertyAccessor TaxonomyPropertyAccessor => TaxonomyPropertyAccessor.Create(TaxonomyTermSetItem);

	private TranslatableTermSet TermSet
	{
		get
		{
			if (termSet == null)
			{
				termSet = this as TranslatableTermSet;
				if (termSet == null)
				{
					TranslatableTerm translatableTerm = this as TranslatableTerm;
					termSet = translatableTerm.TermSet;
				}
			}
			return termSet;
		}
	}

	protected TranslatableTermSetItem(TermSetItem termSetItem, RecordCollection records)
	{
		CommonUtilities.ConfirmNotNull((object)termSetItem, "termSetItem");
		TaxonomyTermSetItem = termSetItem;
		Records = records;
	}

	internal bool IsChildDefaultLabel(string label, int lcid)
	{
		DefaultLabelCache defaultLabelCache = GetChildDefaultLabelCache(lcid);
		return defaultLabelCache.ContainsEntry(label);
	}

	internal void UpdateChildDefaultLabel(string oldLabel, string newLabel, int lcid)
	{
		DefaultLabelCache defaultLabelCache = GetChildDefaultLabelCache(lcid);
		defaultLabelCache.UpdateEntry(oldLabel, newLabel);
	}

	internal DateTime? GetWaterline(CultureInfo culture)
	{
		return TaxonomyPropertyAccessor.GetWaterline(culture);
	}

	internal void PrimeChildFriendlyUrlSegments(int lcid)
	{
		GetChildFriendlyUrlSegmentCache(lcid);
	}

	internal bool IsChildFriendlyUrlSegment(string segment, int lcid)
	{
		FriendlyUrlSegmentCache friendlyUrlSegmentCache = GetChildFriendlyUrlSegmentCache(lcid);
		return friendlyUrlSegmentCache.ContainsEntry(segment);
	}

	internal void UpdateChildFriendlyUrlSegment(string oldSegment, string newSegment, int lcid)
	{
		FriendlyUrlSegmentCache friendlyUrlSegmentCache = GetChildFriendlyUrlSegmentCache(lcid);
		friendlyUrlSegmentCache.UpdateEntry(oldSegment, newSegment);
	}

	private DefaultLabelCache GetChildDefaultLabelCache(int lcid)
	{
		if (childDefaultLabelCache == null || childDefaultLabelCache.Lcid != lcid)
		{
			childDefaultLabelCache = new DefaultLabelCache(lcid, this);
		}
		return childDefaultLabelCache;
	}

	private FriendlyUrlSegmentCache GetChildFriendlyUrlSegmentCache(int lcid)
	{
		int workingLanguage = TaxonomyTermSetItem.TermStore.WorkingLanguage;
		try
		{
			TaxonomyTermSetItem.TermStore.WorkingLanguage = lcid;
			if (childFriendlyUrlSegmentCache == null || childFriendlyUrlSegmentCache.Lcid != lcid)
			{
				childFriendlyUrlSegmentCache = new FriendlyUrlSegmentCache(lcid, this);
			}
		}
		finally
		{
			TaxonomyTermSetItem.TermStore.WorkingLanguage = workingLanguage;
		}
		return childFriendlyUrlSegmentCache;
	}
}
