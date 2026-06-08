using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Preservation;

internal class CheckSiteIsProvisionedKillSwitch
{
	internal static bool IsInWebProvisioning(SPWeb web)
	{
		if (web != null)
		{
			return !web.Provisioned;
		}
		return true;
	}
}
