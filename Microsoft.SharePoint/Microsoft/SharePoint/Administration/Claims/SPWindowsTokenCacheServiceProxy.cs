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

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B9E RID: 7070
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPWindowsTokenCacheServiceProxy : ISPWindowsTokenCacheServiceContract
	{
		// Token: 0x0601195B RID: 72027 RVA: 0x006D2654 File Offset: 0x006D0854
		public void CacheHandle(IntPtr windowsHandle, int callerPid)
		{
			this.ExecuteOnChannel("CacheHandle", delegate(ISPWindowsTokenCacheServiceContract channel)
			{
				channel.CacheHandle(windowsHandle, callerPid);
			});
		}

		// Token: 0x0601195C RID: 72028 RVA: 0x006D26A8 File Offset: 0x006D08A8
		public bool IsUserHandleCached(string username)
		{
			bool result = false;
			this.ExecuteOnChannel("IsUserHandleCached", delegate(ISPWindowsTokenCacheServiceContract channel)
			{
				result = channel.IsUserHandleCached(username);
			});
			return result;
		}

		// Token: 0x0601195D RID: 72029 RVA: 0x006D2704 File Offset: 0x006D0904
		public IntPtr GetUserHandle(int callerPid)
		{
			IntPtr handle = IntPtr.Zero;
			this.ExecuteOnChannel("GetUserHandle", delegate(ISPWindowsTokenCacheServiceContract channel)
			{
				handle = channel.GetUserHandle(callerPid);
			});
			return handle;
		}

		// Token: 0x0601195E RID: 72030 RVA: 0x006D2748 File Offset: 0x006D0948
		private void ExecuteOnChannel(string tag, SPWindowsTokenCacheServiceProxy.CodeBlock codeBlock)
		{
			using (new SPMonitoredScope(tag))
			{
				IChannel channel = (IChannel)this.GetChannel(SPWindowsTokenCacheServiceProxy.EndpointUrl);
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

		// Token: 0x0601195F RID: 72031 RVA: 0x006D27BC File Offset: 0x006D09BC
		private ISPWindowsTokenCacheServiceContract GetChannel(Uri address)
		{
			if (this.m_ChannelFactory == null)
			{
				lock (this.m_ChannelFactoryLock)
				{
					this.m_ChannelFactory = this.CreateChannelFactory<ISPWindowsTokenCacheServiceContract>();
				}
			}
			return this.m_ChannelFactory.CreateChannelActingAsLoggedOnUser<ISPWindowsTokenCacheServiceContract>(new EndpointAddress(address, new AddressHeader[0]));
		}

		// Token: 0x06011960 RID: 72032 RVA: 0x006D2824 File Offset: 0x006D0A24
		private ConfigurationChannelFactory<T> CreateChannelFactory<T>()
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecurityToken");
			Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
			string text = "WindowsTokenCacheService";
			EndpointAddress endpointAddress = new EndpointAddress(SPWindowsTokenCacheServiceProxy.EndpointUrl, new AddressHeader[0]);
			ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(text, configuration, endpointAddress);
			configurationChannelFactory.ConfigureCredentials<T>(SPServiceAuthenticationMode.Claims);
			return configurationChannelFactory;
		}

		// Token: 0x17005605 RID: 22021
		// (get) Token: 0x06011961 RID: 72033 RVA: 0x006D286E File Offset: 0x006D0A6E
		internal static Uri EndpointUrl
		{
			get
			{
				return new Uri("https://localhost:32844/SecurityTokenServiceApplication/WindowsTokenCache.svc");
			}
		}

		// Token: 0x17005606 RID: 22022
		// (get) Token: 0x06011962 RID: 72034 RVA: 0x006D287A File Offset: 0x006D0A7A
		internal static SPWindowsTokenCacheServiceProxy Local
		{
			get
			{
				if (SPWindowsTokenCacheServiceProxy.s_Instance == null)
				{
					SPWindowsTokenCacheServiceProxy.s_Instance = new SPWindowsTokenCacheServiceProxy();
				}
				return SPWindowsTokenCacheServiceProxy.s_Instance;
			}
		}

		// Token: 0x06011963 RID: 72035 RVA: 0x006D2894 File Offset: 0x006D0A94
		internal static void CacheHandleIfNeeded(WindowsIdentity windowsIdentity)
		{
			try
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer && windowsIdentity.IsAuthenticated)
				{
					ULS.SendTraceTag(7905537U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
					SPWindowsTokenCacheServiceProxy local = SPWindowsTokenCacheServiceProxy.Local;
					if (windowsIdentity != null && windowsIdentity.IsAuthenticated && !windowsIdentity.IsAnonymous && !windowsIdentity.Owner.IsWellKnown(WellKnownSidType.NetworkServiceSid) && !windowsIdentity.Owner.IsWellKnown(WellKnownSidType.LocalServiceSid))
					{
						local.CacheHandle(windowsIdentity.Token, SPKernel32.GetCurrentProcessId());
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1702312053U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Failed to cache WindowsIdentity: {0}.", new object[] { ex });
			}
		}

		// Token: 0x06011964 RID: 72036 RVA: 0x006D2948 File Offset: 0x006D0B48
		internal static bool IsUserHandleNeededAndCached(IClaimsIdentity claimsIdentity)
		{
			try
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer && claimsIdentity.IsAuthenticated)
				{
					ULS.SendTraceTag(7905538U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(claimsIdentity.Name);
					if (SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer) == SPOriginalIssuerType.Windows)
					{
						SPWindowsTokenCacheServiceProxy local = SPWindowsTokenCacheServiceProxy.Local;
						return local.IsUserHandleCached(claimsIdentity.Name);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1702312054U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsClaimsAuthenticationHttpModule: Error verifying that the user's Windows token is cached: {0}.", new object[] { ex });
			}
			return true;
		}

		// Token: 0x06011965 RID: 72037 RVA: 0x006D29EC File Offset: 0x006D0BEC
		internal static bool IsUserHandleNeededAndCached(NTAccount account)
		{
			try
			{
				if (SPServer.LocalServerRole == SPServerRole.SingleServer)
				{
					ULS.SendTraceTag(7905539U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
					SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(account.Value);
					string text = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, spclaim.OriginalIssuer);
					SPWindowsTokenCacheServiceProxy local = SPWindowsTokenCacheServiceProxy.Local;
					return local.IsUserHandleCached(text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2205132U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsClaimsAuthenticationHttpModule: Error verifying that the user's Windows token is cached: {0}.", new object[] { ex });
			}
			return true;
		}

		// Token: 0x0400B8E1 RID: 47329
		private ChannelFactory<ISPWindowsTokenCacheServiceContract> m_ChannelFactory;

		// Token: 0x0400B8E2 RID: 47330
		private object m_ChannelFactoryLock = new object();

		// Token: 0x0400B8E3 RID: 47331
		private static SPWindowsTokenCacheServiceProxy s_Instance;

		// Token: 0x02001B9F RID: 7071
		// (Invoke) Token: 0x06011967 RID: 72039
		private delegate void CodeBlock(ISPWindowsTokenCacheServiceContract serviceContract);
	}
}
