using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal static class ODataConnectionSettingsUtil
{
	private static IConnectionSettingsProvider connectionSettingsProvider;

	private static IConnectionSettingsProvider ConnectionSettingsProvider
	{
		get
		{
			if (connectionSettingsProvider == null)
			{
				connectionSettingsProvider = SecureStoreHelper.GetConnectionSettingsProvider();
			}
			return connectionSettingsProvider;
		}
	}

	public static void CreateODataConnection(ODataConnectionSettings serviceConn)
	{
		if (serviceConn == null)
		{
			throw new ArgumentNullException("serviceConn");
		}
		ConnectionSettingsProvider.CreateConnectionSettings(ODataConnectionSettings.ToConnectionSettings(serviceConn));
	}

	public static void UpdateODataConnection(ODataConnectionSettings connectionSettings)
	{
		if (connectionSettings == null)
		{
			throw new ArgumentNullException("connectionSettings");
		}
		ConnectionSettingsProvider.UpdateConnectionSettings(ODataConnectionSettings.ToConnectionSettings(connectionSettings));
	}

	public static void DeleteODataConnection(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		ConnectionSettingsProvider.DeleteConnectionSettings(name);
	}

	public static IEnumerable<ODataConnectionSettings> GetAllODataConnectionSettings()
	{
		IEnumerable<ConnectionSettings> allConnectionSettings = ConnectionSettingsProvider.GetAllConnectionSettings((ConnectionSettingsType)1);
		List<ODataConnectionSettings> list = new List<ODataConnectionSettings>();
		foreach (ConnectionSettings item in allConnectionSettings)
		{
			list.Add(ODataConnectionSettings.FromConnectionSettings(item));
		}
		return list;
	}

	public static ODataConnectionSettings GetODataConnectionSettings(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		ConnectionSettings connectionSettings = ConnectionSettingsProvider.GetConnectionSettings(name, false);
		return ODataConnectionSettings.FromConnectionSettings(connectionSettings);
	}

	public static ODataConnectionSettings GetODataConnectionSettingsWithCredential(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		ConnectionSettings connectionSettings = ConnectionSettingsProvider.GetConnectionSettings(name, true);
		return ODataConnectionSettings.FromConnectionSettings(connectionSettings);
	}

	public static ODataConnectionSettings GetMetadataConnectionSettings(string serviceName)
	{
		if (string.IsNullOrEmpty(serviceName))
		{
			throw new ArgumentNullException("serviceName");
		}
		ConnectionSettings childConnectionSettings = ConnectionSettingsProvider.GetChildConnectionSettings(serviceName);
		return ODataConnectionSettings.FromConnectionSettings(childConnectionSettings);
	}
}
