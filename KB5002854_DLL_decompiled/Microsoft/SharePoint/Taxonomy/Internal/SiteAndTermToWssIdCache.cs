using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SiteAndTermToWssIdCache : CombinableCache<SiteAndTermKey, WssIdTermEntry>
{
	internal class GuidToIntMap
	{
		internal class Pair
		{
			private int item;

			private int count;

			internal int Value
			{
				get
				{
					return item;
				}
				set
				{
					item = value;
				}
			}

			internal int Count => count;

			internal Pair(int val)
			{
				item = val;
				count = 0;
			}

			internal int AddReference()
			{
				return checked(++count);
			}

			internal int RemoveReference()
			{
				return checked(--count);
			}
		}

		private Dictionary<Guid, Pair> map;

		internal int this[Guid term] => map[term].Value;

		internal GuidToIntMap()
		{
			map = new Dictionary<Guid, Pair>();
		}

		internal int GetRefCount(Guid term)
		{
			return map[term].Count;
		}

		internal int IncrementRefCount(Guid term)
		{
			return map[term].AddReference();
		}

		internal int DecrementRefCount(Guid term)
		{
			return map[term].RemoveReference();
		}

		internal bool ContainsKey(Guid term)
		{
			return map.ContainsKey(term);
		}

		internal bool ContainsValue(int id, out Guid key)
		{
			bool result = false;
			key = Guid.Empty;
			foreach (Guid key2 in map.Keys)
			{
				Pair pair = map[key2];
				if (pair.Value == id)
				{
					result = true;
					key = key2;
					break;
				}
			}
			return result;
		}

		internal void Add(Guid term, int id)
		{
			map.Add(term, new Pair(id));
		}

		internal bool GetKey(int value, out Guid key)
		{
			bool result = false;
			key = Guid.Empty;
			Dictionary<Guid, Pair>.Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value.Value == value)
				{
					key = enumerator.Current.Key;
					result = true;
					break;
				}
			}
			return result;
		}

		internal void Remove(Guid key)
		{
			map.Remove(key);
		}

		internal Dictionary<Guid, Pair>.Enumerator GetEnumerator()
		{
			return map.GetEnumerator();
		}

		internal int Clear()
		{
			int count = map.Count;
			map.Clear();
			return count;
		}
	}

	private const int INITIAL_SEEDING = 1;

	private const int TERMSET_CHILDREN_LOADED_ID = 0;

	private const int TERM_NOT_EXIST = -1;

	private const int INVALID_CACHE_ID = -1;

	private GuidToIntMap siteIdToSiteInt;

	private GuidToIntMap termSetIdToTermSetInt;

	private GuidToIntMap termIdToTermInt;

	private int nextSiteInt;

	private int nextTermSetInt;

	private int nextTermInt;

	public override WssIdTermEntry this[SiteAndTermKey key]
	{
		get
		{
			return base[key];
		}
		set
		{
			base[key] = value;
		}
	}

	internal SiteAndTermToWssIdCache(TaxonomyCache taxonomyCache)
		: base(taxonomyCache)
	{
		CommonUtilities.ConfirmNotNull(taxonomyCache, "taxonomyCache");
		siteIdToSiteInt = new GuidToIntMap();
		termSetIdToTermSetInt = new GuidToIntMap();
		termIdToTermInt = new GuidToIntMap();
		nextSiteInt = 1;
		nextTermSetInt = 1;
		nextTermInt = 1;
	}

	public override void Flush()
	{
		using (AcquireWriterLock())
		{
			base.HashTable.Clear();
			siteIdToSiteInt.Clear();
			nextSiteInt = 1;
			termSetIdToTermSetInt.Clear();
			nextTermSetInt = 1;
			termIdToTermInt.Clear();
			nextTermInt = 1;
			estimatedCacheSize = 0;
		}
	}

	protected override void TrimmingNotification(CacheEntry<SiteAndTermKey, WssIdTermEntry> entry)
	{
		checked
		{
			if (entry != null)
			{
				estimatedCacheSize -= 16;
				RemoveReferenceFromGuidIntMapping(siteIdToSiteInt, entry.Key.Site);
				RemoveReferenceFromGuidIntMapping(termSetIdToTermSetInt, entry.Key.TermSet);
				if (entry.Key.Term != 0)
				{
					RemoveReferenceFromGuidIntMapping(termIdToTermInt, entry.Key.Term);
				}
			}
			base.TrimmingNotification(entry);
		}
	}

	protected override void AddedNotification(CacheEntry<SiteAndTermKey, WssIdTermEntry> entry)
	{
		checked
		{
			if (entry != null)
			{
				CommonUtilities.ConfirmNotNull(entry, "entry");
				estimatedCacheSize += 16;
			}
			base.AddedNotification(entry);
		}
	}

	internal bool TryGetTermSetAndTermId(Guid siteId, int wssId, out Guid termSetId, out Guid termId)
	{
		bool result = false;
		termSetId = Guid.Empty;
		termId = Guid.Empty;
		using (AcquireReaderLock())
		{
			if (siteIdToSiteInt.ContainsKey(siteId))
			{
				int num = siteIdToSiteInt[siteId];
				foreach (CacheEntry<SiteAndTermKey, WssIdTermEntry> value in base.HashTable.Values)
				{
					if (value.Key.Site == num && value.Value.Ids != null && value.Value.Ids.Contains(wssId))
					{
						if (termSetIdToTermSetInt.ContainsValue(value.Key.TermSet, out termSetId) && termIdToTermInt.ContainsValue(value.Key.Term, out termId))
						{
							result = true;
							value.IncrementCount();
						}
						else
						{
							ULS.SendTraceTag(1987077999u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy Site And Term To Wss Id cache has inconsistent guids and ids.");
						}
						break;
					}
				}
			}
		}
		return result;
	}

	private void GetChildrenWssIds(SiteAndTermKey currentKey, List<int> children, int limit)
	{
		WssIdTermEntry wssIdTermEntry = base[currentKey];
		if (wssIdTermEntry == null)
		{
			return;
		}
		if (wssIdTermEntry.Ids != null)
		{
			children.AddRange(wssIdTermEntry.Ids);
			if (children.Count >= limit)
			{
				children.RemoveRange(limit, checked(children.Count - limit));
				return;
			}
		}
		if (!wssIdTermEntry.ChildrenLoaded)
		{
			return;
		}
		foreach (int child in wssIdTermEntry.Children)
		{
			currentKey.Term = child;
			GetChildrenWssIds(currentKey, children, limit);
		}
	}

	internal void LoadChildren(SPSite site, TermStore termStore, Guid termSetId, bool elevateIfNecessary)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected O, but got Unknown
		CodeToRunElevated val = null;
		checked
		{
			using (AcquireWriterLock())
			{
				SPList val2 = null;
				try
				{
					val2 = TaxonomyField.GetLookupList(site);
				}
				catch (UnauthorizedAccessException)
				{
					if (elevateIfNecessary)
					{
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_000b: Unknown result type (might be due to invalid IL or missing references)
								//IL_0011: Expected O, but got Unknown
								SPSite val4 = new SPSite(site.ID);
								try
								{
									LoadChildren(val4, termStore, termSetId, elevateIfNecessary: false);
								}
								finally
								{
									((IDisposable)val4)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
				}
				if (val2 == null)
				{
					return;
				}
				bool flag = false;
				SiteAndTermKey key = default(SiteAndTermKey);
				if (AddIntFromId(siteIdToSiteInt, site.ID, nextSiteInt, out key.Site))
				{
					key.Site = nextSiteInt;
					nextSiteInt++;
					flag = true;
				}
				if (AddIntFromId(termSetIdToTermSetInt, termSetId, nextTermSetInt, out key.TermSet))
				{
					key.TermSet = nextTermSetInt;
					nextTermSetInt++;
					flag = true;
				}
				key.Term = 0;
				if (!ContainsKey(key))
				{
					WssIdTermEntry value = new WssIdTermEntry(null);
					IncrementRefCount(siteIdToSiteInt, site.ID);
					IncrementRefCount(termSetIdToTermSetInt, termSetId);
					Add(key, value);
				}
				if (!flag)
				{
					for (int num = 1; num < nextTermInt; num++)
					{
						key.Term = num;
						if (ContainsKey(key))
						{
							RemoveKey(key);
						}
					}
				}
				bool indexed = val2.Fields.GetField("IdForTermSet").Indexed;
				SPQuery val3 = new SPQuery();
				StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query><Where>");
				stringBuilder.Append("<Eq><FieldRef Name=\"");
				stringBuilder.Append("IdForTermSet");
				stringBuilder.Append("\"></FieldRef><Value Type=\"Text\">");
				stringBuilder.Append(termSetId.ToString());
				stringBuilder.Append("</Value></Eq>");
				stringBuilder.Append("</Where>");
				stringBuilder.Append(indexed ? ContentIterator.ItemEnumerationOrderByNVPField : ContentIterator.ItemEnumerationOrderByID);
				stringBuilder.Append("</Query></View>");
				val3.ViewXml = stringBuilder.ToString();
				SharedTermSet termSet = termStore.ObjectManager.GetTermSet(termSetId);
				termStore.ObjectManager.GetTermSetWithAllTerms(termSet, includeDeprecated: false, skipCacheSandbox: false);
				TermSet termSet2 = termStore.GetTermSet(termSetId);
				ContentIterator contentIterator = new ContentIterator();
				contentIterator.ProcessListItems(val2, val3, delegate(SPListItem listItem)
				{
					try
					{
						Guid termId = new Guid((string)((SPItem)listItem)["IdForTerm"]);
						Term term = termSet2.GetTerm(termId);
						Term term2 = term;
						bool flag2 = false;
						int num2 = -1;
						while (term2 != null && !flag2)
						{
							if (AddIntFromId(termIdToTermInt, term2.Id, nextTermInt, out key.Term))
							{
								key.Term = nextTermInt;
								nextTermInt++;
							}
							if (ContainsKey(key))
							{
								WssIdTermEntry wssIdTermEntry = this[key];
								if (term2 == term)
								{
									if (wssIdTermEntry.Ids == null)
									{
										wssIdTermEntry.Ids = new List<int>();
									}
									wssIdTermEntry.Ids.Add(((SPItem)listItem).ID);
								}
								if (num2 > 0)
								{
									if (!wssIdTermEntry.ChildrenLoaded)
									{
										wssIdTermEntry.Children = new List<int>();
									}
									wssIdTermEntry.Children.Add(num2);
								}
								IncrementRefCount(siteIdToSiteInt, site.ID);
								IncrementRefCount(termSetIdToTermSetInt, termSetId);
								IncrementRefCount(termIdToTermInt, term2.Id);
								this[key] = wssIdTermEntry;
								flag2 = true;
							}
							else
							{
								List<int> wssIds = null;
								if (term2 == term)
								{
									wssIds = new List<int> { ((SPItem)listItem).ID };
								}
								AddPrivate(site.ID, termSetId, term2.Id, wssIds, num2);
							}
							num2 = key.Term;
							term2 = term2.Parent;
						}
					}
					catch (ArgumentException)
					{
					}
				}, (SPListItem listItem, Exception err) => true);
			}
		}
	}

	internal bool TryGetTermAndChildrenWssIds(Guid siteId, Guid termSetId, Guid termId, int limit, out List<int> children)
	{
		bool result = false;
		SiteAndTermKey siteAndTermKey = default(SiteAndTermKey);
		children = new List<int>();
		using (AcquireReaderLock())
		{
			if (siteIdToSiteInt.ContainsKey(siteId) && termSetIdToTermSetInt.ContainsKey(termSetId))
			{
				siteAndTermKey.Site = siteIdToSiteInt[siteId];
				siteAndTermKey.TermSet = termSetIdToTermSetInt[termSetId];
				siteAndTermKey.Term = 0;
				WssIdTermEntry wssIdTermEntry = base[siteAndTermKey];
				if (wssIdTermEntry != null)
				{
					result = true;
					if (termIdToTermInt.ContainsKey(termId))
					{
						siteAndTermKey.Term = termIdToTermInt[termId];
						GetChildrenWssIds(siteAndTermKey, children, limit);
					}
				}
			}
		}
		return result;
	}

	internal bool TryGetWssIds(Guid siteId, Guid termSetId, Guid termId, out List<int> wssIds)
	{
		bool flag = true;
		wssIds = new List<int>();
		SiteAndTermKey key = default(SiteAndTermKey);
		using (AcquireReaderLock())
		{
			if (siteIdToSiteInt.ContainsKey(siteId))
			{
				key.Site = siteIdToSiteInt[siteId];
			}
			else
			{
				flag = false;
			}
			if (flag && termSetIdToTermSetInt.ContainsKey(termSetId))
			{
				key.TermSet = termSetIdToTermSetInt[termSetId];
			}
			else
			{
				flag = false;
			}
			if (flag && termIdToTermInt.ContainsKey(termId))
			{
				key.Term = termIdToTermInt[termId];
			}
			else
			{
				key.Term = 0;
				if (!ContainsKey(key))
				{
					flag = false;
				}
			}
			if (flag)
			{
				WssIdTermEntry wssIdTermEntry = base[key];
				if (wssIdTermEntry != null && wssIdTermEntry.Ids != null && wssIdTermEntry.Ids.Count > 0)
				{
					wssIds = wssIdTermEntry.Ids;
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	internal void Add(Guid siteId, Guid termSetId, Guid termId, List<int> wssIds)
	{
		using (AcquireWriterLock())
		{
			AddPrivate(siteId, termSetId, termId, wssIds, -1);
		}
	}

	internal void Invalidate(Guid termSetId, Guid termId)
	{
		if (termSetId == Guid.Empty || termId == Guid.Empty || siteIdToSiteInt == null)
		{
			return;
		}
		Dictionary<Guid, GuidToIntMap.Pair>.Enumerator enumerator = siteIdToSiteInt.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Guid key = enumerator.Current.Key;
			if (termSetIdToTermSetInt.ContainsKey(termSetId))
			{
				Invalidate(key, termSetId, termId);
			}
		}
	}

	internal void Invalidate(Guid siteId, Guid termSetId, Guid termId)
	{
		bool flag = false;
		bool flag2 = false;
		SiteAndTermKey key = default(SiteAndTermKey);
		using (AcquireReaderLock())
		{
			if (siteIdToSiteInt.ContainsKey(siteId) && termSetIdToTermSetInt.ContainsKey(termSetId))
			{
				key.Site = siteIdToSiteInt[siteId];
				key.TermSet = termSetIdToTermSetInt[termSetId];
				key.Term = 0;
				if (ContainsKey(key))
				{
					flag2 = true;
				}
				if (termIdToTermInt.ContainsKey(termId))
				{
					key.Term = termIdToTermInt[termId];
					if (ContainsKey(key))
					{
						flag = true;
					}
				}
			}
		}
		if (!flag && !flag2)
		{
			return;
		}
		using (AcquireWriterLock())
		{
			if (flag && termIdToTermInt.ContainsKey(termId))
			{
				key.Term = termIdToTermInt[termId];
				if (ContainsKey(key))
				{
					RemoveKey(key);
				}
			}
			if (flag2)
			{
				key.Term = 0;
				if (ContainsKey(key))
				{
					RemoveKey(key);
				}
			}
		}
	}

	private SiteAndTermKey AddPrivate(Guid siteId, Guid termSetId, Guid termId, List<int> wssIds, int childCacheId)
	{
		checked
		{
			SiteAndTermKey siteAndTermKey = default(SiteAndTermKey);
			if (AddIntFromId(siteIdToSiteInt, siteId, nextSiteInt, out siteAndTermKey.Site))
			{
				siteAndTermKey.Site = nextSiteInt;
				nextSiteInt++;
			}
			if (AddIntFromId(termSetIdToTermSetInt, termSetId, nextTermSetInt, out siteAndTermKey.TermSet))
			{
				siteAndTermKey.TermSet = nextTermSetInt;
				nextTermSetInt++;
			}
			if (AddIntFromId(termIdToTermInt, termId, nextTermInt, out siteAndTermKey.Term))
			{
				siteAndTermKey.Term = nextTermInt;
				nextTermInt++;
			}
			WssIdTermEntry wssIdTermEntry = new WssIdTermEntry(wssIds);
			if (childCacheId != -1)
			{
				wssIdTermEntry.Children = new List<int>();
				wssIdTermEntry.Children.Add(childCacheId);
			}
			IncrementRefCount(siteIdToSiteInt, siteId);
			IncrementRefCount(termSetIdToTermSetInt, termSetId);
			IncrementRefCount(termIdToTermInt, termId);
			Add(siteAndTermKey, wssIdTermEntry);
			return siteAndTermKey;
		}
	}

	private void Add(SiteAndTermKey key, WssIdTermEntry value)
	{
		CacheEntry<SiteAndTermKey, WssIdTermEntry> cacheEntry = new CacheEntry<SiteAndTermKey, WssIdTermEntry>(key, value);
		if (base.HashTable[key] is CacheEntry<SiteAndTermKey, WssIdTermEntry> cacheEntry2)
		{
			cacheEntry.Count = cacheEntry2.Count;
			TrimmingNotification(cacheEntry2);
		}
		cacheEntry.IncrementCount();
		base.HashTable[key] = cacheEntry;
		AddedNotification(cacheEntry);
	}

	private void RemoveReferenceFromGuidIntMapping(GuidToIntMap map, int value)
	{
		checked
		{
			if (map.ContainsValue(value, out var key))
			{
				if (map.DecrementRefCount(key) <= 0)
				{
					map.Remove(key);
					estimatedCacheSize -= 24;
				}
			}
			else
			{
				ULS.SendTraceTag(1987078001u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy Site And Term To Wss Id cache has inconsistent guids and ids.");
			}
		}
	}

	private bool AddIntFromId(GuidToIntMap map, Guid key, int newIdIfNotFound, out int oldIdIfFound)
	{
		oldIdIfFound = -1;
		if (map.ContainsKey(key))
		{
			oldIdIfFound = map[key];
			return false;
		}
		map.Add(key, newIdIfNotFound);
		checked
		{
			estimatedCacheSize += 24;
			return true;
		}
	}

	private static void IncrementRefCount(GuidToIntMap map, Guid key)
	{
		if (map.ContainsKey(key))
		{
			map.IncrementRefCount(key);
		}
	}
}
