using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;

namespace Microsoft.Office.Server.Search.Portability.Helpers;

internal sealed class SearchConfigurationExportHelper
{
	private readonly IEnumerable<ISearchConfigurationHandler> configurationHandlers;

	internal SearchConfigurationExportHelper(SearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
		: this(SearchConfigurationPortabilityHelper.CreateDefaultConfigurationHandlers(searchConfigurationPortabilityContext))
	{
	}

	internal SearchConfigurationExportHelper(IEnumerable<ISearchConfigurationHandler> configurationHandlers)
	{
		this.configurationHandlers = configurationHandlers;
	}

	internal Dictionary<SearchObjectOwner, IEnumerable<ISearchConfiguration>> ExportSearchSiteSubscriptionConfiguration(IEnumerable<SearchObjectOwner> configurationOwners)
	{
		List<SearchObjectOwner> list = configurationOwners.ToList();
		ULS.SendTraceTag(8754705u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Settings Export started [Owners: {0}]", string.Join(", ", list));
		Stopwatch stopwatch = Stopwatch.StartNew();
		Dictionary<SearchObjectOwner, IEnumerable<ISearchConfiguration>> result = list.ToDictionary((SearchObjectOwner searchObjectOwner) => searchObjectOwner, ExportSearchConfigurationForOwningScope);
		stopwatch.Stop();
		ULS.SendTraceTag(8754706u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Settings Export completed in {0} ms [Owners: {1}]", stopwatch.ElapsedMilliseconds, string.Join(", ", list));
		return result;
	}

	private IEnumerable<ISearchConfiguration> ExportSearchConfigurationForOwningScope(SearchObjectOwner searchObjectOwner)
	{
		List<ISearchConfiguration> list = new List<ISearchConfiguration>();
		foreach (ISearchConfigurationHandler configurationHandler in configurationHandlers)
		{
			ULS.SendTraceTag(8754707u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search Settings Export started [Owner: {0}, Configuration type: {1}]", searchObjectOwner, configurationHandler.GetType());
			ISearchConfiguration searchConfiguration = configurationHandler.Export(searchObjectOwner);
			if (searchConfiguration != null)
			{
				list.Add(searchConfiguration);
			}
		}
		return list;
	}

	internal static void WriteSearchConfigurationSettings(XmlWriter xmlWriter, Dictionary<SearchObjectOwner, IEnumerable<ISearchConfiguration>> searchConfiguration)
	{
		DataContractSerializer dataContractSerializer = SearchConfigurationPortabilityHelper.CreateXmlSerializer(SearchConfigurationPortabilityHelper.DefaultConfigurationTypes);
		dataContractSerializer.WriteObject(xmlWriter, searchConfiguration);
	}
}
