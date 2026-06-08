using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

internal interface IManagedPropertyInfoProvider
{
	IEnumerable<ManagedPropertyInfo> GetAllRefinableProperties(SiteCollectionReference siteCollectionReference);

	IEnumerable<RefinableManagedPropertyInfo> GetRefinableManagedPropertyInfos(SiteCollectionReference siteCollectionReference, double percentageThreshold = 0.8, TermReference? termReference = null);

	IEnumerable<RefinerData> GetValuesForRefinableProperties(SiteCollectionReference siteCollectionReference, IEnumerable<string> refiners, TermReference term, int maxItems, out long hitCount);

	IEnumerable<Refinement> GetValuesForRefinableProperty(SPSite siteCollection, string managedPropertyName, KeywordQuery query, int maxItems, out long hitCount);

	IEnumerable<Refinement> GetValuesForRefinableProperty(SiteCollectionReference siteCollectionReference, string managedPropertyName, TermReference term, int maxItems, out long hitCount);

	IEnumerable<object> GetSampleValuesForManagedProperty(string managedPropertyName, TermReference termReference, int numRowsToSampleFrom);

	AliasInfoCollection GetAllAliases(SiteCollectionReference siteCollectionReference);
}
