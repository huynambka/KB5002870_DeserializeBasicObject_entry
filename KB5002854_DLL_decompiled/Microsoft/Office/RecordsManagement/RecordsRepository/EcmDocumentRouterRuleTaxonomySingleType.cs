using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleTaxonomySingleType : EcmDocumentRouterRuleTaxonomyType
{
	internal override SupportedOperators SupportedOperators => base.SupportedOperators | SupportedOperators.EqualsOrIsAChildOf;

	internal EcmDocumentRouterRuleTaxonomySingleType()
	{
	}

	internal EcmDocumentRouterRuleTaxonomySingleType(SPSite contextSite, TaxonomySession taxSession, Guid taxonomyStoreId)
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
		TermCollection termFromInputValue = GetTermFromInputValue(text, hasLookupId: false);
		TermCollection termFromInputValue2 = GetTermFromInputValue(inputValue, hasLookupId: true);
		bool flag = termFromInputValue != null && termFromInputValue.Count > 0;
		bool flag2 = termFromInputValue2 != null && termFromInputValue2.Count > 0;
		return flag && flag2 && termFromInputValue[0].Id.Equals(termFromInputValue2[0].Id);
	}

	public override bool? EqualsOrIsAChildOf(object columnValue, object specifiedValue)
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
		TermCollection termFromInputValue = GetTermFromInputValue(text, hasLookupId: false);
		TermCollection termFromInputValue2 = GetTermFromInputValue(inputValue, hasLookupId: true);
		bool flag = termFromInputValue != null && termFromInputValue.Count > 0;
		bool flag2 = termFromInputValue2 != null && termFromInputValue2.Count > 0;
		return flag && flag2 && (termFromInputValue[0].Id.Equals(termFromInputValue2[0].Id) || termFromInputValue[0].GetIsDescendantOf(termFromInputValue2[0]));
	}
}
