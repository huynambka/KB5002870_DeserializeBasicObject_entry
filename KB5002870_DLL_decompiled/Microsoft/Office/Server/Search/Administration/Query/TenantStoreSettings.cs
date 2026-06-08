using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.Administration.Query;

public class TenantStoreSettings : ITenantSettings
{
	public static bool AccessTenantStoreForTenant(Guid siteSubscriptionId)
	{
		if (siteSubscriptionId == SPSiteSubscriptionIdentifier.op_Implicit(SPSiteSubscriptionIdentifier.Default))
		{
			ULS.SendTraceTag(36967757u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Do not access TenantStore for SystemTenant with siteSubscriptionId {0}.", siteSubscriptionId);
			return false;
		}
		if (siteSubscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(36967758u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Do not access TenantStore for a tenant with empty siteSubscriptionId");
			return false;
		}
		return true;
	}

	public virtual string GetProperty(Guid siteSubscriptionId, string propertyName)
	{
		if (!AccessTenantStoreForTenant(siteSubscriptionId))
		{
			ULS.SendTraceTag(36967759u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Skip accessing TenantStore for tenant {0}.", siteSubscriptionId);
			return string.Empty;
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			ULS.SendTraceTag(36996870u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Skip accessing TenantStore for null/empty property {0}.", propertyName);
			return string.Empty;
		}
		try
		{
			SPTenantStore val = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, true);
			try
			{
				ULS.SendTraceTag(36313055u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TenantStore for tenant {0} exists in the farm. Retrieving {1} property.", siteSubscriptionId, propertyName);
				return val.GetProperty(propertyName);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36313056u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failure using TenantStore for tenant {0}: {1}.", siteSubscriptionId, ex.Message);
			throw;
		}
	}

	public virtual void SetProperty(Guid siteSubscriptionId, string propertyName, string propertyValue)
	{
		AddOrUpdateProperty(siteSubscriptionId, propertyName, propertyValue);
	}

	public virtual void AddOrUpdateProperty(Guid siteSubscriptionId, string propertyName, string propertyValue)
	{
		if (!AccessTenantStoreForTenant(siteSubscriptionId))
		{
			ULS.SendTraceTag(36967760u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Skip accessing TenantStore for tenant {0}.", siteSubscriptionId);
			return;
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			ULS.SendTraceTag(36996871u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Skip accessing TenantStore for null/empty property {0}.", propertyName);
			return;
		}
		if (string.IsNullOrEmpty(propertyValue))
		{
			ULS.SendTraceTag(36313058u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Skip updating TenantStore for tenant {0} with empty value.", siteSubscriptionId);
			return;
		}
		try
		{
			SPTenantStore val = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, false);
			try
			{
				ULS.SendTraceTag(36313059u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "TenantStore for tenant {0} exists in the farm. Retrieving {1} property.", siteSubscriptionId, propertyName);
				string property = val.GetProperty(propertyName);
				if (!propertyValue.Equals(property, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(36313088u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Updating {0} to {1} for Tenant {2} in its TenantStore. Old value: {3}.", propertyName, propertyValue, siteSubscriptionId, property);
					val.AddOrUpdateProperty(propertyName, propertyValue);
				}
				else
				{
					ULS.SendTraceTag(36313089u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Skip updating TenantStore for Tenant {0}. Value has not changed. Value: {1}", siteSubscriptionId, property);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(36313090u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to update TenantStore for tenant {0}. Content DB may be read-only. UnauthorizedAccessException: {1}.", siteSubscriptionId, ex.ToString());
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(36313091u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to update TenantStore for tenant {0}. Exception: {1}.", siteSubscriptionId, ex2.ToString());
			throw;
		}
	}

	public IDictionary<string, string> GetDictionary(Guid siteSubscriptionId, string propertyName)
	{
		string property = GetProperty(siteSubscriptionId, propertyName);
		if (!string.IsNullOrEmpty(property))
		{
			ULS.SendTraceTag(36967761u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Found a valid string in TenantStore for tenant {0}.", siteSubscriptionId);
			try
			{
				return JsonConvert.DeserializeObject<IDictionary<string, string>>(property);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36967762u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to deserialize json string to dictionary for tenant {0}. Exception: {1}. Json string: {2}", siteSubscriptionId, ex.Message, property);
			}
		}
		ULS.SendTraceTag(36967763u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Returning an empty dictionary for tenant {0}.", siteSubscriptionId);
		return new Dictionary<string, string>();
	}

	public void AddOrUpdateDictionary(Guid siteSubscriptionId, string propertyName, IDictionary<string, string> propertyValue)
	{
		try
		{
			AddOrUpdateProperty(siteSubscriptionId, propertyName, JsonConvert.SerializeObject((object)propertyValue));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36967767u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to update TenantStore for tenant {0}. Exception: {1}.", siteSubscriptionId, ex.ToString());
			throw;
		}
	}

	public virtual void AddOrUpdateKeyInDictionary(Guid siteSubscriptionId, string propertyName, string key, string value)
	{
		if (!AccessTenantStoreForTenant(siteSubscriptionId))
		{
			ULS.SendTraceTag(36967768u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Skip updating TenantStore for tenant {0}.", siteSubscriptionId);
			return;
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			ULS.SendTraceTag(36996872u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Skip accessing TenantStore for null/empty property {0}.", propertyName);
			return;
		}
		try
		{
			SPTenantStore val = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, false);
			try
			{
				string property = val.GetProperty(propertyName);
				IDictionary<string, string> dictionary = null;
				if (!string.IsNullOrEmpty(property))
				{
					try
					{
						dictionary = JsonConvert.DeserializeObject<IDictionary<string, string>>(property);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(36967769u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to deserialize json string to dictionary. Exception: {1}.", ex.ToString());
						dictionary = new Dictionary<string, string>();
					}
				}
				else
				{
					dictionary = new Dictionary<string, string>();
				}
				bool flag = false;
				string value2 = string.Empty;
				if (dictionary.TryGetValue(key, out value2))
				{
					ULS.SendTraceTag(36967770u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Current value for key {0} in the dictionary is {1}.", key, value2);
					if (!value.Equals(value2, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(36967771u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Replacing value for key {0} in the dictionary with {1}.", key, value);
						dictionary.Remove(key);
						dictionary.Add(key, value);
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(36967772u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Skip updating value for key {0} in the dictionary.", key);
					}
				}
				else
				{
					ULS.SendTraceTag(36967773u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Updating key {0} in the dictionary.", key);
					dictionary.Add(key, value);
					flag = true;
				}
				if (flag)
				{
					ULS.SendTraceTag(36967774u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Updating property {0} in the TenantStore for tenant {1}.", propertyName, siteSubscriptionId);
					val.AddOrUpdateProperty(propertyName, JsonConvert.SerializeObject((object)dictionary));
				}
				else
				{
					ULS.SendTraceTag(36967775u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Skip changing property {0} in the TenantStore for tenant {1}.", propertyName, siteSubscriptionId);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(36967776u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to update TenantStore for tenant {0}. Content DB may be read-only. UnauthorizedAccessException: {1}.", siteSubscriptionId, ex2.ToString());
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(36967777u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to update TenantStore for tenant {0}. Exception: {1}.", siteSubscriptionId, ex3.ToString());
			throw;
		}
	}
}
