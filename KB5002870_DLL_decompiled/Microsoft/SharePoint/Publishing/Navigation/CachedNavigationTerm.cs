using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class CachedNavigationTerm : NavigationTerm
{
	private readonly CachedNavigationTermData termData;

	public override Guid Id => termData.Id;

	internal int TreeNodeIndex => termData.TreeNodeIndex;

	public override string TaxonomyName => termData.TaxonomyName;

	public override bool IsReadOnly => true;

	public override NavigationTermSet TermSet => NavigationTermSet.GetAsResolvedByView(termData.TermSetData, base.View);

	public override NavigationTerm Parent => NavigationTerm.GetAsResolvedByView(termData.Parent, base.View);

	public override ReadOnlyCollection<NavigationTerm> Terms => base.View.GetTrimmedChildTerms(termData.TermDatas);

	internal override bool HasChildTerms => base.View.HasTrimmedChildTerms(termData.TermDatas);

	internal override Exception LoadError => termData.LoadError;

	public override bool IsDeprecated => termData.IsDeprecated;

	public override bool IsPinnedRoot => termData.IsPinnedRoot;

	public override string HoverText
	{
		get
		{
			return termData.HoverText;
		}
		set
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
		}
	}

	internal override IList<string> ExcludedProviders => termData.ExcludedProviders;

	public override NavigationLinkType LinkType
	{
		get
		{
			return termData.LinkType;
		}
		set
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
		}
	}

	public override string SimpleLinkUrl
	{
		get
		{
			return termData.SimpleLinkUrl;
		}
		set
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
		}
	}

	public override string AssociatedFolderUrl
	{
		get
		{
			return termData.AssociatedFolderUrl;
		}
		set
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
		}
	}

	public override string CategoryImageUrl
	{
		get
		{
			return termData.CategoryImageUrl;
		}
		set
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
		}
	}

	internal CachedNavigationTerm(CachedNavigationTermData termData, NavigationTermSetView view)
		: base(HttpContextTermSet.GetFrozenViewWithCache(view, termData.TermSetData))
	{
		this.termData = termData;
	}

	public override NavigationTerm GetWithNewView(NavigationTermSetView newView)
	{
		return new CachedNavigationTerm(termData, newView);
	}

	protected override string GetCustomizableStringCustomValue(Enum propertyId)
	{
		CustomizablePropertyId customizablePropertyId = (CustomizablePropertyId)(object)propertyId;
		string text = null;
		return customizablePropertyId switch
		{
			CustomizablePropertyId.Title => termData.CustomTitle, 
			CustomizablePropertyId.FriendlyUrlSegment => termData.CustomFriendlyUrlSegment, 
			CustomizablePropertyId.TargetUrl => termData.CustomTargetUrl, 
			CustomizablePropertyId.TargetUrlForChildTerms => termData.CustomTargetUrlForChildTerms, 
			CustomizablePropertyId.CatalogTargetUrl => termData.CustomCatalogTargetUrl, 
			CustomizablePropertyId.CatalogTargetUrlForChildTerms => termData.CustomCatalogTargetUrlForChildTerms, 
			_ => throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState")), 
		};
	}

	protected override void SetCustomizableStringCustomValue(Enum propertyId, string customValue)
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}

	protected override string GetCustomizableStringDefaultValue(Enum propertyId)
	{
		CustomizablePropertyId customizablePropertyId = (CustomizablePropertyId)(object)propertyId;
		string text = null;
		switch (customizablePropertyId)
		{
		case CustomizablePropertyId.Title:
			text = termData.DefaultTitle;
			break;
		case CustomizablePropertyId.FriendlyUrlSegment:
			text = termData.DefaultFriendlyUrlSegment;
			break;
		}
		if (text == null)
		{
			return base.GetCustomizableStringDefaultValue(propertyId);
		}
		return text;
	}

	public override string GetWebRelativeFriendlyUrl()
	{
		string webRelativeFriendlyUrl = termData.WebRelativeFriendlyUrl;
		if (webRelativeFriendlyUrl == null)
		{
			return base.GetWebRelativeFriendlyUrl();
		}
		return webRelativeFriendlyUrl;
	}

	internal override string GetResolvedDisplayUrl()
	{
		string text = null;
		switch (LinkType)
		{
		case NavigationLinkType.Root:
			text = base.View.ServerRelativeWebUrl;
			break;
		case NavigationLinkType.SimpleLink:
			if (!string.IsNullOrEmpty(SimpleLinkUrl))
			{
				text = CommonUtility.ExpandUrlTokens(SimpleLinkUrl, base.View.ServerRelativeSiteUrl, base.View.ServerRelativeWebUrl, "~language");
			}
			break;
		case NavigationLinkType.FriendlyUrl:
			if (!string.IsNullOrEmpty(base.View.ServerRelativeWebUrl))
			{
				text = SPUtility.ConcatUrls(base.View.ServerRelativeWebUrl, GetWebRelativeFriendlyUrl());
			}
			break;
		default:
			ULS.SendTraceTag(1865755u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unexpected NavigationLinkType value: " + LinkType);
			break;
		}
		return text ?? string.Empty;
	}

	public override string GetResolvedTargetUrlWithoutQuery()
	{
		if (LinkType != NavigationLinkType.FriendlyUrl)
		{
			return string.Empty;
		}
		string value = base.TargetUrl.Value;
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		return CommonUtility.ExpandUrlTokens(value, base.View.ServerRelativeSiteUrl, base.View.ServerRelativeWebUrl, "~language");
	}

	public override Term GetTaxonomyTerm()
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}

	public override void Move(NavigationTermSetItem newParent)
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}

	public override void Delete()
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}

	internal override void DisambiguateFriendlyUrlSegment()
	{
		throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
	}
}
