using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Portability;

public class SearchSettingsExporter : ISearchSettingsExporter
{
	private SearchConfigurationPortability portableSettings;

	private SearchObjectOwner owningScope;

	public SearchSettingsExporter(SPSite site)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		portableSettings = new SearchConfigurationPortability(site);
	}

	public string ExportSearchConfiguration(SPWeb web)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (web.IsRootWeb)
		{
			owningScope = new SearchObjectOwner((SearchObjectLevel)1, web);
		}
		else
		{
			owningScope = new SearchObjectOwner((SearchObjectLevel)0, web);
		}
		return portableSettings.ExportSearchConfiguration(owningScope);
	}
}
