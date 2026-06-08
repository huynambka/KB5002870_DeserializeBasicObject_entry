using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Upgrade", "SPEnterpriseSearchServiceApplication", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class UpgradeSearchServiceApplication : SPSetCmdletBase<SearchServiceApplication>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SearchServiceApplicationPipeBind Identity
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SearchServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		SPManager instance = SPManager.Instance;
		instance.RunUpgradeSession((IUpgradable)(object)base.DataObject, true);
	}
}
