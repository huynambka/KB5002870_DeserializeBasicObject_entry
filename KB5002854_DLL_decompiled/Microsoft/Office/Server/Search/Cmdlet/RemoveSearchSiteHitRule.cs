using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchSiteHitRule : SPRemoveCmdletBase<SiteHitRule>
{
	protected override string ConfirmationMessage => base.DataObject.Site;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SiteHitRulePipeBind Identity
	{
		get
		{
			return (SiteHitRulePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServicePipeBind SearchService
	{
		get
		{
			return (SearchServicePipeBind)((SPCmdlet)this).Fields["SearchService"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchService"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchService);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		base.DataObject.Delete();
	}
}
