using System;
using System.Net;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

public class ODataConnectionSettings : IDisposable
{
	private const string ConnectThroughProxy = "ConnectThroughHybridProxy";

	private const string UseServiceAuthConst = "UseServiceAuth";

	private const string ExtensionProviderConst = "ExtensionProvider";

	private ConnectionSettings connectionSettings;

	private bool disposed;

	public string Name
	{
		get
		{
			return connectionSettings.Name;
		}
		set
		{
			connectionSettings.Name = value;
		}
	}

	public string Description
	{
		get
		{
			return connectionSettings.Description;
		}
		set
		{
			connectionSettings.Description = value;
		}
	}

	public ConnectionSettingsType ConnectionType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return connectionSettings.ConnectionSettingsType;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			connectionSettings.ConnectionSettingsType = value;
		}
	}

	public string ParentName
	{
		get
		{
			return connectionSettings.ParentName;
		}
		set
		{
			connectionSettings.ParentName = value;
		}
	}

	public Uri TargetUri
	{
		get
		{
			return string.IsNullOrEmpty(connectionSettings.Target) ? null : new Uri(connectionSettings.Target);
		}
		set
		{
			connectionSettings.Target = ((value != null) ? value.OriginalString : string.Empty);
		}
	}

	public ODataAuthenticationMode AuthenticationMode
	{
		get
		{
			return (ODataAuthenticationMode)Enum.Parse(typeof(ODataAuthenticationMode), connectionSettings.AuthenticationMode);
		}
		set
		{
			connectionSettings.AuthenticationMode = value.ToString();
		}
	}

	public string SsoApplicationId
	{
		get
		{
			return connectionSettings.SSOApplicationId;
		}
		set
		{
			connectionSettings.SSOApplicationId = value;
		}
	}

	public string SsoProviderImplementationId
	{
		get
		{
			return connectionSettings.SSOProviderImplId;
		}
		set
		{
			connectionSettings.SSOProviderImplId = value;
		}
	}

	public SecureStoreCredentialCollection ServiceCredentials
	{
		get
		{
			return connectionSettings.Credentials;
		}
		set
		{
			connectionSettings.SetTargetCredentials(value);
		}
	}

	public Uri ProxyUri
	{
		get
		{
			return string.IsNullOrEmpty(connectionSettings.ProxyTarget) ? null : new Uri(connectionSettings.ProxyTarget);
		}
		set
		{
			connectionSettings.ProxyTarget = ((value != null) ? value.OriginalString : string.Empty);
		}
	}

	public string ProxySsoApplicationId
	{
		get
		{
			return connectionSettings.ProxySSOApplicationId;
		}
		set
		{
			connectionSettings.ProxySSOApplicationId = value;
		}
	}

	public SecureStoreCredentialCollection ProxyCredentials
	{
		get
		{
			return connectionSettings.ProxyCredentials;
		}
		set
		{
			connectionSettings.SetProxyCredentials(value);
		}
	}

	public bool ConnectThroughHybridProxy
	{
		get
		{
			bool result = false;
			if (connectionSettings.CustomSettings.ContainsKey("ConnectThroughHybridProxy") && !bool.TryParse(connectionSettings.CustomSettings["ConnectThroughHybridProxy"], out result))
			{
				result = false;
			}
			return result;
		}
		set
		{
			connectionSettings.CustomSettings["ConnectThroughHybridProxy"] = value.ToString();
		}
	}

	public bool UseServiceAuth
	{
		get
		{
			bool result = false;
			if (connectionSettings.CustomSettings.ContainsKey("UseServiceAuth") && !bool.TryParse(connectionSettings.CustomSettings["UseServiceAuth"], out result))
			{
				result = false;
			}
			return result;
		}
		set
		{
			connectionSettings.CustomSettings["UseServiceAuth"] = value.ToString();
		}
	}

	public string ExtensionProvider
	{
		get
		{
			string result = null;
			if (connectionSettings.CustomSettings.ContainsKey("ExtensionProvider"))
			{
				result = connectionSettings.CustomSettings["ExtensionProvider"];
			}
			return result;
		}
		set
		{
			connectionSettings.CustomSettings["ExtensionProvider"] = value;
		}
	}

	public WebProxy WebProxy { get; set; }

	public ODataConnectionSettings()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		connectionSettings = new ConnectionSettings();
	}

	public ODataConnectionSettings(ConnectionSettings settings)
	{
		connectionSettings = settings;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && connectionSettings != null)
			{
				connectionSettings.Dispose();
			}
			connectionSettings = null;
			disposed = true;
		}
	}

	internal static ConnectionSettings ToConnectionSettings(ODataConnectionSettings input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		return input.connectionSettings;
	}

	internal static ODataConnectionSettings FromConnectionSettings(ConnectionSettings input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		return new ODataConnectionSettings(input);
	}
}
