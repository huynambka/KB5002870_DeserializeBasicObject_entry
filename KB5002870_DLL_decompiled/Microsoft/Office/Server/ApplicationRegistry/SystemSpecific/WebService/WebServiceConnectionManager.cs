using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class WebServiceConnectionManager : AbstractConnectionManager
{
	public const string WebServiceAuthenticationModePropertyName = "WebServiceAuthenticationMode";

	public const string WebServiceUrlOverridePropertyName = "WebServiceUrlOverride";

	public const string SsoProviderImplementationPropertyName = "SsoProviderImplementation";

	public const string SsoApplicationIdPropertyName = "WebServiceSsoApplicationId";

	public const string LobSystemNamePropertyName = "LobSystemName";

	public const string WebServiceProxyTimeoutPropertyName = "WebServiceProxyTimeout";

	private static EnvironmentPermission environmentPermission = new EnvironmentPermission(PermissionState.Unrestricted);

	private HttpAuthenticationMode webServiceAuthenticationMode = HttpAuthenticationMode.RevertToSelf;

	private WebProxy webProxy;

	private ISecureStoreProvider ssoProvider;

	private string ssoApplicationId;

	private Type dynamicWebServiceProxyType;

	private Uri overrideWebServiceUrl;

	private int? overrideWebServiceTimeout = null;

	protected virtual WebProxy WebProxy => webProxy;

	protected virtual HttpAuthenticationMode WebServiceAuthenticationMode => webServiceAuthenticationMode;

	protected virtual ISecureStoreProvider SsoProvider => ssoProvider;

	protected virtual string SsoApplicationId => ssoApplicationId;

	protected virtual Type DynamicWebServiceProxyType => dynamicWebServiceProxyType;

	protected virtual int? OverrideWebServiceTimeout => overrideWebServiceTimeout;

	public override void Initialize(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		base.Initialize(lobSystemInstanceProperties);
		webProxy = GetWebProxy(lobSystemInstanceProperties);
		webServiceAuthenticationMode = GetWebServiceAuthenticationMode(lobSystemInstanceProperties);
		if (webServiceAuthenticationMode.Equals(HttpAuthenticationMode.Credentials) || webServiceAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
		{
			ssoProvider = GetSsoProvider(lobSystemInstanceProperties);
			ssoApplicationId = GetSsoApplicationId(lobSystemInstanceProperties);
		}
		dynamicWebServiceProxyType = GetDynamicProxyType(lobSystemInstanceProperties);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988203u, ULSCat.msoulscat_SPS_BusinessData, "Initialized WebService connection manager:");
			PortalLog.LogStringTag(925988204u, ULSCat.msoulscat_SPS_BusinessData, "Web Service AuthN mode: " + WebServiceAuthenticationMode);
			PortalLog.LogStringTag(925988207u, ULSCat.msoulscat_SPS_BusinessData, "Web Service Dynamic Proxy Type: " + DynamicWebServiceProxyType);
			if (webServiceAuthenticationMode.Equals(HttpAuthenticationMode.Credentials) || webServiceAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
			{
				PortalLog.LogStringTag(925988205u, ULSCat.msoulscat_SPS_BusinessData, "Web Service SSO Provider: " + SsoProvider);
				PortalLog.LogStringTag(925988206u, ULSCat.msoulscat_SPS_BusinessData, "Web Service SSO App Id: " + SsoApplicationId);
			}
		}
		if (lobSystemInstanceProperties.ContainsKey("WebServiceUrlOverride"))
		{
			overrideWebServiceUrl = WebServiceSystemPropertyParser.GetUri(lobSystemInstanceProperties, "WebServiceUrlOverride");
		}
		overrideWebServiceTimeout = GetDynamicProxyTimeout(lobSystemInstanceProperties);
	}

	public override object GetConnection()
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected I4, but got Unknown
		HttpWebClientProtocol httpWebClientProtocol = null;
		try
		{
			httpWebClientProtocol = (HttpWebClientProtocol)Activator.CreateInstance(dynamicWebServiceProxyType);
		}
		catch (TargetInvocationException ex)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925988208u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating web service proxy Type: " + dynamicWebServiceProxyType.AssemblyQualifiedName);
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					PortalLog.LogStringTag(925988209u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
					PortalLog.LogStringTag(925988210u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
					ex2 = ex2.InnerException;
					num = checked(num + 1);
				}
			}
			throw ex.InnerException;
		}
		httpWebClientProtocol.Proxy = WebProxy;
		if (overrideWebServiceUrl != null)
		{
			httpWebClientProtocol.Url = overrideWebServiceUrl.ToString();
		}
		if (overrideWebServiceTimeout.HasValue)
		{
			httpWebClientProtocol.Timeout = overrideWebServiceTimeout.Value;
		}
		if (WebServiceAuthenticationMode.Equals(HttpAuthenticationMode.Credentials) || WebServiceAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
		{
			SecureStoreCredentialCollection restrictedCredentials = SsoProvider.GetRestrictedCredentials(ssoApplicationId);
			string text;
			string text2;
			try
			{
				SecureString secureString = null;
				SecureString secureString2 = null;
				if (restrictedCredentials != null)
				{
					foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
					{
						if (item == null)
						{
							continue;
						}
						SecureStoreCredentialType credentialType = item.CredentialType;
						switch ((int)credentialType)
						{
						case 0:
						case 5:
							if (secureString == null)
							{
								secureString = item.Credential;
							}
							break;
						case 1:
						case 6:
							if (secureString2 == null)
							{
								secureString2 = item.Credential;
							}
							break;
						}
						if (secureString2 != null && secureString != null)
						{
							break;
						}
					}
				}
				if (secureString == null || secureString2 == null)
				{
					throw new FormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8768)));
				}
				IntPtr ptr = (IntPtr)0;
				try
				{
					ptr = Marshal.SecureStringToBSTR(secureString);
					text = Marshal.PtrToStringBSTR(ptr);
				}
				finally
				{
					Marshal.FreeBSTR(ptr);
				}
				try
				{
					ptr = Marshal.SecureStringToBSTR(secureString2);
					text2 = Marshal.PtrToStringBSTR(ptr);
				}
				finally
				{
					Marshal.FreeBSTR(ptr);
				}
			}
			finally
			{
				((IDisposable)restrictedCredentials)?.Dispose();
			}
			if (text == null || text2 == null)
			{
				throw new FormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8768)));
			}
			if (WebServiceAuthenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
			{
				string[] array = text.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
				string userName = array[1].Trim();
				string domain = array[0].Trim();
				httpWebClientProtocol.Credentials = new NetworkCredential(userName, text2, domain);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988211u, ULSCat.msoulscat_SPS_BusinessData, "Setting Windows credentials obtained from SSO on WebService Proxy");
				}
			}
			else
			{
				httpWebClientProtocol.Credentials = new NetworkCredential(text, text2);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988212u, ULSCat.msoulscat_SPS_BusinessData, "Setting Non Windows credentials obtained from SSO on WebService Proxy");
				}
			}
		}
		else
		{
			environmentPermission.Assert();
			try
			{
				httpWebClientProtocol.Credentials = CredentialCache.DefaultNetworkCredentials;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925988213u, ULSCat.msoulscat_SPS_BusinessData, "Setting Default credentials on WebService Proxy");
			}
		}
		IncrementPool();
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988214u, ULSCat.msoulscat_SPS_BusinessData, "Opened a WebService connection: " + httpWebClientProtocol.Url);
		}
		return httpWebClientProtocol;
	}

	public override void CloseConnection(object connection)
	{
		if (connection == null || !(connection is HttpWebClientProtocol))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8823), "connection");
		}
		DecrementPool();
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988215u, ULSCat.msoulscat_SPS_BusinessData, "Closed a WebService connection: " + ((HttpWebClientProtocol)connection).Url);
		}
	}

	protected virtual WebProxy GetWebProxy(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		return WebServiceSystemPropertyParser.GetWebProxy(lobSystemInstanceProperties);
	}

	protected virtual HttpAuthenticationMode GetWebServiceAuthenticationMode(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		return WebServiceSystemPropertyParser.GetHttpAuthenticationMode(lobSystemInstanceProperties, "WebServiceAuthenticationMode");
	}

	protected virtual ISecureStoreProvider GetSsoProvider(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties.ContainsKey("SsoProviderImplementation") && !lobSystemInstanceProperties.ContainsKey("WebServiceSsoApplicationId"))
		{
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8767), new object[1] { "WebServiceSsoApplicationId" }));
		}
		return LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
	}

	protected virtual string GetSsoApplicationId(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		return LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "WebServiceSsoApplicationId");
	}

	protected virtual Type GetDynamicProxyType(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		if (!lobSystemInstanceProperties.ContainsKey("LobSystemName"))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8824), new object[1] { "LobSystemName" }), "lobSystemInstanceProperties");
		}
		Type type = null;
		string text = null;
		try
		{
			text = (string)lobSystemInstanceProperties["LobSystemName"];
		}
		catch (InvalidCastException inner)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8825), new object[1] { "LobSystemName" }), inner);
		}
		Assembly proxyAssembly = ProxyAssemblyCache.Value.GetProxyAssembly(text);
		Type[] types = proxyAssembly.GetTypes();
		foreach (Type type2 in types)
		{
			if (type2.IsSubclassOf(typeof(HttpWebClientProtocol)))
			{
				type = type2;
				break;
			}
		}
		if (type == null)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8825), new object[1] { "LobSystemName" }));
		}
		return type;
	}

	protected virtual int? GetDynamicProxyTimeout(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		int? result = null;
		if (lobSystemInstanceProperties.ContainsKey("WebServiceProxyTimeout"))
		{
			object value = lobSystemInstanceProperties["WebServiceProxyTimeout"];
			try
			{
				return Convert.ToInt32(value, CultureInfo.InvariantCulture);
			}
			catch (OverflowException inner)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8825), new object[1] { "WebServiceProxyTimeout" }), inner);
			}
			catch (FormatException inner2)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8825), new object[1] { "WebServiceProxyTimeout" }), inner2);
			}
		}
		return result;
	}
}
