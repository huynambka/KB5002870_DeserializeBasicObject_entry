using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchTopology")]
internal sealed class GetSearchTopology : SPGetCmdletBase<ISearchTopology>
{
	private SearchServiceApplication searchServiceApplication;

	[Parameter(Mandatory = false, Position = 0)]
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

	[Parameter(Mandatory = false)]
	public SwitchParameter Active
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ((SPCmdlet)this).Fields["Active"];
			if (obj == null)
			{
				return new SwitchParameter(false);
			}
			return (SwitchParameter)obj;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).Fields["Active"] = value;
		}
	}

	protected override void InternalValidate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		searchServiceApplication = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		SwitchParameter active = Active;
		if (((SwitchParameter)(ref active)).IsPresent)
		{
			base.DataObject = searchServiceApplication.ActiveTopology;
			if (base.DataObject == null)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		else if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
	}

	protected override IEnumerable<ISearchTopology> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			return (IEnumerable<ISearchTopology>)(object)new ISearchTopology[1] { base.DataObject };
		}
		if (!((SPCmdlet)this).Fields.Contains("Identity"))
		{
			return searchServiceApplication.Topologies;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)3470));
	}
}
