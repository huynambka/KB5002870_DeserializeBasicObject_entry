using System;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class CachedNavigationTermData : ICachedNavigationTermSetItem
{
	internal readonly int TreeNodeIndex;

	internal readonly CachedNavigationTermSetData TermSetData;

	internal readonly CachedNavigationTermData Parent;

	internal readonly CachedNavigationTermData[] TermDatas;

	internal readonly Exception LoadError;

	internal readonly string TaxonomyName;

	internal readonly string CustomTitle;

	internal readonly string HoverText;

	internal readonly string[] ExcludedProviders;

	internal readonly NavigationLinkType LinkType;

	internal readonly string SimpleLinkUrl;

	internal readonly string AssociatedFolderUrl;

	internal readonly string CustomFriendlyUrlSegment;

	internal readonly string CustomTargetUrl;

	internal readonly string CustomTargetUrlForChildTerms;

	internal readonly string CategoryImageUrl;

	internal readonly string CustomCatalogTargetUrl;

	internal readonly string CustomCatalogTargetUrlForChildTerms;

	internal readonly bool IsDeprecated;

	internal readonly bool IsPinnedRoot;

	internal readonly string WebRelativeFriendlyUrl;

	internal readonly string DefaultTitle;

	internal readonly string DefaultFriendlyUrlSegment;

	internal Guid Id { get; private set; }

	internal CachedNavigationTermData(NavigationTerm term, CachedNavigationTermSetData termSetData, CachedNavigationTermData parentTermData, StringDeduplicator deduplicator)
	{
		CachedNavigationTermData parentTermData2 = this;
		Id = term.Id;
		TreeNodeIndex = termSetData.GetNextTreeNodeIndex();
		TermSetData = termSetData;
		Parent = parentTermData;
		try
		{
			TaxonomyName = deduplicator.GetString(term.TaxonomyName);
			CustomTitle = deduplicator.GetString(term.Title.CustomValue);
			HoverText = deduplicator.GetString(term.HoverText);
			ExcludedProviders = term.ExcludedProviders.Select((string str) => deduplicator.GetString(str)).ToArray();
			LinkType = term.LinkType;
			SimpleLinkUrl = deduplicator.GetString(term.SimpleLinkUrl);
			AssociatedFolderUrl = deduplicator.GetString(term.AssociatedFolderUrl);
			CustomFriendlyUrlSegment = deduplicator.GetString(term.FriendlyUrlSegment.CustomValue);
			CustomTargetUrl = deduplicator.GetString(term.TargetUrl.CustomValue);
			CustomTargetUrlForChildTerms = deduplicator.GetString(term.TargetUrlForChildTerms.CustomValue);
			CategoryImageUrl = deduplicator.GetString(term.CategoryImageUrl);
			CustomCatalogTargetUrl = deduplicator.GetString(term.CatalogTargetUrl.CustomValue);
			CustomCatalogTargetUrlForChildTerms = deduplicator.GetString(term.CatalogTargetUrlForChildTerms.CustomValue);
			IsDeprecated = term.IsDeprecated;
			IsPinnedRoot = term.IsPinnedRoot;
		}
		catch (Exception loadError)
		{
			Exception ex = (LoadError = loadError);
			if (string.IsNullOrEmpty(TaxonomyName))
			{
				ULS.SendTraceTag(2154825u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CachedNavigationTerm: Unable to read TaxonomyName property: {0}", ex.Message);
				TaxonomyName = string.Empty;
			}
			CustomTitle = "Error: " + ex.Message;
			HoverText = string.Empty;
			ExcludedProviders = new string[0];
			LinkType = NavigationLinkType.SimpleLink;
			SimpleLinkUrl = string.Empty;
			AssociatedFolderUrl = string.Empty;
			CustomFriendlyUrlSegment = null;
			CustomTargetUrl = null;
			CustomTargetUrlForChildTerms = null;
			CategoryImageUrl = string.Empty;
			CustomCatalogTargetUrl = null;
			CustomCatalogTargetUrlForChildTerms = null;
			IsDeprecated = false;
			IsPinnedRoot = false;
			try
			{
				CustomFriendlyUrlSegment = term.FriendlyUrlSegment.CustomValue;
			}
			catch (Exception)
			{
			}
			try
			{
				CustomTargetUrlForChildTerms = term.TargetUrlForChildTerms.CustomValue;
			}
			catch (Exception)
			{
			}
			try
			{
				CustomCatalogTargetUrlForChildTerms = term.CatalogTargetUrlForChildTerms.CustomValue;
			}
			catch (Exception)
			{
			}
		}
		CachedNavigationTerm cachedNavigationTerm = new CachedNavigationTerm(this, term.View);
		DefaultTitle = cachedNavigationTerm.Title.DefaultValue;
		DefaultFriendlyUrlSegment = cachedNavigationTerm.FriendlyUrlSegment.Value;
		WebRelativeFriendlyUrl = cachedNavigationTerm.GetWebRelativeFriendlyUrl();
		TermDatas = term.Terms.Select((NavigationTerm t) => new CachedNavigationTermData(t, termSetData, parentTermData2, deduplicator)).ToArray();
	}

	CachedNavigationTermData[] ICachedNavigationTermSetItem.GetTermDatas()
	{
		return TermDatas;
	}

	internal int CalculateEstimatedSize()
	{
		int num = 0;
		checked
		{
			num += CachedObjectUtils.EstimateSize(Id);
			num += CachedObjectUtils.EstimateSize(TreeNodeIndex);
			num += CachedObjectUtils.EstimateSize(TermSetData);
			num += CachedObjectUtils.EstimateSize(Parent);
			num += CachedObjectUtils.EstimateSize(TermDatas);
			num += CachedObjectUtils.EstimateSize(LoadError);
			num += CachedObjectUtils.EstimateSize(TaxonomyName);
			num += CachedObjectUtils.EstimateSize(CustomTitle);
			num += CachedObjectUtils.EstimateSize(HoverText);
			num += CachedObjectUtils.EstimateSize(ExcludedProviders);
			num += CachedObjectUtils.EstimateSize(LinkType);
			num += CachedObjectUtils.EstimateSize(SimpleLinkUrl);
			num += CachedObjectUtils.EstimateSize(AssociatedFolderUrl);
			num += CachedObjectUtils.EstimateSize(CustomFriendlyUrlSegment);
			num += CachedObjectUtils.EstimateSize(CustomTargetUrl);
			num += CachedObjectUtils.EstimateSize(CustomTargetUrlForChildTerms);
			num += CachedObjectUtils.EstimateSize(CategoryImageUrl);
			num += CachedObjectUtils.EstimateSize(CustomCatalogTargetUrl);
			num += CachedObjectUtils.EstimateSize(CustomCatalogTargetUrlForChildTerms);
			num += CachedObjectUtils.EstimateSize(IsDeprecated);
			num += CachedObjectUtils.EstimateSize(IsPinnedRoot);
			num += CachedObjectUtils.EstimateSize(WebRelativeFriendlyUrl);
			if (TermDatas != null)
			{
				CachedNavigationTermData[] termDatas = TermDatas;
				foreach (CachedNavigationTermData cachedNavigationTermData in termDatas)
				{
					num += CachedObjectUtils.EstimateSize(cachedNavigationTermData);
					num += cachedNavigationTermData.CalculateEstimatedSize();
				}
			}
			return num;
		}
	}
}
