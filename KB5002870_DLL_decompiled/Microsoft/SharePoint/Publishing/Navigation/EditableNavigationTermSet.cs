using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class EditableNavigationTermSet : NavigationTermSet
{
	private const string TagAttachedWebHistory = "AttachedWebHistory";

	private const string TagAttachedWeb = "AttachedWeb";

	private readonly TermSet taxonomyTermSet;

	public override Guid Id => taxonomyTermSet.Id;

	public override string TaxonomyName => taxonomyTermSet.Name ?? string.Empty;

	public override bool IsReadOnly => false;

	public override ReadOnlyCollection<NavigationTerm> Terms => new ReadOnlyCollection<NavigationTerm>((from childTaxTerm in taxonomyTermSet.Terms
		select NavigationTerm.GetAsResolvedByView(childTaxTerm, base.View) into childTerm
		where base.View.IsVisibleInView(childTerm)
		select childTerm).ToArray());

	public override Guid TermStoreId => taxonomyTermSet.TermStore.Id;

	public override Guid TermGroupId => taxonomyTermSet.Group.Id;

	public override int Lcid => taxonomyTermSet.TermStore.WorkingLanguage;

	public override bool LoadedFromPersistedData => taxonomyTermSet.LoadedFromPersistedData;

	private TaxonomyNavPropertyBagAccessor PropertyBagAccessor => TaxonomyNavPropertyBagAccessor.Create(taxonomyTermSet);

	public override bool IsNavigationTermSet
	{
		get
		{
			return PropertyBagAccessor.GetBoolean("_Sys_Nav_IsNavigationTermSet") ?? false;
		}
		set
		{
			PropertyBagAccessor.SetBoolean("_Sys_Nav_IsNavigationTermSet", value, false);
		}
	}

	internal EditableNavigationTermSet(TermSet taxonomyTermSet, NavigationTermSetView view)
		: base(view)
	{
		this.taxonomyTermSet = taxonomyTermSet;
	}

	public override NavigationTermSet GetWithNewView(NavigationTermSetView newView)
	{
		return new EditableNavigationTermSet(taxonomyTermSet, newView);
	}

	protected override string GetCustomizableStringCustomValue(Enum propertyId)
	{
		CustomizablePropertyId customizablePropertyId = (CustomizablePropertyId)(object)propertyId;
		string customizableStringPropertyName = NavigationTermSetItem.GetCustomizableStringPropertyName(customizablePropertyId);
		switch (customizablePropertyId)
		{
		case CustomizablePropertyId.Title:
			return PropertyBagAccessor.GetString(customizableStringPropertyName);
		case CustomizablePropertyId.TargetUrlForChildTerms:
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
			throw new NotSupportedException();
		case CustomizablePropertyId.TargetUrlForChildTerms:
		case CustomizablePropertyId.CatalogTargetUrlForChildTerms:
			SetAndValidatePageUrlProperty(customizableStringPropertyName, customValue);
			break;
		default:
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
	}

	internal override NavigationTermSetAttachedWeb GetAttachedWeb()
	{
		TaxonomyNavPropertyBagAccessor termSetPropertyBag = TaxonomyNavPropertyBagAccessor.Create(taxonomyTermSet);
		return GetAttachedWeb(termSetPropertyBag);
	}

	private static NavigationTermSetAttachedWeb GetAttachedWeb(PropertyBagAccessor termSetPropertyBag)
	{
		PrefixedPropertyBagAccessor accessor = PrefixedPropertyBagAccessor.Create(termSetPropertyBag, "_Sys_Nav_AttachedWeb_");
		return NavigationTermSetAttachedWeb.ReadFromAccessorWithNull(accessor);
	}

	internal static NavigationTermSetAttachedWeb GetAttachedWebFromPropertyBag(IDictionary<string, string> propertyBag)
	{
		StringDictionaryPropertyBagAccessor termSetPropertyBag = StringDictionaryPropertyBagAccessor.Create(propertyBag);
		return GetAttachedWeb(termSetPropertyBag);
	}

	internal override void SetAttachedWeb(NavigationTermSetAttachedWeb newAttachedWeb)
	{
		TaxonomyNavPropertyBagAccessor taxonomyNavPropertyBagAccessor = TaxonomyNavPropertyBagAccessor.Create(taxonomyTermSet);
		PrefixedPropertyBagAccessor accessor = PrefixedPropertyBagAccessor.Create(taxonomyNavPropertyBagAccessor, "_Sys_Nav_AttachedWeb_");
		NavigationTermSetAttachedWeb oldAttachedWeb = GetAttachedWeb(taxonomyNavPropertyBagAccessor);
		List<NavigationTermSetAttachedWeb> attachedWebHistory = GetAttachedWebHistory(taxonomyNavPropertyBagAccessor);
		if (newAttachedWeb != null)
		{
			attachedWebHistory.RemoveAll((NavigationTermSetAttachedWeb web) => web.IsEquivalentTo(newAttachedWeb));
		}
		if (oldAttachedWeb != null && (newAttachedWeb == null || !oldAttachedWeb.IsEquivalentTo(newAttachedWeb)))
		{
			attachedWebHistory.RemoveAll((NavigationTermSetAttachedWeb web) => web.IsEquivalentTo(oldAttachedWeb));
			attachedWebHistory.Insert(0, oldAttachedWeb.GetWithUpdatedTimestamp());
		}
		while (attachedWebHistory.Count > 0)
		{
			string text = WriteAttachedWebHistoryToXml(attachedWebHistory) ?? string.Empty;
			if (text.Length < 10140)
			{
				break;
			}
			attachedWebHistory.RemoveAt(checked(attachedWebHistory.Count - 1));
		}
		NavigationTermSetAttachedWeb.WriteToAccessorWithNull(accessor, newAttachedWeb);
		string text2 = WriteAttachedWebHistoryToXml(attachedWebHistory);
		if (newAttachedWeb != null && text2 == null)
		{
			text2 = string.Empty;
		}
		taxonomyNavPropertyBagAccessor.SetString("_Sys_Nav_AttachedWebHistory", text2);
	}

	internal override ReadOnlyCollection<NavigationTermSetAttachedWeb> GetAttachedWebHistory()
	{
		TaxonomyNavPropertyBagAccessor termSetPropertyBag = TaxonomyNavPropertyBagAccessor.Create(taxonomyTermSet);
		List<NavigationTermSetAttachedWeb> attachedWebHistory = GetAttachedWebHistory(termSetPropertyBag);
		return new ReadOnlyCollection<NavigationTermSetAttachedWeb>(attachedWebHistory);
	}

	private static List<NavigationTermSetAttachedWeb> GetAttachedWebHistory(PropertyBagAccessor termSetPropertyBag)
	{
		string xml = termSetPropertyBag.GetString("_Sys_Nav_AttachedWebHistory");
		return ReadAttachedWebHistoryFromXml(xml);
	}

	internal static ReadOnlyCollection<NavigationTermSetAttachedWeb> GetAttachedWebHistoryFromPropertyBag(IDictionary<string, string> propertyBag)
	{
		StringDictionaryPropertyBagAccessor termSetPropertyBag = StringDictionaryPropertyBagAccessor.Create(propertyBag);
		List<NavigationTermSetAttachedWeb> attachedWebHistory = GetAttachedWebHistory(termSetPropertyBag);
		return new ReadOnlyCollection<NavigationTermSetAttachedWeb>(attachedWebHistory);
	}

	private static List<NavigationTermSetAttachedWeb> ReadAttachedWebHistoryFromXml(string xml)
	{
		List<NavigationTermSetAttachedWeb> list = new List<NavigationTermSetAttachedWeb>();
		if (!string.IsNullOrWhiteSpace(xml))
		{
			using StringReader textReader = new StringReader(xml);
			XDocument container = XDocument.Load(textReader, LoadOptions.SetLineInfo);
			XElement xElement = container.RequiredElement("AttachedWebHistory");
			foreach (XElement item in xElement.Elements())
			{
				NavigationTermSetAttachedWeb navigationTermSetAttachedWeb = NavigationTermSetAttachedWeb.ReadFromAccessorWithNull(XElementPropertyBagAccessor.Create(item));
				CommonUtilities.ConfirmNotNull(navigationTermSetAttachedWeb, "attachedWeb");
				list.Add(navigationTermSetAttachedWeb);
			}
		}
		return list;
	}

	private static string WriteAttachedWebHistoryToXml(List<NavigationTermSetAttachedWeb> attachedWebHistory)
	{
		if (attachedWebHistory.Count == 0)
		{
			return null;
		}
		XElement xElement = new XElement("AttachedWebHistory");
		foreach (NavigationTermSetAttachedWeb item in attachedWebHistory)
		{
			XElement xElement2 = new XElement("AttachedWeb");
			item.WriteToAccessor(XElementPropertyBagAccessor.Create(xElement2));
			xElement.Add(xElement2);
		}
		XDocument xDocument = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), xElement);
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = false;
		xmlWriterSettings.NewLineChars = string.Empty;
		XmlWriterSettings settings = xmlWriterSettings;
		using (XmlWriter writer = XmlWriter.Create(stringBuilder, settings))
		{
			xDocument.Save(writer);
		}
		return stringBuilder.ToString();
	}

	public override TermSet GetTaxonomyTermSet()
	{
		return taxonomyTermSet;
	}

	internal override IEnumerable<NavigationTerm> EnumerateAllTerms()
	{
		foreach (NavigationTermSetItem termOrTermSet in NavigationHelpers.EnumerateTreeBreadthFirst(this, (NavigationTermSetItem t) => t.Terms.Cast<NavigationTermSetItem>()))
		{
			if (termOrTermSet is NavigationTerm term)
			{
				yield return term;
			}
		}
	}

	internal override NavigationTerm GetTerm(Guid id)
	{
		Term term = taxonomyTermSet.GetTerm(id);
		if (term == null)
		{
			return null;
		}
		return NavigationTerm.GetAsResolvedByView(term, base.View);
	}

	internal override int CalculateEstimatedSize()
	{
		return 0;
	}

	private string GetAndValidateUrlProperty(string propertyName)
	{
		string value = PropertyBagAccessor.GetString(propertyName);
		return NavigationTermSetItem.GetValidatedUrl(value, propertyName);
	}

	private void SetAndValidatePageUrlProperty(string propertyName, string value)
	{
		string validatedPageUrl = NavigationTermSetItem.GetValidatedPageUrl(value, propertyName);
		PropertyBagAccessor.SetString(propertyName, validatedPageUrl);
	}
}
