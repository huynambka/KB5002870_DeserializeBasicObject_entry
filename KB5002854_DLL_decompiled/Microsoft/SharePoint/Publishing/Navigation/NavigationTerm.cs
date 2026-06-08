using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "74B7367A-E303-43E8-891E-DAC764C96E53", FactoryType = typeof(PublishingClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class NavigationTerm : NavigationTermSetItem
{
	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract NavigationTermSet TermSet { get; }

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract NavigationTerm Parent { get; }

	internal NavigationTermSetItem ParentTermOrTermSet
	{
		get
		{
			NavigationTermSetItem parent = Parent;
			if (parent != null)
			{
				return parent;
			}
			return TermSet;
		}
	}

	internal abstract Exception LoadError { get; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract bool IsDeprecated { get; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract bool IsPinnedRoot { get; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsPinned
	{
		get
		{
			if (IsPinnedRoot)
			{
				return true;
			}
			if (Parent == null)
			{
				return false;
			}
			return Parent.IsPinned;
		}
	}

	internal string CanonicalId => PublishingClientObjectFactory.GetCanonicalId(this);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract string HoverText { get; set; }

	internal abstract IList<string> ExcludedProviders { get; }

	[ClientCallableProperty(Name = "ExcludedProviders", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal NavigationTermProviderNameCollectionCsom ExcludedProvidersCsom => new NavigationTermProviderNameCollectionCsom(ExcludedProviders);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool ExcludeFromGlobalNavigation
	{
		get
		{
			return GetProviderExcluded("GlobalNavigationTaxonomyProvider");
		}
		set
		{
			SetProviderExcluded("GlobalNavigationTaxonomyProvider", value);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool ExcludeFromCurrentNavigation
	{
		get
		{
			return GetProviderExcluded("CurrentNavigationTaxonomyProvider");
		}
		set
		{
			SetProviderExcluded("CurrentNavigationTaxonomyProvider", value);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract string SimpleLinkUrl { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract string AssociatedFolderUrl { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public CustomizableString FriendlyUrlSegment => new CustomizableString(this, CustomizablePropertyId.FriendlyUrlSegment);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public CustomizableString TargetUrl => new CustomizableString(this, CustomizablePropertyId.TargetUrl);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract string CategoryImageUrl { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public CustomizableString CatalogTargetUrl => new CustomizableString(this, CustomizablePropertyId.CatalogTargetUrl);

	internal NavigationTerm(NavigationTermSetView view)
		: base(view)
	{
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static NavigationTerm GetAsResolvedByWeb(Term term, SPWeb web, string siteMapProviderName)
	{
		return GetAsResolvedByView(term, new NavigationTermSetView(web, siteMapProviderName));
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static NavigationTerm GetAsResolvedByView(Term term, NavigationTermSetView view)
	{
		if (term != null)
		{
			return new EditableNavigationTerm(term, view);
		}
		return null;
	}

	internal static NavigationTerm GetAsResolvedByView(CachedNavigationTermData sharedTerm, NavigationTermSetView view)
	{
		if (sharedTerm != null)
		{
			return new CachedNavigationTerm(sharedTerm, view);
		}
		return null;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new NavigationTerm GetAsEditable(TaxonomySession taxonomySession)
	{
		Term taxonomyTerm = GetTaxonomyTerm(taxonomySession);
		return GetAsResolvedByView(taxonomyTerm, base.View);
	}

	protected sealed override NavigationTermSetItem GetAsEditableTermSetItem(TaxonomySession taxonomySession)
	{
		return GetAsEditable(taxonomySession);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new abstract NavigationTerm GetWithNewView(NavigationTermSetView newView);

	internal new NavigationTerm GetWithNewView(Action<NavigationTermSetView> modifierDelegate)
	{
		NavigationTermSetView copy = base.View.GetCopy();
		modifierDelegate(copy);
		return GetWithNewView(copy);
	}

	protected sealed override NavigationTermSetItem GetTermSetItemWithNewView(NavigationTermSetView newView)
	{
		return GetWithNewView(newView);
	}

	protected override string GetCustomizableStringDefaultValue(Enum propertyId)
	{
		switch ((CustomizablePropertyId)(object)propertyId)
		{
		case CustomizablePropertyId.Title:
			return TaxonomyItem.ConvertNormalizedNameForDisplay(TaxonomyName);
		case CustomizablePropertyId.FriendlyUrlSegment:
			return NavigationHelpers.GenerateFriendlyUrlSegment(TaxonomyName, TermSet.Lcid);
		case CustomizablePropertyId.TargetUrl:
		case CustomizablePropertyId.TargetUrlForChildTerms:
			return ParentTermOrTermSet.TargetUrlForChildTerms.Value;
		case CustomizablePropertyId.CatalogTargetUrl:
		case CustomizablePropertyId.CatalogTargetUrlForChildTerms:
			return ParentTermOrTermSet.CatalogTargetUrlForChildTerms.Value;
		default:
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string GetResolvedTargetUrl(string browserQueryString, string[] remainingUrlSegments)
	{
		HttpUrlBuilder resolvedTargetUrlBuilder = GetResolvedTargetUrlBuilder(HttpUrlQueryBuilder.FromStringWithNull(browserQueryString), remainingUrlSegments);
		if (resolvedTargetUrlBuilder == null)
		{
			return string.Empty;
		}
		return resolvedTargetUrlBuilder.ToString();
	}

	internal HttpUrlBuilder GetResolvedTargetUrlBuilder(HttpUrlQueryBuilder browserQuery, string[] remainingUrlSegments)
	{
		if (LinkType != NavigationLinkType.FriendlyUrl)
		{
			return null;
		}
		string text = ((remainingUrlSegments == null || remainingUrlSegments.Length <= 0) ? TargetUrl.Value : CatalogTargetUrl.Value);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		HttpUrlQueryBuilder targetUrlQuery = TaxonomyNavigationContext.GetTargetUrlQuery(this, remainingUrlSegments);
		return base.View.GetResolvedUrl(text, targetUrlQuery, browserQuery);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public virtual string GetResolvedTargetUrlWithoutQuery()
	{
		if (LinkType != NavigationLinkType.FriendlyUrl)
		{
			return string.Empty;
		}
		HttpUrlBuilder resolvedUrl = base.View.GetResolvedUrl(TargetUrl.Value, null, null);
		if (resolvedUrl != null)
		{
			return resolvedUrl.ToString();
		}
		return string.Empty;
	}

	internal override HttpUrlBuilder GetResolvedDisplayUrlBuilder(HttpUrlQueryBuilder browserQuery)
	{
		string text = null;
		switch (LinkType)
		{
		case NavigationLinkType.Root:
		{
			if (!HttpUrlBuilder.TryCreate(base.View.ServerRelativeWebUrl, out var builder))
			{
				return null;
			}
			return builder;
		}
		case NavigationLinkType.SimpleLink:
			text = SimpleLinkUrl;
			break;
		case NavigationLinkType.FriendlyUrl:
			text = SPUtility.ConcatUrls(base.View.ServerRelativeWebUrl, GetWebRelativeFriendlyUrl());
			break;
		default:
			ULS.SendTraceTag(1865756u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unexpected NavigationLinkType value: " + LinkType);
			return null;
		}
		return base.View.GetResolvedUrl(text, null, browserQuery);
	}

	internal HttpUrlBuilder GetResolvedAssociatedFolderUrlBuilder()
	{
		if (string.IsNullOrWhiteSpace(AssociatedFolderUrl))
		{
			return null;
		}
		return base.View.GetResolvedUrl(AssociatedFolderUrl, null, null);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string GetResolvedAssociatedFolderUrl()
	{
		HttpUrlBuilder resolvedAssociatedFolderUrlBuilder = GetResolvedAssociatedFolderUrlBuilder();
		if (resolvedAssociatedFolderUrlBuilder == null)
		{
			return string.Empty;
		}
		return resolvedAssociatedFolderUrlBuilder.ToString();
	}

	internal bool GetProviderExcluded(string providerName)
	{
		return ExcludedProviders.Contains(providerName, NavigationHelpers.SiteMapProviderNameComparer);
	}

	internal void SetProviderExcluded(string providerName, bool excluded)
	{
		if (GetProviderExcluded(providerName) != excluded)
		{
			if (excluded)
			{
				ExcludedProviders.Add(providerName);
			}
			else
			{
				ExcludedProviders.Remove(providerName);
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public virtual string GetWebRelativeFriendlyUrl()
	{
		if (LinkType != NavigationLinkType.FriendlyUrl)
		{
			return string.Empty;
		}
		HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder("/");
		for (NavigationTerm navigationTerm = this; navigationTerm != null; navigationTerm = navigationTerm.Parent)
		{
			httpUrlBuilder.Path.Segments.Insert(0, navigationTerm.FriendlyUrlSegment.Value);
		}
		return httpUrlBuilder.ToString();
	}

	public Term GetTaxonomyTerm(TaxonomySession taxonomySession)
	{
		return NavigationHelpers.GetTermFromTaxonomy(taxonomySession, TermSet.TermStoreId, TermSet.Id, Id);
	}

	internal override NavigationTermSet GetTermSet()
	{
		return TermSet;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal NavigationTermCollectionCsom GetAllParentTerms()
	{
		List<NavigationTerm> list = new List<NavigationTerm>();
		for (NavigationTerm parent = Parent; parent != null; parent = parent.Parent)
		{
			list.Add(parent);
		}
		return new NavigationTermCollectionCsom(list);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract Term GetTaxonomyTerm();

	internal override TermSetItem GetTaxonomyTermSetItem()
	{
		return GetTaxonomyTerm();
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract void Move(NavigationTermSetItem newParent);

	[ClientCallable(Name = "DeleteObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract void Delete();

	internal abstract void DisambiguateFriendlyUrlSegment();
}
