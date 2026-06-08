using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleTaxonomyType : EcmDocumentRouterRuleComparableType
{
	internal const string TaxonomyFieldType = "TaxonomyFieldType";

	internal const string TaxonomyFieldTypeMulti = "TaxonomyFieldTypeMulti";

	internal const string TermSeparator = ";#";

	internal const string NonLookupIdTermSeparator = ":";

	internal const string PairSplitter = ";#";

	internal SPSite site;

	internal TaxonomySession taxonomySession;

	internal Guid taxStoreId;

	internal override SupportedOperators SupportedOperators => (SupportedOperators)65;

	internal SPSite Site => site;

	internal Guid TermStoreId => taxStoreId;

	internal EcmDocumentRouterRuleTaxonomyType()
	{
	}

	internal EcmDocumentRouterRuleTaxonomyType(SPSite contextSite, TaxonomySession taxSession, Guid taxStoreId)
	{
		site = contextSite;
		this.taxStoreId = taxStoreId;
		taxonomySession = taxSession;
	}

	internal TermStore GetTermStore()
	{
		if (taxonomySession == null)
		{
			taxonomySession = new TaxonomySession(Site);
		}
		TermStore result = null;
		if (!TermStoreId.Equals(Guid.Empty))
		{
			try
			{
				result = taxonomySession.TermStores[TermStoreId];
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1664510066u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine::GetTermStore: Termstore {0} could not be found in {1}", TermStoreId.ToString(), Site.Url);
			}
		}
		else
		{
			result = taxonomySession.DefaultKeywordsTermStore;
		}
		return result;
	}

	internal TermCollection GetTermCollectionFromInputValue(string inputValue, bool hasLookupId)
	{
		TermStore termStore = GetTermStore();
		if (termStore == null)
		{
			ULS.SendTraceTag(1664510064u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine::GetTermCollectionFromInputValue: Evaluation condition based on taxonomy column failed because a termstore could not be found in {0}", Site.Url);
			return null;
		}
		if (string.IsNullOrEmpty(inputValue))
		{
			ULS.SendTraceTag(1698063474u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine::GetTermCollectionFromInputValue: Evalutation of condition based on taxonomy column failed because field value was empty");
			return null;
		}
		TaxonomyFieldValueCollection taxonomyFieldValueCollection = (hasLookupId ? new TaxonomyFieldValueCollection(inputValue) : TaxonomyFieldControl.GetTaxonomyCollection(inputValue));
		int count = taxonomyFieldValueCollection.Count;
		Guid[] array = new Guid[count];
		int num = 0;
		foreach (TaxonomyFieldValue item in taxonomyFieldValueCollection)
		{
			ref Guid reference = ref array[num];
			reference = new Guid(item.TermGuid);
			num++;
		}
		return termStore.GetTerms(array);
	}

	internal TermCollection GetTermFromInputValue(string inputValue, bool hasLookupId)
	{
		TermStore termStore = GetTermStore();
		if (termStore == null)
		{
			ULS.SendTraceTag(1698063475u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine::GetTermFromInputValue: Evaluation condition based on taxonomy column failed because a termstore could not be found in {0}", Site.Url);
			return null;
		}
		if (string.IsNullOrEmpty(inputValue))
		{
			ULS.SendTraceTag(1698063476u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine::GetTermFromInputValue: Evalutation of condition based on taxonomy column failed because field value was empty");
			return null;
		}
		TaxonomyFieldValue taxonomyFieldValue = (hasLookupId ? new TaxonomyFieldValue(inputValue) : new TaxonomyFieldValue(string.Empty));
		if (!hasLookupId)
		{
			taxonomyFieldValue.PopulateFromLabelGuidPair(inputValue);
		}
		return termStore.GetTerms(new Guid[1]
		{
			new Guid(taxonomyFieldValue.TermGuid)
		});
	}

	internal static string[] ParseInputValueIntoTermArray(string inputValue, bool hasLookupIds)
	{
		string[] separator = new string[1] { hasLookupIds ? ";#" : ":" };
		string[] array = inputValue.Split(separator, StringSplitOptions.None);
		int i = 0;
		int num = ((!hasLookupIds) ? 1 : 2);
		string[] array2 = new string[array.Length / num];
		if (hasLookupIds)
		{
			for (; i < array.Length; i += 2)
			{
				array2[i / 2] = array[i] + ";#" + array[i + 1];
			}
		}
		else
		{
			array2 = array;
		}
		return array2;
	}
}
