using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchAnalyticsProcessingComponent", SupportsShouldProcess = true)]
internal sealed class NewAnalyticsProcessingComponent : SPNewCmdletBase<AnalyticsProcessingComponent>
{
	private ISearchTopology searchTopology;

	private SearchServiceInstance searchServiceInstance;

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

	[Parameter(Mandatory = true)]
	public SearchServiceInstancePipeBind SearchServiceInstance
	{
		get
		{
			return (SearchServiceInstancePipeBind)((SPCmdlet)this).Fields["SearchServiceInstance"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchServiceInstance"] = value;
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		searchTopology = SearchTopology.Read(SearchApplication);
		searchServiceInstance = ((SPCmdletPipeBind<SearchServiceInstance>)SearchServiceInstance).Read();
		if ((int)((SPPersistedObject)searchServiceInstance).Status != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1632));
		}
		SPServerRole role = ((SPServiceInstance)searchServiceInstance).Server.Role;
		if (!SearchAdminUtils.IsSupportedSearchServerRole(role))
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)4164));
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override AnalyticsProcessingComponent CreateDataObject()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		AnalyticsProcessingComponent val = new AnalyticsProcessingComponent(((SPPersistedObject)((SPServiceInstance)searchServiceInstance).Server).Name);
		searchTopology.AddComponent((ISearchComponent)(object)val);
		searchTopology.Store();
		return val;
	}
}
