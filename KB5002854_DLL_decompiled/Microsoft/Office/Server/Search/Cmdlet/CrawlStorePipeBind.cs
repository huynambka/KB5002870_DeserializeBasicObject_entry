using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class CrawlStorePipeBind : SPCmdletPipeBind<CrawlStore>
{
	private Guid id;

	private string name;

	private CrawlStore pipedObject;

	public CrawlStorePipeBind(string stringValue)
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

	public CrawlStorePipeBind(CrawlStore inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(CrawlStore crawlStore)
	{
		id = crawlStore.Id;
		name = crawlStore.Name;
		pipedObject = crawlStore;
	}

	public override CrawlStore Read()
	{
		return pipedObject;
	}

	public CrawlStore Read(SearchServiceApplicationPipeBind searchAppPipeBind)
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
			return ((UpdatableCollection<Guid, CrawlStore>)(object)val.CrawlStores)[id];
		}
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)val.CrawlStores)
		{
			if (item.Name == name)
			{
				return item;
			}
		}
		throw new KeyNotFoundException(string.Format(StringResourceManager.GetString((LocStringId)2097), name));
	}
}
