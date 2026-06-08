using System;
using System.Configuration;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPWindowsTokenCacheServiceProxy : ISPWindowsTokenCacheServiceContract
{
	private delegate void CodeBlock(ISPWindowsTokenCacheServiceContract serviceContract);

	private ChannelFactory<ISPWindowsTokenCacheServiceContract> m_ChannelFactory;

	private object m_ChannelFactoryLock = new object();

	private static SPWindowsTokenCacheServiceProxy s_Instance;

	internal static Uri EndpointUrl => new Uri("https://localhost:32844/SecurityTokenServiceApplication/WindowsTokenCache.svc");

	internal static SPWindowsTokenCacheServiceProxy Local
	{
		get
		{
			if (s_Instance == null)
			{
				s_Instance = new SPWindowsTokenCacheServiceProxy();
			}
			return s_Instance;
		}
	}

	public void CacheHandle(IntPtr windowsHandle, int callerPid)
	{
		ExecuteOnChannel("CacheHandle", delegate(ISPWindowsTokenCacheServiceContract channel)
		{
			channel.CacheHandle(windowsHandle, callerPid);
		});
	}

	public bool IsUserHandleCached(string username)
	{
		bool result = false;
		ExecuteOnChannel("IsUserHandleCached", delegate(ISPWindowsTokenCacheServiceContract channel)
		{
			result = channel.IsUserHandleCached(username);
		});
		return result;
	}

	public IntPtr GetUserHandle(int callerPid)
	{
		IntPtr handle = IntPtr.Zero;
		ExecuteOnChannel("GetUserHandle", delegate(ISPWindowsTokenCacheServiceContract channel)
		{
			handle = channel.GetUserHandle(callerPid);
		});
		return handle;
	}

	private void ExecuteOnChannel(string tag, CodeBlock codeBlock)
	{
		using (new SPMonitoredScope(tag))
		{
			IChannel channel = (IChannel)GetChannel(EndpointUrl);
			try
			{
				codeBlock((ISPWindowsTokenCacheServiceContract)channel);
				channel.Close();
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
	}

	private ISPWindowsTokenCacheServiceContract GetChannel(Uri address)
	{
		if (m_ChannelFactory == null)
		{
			lock (m_ChannelFactoryLock)
			{
				m_ChannelFactory = CreateChannelFactory<ISPWindowsTokenCacheServiceContract>();
			}
		}
		return m_ChannelFactory.CreateChannelActingAsLoggedOnUser(new EndpointAddress(address));
	}

	private ConfigurationChannelFactory<T> CreateChannelFactory<T>()
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecurityToken");
		Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
		string endpointConfigurationName = "WindowsTokenCacheService";
		EndpointAddress remoteAddress = new EndpointAddress(EndpointUrl);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, remoteAddress);
		configurationChannelFactory.ConfigureCredentials(SPServiceAuthenticationMode.Claims);
		return configurationChannelFactory;
	}

	internal static void CacheHandleIfNeeded(WindowsIdentity windowsIdentity)
	{
		try
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer && windowsIdentity.IsAuthenticated)
			{
				ULS.SendTraceTag(7905537u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				SPWindowsTokenCacheServiceProxy local = Local;
				if (windowsIdentity != null && windowsIdentity.IsAuthenticated && !windowsIdentity.IsAnonymous && !windowsIdentity.Owner.IsWellKnown(WellKnownSidType.NetworkServiceSid) && !windowsIdentity.Owner.IsWellKnown(WellKnownSidType.LocalServiceSid))
				{
					local.CacheHandle(windowsIdentity.Token, SPKernel32.GetCurrentProcessId());
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1702312053u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Failed to cache WindowsIdentity: {0}.", ex);
		}
	}

	internal static bool IsUserHandleNeededAndCached(IClaimsIdentity claimsIdentity)
	{
		try
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer && ((IIdentity)claimsIdentity).IsAuthenticated)
			{
				ULS.SendTraceTag(7905538u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				SPClaim sPClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(((IIdentity)claimsIdentity).Name);
				if (SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer) == SPOriginalIssuerType.Windows)
				{
					SPWindowsTokenCacheServiceProxy local = Local;
					return local.IsUserHandleCached(((IIdentity)claimsIdentity).Name);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1702312054u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsClaimsAuthenticationHttpModule: Error verifying that the user's Windows token is cached: {0}.", ex);
		}
		return true;
	}

	internal static bool IsUserHandleNeededAndCached(NTAccount account)
	{
		try
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905539u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				SPClaim sPClaim = SPActiveDirectoryClaimProvider.CreateUserClaim(account.Value);
				string username = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, sPClaim.OriginalIssuer);
				SPWindowsTokenCacheServiceProxy local = Local;
				return local.IsUserHandleCached(username);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2205132u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsClaimsAuthenticationHttpModule: Error verifying that the user's Windows token is cached: {0}.", ex);
		}
		return true;
	}
}
