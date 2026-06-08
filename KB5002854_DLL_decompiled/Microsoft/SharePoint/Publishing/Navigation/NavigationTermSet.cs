using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "5ED5AE4C-8E92-4E56-AF6E-D349611614D8", FactoryType = typeof(PublishingClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class NavigationTermSet : NavigationTermSetItem
{
	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract Guid TermStoreId { get; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract Guid TermGroupId { get; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract int Lcid { get; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract bool LoadedFromPersistedData { get; }

	internal string CanonicalId => PublishingClientObjectFactory.GetCanonicalId(this);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override NavigationLinkType LinkType
	{
		get
		{
			return NavigationLinkType.Root;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract bool IsNavigationTermSet { get; set; }

	internal NavigationTermSet(NavigationTermSetView view)
		: base(view)
	{
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static NavigationTermSet GetAsResolvedByWeb(TermSet termSet, SPWeb web, string siteMapProviderName)
	{
		return GetAsResolvedByView(termSet, new NavigationTermSetView(web, siteMapProviderName));
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static NavigationTermSet GetAsResolvedByView(TermSet termSet, NavigationTermSetView view)
	{
		if (termSet != null)
		{
			return new EditableNavigationTermSet(termSet, view);
		}
		return null;
	}

	internal static NavigationTermSet GetAsResolvedByView(CachedNavigationTermSetData sharedTermSet, NavigationTermSetView view)
	{
		if (sharedTermSet != null)
		{
			return new CachedNavigationTermSet(sharedTermSet, view);
		}
		return null;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new NavigationTermSet GetAsEditable(TaxonomySession taxonomySession)
	{
		TermSet taxonomyTermSet = GetTaxonomyTermSet(taxonomySession);
		return GetAsResolvedByView(taxonomyTermSet, base.View);
	}

	protected sealed override NavigationTermSetItem GetAsEditableTermSetItem(TaxonomySession taxonomySession)
	{
		return GetAsEditable(taxonomySession);
	}

	internal NavigationTermSet GetAsReadOnly()
	{
		if (IsReadOnly)
		{
			return this;
		}
		return new CachedNavigationTermSet(new CachedNavigationTermSetData(this), base.View);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new abstract NavigationTermSet GetWithNewView(NavigationTermSetView newView);

	internal new NavigationTermSet GetWithNewView(Action<NavigationTermSetView> modifierDelegate)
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
		case CustomizablePropertyId.TargetUrlForChildTerms:
		case CustomizablePropertyId.CatalogTargetUrlForChildTerms:
			return string.Empty;
		case CustomizablePropertyId.Title:
			return base.View.WebTitle;
		default:
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
	}

	internal abstract NavigationTermSetAttachedWeb GetAttachedWeb();

	internal abstract void SetAttachedWeb(NavigationTermSetAttachedWeb attachedWeb);

	internal void SetAttachedWeb(SPWeb web)
	{
		NavigationTermSetAttachedWeb attachedWeb = ((web == null) ? null : new NavigationTermSetAttachedWeb(web));
		SetAttachedWeb(attachedWeb);
	}

	internal abstract ReadOnlyCollection<NavigationTermSetAttachedWeb> GetAttachedWebHistory();

	internal override HttpUrlBuilder GetResolvedDisplayUrlBuilder(HttpUrlQueryBuilder browserQuery)
	{
		if (!HttpUrlBuilder.TryCreate(base.View.ServerRelativeWebUrl, out var builder))
		{
			return null;
		}
		return builder;
	}

	internal override NavigationTermSet GetTermSet()
	{
		return this;
	}

	public TermSet GetTaxonomyTermSet(TaxonomySession taxonomySession)
	{
		return NavigationHelpers.GetTermSetFromTaxonomy(taxonomySession, TermStoreId, Id);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract TermSet GetTaxonomyTermSet();

	internal override TermSetItem GetTaxonomyTermSetItem()
	{
		return GetTaxonomyTermSet();
	}

	internal abstract IEnumerable<NavigationTerm> EnumerateAllTerms();

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal NavigationTermCollectionCsom GetAllTerms()
	{
		return new NavigationTermCollectionCsom(EnumerateAllTerms().ToList());
	}

	internal abstract NavigationTerm GetTerm(Guid id);

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public NavigationTerm FindTermForUrl(string url)
	{
		NavigationTermSetLookup navigationTermSetLookup = new NavigationTermSetLookup(this);
		return navigationTermSetLookup.FindTermForUrl(url);
	}

	internal abstract int CalculateEstimatedSize();
}
