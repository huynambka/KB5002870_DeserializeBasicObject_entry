using System;
using System.IdentityModel.Tokens;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Security;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B29 RID: 2857
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public static class SPChannelFactoryOperations
	{
		// Token: 0x06007A56 RID: 31318 RVA: 0x00385E10 File Offset: 0x00384010
		public static void ConfigureCredentials<TChannel>(this ChannelFactory<TChannel> factory, SPServiceAuthenticationMode authenticationMode)
		{
			if (factory == null)
			{
				ULS.SendTraceTag(24749144U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
				throw new ArgumentNullException("factory");
			}
			factory.Credentials.ServiceCertificate.Authentication.CustomCertificateValidator = SPCertificateValidator.Default;
			factory.Credentials.ServiceCertificate.Authentication.CertificateValidationMode = X509CertificateValidationMode.Custom;
			SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
			if (authenticationMode == SPServiceAuthenticationMode.Claims)
			{
				factory.ConfigureChannelFactory<TChannel>();
				factory.Credentials.IssuedToken.LocalIssuerAddress = SPSecurityTokenServiceApplication.EndpointAddress;
				factory.Credentials.IssuedToken.LocalIssuerBinding = SPSecurityTokenServiceApplication.Binding;
				SPServiceContextBehavior.Attach(factory);
				return;
			}
			ULS.SendTraceTag(24749145U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The authentication mode is unsupported so throwing. Mode: '{0}'.", new object[] { authenticationMode });
			throw new ArgumentOutOfRangeException("authenticationMode");
		}

		// Token: 0x06007A57 RID: 31319 RVA: 0x00385EE3 File Offset: 0x003840E3
		public static TChannel CreateChannelActingAsLoggedOnUser<TChannel>(this ChannelFactory<TChannel> factory)
		{
			if (factory == null)
			{
				ULS.SendTraceTag(24749146U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
				throw new ArgumentNullException("factory");
			}
			return SPChannelFactoryOperations.InternalCreateChannelActingAsLoggedOnUser<TChannel>(factory, null, null);
		}

		// Token: 0x06007A58 RID: 31320 RVA: 0x00385F14 File Offset: 0x00384114
		public static TChannel CreateChannelActingAsLoggedOnUser<TChannel>(this ChannelFactory<TChannel> factory, EndpointAddress address)
		{
			if (factory == null)
			{
				ULS.SendTraceTag(24749147U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
				throw new ArgumentNullException("factory");
			}
			if (null == address)
			{
				ULS.SendTraceTag(24749148U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
				throw new ArgumentNullException("address");
			}
			return SPChannelFactoryOperations.InternalCreateChannelActingAsLoggedOnUser<TChannel>(factory, address, null);
		}

		// Token: 0x06007A59 RID: 31321 RVA: 0x00385F78 File Offset: 0x00384178
		public static TChannel CreateChannelActingAsLoggedOnUser<TChannel>(this ChannelFactory<TChannel> factory, EndpointAddress address, Uri via)
		{
			if (factory == null)
			{
				ULS.SendTraceTag(24749149U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
				throw new ArgumentNullException("factory");
			}
			if (null == address)
			{
				ULS.SendTraceTag(24749150U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
				throw new ArgumentNullException("address");
			}
			return SPChannelFactoryOperations.InternalCreateChannelActingAsLoggedOnUser<TChannel>(factory, address, via);
		}

		// Token: 0x06007A5A RID: 31322 RVA: 0x00385FDB File Offset: 0x003841DB
		public static TChannel CreateChannelAsProcess<TChannel>(this ChannelFactory<TChannel> factory)
		{
			if (factory == null)
			{
				ULS.SendTraceTag(24749151U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
				throw new ArgumentNullException("factory");
			}
			return factory.CreateChannelAsProcess<TChannel>(null, null);
		}

		// Token: 0x06007A5B RID: 31323 RVA: 0x0038600C File Offset: 0x0038420C
		public static TChannel CreateChannelAsProcess<TChannel>(this ChannelFactory<TChannel> factory, EndpointAddress address)
		{
			if (factory == null)
			{
				ULS.SendTraceTag(24749152U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
				throw new ArgumentNullException("factory");
			}
			if (null == address)
			{
				ULS.SendTraceTag(24749153U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
				throw new ArgumentNullException("address");
			}
			return factory.CreateChannelAsProcess<TChannel>(address, null);
		}

		// Token: 0x06007A5C RID: 31324 RVA: 0x00386070 File Offset: 0x00384270
		public static TChannel CreateChannelAsProcess<TChannel>(this ChannelFactory<TChannel> factory, EndpointAddress address, Uri via)
		{
			if (factory == null)
			{
				ULS.SendTraceTag(24749154U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
				throw new ArgumentNullException("factory");
			}
			if (null == address)
			{
				ULS.SendTraceTag(24749155U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
				throw new ArgumentNullException("address");
			}
			TChannel tchannel;
			using (new SPMonitoredScope("CreateChannelAsProcess:" + typeof(TChannel).FullName))
			{
				ULS.SendTraceTag(24749184U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Creating chanel as process.");
				if (address.Identity == null)
				{
					ULS.SendTraceTag(24749185U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.VerboseEx, "The address has no identity.");
					address = new EndpointAddress(address.Uri, EndpointIdentity.CreateDnsIdentity(address.Uri.DnsSafeHost), address.Headers);
				}
				if (null != address)
				{
					ULS.SendTraceTag(24749186U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Getting process token possibly from cache. Uri: '{0}'.", new object[] { address.Uri });
				}
				else
				{
					ULS.SendTraceTag(24749187U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Getting process token possibly from cache.");
				}
				SecurityToken processSecurityTokenForServiceContext = SPSecurityContext.GetProcessSecurityTokenForServiceContext();
				using (new SPMonitoredScope("CreateChannelWithIssuedToken"))
				{
					if (null == address)
					{
						tchannel = factory.CreateChannelWithIssuedToken<TChannel>(processSecurityTokenForServiceContext);
					}
					else
					{
						tchannel = factory.CreateChannelWithIssuedToken<TChannel>(address, via, processSecurityTokenForServiceContext);
					}
				}
			}
			return tchannel;
		}

		// Token: 0x06007A5D RID: 31325 RVA: 0x003861F4 File Offset: 0x003843F4
		private static TChannel InternalCreateChannelActingAsLoggedOnUser<TChannel>(ChannelFactory<TChannel> factory, EndpointAddress address, Uri via)
		{
			if (factory == null)
			{
				ULS.SendTraceTag(24749188U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The factory is null so throwing.");
				throw new ArgumentNullException("factory");
			}
			if (null == address)
			{
				ULS.SendTraceTag(24749189U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The address is null so throwing.");
				throw new ArgumentNullException("address");
			}
			ULS.SendTraceTag(24749190U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Creating chanel for act as request.");
			Uri uri = new Uri("urn:schemas-microsoft-com:sharepoint:service");
			if (address.Identity == null)
			{
				ULS.SendTraceTag(24749191U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.VerboseEx, "The address has no identity.");
				address = new EndpointAddress(address.Uri, EndpointIdentity.CreateDnsIdentity(address.Uri.DnsSafeHost), address.Headers);
			}
			TChannel tchannel;
			using (new SPMonitoredScope("CreateChannelActingAsLoggedOnUser:" + typeof(TChannel).FullName))
			{
				if (null != address)
				{
					ULS.SendTraceTag(24749192U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Getting act as process token. Uri: '{0}'.", new object[] { address.Uri });
				}
				else
				{
					ULS.SendTraceTag(24749193U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Verbose, "Getting act as process token.");
				}
				SecurityToken securityToken = SPSecurityContext.SecurityTokenForServiceContext(uri);
				using (new SPMonitoredScope("CreateChannelWithIssuedToken"))
				{
					if (null == address)
					{
						tchannel = factory.CreateChannelWithIssuedToken<TChannel>(securityToken);
					}
					else
					{
						tchannel = factory.CreateChannelWithIssuedToken<TChannel>(address, via, securityToken);
					}
				}
			}
			return tchannel;
		}
	}
}
