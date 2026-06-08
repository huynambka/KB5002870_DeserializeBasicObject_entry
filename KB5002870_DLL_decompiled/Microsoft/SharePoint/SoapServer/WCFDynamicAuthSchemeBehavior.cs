using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public sealed class WCFDynamicAuthSchemeBehavior : Attribute, IServiceBehavior
{
	private class SPAuthenticationInfo
	{
		public AuthenticationMode AuthMode;

		public bool windowsEnabled;

		public bool ntlmEnabled;

		public bool basicEnabled;

		public HttpClientCredentialType defaultCredentialType;
	}

	private static SPAuthenticationInfo s_authInfo;

	private static SPAuthenticationInfo AuthInfo
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			if (s_authInfo == null)
			{
				SPAuthenticationInfo authInfo = new SPAuthenticationInfo();
				SecurityContext.RunAsProcess((CodeToRunElevated)delegate
				{
					//IL_0089: Unknown result type (might be due to invalid IL or missing references)
					//IL_0090: Expected O, but got Unknown
					//IL_0098: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
					AuthenticationMode authMode = AuthenticationMode.Windows;
					try
					{
						AuthenticationSection authenticationSection = (AuthenticationSection)WebConfigurationManager.GetSection("system.web/authentication", "/");
						authMode = authenticationSection.Mode;
					}
					catch (InvalidOperationException)
					{
					}
					SPIisWebSite.CurrentInstanceId.ToString(CultureInfo.InvariantCulture);
					authInfo.AuthMode = authMode;
					HttpContext current = HttpContext.Current;
					SPWebApplication val = null;
					Uri uri = new Uri(current.Request.Url.GetLeftPart(UriPartial.Authority));
					try
					{
						val = SPWebApplication.Lookup(uri, false, false);
					}
					catch (UriFormatException)
					{
					}
					if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
					{
						throw new ArgumentException();
					}
					SPSite val2 = new SPSite(SPFarm.Local, uri, false);
					try
					{
						SPIisSettings val3 = val.IisSettings[val2.Zone];
						authInfo.basicEnabled = val3.UseBasicAuthentication;
						if (authInfo.basicEnabled)
						{
							authInfo.defaultCredentialType = HttpClientCredentialType.Basic;
						}
						if (((Enum)val3.AuthorizationFlags).HasFlag((Enum)(object)(AuthorizationFlags)4))
						{
							authInfo.windowsEnabled = true;
							authInfo.ntlmEnabled = true;
							authInfo.defaultCredentialType = HttpClientCredentialType.Ntlm;
						}
						else if (!val3.DisableKerberos)
						{
							authInfo.windowsEnabled = true;
							authInfo.defaultCredentialType = HttpClientCredentialType.Windows;
						}
						else
						{
							authInfo.windowsEnabled = false;
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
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
		UpdateAuthenticationScheme(serviceDescription.Endpoints);
	}

	private static void UpdateAuthenticationScheme(IEnumerable<ServiceEndpoint> endpoints)
	{
		SPAuthenticationInfo authInfo = AuthInfo;
		foreach (ServiceEndpoint endpoint in endpoints)
		{
			if (!(endpoint.Binding is BasicHttpBinding basicHttpBinding))
			{
				continue;
			}
			if (authInfo.AuthMode == AuthenticationMode.Forms || authInfo.AuthMode == AuthenticationMode.None)
			{
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
				continue;
			}
			switch (basicHttpBinding.Security.Transport.ClientCredentialType)
			{
			case HttpClientCredentialType.Windows:
				if (!authInfo.windowsEnabled)
				{
					basicHttpBinding.Security.Transport.ClientCredentialType = authInfo.defaultCredentialType;
				}
				break;
			case HttpClientCredentialType.Ntlm:
				if (!authInfo.ntlmEnabled)
				{
					basicHttpBinding.Security.Transport.ClientCredentialType = authInfo.defaultCredentialType;
				}
				break;
			case HttpClientCredentialType.Basic:
				if (!authInfo.basicEnabled)
				{
					basicHttpBinding.Security.Transport.ClientCredentialType = authInfo.defaultCredentialType;
				}
				break;
			}
		}
	}
}
