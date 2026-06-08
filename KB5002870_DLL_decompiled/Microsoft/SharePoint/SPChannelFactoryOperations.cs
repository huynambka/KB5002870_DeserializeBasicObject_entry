using System;
using System.IdentityModel.Tokens;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Security;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public static class SPChannelFactoryOperations
{
	public static void ConfigureCredentials<TChannel>(this ChannelFactory<TChannel> factory, SPServiceAuthenticationMode authenticationMode)
	{
		if (factory == null)
		{
			ULS.SendTraceTag(24749144u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
			throw new ArgumentNullException("factory");
		}
		factory.Credentials.ServiceCertificate.Authentication.CustomCertificateValidator = SPCertificateValidator.Default;
		factory.Credentials.ServiceCertificate.Authentication.CertificateValidationMode = X509CertificateValidationMode.Custom;
		SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
		if (authenticationMode == SPServiceAuthenticationMode.Claims)
		{
			ChannelFactoryOperations.ConfigureChannelFactory<TChannel>(factory);
			factory.Credentials.IssuedToken.LocalIssuerAddress = SPSecurityTokenServiceApplication.EndpointAddress;
			factory.Credentials.IssuedToken.LocalIssuerBinding = SPSecurityTokenServiceApplication.Binding;
			SPServiceContextBehavior.Attach(factory);
			return;
		}
		ULS.SendTraceTag(24749145u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The authentication mode is unsupported so throwing. Mode: '{0}'.", authenticationMode);
		throw new ArgumentOutOfRangeException("authenticationMode");
	}

	public static TChannel CreateChannelActingAsLoggedOnUser<TChannel>(this ChannelFactory<TChannel> factory)
	{
		if (factory == null)
		{
			ULS.SendTraceTag(24749146u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
			throw new ArgumentNullException("factory");
		}
		return InternalCreateChannelActingAsLoggedOnUser(factory, null, null);
	}

	public static TChannel CreateChannelActingAsLoggedOnUser<TChannel>(this ChannelFactory<TChannel> factory, EndpointAddress address)
	{
		if (factory == null)
		{
			ULS.SendTraceTag(24749147u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
			throw new ArgumentNullException("factory");
		}
		if (null == address)
		{
			ULS.SendTraceTag(24749148u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
			throw new ArgumentNullException("address");
		}
		return InternalCreateChannelActingAsLoggedOnUser(factory, address, null);
	}

	public static TChannel CreateChannelActingAsLoggedOnUser<TChannel>(this ChannelFactory<TChannel> factory, EndpointAddress address, Uri via)
	{
		if (factory == null)
		{
			ULS.SendTraceTag(24749149u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
			throw new ArgumentNullException("factory");
		}
		if (null == address)
		{
			ULS.SendTraceTag(24749150u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
			throw new ArgumentNullException("address");
		}
		return InternalCreateChannelActingAsLoggedOnUser(factory, address, via);
	}

	public static TChannel CreateChannelAsProcess<TChannel>(this ChannelFactory<TChannel> factory)
	{
		if (factory == null)
		{
			ULS.SendTraceTag(24749151u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
			throw new ArgumentNullException("factory");
		}
		return factory.CreateChannelAsProcess(null, null);
	}

	public static TChannel CreateChannelAsProcess<TChannel>(this ChannelFactory<TChannel> factory, EndpointAddress address)
	{
		if (factory == null)
		{
			ULS.SendTraceTag(24749152u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
			throw new ArgumentNullException("factory");
		}
		if (null == address)
		{
			ULS.SendTraceTag(24749153u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
			throw new ArgumentNullException("address");
		}
		return factory.CreateChannelAsProcess(address, null);
	}

	public static TChannel CreateChannelAsProcess<TChannel>(this ChannelFactory<TChannel> factory, EndpointAddress address, Uri via)
	{
		if (factory == null)
		{
			ULS.SendTraceTag(24749154u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
			throw new ArgumentNullException("factory");
		}
		if (null == address)
		{
			ULS.SendTraceTag(24749155u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
			throw new ArgumentNullException("address");
		}
		using (new SPMonitoredScope("CreateChannelAsProcess:" + typeof(TChannel).FullName))
		{
			ULS.SendTraceTag(24749184u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Creating chanel as process.");
			if (address.Identity == null)
			{
				ULS.SendTraceTag(24749185u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.VerboseEx, "The address has no identity.");
				address = new EndpointAddress(address.Uri, EndpointIdentity.CreateDnsIdentity(address.Uri.DnsSafeHost), address.Headers);
			}
			if (null != address)
			{
				ULS.SendTraceTag(24749186u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Getting process token possibly from cache. Uri: '{0}'.", address.Uri);
			}
			else
			{
				ULS.SendTraceTag(24749187u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Getting process token possibly from cache.");
			}
			SecurityToken processSecurityTokenForServiceContext = SPSecurityContext.GetProcessSecurityTokenForServiceContext();
			using (new SPMonitoredScope("CreateChannelWithIssuedToken"))
			{
				if (null == address)
				{
					return ChannelFactoryOperations.CreateChannelWithIssuedToken<TChannel>(factory, processSecurityTokenForServiceContext);
				}
				return ChannelFactoryOperations.CreateChannelWithIssuedToken<TChannel>(factory, address, via, processSecurityTokenForServiceContext);
			}
		}
	}

	private static TChannel InternalCreateChannelActingAsLoggedOnUser<TChannel>(ChannelFactory<TChannel> factory, EndpointAddress address, Uri via)
	{
		if (factory == null)
		{
			ULS.SendTraceTag(24749188u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
			throw new ArgumentNullException("factory");
		}
		if (null == address)
		{
			ULS.SendTraceTag(24749189u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
			throw new ArgumentNullException("address");
		}
		ULS.SendTraceTag(24749190u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Creating chanel for act as request.");
		Uri contextUri = new Uri("urn:schemas-microsoft-com:sharepoint:service");
		if (address.Identity == null)
		{
			ULS.SendTraceTag(24749191u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.VerboseEx, "The address has no identity.");
			address = new EndpointAddress(address.Uri, EndpointIdentity.CreateDnsIdentity(address.Uri.DnsSafeHost), address.Headers);
		}
		using (new SPMonitoredScope("CreateChannelActingAsLoggedOnUser:" + typeof(TChannel).FullName))
		{
			if (null != address)
			{
				ULS.SendTraceTag(24749192u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Getting act as process token. Uri: '{0}'.", address.Uri);
			}
			else
			{
				ULS.SendTraceTag(24749193u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Getting act as process token.");
			}
			SecurityToken securityToken = SPSecurityContext.SecurityTokenForServiceContext(contextUri);
			using (new SPMonitoredScope("CreateChannelWithIssuedToken"))
			{
				if (null == address)
				{
					return ChannelFactoryOperations.CreateChannelWithIssuedToken<TChannel>(factory, securityToken);
				}
				return ChannelFactoryOperations.CreateChannelWithIssuedToken<TChannel>(factory, address, via, securityToken);
			}
		}
	}
}
