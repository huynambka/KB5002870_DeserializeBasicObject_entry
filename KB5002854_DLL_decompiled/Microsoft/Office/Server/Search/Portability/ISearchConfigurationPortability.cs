using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Portability;

public interface ISearchConfigurationPortability
{
	string ExportSearchConfiguration(SearchObjectOwner owningScope);

	void ImportSearchConfiguration(SearchObjectOwner owningScope, string searchConfiguration);
}
