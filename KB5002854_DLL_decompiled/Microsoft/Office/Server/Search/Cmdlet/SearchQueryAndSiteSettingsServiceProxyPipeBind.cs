using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchQueryAndSiteSettingsServiceProxyPipeBind : SPCmdletPipeBind<SearchQueryAndSiteSettingsServiceProxy>
{
	private SearchQueryAndSiteSettingsServiceProxy pipedObject;

	public SearchQueryAndSiteSettingsServiceProxyPipeBind(string inputString)
	{
	}

	public SearchQueryAndSiteSettingsServiceProxyPipeBind(SearchQueryAndSiteSettingsServiceProxy inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SearchQueryAndSiteSettingsServiceProxy searchQueryAndSiteSettingsServiceProxy)
	{
		pipedObject = searchQueryAndSiteSettingsServiceProxy;
	}

	public override SearchQueryAndSiteSettingsServiceProxy Read()
	{
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			return pipedObject;
		}
		SPFarm val = DataUtility.ResolveFarm();
		return ((SPPersistedObjectCollection<SPServiceProxy>)(object)val.ServiceProxies).GetValue<SearchQueryAndSiteSettingsServiceProxy>();
	}
}
