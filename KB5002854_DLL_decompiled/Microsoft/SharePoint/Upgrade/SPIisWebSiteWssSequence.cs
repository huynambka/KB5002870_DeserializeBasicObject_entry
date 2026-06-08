using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPIisWebSiteWssAction))]
[TargetUpgradableObject(typeof(SPIisWebSite))]
internal sealed class SPIisWebSiteWssSequence : SPIisWebSiteSequence
{
	public override Version BuildVersion
	{
		set
		{
			SPWebApplication.SetVersionOnIisWebSite(SPProvisioningAssistant.GetBinaryVersion(value).ToString(), value.ToString(), base.IisWebSite.GetRootVirtualDirectoryPhysicalPath(), force: true);
		}
	}
}
