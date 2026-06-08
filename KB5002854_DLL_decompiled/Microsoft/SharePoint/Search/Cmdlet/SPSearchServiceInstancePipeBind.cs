using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Search.Cmdlet;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPSearchServiceInstancePipeBind : SPCmdletPipeBind<SPSearchServiceInstance>
{
	private Guid id;

	private string name;

	private SPSearchServiceInstance pipedObject;

	public SPSearchServiceInstancePipeBind(string stringValue)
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

	public SPSearchServiceInstancePipeBind(SPSearchServiceInstance inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SPSearchServiceInstance instance)
	{
		id = ((SPPersistedObject)instance).Id;
		name = ((SPPersistedObject)((SPServiceInstance)instance).Server).Name;
		pipedObject = instance;
	}

	public override SPSearchServiceInstance Read()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			return pipedObject;
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2054));
		}
		SPSearchService service = SPSearchService.GetService(local);
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("SPSearchService not found.");
		}
		if (id != Guid.Empty)
		{
			return (SPSearchServiceInstance)local.GetObject(id);
		}
		SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)local.Servers).GetValue<SPServer>(name);
		SPSearchServiceInstance val = (((SPPersistedObject)(object)value != (SPPersistedObject)null) ? ((SPPersistedObjectCollection<SPServiceInstance>)(object)value.ServiceInstances).GetValue<SPSearchServiceInstance>() : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2123), new object[1] { name });
			throw new KeyNotFoundException(message);
		}
		return val;
	}
}
