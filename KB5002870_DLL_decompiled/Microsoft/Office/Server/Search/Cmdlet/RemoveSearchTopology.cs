using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchTopology : SPRemoveCmdletBase<ISearchTopology>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SearchTopologyPipeBind Identity
	{
		get
		{
			return (SearchTopologyPipeBind)((SPCmdlet)this).Fields["Identity"];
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

	protected override string ConfirmationMessage => base.DataObject.TopologyId.ToString();

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication);
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void DeleteDataObject()
	{
		base.DataObject.Delete();
	}
}
