using System;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public sealed class ConnectionSettings : IDisposable
{
	private const int ApplicationNameLength = 256;

	private const int DescriptionLength = 1024;

	private const int NameLength = 256;

	private const int PropertiesLength = 4000;

	private Dictionary<string, string> customSettings;

	public string AuthenticationMode { get; set; }

	public SecureStoreCredentialCollection Credentials { get; private set; }

	public string Description { get; set; }

	public string Name { get; set; }

	public string ParentName { get; set; }

	public Dictionary<string, string> CustomSettings
	{
		get
		{
			if (customSettings == null)
			{
				customSettings = new Dictionary<string, string>();
			}
			return customSettings;
		}
	}

	public SecureStoreCredentialCollection ProxyCredentials { get; private set; }

	public string ProxySSOApplicationId { get; set; }

	public string ProxyTarget { get; set; }

	public string SSOApplicationId { get; set; }

	public string SSOProviderImplId { get; set; }

	public string Target { get; set; }

	public ConnectionSettingsType ConnectionSettingsType { get; set; }

	public ConnectionSettings()
	{
	}

	public ConnectionSettings(string name, string descr, ConnectionSettingsType connectionSettingsType, string target, string authenticationMode, string ssoApplicationId, string ssoProviderImplId, string proxyTarget, string proxySSOApplicationId, string parentName, Dictionary<string, string> customSettings)
	{
		Name = name;
		Description = descr;
		Target = target;
		ConnectionSettingsType = connectionSettingsType;
		AuthenticationMode = authenticationMode;
		SSOApplicationId = ssoApplicationId;
		SSOProviderImplId = ssoProviderImplId;
		ProxyTarget = proxyTarget;
		ProxySSOApplicationId = proxySSOApplicationId;
		ParentName = parentName;
		this.customSettings = customSettings;
	}

	public void Dispose()
	{
		if (ProxyCredentials != null)
		{
			ProxyCredentials.Dispose();
			ProxyCredentials = null;
		}
		if (Credentials != null)
		{
			Credentials.Dispose();
			Credentials = null;
		}
	}

	public void SetTargetCredentials(SecureStoreCredentialCollection credentials)
	{
		Credentials = credentials;
	}

	public void SetProxyCredentials(SecureStoreCredentialCollection credentials)
	{
		ProxyCredentials = credentials;
	}
}
