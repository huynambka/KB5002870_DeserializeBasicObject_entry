using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Upgrade", "SPEnterpriseSearchServiceApplicationSiteSettings", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class UpgradeSearchServiceApplicationSiteSettings : SPSetCmdletBase<SiteSettings>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPSitePipeBind Identity
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SPSitePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	protected override void InternalValidate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		SPSite val = ((SPCmdletPipeBind<SPSite>)(object)Identity).Read();
		base.DataObject = new SiteSettings(val);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		base.DataObject.Upgrade((SPLog)null);
	}
}
