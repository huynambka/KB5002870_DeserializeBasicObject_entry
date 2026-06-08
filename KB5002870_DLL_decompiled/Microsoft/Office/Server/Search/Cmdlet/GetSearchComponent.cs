using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchComponent")]
internal sealed class GetSearchComponent : SPGetCmdletBase<ISearchComponent>
{
	private ISearchTopology searchTopology;

	[Parameter(Mandatory = false, Position = 0)]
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

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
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

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication, SearchTopology);
		}
		else
		{
			searchTopology = SearchTopology.Read(SearchApplication);
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override IEnumerable<ISearchComponent> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			return (IEnumerable<ISearchComponent>)(object)new ISearchComponent[1] { base.DataObject };
		}
		return searchTopology.GetComponents();
	}
}
