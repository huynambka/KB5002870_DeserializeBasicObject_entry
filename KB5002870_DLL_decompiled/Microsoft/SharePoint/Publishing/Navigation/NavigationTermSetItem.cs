using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "F99351D7-E3F3-4185-A0CA-D0426FF83FDE", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DebuggerDisplay("{DebugText}")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class NavigationTermSetItem : ICustomizableStringOwner
{
	protected enum CustomizablePropertyId
	{
		Title,
		FriendlyUrlSegment,
		TargetUrl,
		TargetUrlForChildTerms,
		CatalogTargetUrl,
		CatalogTargetUrlForChildTerms,
		SimpleLinkUrl
	}

	private NavigationTermSetView view;

	private static Regex taxonomyNameInvalidCharRegex = new Regex("[;\"<>|&\\t]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract Guid Id { get; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract string TaxonomyName { get; }

	private string DebugText
	{
		get
		{
			string text = "\"" + ToString() + "\" (";
			text = ((!(this is NavigationTermSet)) ? (text + LinkType.ToString() + " NavigationTerm") : (text + "NavigationTermSet"));
			return text + (IsReadOnly ? ", read-only)" : ")");
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract bool IsReadOnly { get; }

	public abstract ReadOnlyCollection<NavigationTerm> Terms { get; }

	[ClientCallable(Name = "Terms", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal NavigationTermCollectionCsom TermsCsom => new NavigationTermCollectionCsom(Terms);

	internal virtual bool HasChildTerms => Terms.Count > 0;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public NavigationTermSetView View => view;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public CustomizableString Title => new CustomizableString(this, CustomizablePropertyId.Title);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public abstract NavigationLinkType LinkType { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public CustomizableString TargetUrlForChildTerms => new CustomizableString(this, CustomizablePropertyId.TargetUrlForChildTerms);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public CustomizableString CatalogTargetUrlForChildTerms => new CustomizableString(this, CustomizablePropertyId.CatalogTargetUrlForChildTerms);

	internal NavigationTermSetItem(NavigationTermSetView view)
	{
		CommonUtilities.ConfirmNotNull(view, "view");
		this.view = view.GetAsFrozen();
	}

	internal static NavigationTermSetItem GetAsResolvedByWeb(TermSetItem termOrTermSet, SPWeb web, string siteMapProviderName)
	{
		if (termOrTermSet is TermSet termSet)
		{
			return NavigationTermSet.GetAsResolvedByWeb(termSet, web, siteMapProviderName);
		}
		return NavigationTerm.GetAsResolvedByWeb((Term)termOrTermSet, web, siteMapProviderName);
	}

	internal static NavigationTermSetItem GetAsResolvedByView(TermSetItem termOrTermSet, NavigationTermSetView view)
	{
		if (termOrTermSet is TermSet termSet)
		{
			return NavigationTermSet.GetAsResolvedByView(termSet, view);
		}
		return NavigationTerm.GetAsResolvedByView((Term)termOrTermSet, view);
	}

	protected abstract string GetCustomizableStringCustomValue(Enum propertyId);

	protected abstract void SetCustomizableStringCustomValue(Enum propertyId, string customValue);

	protected abstract string GetCustomizableStringDefaultValue(Enum propertyId);

	string ICustomizableStringOwner.GetCustomValue(Enum propertyId)
	{
		return GetCustomizableStringCustomValue(propertyId);
	}

	void ICustomizableStringOwner.SetCustomValue(Enum propertyId, string customValue)
	{
		SetCustomizableStringCustomValue(propertyId, customValue);
	}

	string ICustomizableStringOwner.GetDefaultValue(Enum propertyId)
	{
		return GetCustomizableStringDefaultValue(propertyId);
	}

	public override string ToString()
	{
		string value = Title.Value;
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return TaxonomyName;
	}

	internal void RequireEditable()
	{
		if (IsReadOnly)
		{
			throw new InvalidOperationException(Resources.GetString("TaxonomyNavObjectIsReadOnly"));
		}
	}

	public NavigationTermSetItem GetAsEditable(TaxonomySession taxonomySession)
	{
		return GetAsEditableTermSetItem(taxonomySession);
	}

	protected abstract NavigationTermSetItem GetAsEditableTermSetItem(TaxonomySession taxonomySession);

	internal NavigationTermSetItem GetWithNewView(NavigationTermSetView newView)
	{
		return GetTermSetItemWithNewView(newView);
	}

	internal NavigationTermSetItem GetWithNewView(Action<NavigationTermSetView> modifierDelegate)
	{
		NavigationTermSetView copy = View.GetCopy();
		modifierDelegate(copy);
		return GetWithNewView(copy);
	}

	protected abstract NavigationTermSetItem GetTermSetItemWithNewView(NavigationTermSetView newView);

	internal abstract HttpUrlBuilder GetResolvedDisplayUrlBuilder(HttpUrlQueryBuilder browserQuery);

	internal HttpUrlBuilder GetResolvedDisplayUrlBuilder()
	{
		return GetResolvedDisplayUrlBuilder(null);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string GetResolvedDisplayUrl(string browserQueryString)
	{
		if (string.IsNullOrEmpty(browserQueryString))
		{
			return GetResolvedDisplayUrl();
		}
		return GetResolvedDisplayUrlCore(browserQueryString);
	}

	internal virtual string GetResolvedDisplayUrl()
	{
		return GetResolvedDisplayUrlCore(null);
	}

	private string GetResolvedDisplayUrlCore(string browserQueryString)
	{
		HttpUrlBuilder resolvedDisplayUrlBuilder = GetResolvedDisplayUrlBuilder(HttpUrlQueryBuilder.FromStringWithNull(browserQueryString));
		if (resolvedDisplayUrlBuilder == null)
		{
			return string.Empty;
		}
		return resolvedDisplayUrlBuilder.ToString();
	}

	internal abstract NavigationTermSet GetTermSet();

	internal abstract TermSetItem GetTaxonomyTermSetItem();

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermStore GetTaxonomyTermStore()
	{
		return GetTaxonomyTermSetItem().TermStore;
	}

	internal NavigationTerm FindChildMatchingFriendlyUrlSegment(string urlSegment)
	{
		foreach (NavigationTerm term in Terms)
		{
			if (string.Compare(term.FriendlyUrlSegment.Value, urlSegment, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return term;
			}
		}
		return null;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public NavigationTerm CreateTerm(string termName, NavigationLinkType linkType, Guid termId)
	{
		TermSetItem taxonomyTermSetItem = GetTaxonomyTermSetItem();
		string disambiguatedTermName = GetDisambiguatedTermName(termName, taxonomyTermSetItem);
		Term term = taxonomyTermSetItem.CreateTerm(disambiguatedTermName, taxonomyTermSetItem.TermStore.WorkingLanguage, termId);
		term.ForceAddToParentCustomSortOrder();
		NavigationTerm asResolvedByView = NavigationTerm.GetAsResolvedByView(term, View);
		asResolvedByView.LinkType = linkType;
		asResolvedByView.DisambiguateFriendlyUrlSegment();
		return asResolvedByView;
	}

	private string GetDisambiguatedTermName(string baseName, TermSetItem termOrTermSet)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (Term term in termOrTermSet.Terms)
		{
			if (!(term.Id == Id))
			{
				hashSet.Add(TaxonomyItem.NormalizeName(term.Name));
			}
		}
		string input = TaxonomyItem.NormalizeName(baseName);
		input = taxonomyNameInvalidCharRegex.Replace(input, " ");
		input = TaxonomyItem.NormalizeName(input).Trim();
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(GetTermSet().Lcid);
		if (input.Length == 0)
		{
			input = Resources.GetStringEx("TaxonomyNavigationEmptyUrlSegment", cultureInfo);
		}
		if (!hashSet.Contains(input))
		{
			return input;
		}
		int num = 2;
		string formattedString;
		while (true)
		{
			formattedString = Resources.GetFormattedString("TaxonomyNavigationFormatForAmbiguousTermName", input, num.ToString(cultureInfo));
			if (!hashSet.Contains(formattedString))
			{
				break;
			}
			num = checked(num + 1);
		}
		return formattedString;
	}

	public NavigationTerm CreateTerm(string termName, NavigationLinkType linkType)
	{
		return CreateTerm(termName, linkType, Guid.NewGuid());
	}

	protected static string GetCustomizableStringPropertyName(CustomizablePropertyId customizablePropertyId)
	{
		return customizablePropertyId switch
		{
			CustomizablePropertyId.Title => "_Sys_Nav_Title", 
			CustomizablePropertyId.FriendlyUrlSegment => "_Sys_Nav_FriendlyUrlSegment", 
			CustomizablePropertyId.TargetUrl => "_Sys_Nav_TargetUrl", 
			CustomizablePropertyId.TargetUrlForChildTerms => "_Sys_Nav_TargetUrlForChildTerms", 
			CustomizablePropertyId.CatalogTargetUrl => "_Sys_Nav_CatalogTargetUrl", 
			CustomizablePropertyId.CatalogTargetUrlForChildTerms => "_Sys_Nav_CatalogTargetUrlForChildTerms", 
			_ => throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState")), 
		};
	}

	private static string GetValidatedUrlInternal(string value, string propertyName, bool checkForPage, bool allowUri)
	{
		if (value == null)
		{
			return value;
		}
		value = value.Trim();
		if (value.Length == 0)
		{
			return value;
		}
		if (!HttpUrlBuilder.TryCreate(value, out var builder, out var parseException))
		{
			if (allowUri && Uri.TryCreate(value, UriKind.Absolute, out var result) && SPUrlUtility.IsProtocolAllowed(value))
			{
				return result.ToString();
			}
			throw new ArgumentException(Resources.GetFormattedString("TaxonomyNavInvalidUrlSyntaxForField", parseException.Message), parseException);
		}
		if (builder != null && checkForPage && !builder.Path.ToString().EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(Resources.GetFormattedString("TaxonomyNavErrorRequestedUrlNotAPage", ""));
		}
		switch (builder.Relativity)
		{
		case HttpUrlRelativity.Absolute:
			if (!TaxonomyNavigationPropertyNames.PropertiesSupportingAbsoluteUrls.Contains(propertyName, StringComparer.OrdinalIgnoreCase))
			{
				throw new ArgumentException(Resources.GetString("TaxonomyNavAbsoluteUrlNotAllowed"));
			}
			break;
		default:
			throw new ArgumentException(Resources.GetString("TaxonomyNavUnsupportedRelativeUrlSyntax"));
		case HttpUrlRelativity.ServerRelative:
		case HttpUrlRelativity.SiteRelative:
		case HttpUrlRelativity.WebRelative:
			break;
		}
		return builder.ToString();
	}

	protected static string GetValidatedPageUrl(string value, string propertyName)
	{
		return GetValidatedUrlInternal(value, propertyName, checkForPage: true, allowUri: false);
	}

	protected static string GetValidatedUrl(string value, string propertyName)
	{
		return GetValidatedUrlInternal(value, propertyName, checkForPage: false, allowUri: false);
	}

	protected static string GetValidatedSimpleLink(string value, string propertyName)
	{
		return GetValidatedUrlInternal(value, propertyName, checkForPage: false, allowUri: true);
	}
}
