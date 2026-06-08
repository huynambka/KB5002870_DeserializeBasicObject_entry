using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("230C09FC-930A-4867-8C2F-8D971D345977")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchQueryAndSiteSettingsServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => StringResourceManager.GetString(LocStringId.SearchWebServiceManagerServiceInstance_TypeName);

	public SearchQueryAndSiteSettingsServiceInstance()
	{
	}

	internal SearchQueryAndSiteSettingsServiceInstance(string name, SPServer server, SearchQueryAndSiteSettingsService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole)
		{
			return 6 == (int)serverRole;
		}
		return true;
	}
}
