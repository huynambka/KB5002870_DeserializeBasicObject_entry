using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchServiceInstancePipeBind : SPCmdletPipeBind<SearchServiceInstance>
{
	private Guid id;

	private string name;

	private SearchServiceInstance pipedObject;

	public SearchServiceInstancePipeBind(string stringValue)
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

	public SearchServiceInstancePipeBind(SearchServiceInstance inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SearchServiceInstance instance)
	{
		id = ((SPPersistedObject)instance).Id;
		name = ((SPPersistedObject)((SPServiceInstance)instance).Server).Name;
		pipedObject = instance;
	}

	public override SearchServiceInstance Read()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			object obj = ((SPPersistedObject)pipedObject).Clone();
			return (SearchServiceInstance)((obj is SearchServiceInstance) ? obj : null);
		}
		SPFarm val = DataUtility.ResolveFarm();
		SearchService service = SearchService.GetService(val);
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1348));
		}
		if (id != Guid.Empty)
		{
			return (SearchServiceInstance)val.GetObject(id);
		}
		SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)val.Servers).GetValue<SPServer>(name);
		SearchServiceInstance val2 = (((SPPersistedObject)(object)value != (SPPersistedObject)null) ? ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SearchServiceInstance>() : null);
		if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2122), new object[1] { name });
			throw new KeyNotFoundException(message);
		}
		return val2;
	}
}
