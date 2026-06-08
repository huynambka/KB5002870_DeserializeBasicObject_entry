using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchCrawlRule : SPRemoveCmdletBase<CrawlRule>
{
	protected override string ConfirmationMessage => base.DataObject.Path;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public CrawlRulePipeBind Identity
	{
		get
		{
			return (CrawlRulePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
	}

	protected override void DeleteDataObject()
	{
		base.DataObject.Delete();
	}
}
