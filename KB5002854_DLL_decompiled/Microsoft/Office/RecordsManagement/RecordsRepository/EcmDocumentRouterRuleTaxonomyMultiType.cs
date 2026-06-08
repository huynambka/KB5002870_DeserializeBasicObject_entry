using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleTaxonomyMultiType : EcmDocumentRouterRuleTaxonomyType
{
	internal override SupportedOperators SupportedOperators => base.SupportedOperators | SupportedOperators.Contains | SupportedOperators.ContainsAny | SupportedOperators.ContainsAnyOrChildOf;

	internal EcmDocumentRouterRuleTaxonomyMultiType()
	{
	}

	internal EcmDocumentRouterRuleTaxonomyMultiType(SPSite contextSite, TaxonomySession taxSession, Guid taxonomyStoreId)
		: base(contextSite, taxSession, taxonomyStoreId)
	{
	}

	public override bool? IsEqual(object columnValue, object specifiedValue)
	{
		if (columnValue == null || specifiedValue == null)
		{
			return false;
		}
		string text = columnValue.ToString();
		string inputValue = specifiedValue.ToString();
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text))
		{
			return false;
		}
		TermCollection termCollectionFromInputValue = GetTermCollectionFromInputValue(text, hasLookupId: false);
		TermCollection termCollectionFromInputValue2 = GetTermCollectionFromInputValue(inputValue, hasLookupId: true);
		return termCollectionFromInputValue.Count == termCollectionFromInputValue2.Count && ContainsAllTerms(termCollectionFromInputValue, termCollectionFromInputValue2, includeChildren: false);
	}

	public override bool? Contains(object columnValue, object specifiedValue)
	{
		if (columnValue == null || specifiedValue == null)
		{
			return false;
		}
		string text = columnValue.ToString();
		string inputValue = specifiedValue.ToString();
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text))
		{
			return false;
		}
		TermCollection termCollectionFromInputValue = GetTermCollectionFromInputValue(text, hasLookupId: false);
		TermCollection termCollectionFromInputValue2 = GetTermCollectionFromInputValue(inputValue, hasLookupId: true);
		return ContainsAllTerms(termCollectionFromInputValue, termCollectionFromInputValue2, includeChildren: false);
	}

	public override bool? ContainsAny(object columnValue, object specifiedValue)
	{
		if (columnValue == null || specifiedValue == null)
		{
			return false;
		}
		string text = columnValue.ToString();
		string inputValue = specifiedValue.ToString();
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text))
		{
			return false;
		}
		TermCollection termCollectionFromInputValue = GetTermCollectionFromInputValue(text, hasLookupId: false);
		TermCollection termCollectionFromInputValue2 = GetTermCollectionFromInputValue(inputValue, hasLookupId: true);
		return ContainsAnyTerms(termCollectionFromInputValue, termCollectionFromInputValue2, includeChildren: false);
	}

	public override bool? ContainsAnyOrChildOf(object columnValue, object specifiedValue)
	{
		if (columnValue == null || specifiedValue == null)
		{
			return false;
		}
		string text = columnValue.ToString();
		string inputValue = specifiedValue.ToString();
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text))
		{
			return false;
		}
		TermCollection termCollectionFromInputValue = GetTermCollectionFromInputValue(text, hasLookupId: false);
		TermCollection termCollectionFromInputValue2 = GetTermCollectionFromInputValue(inputValue, hasLookupId: true);
		return ContainsAnyTerms(termCollectionFromInputValue, termCollectionFromInputValue2, includeChildren: true);
	}

	public override bool? ContainsAllOrChildOf(object columnValue, object specifiedValue)
	{
		if (columnValue == null || specifiedValue == null)
		{
			return false;
		}
		string text = columnValue.ToString();
		string inputValue = specifiedValue.ToString();
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text))
		{
			return false;
		}
		TermCollection termCollectionFromInputValue = GetTermCollectionFromInputValue(text, hasLookupId: false);
		TermCollection termCollectionFromInputValue2 = GetTermCollectionFromInputValue(inputValue, hasLookupId: true);
		return ContainsAllTerms(termCollectionFromInputValue, termCollectionFromInputValue2, includeChildren: true);
	}

	internal static bool ContainsAllTerms(TermCollection containingCollection, TermCollection containedCollection, bool includeChildren)
	{
		if (containingCollection == null || containedCollection == null)
		{
			return false;
		}
		foreach (Term item in containedCollection)
		{
			if (!ContainsTerm(containingCollection, item, includeChildren))
			{
				return false;
			}
		}
		return true;
	}

	internal static bool ContainsAnyTerms(TermCollection containingCollection, TermCollection containedCollection, bool includeChildren)
	{
		if (containingCollection == null || containedCollection == null)
		{
			return false;
		}
		foreach (Term item in containedCollection)
		{
			if (ContainsTerm(containingCollection, item, includeChildren))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool ContainsTerm(TermCollection containingCollection, Term containedTerm, bool includeChildren)
	{
		if (containingCollection == null || containingCollection.Count <= 0 || containedTerm == null)
		{
			return false;
		}
		try
		{
			if (containingCollection[containedTerm.Id] != null)
			{
				return true;
			}
		}
		catch (ArgumentOutOfRangeException)
		{
		}
		if (includeChildren)
		{
			foreach (Term item in containingCollection)
			{
				if (item.GetIsDescendantOf(containedTerm))
				{
					return true;
				}
			}
		}
		return false;
	}
}
