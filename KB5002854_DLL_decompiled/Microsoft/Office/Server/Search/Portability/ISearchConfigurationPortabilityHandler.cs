using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Portability;

internal interface ISearchConfigurationPortabilityHandler
{
	void Export(SearchObjectOwner owningScope, SearchConfigurationSettings outPackage);

	void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package);

	void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package, Dictionary<string, string> tokens);

	void Delete(SearchObjectOwner owningScope, SearchConfigurationSettings package);
}
