using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchServiceApplicationPipeBind : SPCmdletPipeBind<SearchServiceApplication>
{
	private Guid id;

	private string name;

	private SearchServiceApplication pipedObject;

	private bool ignored = true;

	public SearchServiceApplicationPipeBind(string stringValue)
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

	public SearchServiceApplicationPipeBind(SearchServiceApplication inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SearchServiceApplication searchApp)
	{
		id = ((SPPersistedObject)searchApp).Id;
		name = ((SPPersistedObject)searchApp).Name;
		pipedObject = searchApp;
	}

	public override SearchServiceApplication Read()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		ignored = false;
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			return (SearchServiceApplication)((SPPersistedObject)pipedObject).Clone();
		}
		SPFarm val = DataUtility.ResolveFarm();
		SearchService service = SearchService.GetService(val);
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1348));
		}
		SearchServiceApplication value;
		if (id != Guid.Empty)
		{
			value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications).GetValue<SearchServiceApplication>(id);
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new KeyNotFoundException(string.Format(StringResourceManager.GetString((LocStringId)2108), id.ToString()));
			}
			object obj = ((SPPersistedObject)value).Clone();
			return (SearchServiceApplication)((obj is SearchServiceApplication) ? obj : null);
		}
		value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications).GetValue<SearchServiceApplication>(name);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new KeyNotFoundException(string.Format(StringResourceManager.GetString((LocStringId)2108), name));
		}
		object obj2 = ((SPPersistedObject)value).Clone();
		return (SearchServiceApplication)((obj2 is SearchServiceApplication) ? obj2 : null);
	}

	internal void CheckIgnored(SPCmdlet cmdlet)
	{
		if (ignored)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2126), new object[1] { "-SearchApplication" });
			((Cmdlet)cmdlet).WriteWarning(text);
		}
	}
}
