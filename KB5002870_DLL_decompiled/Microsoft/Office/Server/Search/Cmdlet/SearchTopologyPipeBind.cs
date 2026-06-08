using System;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchTopologyPipeBind : SPCmdletPipeBind<ISearchTopology>
{
	private Guid id;

	private bool isIgnored = true;

	private ISearchTopology pipedObject;

	public SearchTopologyPipeBind(string stringValue)
	{
		id = new Guid(stringValue);
	}

	public SearchTopologyPipeBind(ISearchTopology inputObject)
		: base(inputObject)
	{
	}

	public ISearchTopology Read(SearchServiceApplicationPipeBind searchApplicationPipeBind)
	{
		isIgnored = false;
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchApplicationPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchApplicationPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		ISearchTopology topology = val.GetTopology(id);
		if (topology == null)
		{
			throw new InvalidOperationException(string.Format(StringResourceManager.GetString((LocStringId)3469), id));
		}
		return topology;
	}

	public override ISearchTopology Read()
	{
		isIgnored = false;
		return pipedObject;
	}

	internal void CheckIgnored(SPCmdlet cmdlet)
	{
		if (isIgnored)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2126), new object[1] { "-SearchTopology" });
			((Cmdlet)cmdlet).WriteWarning(text);
		}
	}

	protected override void Discover(ISearchTopology topology)
	{
		id = topology.TopologyId;
		pipedObject = topology;
	}
}
