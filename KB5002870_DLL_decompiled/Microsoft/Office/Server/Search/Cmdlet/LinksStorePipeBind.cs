using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class LinksStorePipeBind : SPCmdletPipeBind<LinksStore>
{
	private Guid id;

	private string name;

	private LinksStore pipedObject;

	public LinksStorePipeBind(string stringValue)
	{
		try
		{
			id = new Guid(stringValue);
		}
		catch (ArgumentNullException)
		{
		}
		catch (FormatException)
		{
		}
		if (id == Guid.Empty)
		{
			name = stringValue;
		}
	}

	public LinksStorePipeBind(LinksStore inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(LinksStore linksStore)
	{
		id = linksStore.Id;
		name = linksStore.Name;
		pipedObject = linksStore;
	}

	public override LinksStore Read()
	{
		return pipedObject;
	}

	public LinksStore Read(SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		if (id != Guid.Empty)
		{
			return ((UpdatableCollection<Guid, LinksStore>)(object)val.LinksStores)[id];
		}
		foreach (LinksStore item in (IEnumerable<LinksStore>)val.LinksStores)
		{
			if (item.Name == name)
			{
				return item;
			}
		}
		throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2098), new object[1] { name }));
	}
}
