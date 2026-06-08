using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchTopology", SupportsShouldProcess = true)]
internal sealed class SetSearchTopology : SPSetCmdletBase<ISearchTopology>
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

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void UpdateDataObject()
	{
		ISearchTopology dataObject = base.DataObject;
		SearchTopology val = (SearchTopology)(object)((dataObject is SearchTopology) ? dataObject : null);
		val.Activate();
	}
}
