using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public class SPTenantPropertyManager : IDisposable
{
	private const string TenantPropertyPrefix = "TP";

	private bool isDisposed;

	private string policyCenterUrl = string.Empty;

	public SPTenantPropertyManager(string policyCenterUrl)
	{
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			throw new ArgumentNullException("policyCenterUrl");
		}
		this.policyCenterUrl = policyCenterUrl;
	}

	public Dictionary<string, string> GetAll()
	{
		return Get("TP");
	}

	public Dictionary<string, string> Get(TenantPropertyGroup propertyGroup)
	{
		return Get(GetKeyPrefix(propertyGroup));
	}

	public static string GetKey(TenantPropertyGroup propertyGroup, string id)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}_{2}", new object[3]
		{
			"TP",
			(int)propertyGroup,
			id
		});
	}

	public static string GetKeyPrefix(TenantPropertyGroup propertyGroup)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}_", new object[2]
		{
			"TP",
			(int)propertyGroup
		});
	}

	public void Save(TenantPropertyGroup tenantPropertyGroup, string id, string value)
	{
		Save(GetKey(tenantPropertyGroup, id), value);
	}

	public void Delete(TenantPropertyGroup tenantPropertyGroup, string id)
	{
		Delete(GetKey(tenantPropertyGroup, id));
	}

	internal void Save(string key, string value)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(policyCenterUrl);
			try
			{
				val.RootWeb.AllowUnsafeUpdates = true;
				if (((StringDictionary)(object)val.RootWeb.Properties).ContainsKey(key))
				{
					((StringDictionary)(object)val.RootWeb.Properties)[key] = value;
					val.RootWeb.Properties.Update();
				}
				else
				{
					((StringDictionary)(object)val.RootWeb.Properties).Add(key, value);
					val.RootWeb.Properties.Update();
				}
				val.RootWeb.Update();
				ULS.SendTraceTag(4806433u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Saved Dar Tenant Property Key: {0} Value: {1}", key, value);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	internal void Delete(string key)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(policyCenterUrl);
			try
			{
				if (((StringDictionary)(object)val.RootWeb.Properties).ContainsKey(key))
				{
					val.RootWeb.AllProperties.Remove(key);
					((StringDictionary)(object)val.RootWeb.Properties)[key] = null;
					val.RootWeb.Update();
					val.RootWeb.Properties.Update();
					ULS.SendTraceTag(4806434u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Deleted Dar Tenant Property Key: {0}", key);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private Dictionary<string, string> Get(string keyPrefix)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		Dictionary<string, string> properties = new Dictionary<string, string>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(policyCenterUrl);
			try
			{
				if (val.RootWeb.Properties != null)
				{
					foreach (string key in ((StringDictionary)(object)val.RootWeb.Properties).Keys)
					{
						if (key.StartsWith(keyPrefix, StringComparison.OrdinalIgnoreCase))
						{
							properties.Add(key, ((StringDictionary)(object)val.RootWeb.Properties)[key]);
						}
					}
					return;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return properties;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!isDisposed)
		{
		}
		isDisposed = true;
	}
}
