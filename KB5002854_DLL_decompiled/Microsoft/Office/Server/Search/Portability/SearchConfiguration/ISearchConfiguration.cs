using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

internal interface ISearchConfiguration
{
	void Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner);

	bool IsEquivalentConfiguration(ISearchConfiguration other);

	int GetConfigurationEqivalenceConsistentHash();
}
