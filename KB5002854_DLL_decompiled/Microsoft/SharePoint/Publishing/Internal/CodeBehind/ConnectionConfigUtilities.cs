using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

internal static class ConnectionConfigUtilities
{
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	internal static bool ConfigureTaggingTermPicker(TaxonomySession taxSession, TaxonomyWebTaggingControl pickerControl, CatalogTaxonomyFieldSettings selectedField, bool selectTerm)
	{
		Guid guid2;
		Guid guid3;
		Guid guid = (guid2 = (guid3 = Guid.Empty));
		if (selectedField != null)
		{
			guid = selectedField.TermId;
			guid2 = selectedField.TermSetId;
			guid3 = selectedField.TermStoreId;
		}
		bool flag = guid2 != Guid.Empty && guid3 != Guid.Empty;
		pickerControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		pickerControl.IsMulti = false;
		pickerControl.IsIncludeDeprecated = false;
		pickerControl.IsIncludeUnavailable = true;
		pickerControl.Language = CultureInfo.CurrentUICulture.LCID;
		pickerControl.SSPList = guid3.ToString();
		pickerControl.TermSetList = guid2.ToString();
		pickerControl.IsSpanTermSets = !flag;
		pickerControl.IsSpanTermStores = !flag;
		pickerControl.IsDisplayPickerButton = true;
		pickerControl.AllowFillIn = true;
		if (flag && guid != Guid.Empty && selectTerm && FriendlyUrlUtilities.GetTaxonomyTerm(guid3, guid2, guid, taxSession) is Term item)
		{
			pickerControl.SetValidatedTerms(new List<Term> { item }, out var _);
		}
		TermSetItem selectedTermSetItems = GetSelectedTermSetItems(taxSession, pickerControl, getContextNav: false);
		if (flag)
		{
			return selectedTermSetItems != null;
		}
		return false;
	}

	internal static TermSetItem GetSelectedTermSetItems(TaxonomySession taxSession, TaxonomyWebTaggingControl pickerControl, bool getContextNav)
	{
		TermSetItem termSetItem = null;
		Term taxonomyTerm = FriendlyUrlUtilities.GetTaxonomyTerm(pickerControl, taxSession);
		if (taxonomyTerm != null)
		{
			return taxonomyTerm;
		}
		if (getContextNav)
		{
			return FriendlyUrlUtilities.GetContextTermSet().GetAsEditable(taxSession).GetTaxonomyTermSet();
		}
		return FriendlyUrlUtilities.GetTaxonomyTerm(pickerControl.SspId[0], pickerControl.TermSetId[0], Guid.Empty, taxSession);
	}

	internal static NavigationTermSetItem GetSelectedNavigationTermSetItem(TaxonomySession taxSession, TaxonomyWebTaggingControl pickerControl)
	{
		if (taxSession == null || pickerControl == null)
		{
			return null;
		}
		NavigationTermSetItem navigationTermSetItem = FriendlyUrlUtilities.GetContextTermSet().GetAsEditable(taxSession);
		List<Term> validatedTerms = pickerControl.GetValidatedTerms();
		if (navigationTermSetItem != null && validatedTerms != null && validatedTerms.Count > 0)
		{
			Guid id = validatedTerms[0].Id;
			NavigationTerm term = navigationTermSetItem.GetTermSet().GetTerm(id);
			if (term != null)
			{
				navigationTermSetItem = term;
			}
		}
		return navigationTermSetItem;
	}

	internal static string GetSampleTermPath(TaxonomySession taxSession, TaxonomyWebTaggingControl pickerControl)
	{
		TermSetItem selectedTermSetItems = GetSelectedTermSetItems(taxSession, pickerControl, getContextNav: false);
		if (selectedTermSetItems != null)
		{
			if (selectedTermSetItems is TermSet { TermsCount: >0 } termSet)
			{
				return termSet.Terms[0].GetPath();
			}
			if (selectedTermSetItems is Term term)
			{
				return term.GetPath();
			}
		}
		return string.Empty;
	}
}
