using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

internal interface ISearchConfigurationHandler
{
	ISearchConfiguration Export(SearchObjectOwner configurationOwner);

	Type GetConfigurationType();
}
