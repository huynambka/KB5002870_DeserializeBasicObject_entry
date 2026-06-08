using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class EditableNavigationTerm : NavigationTerm, IMonitoredCollectionOwner<string>
{
	private readonly Term taxonomyTerm;

	private List<string> internalExcludedProviders;

	private readonly MonitoredCollection<string> excludedProviders;

	public override Guid Id => taxonomyTerm.Id;

	public override string TaxonomyName => taxonomyTerm.Name ?? string.Empty;

	public override bool IsReadOnly => false;

	public override NavigationTermSet TermSet => NavigationTermSet.GetAsResolvedByView(taxonomyTerm.TermSet, base.View);

	public override NavigationTerm Parent => NavigationTerm.GetAsResolvedByView(taxonomyTerm.Parent, base.View);

	public override ReadOnlyCollection<NavigationTerm> Terms => new ReadOnlyCollection<NavigationTerm>((from childTaxTerm in taxonomyTerm.Terms
		select NavigationTerm.GetAsResolvedByView(childTaxTerm, base.View) into childTerm
		where base.View.IsVisibleInView(childTerm)
		select childTerm).ToArray());

	internal override Exception LoadError => null;

	public override bool IsDeprecated => taxonomyTerm.IsDeprecated;

	public override bool IsPinnedRoot => taxonomyTerm.IsPinnedRoot;

	private TaxonomyNavPropertyBagAccessor PropertyBagAccessor => TaxonomyNavPropertyBagAccessor.Create(taxonomyTerm);

	public override string HoverText
	{
		get
		{
			return PropertyBagAccessor.GetString("_Sys_Nav_HoverText") ?? string.Empty;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "HoverText");
			PropertyBagAccessor.SetString("_Sys_Nav_HoverText", value, string.Empty);
		}
	}

	internal override IList<string> ExcludedProviders => excludedProviders;

	public override NavigationLinkType LinkType
	{
		get
		{
			string andValidateSimpleLinkProperty = GetAndValidateSimpleLinkProperty("_Sys_Nav_SimpleLinkUrl");
			return (andValidateSimpleLinkProperty == null) ? NavigationLinkType.FriendlyUrl : NavigationLinkType.SimpleLink;
		}
		set
		{
			string text = PropertyBagAccessor.GetString("_Sys_Nav_SimpleLinkUrl");
			NavigationLinkType navigationLinkType = ((text == null) ? NavigationLinkType.FriendlyUrl : NavigationLinkType.SimpleLink);
			if (value != navigationLinkType)
			{
				switch (value)
				{
				case NavigationLinkType.SimpleLink:
				{
					string value2 = PropertyBagAccessor.GetString("_Sys_Nav_SimpleLinkUrlDisabled") ?? string.Empty;
					SetAndValidateUrlProperty("_Sys_Nav_SimpleLinkUrl", value2);
					SetAndValidateUrlProperty("_Sys_Nav_SimpleLinkUrlDisabled", null);
					break;
				}
				case NavigationLinkType.FriendlyUrl:
					SetAndValidateSimpleLinkProperty("_Sys_Nav_SimpleLinkUrlDisabled", text);
					SetAndValidateSimpleLinkProperty("_Sys_Nav_SimpleLinkUrl", null);
					break;
				default:
					throw new InvalidOperationException(Resources.GetFormattedString("TaxonomyNavInvalidNodeType", value.ToString()));
				}
			}
		}
	}

	public override string SimpleLinkUrl
	{
		get
		{
			string andValidateSimpleLinkProperty = GetAndValidateSimpleLinkProperty("_Sys_Nav_SimpleLinkUrl");
			NavigationLinkType navigationLinkType = ((andValidateSimpleLinkProperty == null) ? NavigationLinkType.FriendlyUrl : NavigationLinkType.SimpleLink);
			if (navigationLinkType == NavigationLinkType.SimpleLink)
			{
				return andValidateSimpleLinkProperty ?? string.Empty;
			}
			return GetAndValidateSimpleLinkProperty("_Sys_Nav_SimpleLinkUrlDisabled") ?? string.Empty;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "SimpleLinkUrl");
			RequireLinkType(NavigationLinkType.SimpleLink);
			string text = PropertyBagAccessor.GetString("_Sys_Nav_SimpleLinkUrl");
			NavigationLinkType navigationLinkType = ((text == null) ? NavigationLinkType.FriendlyUrl : NavigationLinkType.SimpleLink);
			if (navigationLinkType == NavigationLinkType.SimpleLink)
			{
				SetAndValidateSimpleLinkProperty("_Sys_Nav_SimpleLinkUrl", value);
			}
			else
			{
				SetAndValidateSimpleLinkProperty("_Sys_Nav_SimpleLinkUrlDisabled", value, string.Empty);
			}
		}
	}

	public override string AssociatedFolderUrl
	{
		get
		{
			return GetAndValidateUrlProperty("_Sys_Nav_AssociatedFolderUrl") ?? string.Empty;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "AssociatedFolderUrl");
			SetAndValidateUrlProperty("_Sys_Nav_AssociatedFolderUrl", value, string.Empty);
		}
	}

	public override string CategoryImageUrl
	{
		get
		{
			return GetAndValidateUrlProperty("_Sys_Nav_CategoryImageUrl") ?? string.Empty;
		}
		set
		{
			RequireLinkType(NavigationLinkType.FriendlyUrl);
			SetAndValidateUrlProperty("_Sys_Nav_CategoryImageUrl", value, string.Empty);
		}
	}

	IList<string> IMonitoredCollectionOwner<string>.InternalList
	{
		get
		{
			if (internalExcludedProviders == null)
			{
				string encodedArray = PropertyBagAccessor.GetString("_Sys_Nav_ExcludedProviders") ?? string.Empty;
				string[] source = NavigationHelpers.DecodeJsonArray(encodedArray);
				internalExcludedProviders = source.ToList();
			}
			return internalExcludedProviders;
		}
	}

	internal EditableNavigationTerm(Term taxonomyTerm, NavigationTermSetView view)
		: base(view)
	{
		this.taxonomyTerm = taxonomyTerm;
		internalExcludedProviders = null;
		excludedProviders = new MonitoredCollection<string>(this);
	}

	public override NavigationTerm GetWithNewView(NavigationTermSetView newView)
	{
		return new EditableNavigationTerm(taxonomyTerm, newView);
	}

	protected override string GetCustomizableStringCustomValue(Enum propertyId)
	{
		CustomizablePropertyId customizablePropertyId = (CustomizablePropertyId)(object)propertyId;
		string customizableStringPropertyName = NavigationTermSetItem.GetCustomizableStringPropertyName(customizablePropertyId);
		switch (customizablePropertyId)
		{
		case CustomizablePropertyId.Title:
			return PropertyBagAccessor.GetString(customizableStringPropertyName);
		case CustomizablePropertyId.FriendlyUrlSegment:
		{
			string text = PropertyBagAccessor.GetString(customizableStringPropertyName);
			ValidateFriendlyUrlSegment(text);
			return text;
		}
		case CustomizablePropertyId.TargetUrl:
		case CustomizablePropertyId.TargetUrlForChildTerms:
		case CustomizablePropertyId.CatalogTargetUrl:
		case CustomizablePropertyId.CatalogTargetUrlForChildTerms:
			return GetAndValidateUrlProperty(customizableStringPropertyName);
		default:
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
	}

	protected override void SetCustomizableStringCustomValue(Enum propertyId, string customValue)
	{
		CustomizablePropertyId customizablePropertyId = (CustomizablePropertyId)(object)propertyId;
		string customizableStringPropertyName = NavigationTermSetItem.GetCustomizableStringPropertyName(customizablePropertyId);
		switch (customizablePropertyId)
		{
		case CustomizablePropertyId.Title:
			PropertyBagAccessor.SetString(customizableStringPropertyName, customValue);
			break;
		case CustomizablePropertyId.FriendlyUrlSegment:
			ValidateFriendlyUrlSegment(customValue);
			PropertyBagAccessor.SetString(customizableStringPropertyName, customValue);
			break;
		case CustomizablePropertyId.TargetUrl:
		case CustomizablePropertyId.CatalogTargetUrl:
			RequireLinkType(NavigationLinkType.FriendlyUrl);
			SetAndValidatePageUrlProperty(customizableStringPropertyName, customValue);
			break;
		case CustomizablePropertyId.TargetUrlForChildTerms:
		case CustomizablePropertyId.CatalogTargetUrlForChildTerms:
			SetAndValidatePageUrlProperty(customizableStringPropertyName, customValue);
			break;
		default:
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
	}

	private static void ValidateFriendlyUrlSegment(string friendlyUrlSegment)
	{
		if (friendlyUrlSegment == null)
		{
			return;
		}
		string text = NavigationHelpers.TrimRiskyCharactersFromUrlSegment(friendlyUrlSegment);
		if (!(friendlyUrlSegment != text))
		{
			return;
		}
		char data = '?';
		for (int i = 0; i < friendlyUrlSegment.Length; i = checked(i + 1))
		{
			if (i >= text.Length || friendlyUrlSegment[i] != text[i])
			{
				data = friendlyUrlSegment[i];
				break;
			}
		}
		string text2 = data.ToJson();
		throw new FormatException(Resources.GetFormattedString("TaxonomyNavInvalidFriendlyUrlSegment", text2));
	}

	void IMonitoredCollectionOwner<string>.OnMonitoredCollectionValidateItem(IList<string> list, string item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
	}

	void IMonitoredCollectionOwner<string>.OnMonitoredCollectionChanged(IList<string> list)
	{
		string text = NavigationHelpers.EncodeJsonArray(list.ToArray());
		PropertyBagAccessor.SetString("_Sys_Nav_ExcludedProviders", text.Trim(), string.Empty);
	}

	public override Term GetTaxonomyTerm()
	{
		return taxonomyTerm;
	}

	public override void Move(NavigationTermSetItem newParent)
	{
		CommonUtilities.ConfirmNotNull(newParent, "newParent");
		TermSetItem taxonomyTermSetItem = newParent.GetTaxonomyTermSetItem();
		if (taxonomyTermSetItem is TermSet parentTermSet)
		{
			taxonomyTerm.Move(parentTermSet);
		}
		else
		{
			taxonomyTerm.Move((Term)taxonomyTermSetItem);
		}
	}

	public override void Delete()
	{
		taxonomyTerm.Delete();
	}

	internal override void DisambiguateFriendlyUrlSegment()
	{
		string value = base.FriendlyUrlSegment.Value;
		NavigationTermSetItem withNewView = base.ParentTermOrTermSet.GetWithNewView(NavigationTermSetView.Empty);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (NavigationTerm term in withNewView.Terms)
		{
			if (!(term.Id == Id))
			{
				hashSet.Add(term.FriendlyUrlSegment.Value);
			}
		}
		if (!hashSet.Contains(value))
		{
			return;
		}
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(TermSet.Lcid);
		int num = 2;
		string formattedString;
		while (true)
		{
			formattedString = Resources.GetFormattedString("TaxonomyNavigationFormatForAmbiguousUrlSegment", value, num.ToString(cultureInfo));
			if (!hashSet.Contains(formattedString))
			{
				break;
			}
			num = checked(num + 1);
		}
		base.FriendlyUrlSegment.Value = formattedString;
	}

	private void RequireLinkType(NavigationLinkType requiredLinkType)
	{
		NavigationLinkType linkType = LinkType;
		if (linkType != requiredLinkType)
		{
			throw new InvalidOperationException(Resources.GetFormattedString("TaxonomyNavIllegalNodeTypeForOperation", linkType.ToString()));
		}
	}

	private string GetAndValidateUrlProperty(string propertyName)
	{
		string value = PropertyBagAccessor.GetString(propertyName);
		return NavigationTermSetItem.GetValidatedUrl(value, propertyName);
	}

	private void SetAndValidateUrlProperty(string propertyName, string value, string defaultValue = null)
	{
		string validatedUrl = NavigationTermSetItem.GetValidatedUrl(value, propertyName);
		PropertyBagAccessor.SetString(propertyName, validatedUrl, defaultValue);
	}

	private void SetAndValidatePageUrlProperty(string propertyName, string value, string defaultValue = null)
	{
		string validatedPageUrl = NavigationTermSetItem.GetValidatedPageUrl(value, propertyName);
		PropertyBagAccessor.SetString(propertyName, validatedPageUrl, defaultValue);
	}

	private string GetAndValidateSimpleLinkProperty(string propertyName)
	{
		string value = PropertyBagAccessor.GetString(propertyName);
		return NavigationTermSetItem.GetValidatedSimpleLink(value, propertyName);
	}

	private void SetAndValidateSimpleLinkProperty(string propertyName, string value, string defaultValue = null)
	{
		string validatedSimpleLink = NavigationTermSetItem.GetValidatedSimpleLink(value, propertyName);
		PropertyBagAccessor.SetString(propertyName, validatedSimpleLink, defaultValue);
	}
}
