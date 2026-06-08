using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchQueryAndSiteSettingsServicePipeBind : SPCmdletPipeBind<SearchQueryAndSiteSettingsService>
{
	private SearchQueryAndSiteSettingsService pipedObject;

	public SearchQueryAndSiteSettingsServicePipeBind(string inputString)
	{
	}

	public SearchQueryAndSiteSettingsServicePipeBind(SearchQueryAndSiteSettingsService inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SearchQueryAndSiteSettingsService searchQueryAndSiteSettingsService)
	{
		pipedObject = searchQueryAndSiteSettingsService;
	}

	public override SearchQueryAndSiteSettingsService Read()
	{
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			return pipedObject;
		}
		SPFarm val = DataUtility.ResolveFarm();
		return ((SPPersistedObjectCollection<SPService>)(object)val.Services).GetValue<SearchQueryAndSiteSettingsService>();
	}
}
