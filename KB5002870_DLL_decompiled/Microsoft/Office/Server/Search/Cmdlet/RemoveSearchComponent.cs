using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchComponent : SPRemoveCmdletBase<ISearchComponent>
{
	private ISearchTopology searchTopology;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SearchComponentPipeBind Identity
	{
		get
		{
			return (SearchComponentPipeBind)((SPCmdlet)this).Fields["Identity"];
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

	[Parameter(Mandatory = true)]
	public SearchTopologyPipeBind SearchTopology
	{
		get
		{
			return (SearchTopologyPipeBind)((SPCmdlet)this).Fields["SearchTopology"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchTopology"] = value;
		}
	}

	protected override string ConfirmationMessage => base.DataObject.Name;

	protected override void InternalValidate()
	{
		searchTopology = SearchTopology.Read(SearchApplication);
		base.DataObject = Identity.Read(SearchApplication, SearchTopology);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void DeleteDataObject()
	{
		searchTopology.RemoveComponent(SelectComponentToDeleteFromTopology(base.DataObject));
		searchTopology.Store();
	}

	private ISearchComponent SelectComponentToDeleteFromTopology(ISearchComponent componentToDelete)
	{
		IEnumerable<ISearchComponent> source = from component in searchTopology.GetComponents()
			where component.ComponentId == componentToDelete.ComponentId
			select component;
		return source.SingleOrDefault();
	}
}
