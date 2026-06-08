using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.Text;
using System.Web.Configuration;
using System.Web.Hosting;
using Microsoft.Office.Server.Security;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Client;

public sealed class ClientRequestServiceBehaviorAttribute : Attribute, IServiceBehavior
{
	[Flags]
	private enum AuthFlags
	{
		None = 0,
		Anonymous = 1,
		Basic = 2,
		NTLM = 4,
		MD5 = 0x10,
		Passport = 0x40
	}

	private class AuthenticationInfo
	{
		public AuthenticationMode AuthMode;

		public string NTAuthenticationProviders;

		public AuthFlags AuthFlags;
	}

	private const string WebConfigPathAuthentication = "system.web/authentication";

	private const string WebServerConfigPathWindowsAuthentication = "system.webServer/security/authentication/windowsAuthentication";

	private const string WebServerConfigPathAnonymousAuthentication = "system.webServer/security/authentication/anonymousAuthentication";

	private const string WebServerConfigPathBasicAuthentication = "system.webServer/security/authentication/basicAuthentication";

	private const string WebServerConfigPathDigestAuthentication = "system.webServer/security/authentication/digestAuthentication";

	private const string WebServerConfigAttributeEnabled = "enabled";

	private const string WebServerConfigAttributeValue = "value";

	private const string WebServerConfigElementProviders = "providers";

	private static AuthenticationInfo s_authInfo;

	private static AuthenticationInfo AuthInfo
	{
		get
		{
			if (s_authInfo == null)
			{
				ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
				AuthenticationInfo authInfo = new AuthenticationInfo();
				string virtualPath = HostingEnvironment.ApplicationVirtualPath;
				string siteName = HostingEnvironment.SiteName;
				SecurityContext.RunAsProcess(delegate
				{
					AuthenticationMode authenticationMode = AuthenticationMode.Windows;
					try
					{
						AuthenticationSection authenticationSection = (AuthenticationSection)WebConfigurationManager.GetSection("system.web/authentication", virtualPath);
						authenticationMode = authenticationSection.Mode;
					}
					catch (InvalidOperationException ex)
					{
						clientServiceHost.SendTraceTag(3700243u, TraceLevel.Error, "Error when trying to get Authentication from web.config: {0}", ex);
					}
					clientServiceHost.SendTraceTag(3700244u, TraceLevel.Warning, "AuthenticationMode={0}", authenticationMode);
					authInfo.AuthMode = authenticationMode;
					ConfigurationSection section = WebConfigurationManager.GetSection(siteName, virtualPath, "system.webServer/security/authentication/windowsAuthentication");
					if (CheckConfigurationSectionBoolAttribute(clientServiceHost, section, "system.webServer/security/authentication/windowsAuthentication", "enabled"))
					{
						authInfo.AuthFlags |= AuthFlags.NTLM;
						StringBuilder stringBuilder = new StringBuilder();
						foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)((ConfigurationElement)section).GetCollection("providers"))
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append(",");
							}
							string value = item["value"] as string;
							if (!string.IsNullOrEmpty(value))
							{
								stringBuilder.Append(value);
							}
						}
						authInfo.NTAuthenticationProviders = stringBuilder.ToString();
					}
					section = WebConfigurationManager.GetSection(siteName, virtualPath, "system.webServer/security/authentication/anonymousAuthentication");
					if (CheckConfigurationSectionBoolAttribute(clientServiceHost, section, "system.webServer/security/authentication/anonymousAuthentication", "enabled"))
					{
						authInfo.AuthFlags |= AuthFlags.Anonymous;
					}
					section = WebConfigurationManager.GetSection(siteName, virtualPath, "system.webServer/security/authentication/basicAuthentication");
					if (CheckConfigurationSectionBoolAttribute(clientServiceHost, section, "system.webServer/security/authentication/basicAuthentication", "enabled"))
					{
						authInfo.AuthFlags |= AuthFlags.Basic;
					}
					section = WebConfigurationManager.GetSection(siteName, virtualPath, "system.webServer/security/authentication/digestAuthentication");
					if (CheckConfigurationSectionBoolAttribute(clientServiceHost, section, "system.webServer/security/authentication/digestAuthentication", "enabled"))
					{
						authInfo.AuthFlags |= AuthFlags.MD5;
					}
					clientServiceHost.SendTraceTag(3700245u, TraceLevel.Warning, "AuthFlags={0}, NTAuthenticationProviders={1}", authInfo.AuthFlags, authInfo.NTAuthenticationProviders);
				});
				s_authInfo = authInfo;
			}
			return s_authInfo;
		}
	}

	void IServiceBehavior.AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
	{
	}

	void IServiceBehavior.ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
	}

	void IServiceBehavior.Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
		UpdateMaxReceivedMessageSize(serviceDescription.Endpoints);
	}

	private void UpdateMaxReceivedMessageSize(IEnumerable<ServiceEndpoint> endpoints)
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		int maxReceivedMessageSizeOrDefault = clientServiceHost.ClientRequestServiceSettings.MaxReceivedMessageSizeOrDefault;
		foreach (ServiceEndpoint endpoint in endpoints)
		{
			if (!(endpoint.Binding is CustomBinding customBinding))
			{
				continue;
			}
			foreach (BindingElement element in customBinding.Elements)
			{
				if (element is HttpTransportBindingElement httpTransportBindingElement)
				{
					if (maxReceivedMessageSizeOrDefault > 0)
					{
						httpTransportBindingElement.MaxReceivedMessageSize = maxReceivedMessageSizeOrDefault;
					}
					httpTransportBindingElement.TransferMode = TransferMode.Streamed;
				}
			}
		}
	}

	internal static AuthenticationSchemes GetAllAuthenticationSchemes(out AuthenticationSchemes defaultOne)
	{
		AuthenticationInfo authInfo = AuthInfo;
		if (authInfo == null)
		{
			defaultOne = AuthenticationSchemes.Negotiate;
			return AuthenticationSchemes.Negotiate;
		}
		AuthenticationSchemes authenticationSchemes = AuthenticationSchemes.None;
		defaultOne = AuthenticationSchemes.None;
		if ((authInfo.AuthFlags & AuthFlags.Anonymous) != AuthFlags.None)
		{
			defaultOne = AuthenticationSchemes.Anonymous;
			authenticationSchemes |= AuthenticationSchemes.Anonymous;
		}
		if ((authInfo.AuthFlags & AuthFlags.Basic) != AuthFlags.None)
		{
			defaultOne = AuthenticationSchemes.Basic;
			authenticationSchemes |= AuthenticationSchemes.Basic;
		}
		if ((authInfo.AuthFlags & AuthFlags.MD5) != AuthFlags.None)
		{
			defaultOne = AuthenticationSchemes.Digest;
			authenticationSchemes |= AuthenticationSchemes.Digest;
		}
		if ((authInfo.AuthFlags & AuthFlags.NTLM) != AuthFlags.None)
		{
			bool flag = false;
			if (authInfo.NTAuthenticationProviders != null && authInfo.NTAuthenticationProviders.IndexOf("NTLM", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				defaultOne = AuthenticationSchemes.Ntlm;
				authenticationSchemes |= AuthenticationSchemes.Ntlm;
				flag = true;
			}
			if (authInfo.NTAuthenticationProviders != null && authInfo.NTAuthenticationProviders.IndexOf("Negotiate", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				defaultOne = AuthenticationSchemes.Negotiate;
				authenticationSchemes |= AuthenticationSchemes.Negotiate;
				flag = true;
			}
			if (!flag)
			{
				defaultOne = AuthenticationSchemes.Ntlm;
				authenticationSchemes |= AuthenticationSchemes.Ntlm;
			}
		}
		if (authenticationSchemes == AuthenticationSchemes.None)
		{
			authenticationSchemes = AuthenticationSchemes.Anonymous;
		}
		if (defaultOne == AuthenticationSchemes.None)
		{
			defaultOne = AuthenticationSchemes.Anonymous;
		}
		if (authInfo.AuthMode != AuthenticationMode.Windows && (authInfo.AuthFlags & AuthFlags.Anonymous) != AuthFlags.None)
		{
			defaultOne = AuthenticationSchemes.Anonymous;
		}
		return authenticationSchemes;
	}

	private static bool CheckConfigurationSectionBoolAttribute(ClientServiceHost clientServiceHost, ConfigurationSection section, string sectionName, string attrName)
	{
		if (section == null)
		{
			clientServiceHost.SendTraceTag(3700246u, TraceLevel.Warning, "Section {0} is null", sectionName);
			return false;
		}
		if (((ConfigurationElement)section)[attrName] == null)
		{
			clientServiceHost.SendTraceTag(3700247u, TraceLevel.Warning, "Section {0} Attribute {1} is null", sectionName, attrName);
			return false;
		}
		clientServiceHost.SendTraceTag(3700248u, TraceLevel.Warning, "Section {0} Attribute {1}: {2}", sectionName, attrName, ((ConfigurationElement)section)[attrName]);
		return (bool)((ConfigurationElement)section)[attrName];
	}
}
