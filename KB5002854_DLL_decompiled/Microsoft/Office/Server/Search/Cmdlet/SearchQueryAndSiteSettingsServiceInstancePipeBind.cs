using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SearchQueryAndSiteSettingsServiceInstancePipeBind : SPCmdletPipeBind<SearchQueryAndSiteSettingsServiceInstance>
{
	private Guid id;

	private string name;

	private SearchQueryAndSiteSettingsServiceInstance pipedObject;

	public SearchQueryAndSiteSettingsServiceInstancePipeBind(string stringValue)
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

	public SearchQueryAndSiteSettingsServiceInstancePipeBind(SearchQueryAndSiteSettingsServiceInstance inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SearchQueryAndSiteSettingsServiceInstance instance)
	{
		id = ((SPPersistedObject)instance).Id;
		name = ((SPPersistedObject)((SPServiceInstance)instance).Server).Name;
		pipedObject = instance;
	}

	public override SearchQueryAndSiteSettingsServiceInstance Read()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			return pipedObject;
		}
		SPFarm val = DataUtility.ResolveFarm();
		SearchQueryAndSiteSettingsService value = ((SPPersistedObjectCollection<SPService>)(object)val.Services).GetValue<SearchQueryAndSiteSettingsService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2048));
		}
		if (id != Guid.Empty)
		{
			return (SearchQueryAndSiteSettingsServiceInstance)val.GetObject(id);
		}
		SPServer value2 = ((SPPersistedObjectCollection<SPServer>)(object)val.Servers).GetValue<SPServer>(name);
		SearchQueryAndSiteSettingsServiceInstance val2 = (((SPPersistedObject)(object)value2 != (SPPersistedObject)null) ? ((SPPersistedObjectCollection<SPServiceInstance>)(object)value2.ServiceInstances).GetValue<SearchQueryAndSiteSettingsServiceInstance>() : null);
		if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2121), new object[1] { name });
			throw new KeyNotFoundException(message);
		}
		return val2;
	}
}
