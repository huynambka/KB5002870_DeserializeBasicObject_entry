using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Portability.Helpers;

internal sealed class SearchConfigurationImportHelper
{
	private readonly ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext;

	internal SearchConfigurationImportHelper(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
	{
		this.searchConfigurationPortabilityContext = searchConfigurationPortabilityContext;
	}

	public void ImportSearchSiteSubscriptingConfiguration(IEnumerable<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> searchConfigurationMap)
	{
		if (searchConfigurationPortabilityContext.IsRemote)
		{
			SPSiteSubscription siteSubscriptionObject = SearchConfigurationPortabilityHelper.GetSiteSubscriptionObject(searchConfigurationMap);
			HashSet<SearchObjectOwner> allSearchObjectOwners = SearchConfigurationPortabilityHelper.GetAllSearchObjectOwners(siteSubscriptionObject);
			searchConfigurationMap = ReplaceOwnersInSearchConfiguration(searchConfigurationMap, allSearchObjectOwners);
		}
		DoImportSearchSiteSubscriptionConfiguration(searchConfigurationMap);
	}

	private static IEnumerable<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> ReplaceOwnersInSearchConfiguration(IEnumerable<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> searchConfiguration, HashSet<SearchObjectOwner> allSeachObjectOwners)
	{
		Dictionary<SearchObjectOwner, IEnumerable<ISearchConfiguration>> dictionary = new Dictionary<SearchObjectOwner, IEnumerable<ISearchConfiguration>>();
		foreach (KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>> ownerConfigurationPair in searchConfiguration)
		{
			Func<SearchObjectOwner, bool> predicate = delegate(SearchObjectOwner owner)
			{
				KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>> keyValuePair2 = ownerConfigurationPair;
				return owner.Equals(keyValuePair2.Key);
			};
			SearchObjectOwner key = allSeachObjectOwners.First(predicate);
			KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>> keyValuePair = ownerConfigurationPair;
			dictionary.Add(key, keyValuePair.Value);
		}
		return dictionary;
	}

	internal static IList<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> OrderMostGeneralConfigsFirst(IEnumerable<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> configs)
	{
		return configs.OrderByDescending((KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>> cp) => cp.Key.Level).ToList();
	}

	private void DoImportSearchSiteSubscriptionConfiguration(IEnumerable<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> adjustedSearchConfiguration)
	{
		IList<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> list = OrderMostGeneralConfigsFirst(adjustedSearchConfiguration);
		ULS.SendTraceTag(8754708u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Settings Import started [Owners: {0}]", string.Join(", ", list.Select((KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>> c) => c.Key)));
		Stopwatch stopwatch = Stopwatch.StartNew();
		foreach (KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>> item in list)
		{
			foreach (ISearchConfiguration item2 in item.Value)
			{
				ULS.SendTraceTag(8754709u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Settings Import started [Owner: {0}, Configuration type: {1}]", item.Key, item2.GetType());
				item2.Import(searchConfigurationPortabilityContext, item.Key);
			}
		}
		stopwatch.Stop();
		ULS.SendTraceTag(8754710u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Settings Import completed in {0} ms [Owners: {1}]", stopwatch.ElapsedMilliseconds, string.Join(", ", list.Select((KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>> c) => c.Key)));
	}

	internal static IEnumerable<KeyValuePair<SearchObjectOwner, IEnumerable<ISearchConfiguration>>> ReadSearchConfigurationSettings(XmlReader xmlReader)
	{
		DataContractSerializer dataContractSerializer = SearchConfigurationPortabilityHelper.CreateXmlSerializer(SearchConfigurationPortabilityHelper.DefaultConfigurationTypes);
		return (Dictionary<SearchObjectOwner, IEnumerable<ISearchConfiguration>>)dataContractSerializer.ReadObject(xmlReader);
	}
}
