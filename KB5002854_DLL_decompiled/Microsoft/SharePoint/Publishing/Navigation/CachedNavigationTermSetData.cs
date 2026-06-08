using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class CachedNavigationTermSetData : ICachedNavigationTermSetItem
{
	private long cacheId;

	private static long nextCacheId;

	private readonly Guid termStoreId;

	private readonly Guid termGroupId;

	private readonly Guid termSetId;

	private readonly string taxonomyName;

	private readonly int lcid;

	private readonly bool loadedFromPersistedData;

	private readonly bool isNavigationTermSet;

	private readonly string customTitle;

	private readonly string customTargetUrlForChildTerms;

	private readonly string customCatalogTargetUrlForChildTerms;

	private readonly NavigationTermSetAttachedWeb attachedWeb;

	private readonly CachedNavigationTermData[] termDatas;

	private readonly CachedNavigationTermData[] termDatasRecursive;

	private readonly IDictionary<Guid, CachedNavigationTermData> termDatasDictionary;

	private int treeNodeCount;

	public long CacheId => cacheId;

	public Guid TermStoreId => termStoreId;

	public Guid TermGroupId => termGroupId;

	public Guid TermSetId => termSetId;

	public string TaxonomyName => taxonomyName;

	public int Lcid => lcid;

	public bool LoadedFromPersistedData => loadedFromPersistedData;

	public NavigationTermSetAttachedWeb AttachedWeb => attachedWeb;

	public bool IsNavigationTermSet => isNavigationTermSet;

	public string CustomTitle => customTitle;

	public string CustomTargetUrlForChildTerms => customTargetUrlForChildTerms;

	public string CustomCatalogTargetUrlForChildTerms => customCatalogTargetUrlForChildTerms;

	public CachedNavigationTermData[] TermDatas => termDatas;

	public IDictionary<Guid, CachedNavigationTermData> TermDatasDictionary => termDatasDictionary;

	public CachedNavigationTermData[] TermDatasRecursive => termDatasRecursive;

	public int TreeNodeCount => treeNodeCount;

	public CachedNavigationTermSetData(NavigationTermSet termSet)
	{
		StringDeduplicator deduplicator = new StringDeduplicator();
		cacheId = checked(nextCacheId++);
		termStoreId = termSet.TermStoreId;
		termGroupId = termSet.TermGroupId;
		termSetId = termSet.Id;
		taxonomyName = deduplicator.GetString(termSet.TaxonomyName);
		lcid = termSet.Lcid;
		loadedFromPersistedData = termSet.LoadedFromPersistedData;
		isNavigationTermSet = termSet.IsNavigationTermSet;
		customTitle = deduplicator.GetString(termSet.Title.CustomValue);
		customTargetUrlForChildTerms = deduplicator.GetString(termSet.TargetUrlForChildTerms.CustomValue);
		customCatalogTargetUrlForChildTerms = deduplicator.GetString(termSet.CatalogTargetUrlForChildTerms.CustomValue);
		attachedWeb = termSet.GetAttachedWeb();
		termDatas = termSet.Terms.Select((NavigationTerm t) => new CachedNavigationTermData(t, this, null, deduplicator)).ToArray();
		termDatasRecursive = (from node in NavigationHelpers.EnumerateTreeBreadthFirst(this, (ICachedNavigationTermSetItem node) => node.GetTermDatas())
			where node is CachedNavigationTermData
			select node).Cast<CachedNavigationTermData>().ToArray();
		termDatasDictionary = new Dictionary<Guid, CachedNavigationTermData>(termDatasRecursive.Length);
		CachedNavigationTermData[] array = termDatasRecursive;
		foreach (CachedNavigationTermData cachedNavigationTermData in array)
		{
			termDatasDictionary.Add(cachedNavigationTermData.Id, cachedNavigationTermData);
		}
	}

	internal int GetNextTreeNodeIndex()
	{
		return checked(treeNodeCount++);
	}

	CachedNavigationTermData[] ICachedNavigationTermSetItem.GetTermDatas()
	{
		return termDatas;
	}

	public int CalculateEstimatedSize()
	{
		int num = 0;
		checked
		{
			num += CachedObjectUtils.EstimateSize(termStoreId);
			num += CachedObjectUtils.EstimateSize(termGroupId);
			num += CachedObjectUtils.EstimateSize(termSetId);
			num += CachedObjectUtils.EstimateSize(taxonomyName);
			num += CachedObjectUtils.EstimateSize(lcid);
			num += CachedObjectUtils.EstimateSize(loadedFromPersistedData);
			num += CachedObjectUtils.EstimateSize(isNavigationTermSet);
			num += CachedObjectUtils.EstimateSizeOfDictionaryOnly(termDatasDictionary);
			num += CachedObjectUtils.EstimateSize(customTitle);
			num += CachedObjectUtils.EstimateSize(customTargetUrlForChildTerms);
			num += CachedObjectUtils.EstimateSize(customCatalogTargetUrlForChildTerms);
			if (attachedWeb != null)
			{
				num += attachedWeb.CalculateEstimatedSize();
			}
			if (termDatas != null)
			{
				CachedNavigationTermData[] array = termDatas;
				foreach (CachedNavigationTermData cachedNavigationTermData in array)
				{
					num += cachedNavigationTermData.CalculateEstimatedSize();
				}
			}
			return num;
		}
	}
}
