using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchTopology", SupportsShouldProcess = true)]
internal sealed class NewSearchTopology : SPNewCmdletBase<ISearchTopology>
{
	private bool isCloned;

	private ISearchTopology oldSearchTopology;

	private SearchServiceApplication searchServiceApplication;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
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

	[Parameter(ParameterSetName = "Clone", Mandatory = false)]
	public SwitchParameter Clone
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ((SPCmdlet)this).Fields["Clone"];
			if (obj == null)
			{
				return new SwitchParameter(false);
			}
			return (SwitchParameter)obj;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).Fields["Clone"] = value;
		}
	}

	[Parameter(ParameterSetName = "Clone", Mandatory = false)]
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
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		searchServiceApplication = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		SwitchParameter clone = Clone;
		isCloned = ((SwitchParameter)(ref clone)).IsPresent;
		if (isCloned)
		{
			if (SearchTopology == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)3467));
			}
			oldSearchTopology = SearchTopology.Read(SearchApplication);
		}
		if (SearchTopology != null)
		{
			SearchTopology.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override ISearchTopology CreateDataObject()
	{
		if (isCloned)
		{
			return searchServiceApplication.CreateTopology(oldSearchTopology);
		}
		return searchServiceApplication.CreateTopology();
	}
}
