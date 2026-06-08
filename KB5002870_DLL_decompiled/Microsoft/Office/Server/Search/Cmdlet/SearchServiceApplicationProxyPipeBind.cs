using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchServiceApplicationProxyPipeBind : SPCmdletPipeBind<SearchServiceApplicationProxy>
{
	private Guid id;

	private string name;

	private SearchServiceApplicationProxy pipedObject;

	public SearchServiceApplicationProxyPipeBind(string stringValue)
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

	public SearchServiceApplicationProxyPipeBind(SearchServiceApplicationProxy inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SearchServiceApplicationProxy proxy)
	{
		id = ((SPPersistedObject)proxy).Id;
		name = ((SPPersistedObject)proxy).Name;
		pipedObject = proxy;
	}

	public override SearchServiceApplicationProxy Read()
	{
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			return pipedObject;
		}
		SPFarm val = DataUtility.ResolveFarm();
		SearchQueryAndSiteSettingsServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)val.ServiceProxies).GetValue<SearchQueryAndSiteSettingsServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2048));
		}
		SearchServiceApplicationProxy value2;
		if (id != Guid.Empty)
		{
			value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<SearchServiceApplicationProxy>(id);
			if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
			{
				throw new KeyNotFoundException(string.Format(StringResourceManager.GetString((LocStringId)2109), id.ToString()));
			}
		}
		else
		{
			value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<SearchServiceApplicationProxy>(name);
			if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
			{
				throw new KeyNotFoundException(string.Format(StringResourceManager.GetString((LocStringId)2109), name));
			}
		}
		return value2;
	}
}
