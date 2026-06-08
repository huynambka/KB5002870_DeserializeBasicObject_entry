using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchComponentPipeBind : SPCmdletPipeBind<ISearchComponent>
{
	private readonly Guid guid;

	private readonly string name;

	private ISearchComponent pipedObject;

	public SearchComponentPipeBind(string stringValue)
	{
		if (!Guid.TryParse(stringValue, out guid))
		{
			name = stringValue;
		}
	}

	public SearchComponentPipeBind(ISearchComponent inputObject)
		: base(inputObject)
	{
	}

	public override ISearchComponent Read()
	{
		return pipedObject;
	}

	public ISearchComponent Read(SearchServiceApplicationPipeBind searchApplicationPipeBind, SearchTopologyPipeBind searchTopologyPipeBind)
	{
		if (pipedObject != null)
		{
			return pipedObject;
		}
		ISearchTopology val = null;
		if (searchTopologyPipeBind != null)
		{
			val = searchTopologyPipeBind.Read(searchApplicationPipeBind);
		}
		if (val == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)3468));
		}
		IEnumerable<ISearchComponent> components = val.GetComponents();
		IEnumerable<ISearchComponent> source = components.Where((ISearchComponent component) => component.ComponentId == guid || component.Name == name);
		return source.First();
	}

	protected override void Discover(ISearchComponent searchComponent)
	{
		pipedObject = searchComponent;
	}
}
