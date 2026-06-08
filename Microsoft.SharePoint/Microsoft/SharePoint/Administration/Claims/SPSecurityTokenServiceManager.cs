using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B79 RID: 7033
	[Guid("91C05B05-AE02-42af-8F56-9F3A90C1442B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSecurityTokenServiceManager : SPPersistedObject, IBackupRestore
	{
		// Token: 0x060117D1 RID: 71633 RVA: 0x006CBCF4 File Offset: 0x006C9EF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPSecurityTokenServiceManager()
		{
			this.InitializeCookieValueHandlerData();
		}

		// Token: 0x060117D2 RID: 71634 RVA: 0x006CBF24 File Offset: 0x006CA124
		internal SPSecurityTokenServiceManager(SPPersistedObject parent)
			: base("SecurityTokenServiceManager", parent)
		{
			this.InitializeCookieValueHandlerData();
		}

		// Token: 0x17005580 RID: 21888
		// (get) Token: 0x060117D3 RID: 71635 RVA: 0x006CC15C File Offset: 0x006CA35C
		private string DefaultCookieValueHandlerAssemblyName
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.IdentityModel, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[] { "16.0.0.0", "71e9bce111e9429c" });
			}
		}

		// Token: 0x17005581 RID: 21889
		// (get) Token: 0x060117D4 RID: 71636 RVA: 0x006CC194 File Offset: 0x006CA394
		private string DefaultCookieValueHandlerTypeName
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.IdentityModel.SPSessionSecurityTokenCookieValue", new object[0]);
			}
		}

		// Token: 0x17005582 RID: 21890
		// (get) Token: 0x060117D5 RID: 71637 RVA: 0x006CC1B8 File Offset: 0x006CA3B8
		private Type DefaultCookieValueHandlerType
		{
			get
			{
				if (null == this.m_DefaultCookieHanderType)
				{
					this.m_DefaultCookieHanderType = this.GetType(this.DefaultCookieValueHandlerAssemblyName, this.DefaultCookieValueHandlerTypeName);
					if (null == this.m_DefaultCookieHanderType)
					{
						throw new InvalidOperationException();
					}
				}
				return this.m_DefaultCookieHanderType;
			}
		}

		// Token: 0x17005583 RID: 21891
		// (get) Token: 0x060117D6 RID: 71638 RVA: 0x006CC284 File Offset: 0x006CA484
		internal static string AnonymousUserName
		{
			get
			{
				if (SPSecurityTokenServiceManager.s_AnonymousUsername != null)
				{
					return SPSecurityTokenServiceManager.s_AnonymousUsername;
				}
				lock (SPSecurityTokenServiceManager.s_AnonymousUsernameLockOject)
				{
					if (SPSecurityTokenServiceManager.s_AnonymousUsername == null)
					{
						string anonymousUserName = null;
						string appPoolIdentity = null;
						int iisInstance = SPIisWebSite.CurrentInstanceId;
						if (iisInstance != -1)
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								using (WindowsIdentity current = WindowsIdentity.GetCurrent())
								{
									appPoolIdentity = current.Name;
								}
								using (SPIisWebSite spiisWebSite = new SPIisWebSite(iisInstance))
								{
									if (spiisWebSite.Exists)
									{
										anonymousUserName = spiisWebSite.AnonymousUserName;
									}
								}
							});
						}
						if (anonymousUserName == null || anonymousUserName.Equals("IUSR"))
						{
							SPSecurityTokenServiceManager.s_AnonymousUsername = "NT Authority\\IUSR";
						}
						else if (string.IsNullOrEmpty(anonymousUserName))
						{
							SPSecurityTokenServiceManager.s_AnonymousUsername = appPoolIdentity;
						}
					}
				}
				return SPSecurityTokenServiceManager.s_AnonymousUsername;
			}
		}

		// Token: 0x17005584 RID: 21892
		// (get) Token: 0x060117D7 RID: 71639 RVA: 0x006CC3D0 File Offset: 0x006CA5D0
		internal static SecurityIdentifier AnonymousSecurityIdentifier
		{
			get
			{
				if (SPSecurityTokenServiceManager.s_AnonymousSecurityIdentifier != null)
				{
					return SPSecurityTokenServiceManager.s_AnonymousSecurityIdentifier;
				}
				lock (SPSecurityTokenServiceManager.s_AnonymousUsernameLockOject)
				{
					if (SPSecurityTokenServiceManager.s_AnonymousSecurityIdentifier == null)
					{
						string anonymousUserName = null;
						SecurityIdentifier appPoolIdentity = null;
						int iisInstance = SPIisWebSite.CurrentInstanceId;
						if (iisInstance != -1)
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								using (WindowsIdentity current = WindowsIdentity.GetCurrent())
								{
									appPoolIdentity = current.User;
								}
								using (SPIisWebSite spiisWebSite = new SPIisWebSite(iisInstance))
								{
									if (spiisWebSite.Exists)
									{
										anonymousUserName = spiisWebSite.AnonymousUserName;
									}
								}
							});
						}
						if (SPSecurityTokenServiceManager.AnonymousUserName == null || SPSecurityTokenServiceManager.AnonymousUserName.Equals("IUSR"))
						{
							SPSecurityTokenServiceManager.s_AnonymousSecurityIdentifier = new SecurityIdentifier("S-1-5-17");
						}
						else if (string.IsNullOrEmpty(SPSecurityTokenServiceManager.AnonymousUserName))
						{
							SPSecurityTokenServiceManager.s_AnonymousSecurityIdentifier = appPoolIdentity;
						}
						else
						{
							try
							{
								NTAccount ntaccount = new NTAccount(anonymousUserName);
								SPSecurityTokenServiceManager.s_AnonymousSecurityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
							}
							catch (Exception ex)
							{
								SPSecurityTokenServiceManager.s_AnonymousSecurityIdentifier = new SecurityIdentifier("S-1-5-17");
								ULS.SendTraceTag(17085912U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Couldn't translate username '{0}' to a security identifier. Exception: {1}", new object[]
								{
									anonymousUserName,
									ex.ToString()
								});
							}
						}
					}
				}
				return SPSecurityTokenServiceManager.s_AnonymousSecurityIdentifier;
			}
		}

		// Token: 0x060117D8 RID: 71640 RVA: 0x006CC54C File Offset: 0x006CA74C
		private void InitializeCookieValueHandlerData()
		{
			this.m_CookieValueHandlerAssemblyName = this.DefaultCookieValueHandlerAssemblyName;
			this.m_CookieValueHandlerTypeName = this.DefaultCookieValueHandlerTypeName;
		}

		// Token: 0x060117D9 RID: 71641 RVA: 0x006CC568 File Offset: 0x006CA768
		private Type GetType(string assemblyName, string typeName)
		{
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			if (string.IsNullOrEmpty(assemblyName))
			{
				throw new ArgumentException(null, "assemblyName");
			}
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentException(null, "typeName");
			}
			Type type = null;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			AssemblyName assemblyName2 = new AssemblyName(assemblyName);
			if (string.Equals(executingAssembly.FullName, assemblyName2.FullName, StringComparison.Ordinal))
			{
				type = executingAssembly.GetType(typeName, true, true);
			}
			else
			{
				try
				{
					Assembly assembly = Assembly.Load(assemblyName);
					type = assembly.GetType(typeName, true, true);
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(914583U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error loading the assembly '{0}' with type '{1}': File not found.", new object[] { assemblyName, typeName });
					type = null;
				}
				catch (FileLoadException)
				{
					ULS.SendTraceTag(914584U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error loading assembly '{0}' with type '{1}': File load exception.", new object[] { assemblyName, typeName });
					type = null;
				}
				catch (Exception)
				{
					ULS.SendTraceTag(4849997U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Exception while loading assembly '{0}' with type '{1}'", new object[] { assemblyName, typeName });
					type = null;
				}
			}
			return type;
		}

		// Token: 0x060117DA RID: 71642 RVA: 0x006CC6B8 File Offset: 0x006CA8B8
		private void TestTokenTimeSpan(TimeSpan value)
		{
			if (value <= TimeSpan.Zero)
			{
				throw new ArgumentException(null, "value");
			}
		}

		// Token: 0x17005585 RID: 21893
		// (get) Token: 0x060117DB RID: 71643 RVA: 0x006CC6D3 File Offset: 0x006CA8D3
		public string SecurityTokenServicePublicUrlSuffix
		{
			get
			{
				return "/_vti_bin/spsecuritytokenserviceactive.svc";
			}
		}

		// Token: 0x17005586 RID: 21894
		// (get) Token: 0x060117DC RID: 71644 RVA: 0x006CC6DA File Offset: 0x006CA8DA
		public string SecurityTokenServiceMetadataPublicUrlSuffix
		{
			get
			{
				return "/_vti_bin/spsecuritytokenserviceactive.svc/mex";
			}
		}

		// Token: 0x17005587 RID: 21895
		// (get) Token: 0x060117DD RID: 71645 RVA: 0x006CC6E1 File Offset: 0x006CA8E1
		public SPLocalLoginProvider LocalLoginProvider
		{
			get
			{
				if (null == this.m_LocalLoginProvider)
				{
					this.m_LocalLoginProvider = new SPLocalLoginProvider();
				}
				return this.m_LocalLoginProvider;
			}
		}

		// Token: 0x17005588 RID: 21896
		// (get) Token: 0x060117DE RID: 71646 RVA: 0x006CC704 File Offset: 0x006CA904
		internal SPLocalLoginProvider LocalLoginProviderOrThrow
		{
			get
			{
				SPLocalLoginProvider localLoginProvider = this.LocalLoginProvider;
				if (null == localLoginProvider)
				{
					throw new InvalidOperationException();
				}
				return localLoginProvider;
			}
		}

		// Token: 0x17005589 RID: 21897
		// (get) Token: 0x060117DF RID: 71647 RVA: 0x006CC8B8 File Offset: 0x006CAAB8
		public IEnumerable<string> TrustedLoginProviderNames
		{
			get
			{
				foreach (SPTrustedLoginProvider provider in this.TrustedLoginProviders)
				{
					yield return provider.Name;
				}
				yield break;
			}
		}

		// Token: 0x1700558A RID: 21898
		// (get) Token: 0x060117E0 RID: 71648 RVA: 0x006CC8D5 File Offset: 0x006CAAD5
		public SPTrustedLoginProviderCollection TrustedLoginProviders
		{
			get
			{
				if (this.m_TrustedLoginProviders == null)
				{
					this.m_TrustedLoginProviders = new SPTrustedLoginProviderCollection(this);
				}
				return this.m_TrustedLoginProviders;
			}
		}

		// Token: 0x1700558B RID: 21899
		// (get) Token: 0x060117E1 RID: 71649 RVA: 0x006CC8F1 File Offset: 0x006CAAF1
		public SPTrustedAccessProviderCollection TrustedAccessProviders
		{
			get
			{
				if (this.m_TrustedAccessProviders == null)
				{
					this.m_TrustedAccessProviders = new SPTrustedAccessProviderCollection(this);
				}
				return this.m_TrustedAccessProviders;
			}
		}

		// Token: 0x1700558C RID: 21900
		// (get) Token: 0x060117E2 RID: 71650 RVA: 0x006CC90D File Offset: 0x006CAB0D
		public SPTrustedSecurityTokenServiceCollection TrustedSecurityTokenServices
		{
			get
			{
				if (this.m_TrustedSecurityTokenServices == null)
				{
					this.m_TrustedSecurityTokenServices = new SPTrustedSecurityTokenServiceCollection(this);
				}
				return this.m_TrustedSecurityTokenServices;
			}
		}

		// Token: 0x1700558D RID: 21901
		// (get) Token: 0x060117E3 RID: 71651 RVA: 0x006CC92C File Offset: 0x006CAB2C
		// (set) Token: 0x060117E4 RID: 71652 RVA: 0x006CC960 File Offset: 0x006CAB60
		public SPTrustedSecurityTokenService DefaultTrustedSecurityTokenIssuer
		{
			get
			{
				SPTrustedSecurityTokenService sptrustedSecurityTokenService = null;
				if (Guid.Empty != this.m_DefaultTrustedSecurityTokenIssuerId)
				{
					sptrustedSecurityTokenService = this.TrustedSecurityTokenServices[this.m_DefaultTrustedSecurityTokenIssuerId];
				}
				return sptrustedSecurityTokenService;
			}
			set
			{
				if (null != value)
				{
					this.m_DefaultTrustedSecurityTokenIssuerId = value.Id;
					return;
				}
				this.m_DefaultTrustedSecurityTokenIssuerId = Guid.Empty;
			}
		}

		// Token: 0x1700558E RID: 21902
		// (get) Token: 0x060117E5 RID: 71653 RVA: 0x006CC983 File Offset: 0x006CAB83
		public SPAuthenticationPipelineClaimMappingCollection AuthenticationPipelineClaimMappingRules
		{
			get
			{
				if (this.m_AuthenticationPipelineClaimMappingRules == null)
				{
					this.m_AuthenticationPipelineClaimMappingRules = new SPAuthenticationPipelineClaimMappingCollection(this);
				}
				return this.m_AuthenticationPipelineClaimMappingRules;
			}
		}

		// Token: 0x1700558F RID: 21903
		// (get) Token: 0x060117E6 RID: 71654 RVA: 0x006CC99F File Offset: 0x006CAB9F
		// (set) Token: 0x060117E7 RID: 71655 RVA: 0x006CC9A7 File Offset: 0x006CABA7
		public bool AllowMetadataOverHttp
		{
			get
			{
				return this.m_AllowMetadataOverHttp;
			}
			set
			{
				this.m_AllowMetadataOverHttp = value;
			}
		}

		// Token: 0x17005590 RID: 21904
		// (get) Token: 0x060117E8 RID: 71656 RVA: 0x006CC9B0 File Offset: 0x006CABB0
		// (set) Token: 0x060117E9 RID: 71657 RVA: 0x006CC9C5 File Offset: 0x006CABC5
		public bool UseSessionCookies
		{
			get
			{
				return this.m_UseSessionCookies;
			}
			set
			{
				this.m_UseSessionCookies = value;
			}
		}

		// Token: 0x17005591 RID: 21905
		// (get) Token: 0x060117EA RID: 71658 RVA: 0x006CC9CE File Offset: 0x006CABCE
		// (set) Token: 0x060117EB RID: 71659 RVA: 0x006CC9D6 File Offset: 0x006CABD6
		public TimeSpan WindowsTokenLifetime
		{
			get
			{
				return this.m_WindowsTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_WindowsTokenLifetime = value;
			}
		}

		// Token: 0x17005592 RID: 21906
		// (get) Token: 0x060117EC RID: 71660 RVA: 0x006CC9E6 File Offset: 0x006CABE6
		// (set) Token: 0x060117ED RID: 71661 RVA: 0x006CC9EE File Offset: 0x006CABEE
		public TimeSpan FormsTokenLifetime
		{
			get
			{
				return this.m_FormsTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_FormsTokenLifetime = value;
			}
		}

		// Token: 0x17005593 RID: 21907
		// (get) Token: 0x060117EE RID: 71662 RVA: 0x006CC9FE File Offset: 0x006CABFE
		// (set) Token: 0x060117EF RID: 71663 RVA: 0x006CCA06 File Offset: 0x006CAC06
		internal TimeSpan TrustedTokenLifetime
		{
			get
			{
				return this.m_TrustedTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_TrustedTokenLifetime = value;
			}
		}

		// Token: 0x17005594 RID: 21908
		// (get) Token: 0x060117F0 RID: 71664 RVA: 0x006CCA16 File Offset: 0x006CAC16
		// (set) Token: 0x060117F1 RID: 71665 RVA: 0x006CCA1E File Offset: 0x006CAC1E
		public TimeSpan CookieLifetime
		{
			get
			{
				return this.m_CookieLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_CookieLifetime = value;
			}
		}

		// Token: 0x17005595 RID: 21909
		// (get) Token: 0x060117F2 RID: 71666 RVA: 0x006CCA2E File Offset: 0x006CAC2E
		// (set) Token: 0x060117F3 RID: 71667 RVA: 0x006CCA36 File Offset: 0x006CAC36
		public TimeSpan SessionCookieLifetime
		{
			get
			{
				return this.m_SessionCookieLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_SessionCookieLifetime = value;
			}
		}

		// Token: 0x17005596 RID: 21910
		// (get) Token: 0x060117F4 RID: 71668 RVA: 0x006CCA46 File Offset: 0x006CAC46
		// (set) Token: 0x060117F5 RID: 71669 RVA: 0x006CCA4E File Offset: 0x006CAC4E
		public TimeSpan SessionCookieLifetimeRefreshWindow
		{
			get
			{
				return this.m_SessionCookieLifetimeRefreshWindow;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				if (value >= this.SessionCookieLifetime)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_SessionCookieLifetimeRefreshWindow = value;
			}
		}

		// Token: 0x17005597 RID: 21911
		// (get) Token: 0x060117F6 RID: 71670 RVA: 0x006CCA77 File Offset: 0x006CAC77
		// (set) Token: 0x060117F7 RID: 71671 RVA: 0x006CCA80 File Offset: 0x006CAC80
		public TimeSpan CookieLifetimeRefreshWindow
		{
			get
			{
				return this.m_CookieLifetimeRefreshWindow;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				if (value < this.WindowsTokenLifetime)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value < this.FormsTokenLifetime)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value >= this.CookieLifetime)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_CookieLifetimeRefreshWindow = value;
			}
		}

		// Token: 0x17005598 RID: 21912
		// (get) Token: 0x060117F8 RID: 71672 RVA: 0x006CCAE6 File Offset: 0x006CACE6
		// (set) Token: 0x060117F9 RID: 71673 RVA: 0x006CCAEE File Offset: 0x006CACEE
		public TimeSpan ServiceTokenLifetime
		{
			get
			{
				return this.m_ServiceTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_ServiceTokenLifetime = value;
			}
		}

		// Token: 0x17005599 RID: 21913
		// (get) Token: 0x060117FA RID: 71674 RVA: 0x006CCAFE File Offset: 0x006CACFE
		// (set) Token: 0x060117FB RID: 71675 RVA: 0x006CCB06 File Offset: 0x006CAD06
		public int MaxLogonTokenCacheItems
		{
			get
			{
				return this.m_MaxLogonTokenCacheItems;
			}
			set
			{
				this.m_MaxLogonTokenCacheItems = value;
			}
		}

		// Token: 0x1700559A RID: 21914
		// (get) Token: 0x060117FC RID: 71676 RVA: 0x006CCB0F File Offset: 0x006CAD0F
		// (set) Token: 0x060117FD RID: 71677 RVA: 0x006CCB17 File Offset: 0x006CAD17
		public int MaxLogonTokenOptimisticCacheItems
		{
			get
			{
				return this.m_LogonTokenCacheWeakReferenceCapacity;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_LogonTokenCacheWeakReferenceCapacity = value;
			}
		}

		// Token: 0x1700559B RID: 21915
		// (get) Token: 0x060117FE RID: 71678 RVA: 0x006CCB2F File Offset: 0x006CAD2F
		// (set) Token: 0x060117FF RID: 71679 RVA: 0x006CCB37 File Offset: 0x006CAD37
		public TimeSpan LogonTokenCacheExpirationWindow
		{
			get
			{
				return this.m_LogonTokenCacheExpirationWindow;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_LogonTokenCacheExpirationWindow = value;
			}
		}

		// Token: 0x1700559C RID: 21916
		// (get) Token: 0x06011800 RID: 71680 RVA: 0x006CCB47 File Offset: 0x006CAD47
		// (set) Token: 0x06011801 RID: 71681 RVA: 0x006CCB4F File Offset: 0x006CAD4F
		public int MaxServiceTokenCacheItems
		{
			get
			{
				return this.m_ServiceTokenCacheStrongReferenceCapacity;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_ServiceTokenCacheStrongReferenceCapacity = value;
			}
		}

		// Token: 0x1700559D RID: 21917
		// (get) Token: 0x06011802 RID: 71682 RVA: 0x006CCB67 File Offset: 0x006CAD67
		// (set) Token: 0x06011803 RID: 71683 RVA: 0x006CCB6F File Offset: 0x006CAD6F
		public int MaxServiceTokenOptimisticCacheItems
		{
			get
			{
				return this.m_ServiceTokenCacheWeakReferenceCapacity;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_ServiceTokenCacheWeakReferenceCapacity = value;
			}
		}

		// Token: 0x1700559E RID: 21918
		// (get) Token: 0x06011804 RID: 71684 RVA: 0x006CCB87 File Offset: 0x006CAD87
		// (set) Token: 0x06011805 RID: 71685 RVA: 0x006CCB8F File Offset: 0x006CAD8F
		public TimeSpan ServiceTokenCacheExpirationWindow
		{
			get
			{
				return this.m_ServiceTokenCacheExpirationWindow;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_ServiceTokenCacheExpirationWindow = value;
			}
		}

		// Token: 0x1700559F RID: 21919
		// (get) Token: 0x06011806 RID: 71686 RVA: 0x006CCB9F File Offset: 0x006CAD9F
		// (set) Token: 0x06011807 RID: 71687 RVA: 0x006CCBA7 File Offset: 0x006CADA7
		public TimeSpan ApplicationTokenLifetime
		{
			get
			{
				return this.m_ApplicationTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_ApplicationTokenLifetime = value;
			}
		}

		// Token: 0x170055A0 RID: 21920
		// (get) Token: 0x06011808 RID: 71688 RVA: 0x006CCBB7 File Offset: 0x006CADB7
		// (set) Token: 0x06011809 RID: 71689 RVA: 0x006CCBBF File Offset: 0x006CADBF
		public TimeSpan AuthenticatorTokenLifetime
		{
			get
			{
				return this.m_AuthenticatorTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_AuthenticatorTokenLifetime = value;
			}
		}

		// Token: 0x170055A1 RID: 21921
		// (get) Token: 0x0601180A RID: 71690 RVA: 0x006CCBCF File Offset: 0x006CADCF
		// (set) Token: 0x0601180B RID: 71691 RVA: 0x006CCBD7 File Offset: 0x006CADD7
		public int MinApplicationTokenCacheItems
		{
			get
			{
				return this.m_MinApplicationTokenCacheItems;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MinApplicationTokenCacheItems = value;
			}
		}

		// Token: 0x170055A2 RID: 21922
		// (get) Token: 0x0601180C RID: 71692 RVA: 0x006CCBEF File Offset: 0x006CADEF
		// (set) Token: 0x0601180D RID: 71693 RVA: 0x006CCBF7 File Offset: 0x006CADF7
		public int MaxApplicationTokenCacheItems
		{
			get
			{
				return this.m_MaxApplicationTokenCacheItems;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MaxApplicationTokenCacheItems = value;
			}
		}

		// Token: 0x170055A3 RID: 21923
		// (get) Token: 0x0601180E RID: 71694 RVA: 0x006CCC0F File Offset: 0x006CAE0F
		// (set) Token: 0x0601180F RID: 71695 RVA: 0x006CCC17 File Offset: 0x006CAE17
		public TimeSpan ApplicationTokenCacheExpirationWindow
		{
			get
			{
				return this.m_ApplicationTokenCacheExpirationWindow;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_ApplicationTokenCacheExpirationWindow = value;
			}
		}

		// Token: 0x170055A4 RID: 21924
		// (get) Token: 0x06011810 RID: 71696 RVA: 0x006CCC27 File Offset: 0x006CAE27
		// (set) Token: 0x06011811 RID: 71697 RVA: 0x006CCC2F File Offset: 0x006CAE2F
		public TimeSpan ImplicitFlowTokenLifetime
		{
			get
			{
				return this.m_ImplicitFlowTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_ImplicitFlowTokenLifetime = value;
			}
		}

		// Token: 0x170055A5 RID: 21925
		// (get) Token: 0x06011812 RID: 71698 RVA: 0x006CCC3F File Offset: 0x006CAE3F
		// (set) Token: 0x06011813 RID: 71699 RVA: 0x006CCC47 File Offset: 0x006CAE47
		public TimeSpan LoopbackTokenLifetime
		{
			get
			{
				return this.m_LoopbackTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_LoopbackTokenLifetime = value;
			}
		}

		// Token: 0x170055A6 RID: 21926
		// (get) Token: 0x06011814 RID: 71700 RVA: 0x006CCC57 File Offset: 0x006CAE57
		// (set) Token: 0x06011815 RID: 71701 RVA: 0x006CCC5F File Offset: 0x006CAE5F
		public TimeSpan ProofTokenLifetime
		{
			get
			{
				return this.m_ProofTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_ProofTokenLifetime = value;
			}
		}

		// Token: 0x170055A7 RID: 21927
		// (get) Token: 0x06011816 RID: 71702 RVA: 0x006CCC6F File Offset: 0x006CAE6F
		// (set) Token: 0x06011817 RID: 71703 RVA: 0x006CCC77 File Offset: 0x006CAE77
		public TimeSpan IdentityTokenLifetime
		{
			get
			{
				return this.m_IdentityTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_IdentityTokenLifetime = value;
			}
		}

		// Token: 0x170055A8 RID: 21928
		// (get) Token: 0x06011818 RID: 71704 RVA: 0x006CCC88 File Offset: 0x006CAE88
		// (set) Token: 0x06011819 RID: 71705 RVA: 0x006CCC9D File Offset: 0x006CAE9D
		public bool SuppressModernAuthForOfficeClients
		{
			get
			{
				return this.m_SuppressModernAuthForOfficeClients;
			}
			set
			{
				this.m_SuppressModernAuthForOfficeClients = value;
			}
		}

		// Token: 0x170055A9 RID: 21929
		// (get) Token: 0x0601181A RID: 71706 RVA: 0x006CCCA6 File Offset: 0x006CAEA6
		// (set) Token: 0x0601181B RID: 71707 RVA: 0x006CCCAE File Offset: 0x006CAEAE
		internal TimeSpan AuthenticationRealmCacheLifetime
		{
			get
			{
				return this.m_AuthenticationRealmCacheLifeTime;
			}
			set
			{
				if (value < TimeSpan.Zero)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_AuthenticationRealmCacheLifeTime = value;
			}
		}

		// Token: 0x170055AA RID: 21930
		// (get) Token: 0x0601181C RID: 71708 RVA: 0x006CCCCF File Offset: 0x006CAECF
		// (set) Token: 0x0601181D RID: 71709 RVA: 0x006CCCD7 File Offset: 0x006CAED7
		internal int MinAuthenticationRealmCacheItems
		{
			get
			{
				return this.m_MinAuthenticationRealmCacheItems;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MinAuthenticationRealmCacheItems = value;
			}
		}

		// Token: 0x170055AB RID: 21931
		// (get) Token: 0x0601181E RID: 71710 RVA: 0x006CCCEF File Offset: 0x006CAEEF
		// (set) Token: 0x0601181F RID: 71711 RVA: 0x006CCCF7 File Offset: 0x006CAEF7
		internal int MaxAuthenticationRealmCacheItems
		{
			get
			{
				return this.m_MaxAuthenticationRealmCacheItems;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MaxAuthenticationRealmCacheItems = value;
			}
		}

		// Token: 0x170055AC RID: 21932
		// (get) Token: 0x06011820 RID: 71712 RVA: 0x006CCD0F File Offset: 0x006CAF0F
		internal SPMonitoredScopeThreshold MonitoredScopeThresholds
		{
			get
			{
				if (null == this.m_MonitoredScopeThresholds)
				{
					this.m_MonitoredScopeThresholds = new SPMonitoredScopeThreshold(this);
				}
				return this.m_MonitoredScopeThresholds;
			}
		}

		// Token: 0x170055AD RID: 21933
		// (get) Token: 0x06011821 RID: 71713 RVA: 0x006CCD31 File Offset: 0x006CAF31
		// (set) Token: 0x06011822 RID: 71714 RVA: 0x006CCD39 File Offset: 0x006CAF39
		internal TimeSpan ImpersonationTokenLifetime
		{
			get
			{
				return this.m_ImpersonationTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_ImpersonationTokenLifetime = value;
			}
		}

		// Token: 0x170055AE RID: 21934
		// (get) Token: 0x06011823 RID: 71715 RVA: 0x006CCD49 File Offset: 0x006CAF49
		// (set) Token: 0x06011824 RID: 71716 RVA: 0x006CCD51 File Offset: 0x006CAF51
		internal TimeSpan PreAuthWopiTokenLifetime
		{
			get
			{
				return this.m_PreAuthWopiTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_PreAuthWopiTokenLifetime = value;
			}
		}

		// Token: 0x170055AF RID: 21935
		// (get) Token: 0x06011825 RID: 71717 RVA: 0x006CCD61 File Offset: 0x006CAF61
		// (set) Token: 0x06011826 RID: 71718 RVA: 0x006CCD69 File Offset: 0x006CAF69
		internal TimeSpan AppPlusUserWopiTokenLifetime
		{
			get
			{
				return this.m_AppPlusUserWopiTokenLifetime;
			}
			set
			{
				this.TestTokenTimeSpan(value);
				this.m_AppPlusUserWopiTokenLifetime = value;
			}
		}

		// Token: 0x170055B0 RID: 21936
		// (get) Token: 0x06011827 RID: 71719 RVA: 0x006CCD79 File Offset: 0x006CAF79
		// (set) Token: 0x06011828 RID: 71720 RVA: 0x006CCD81 File Offset: 0x006CAF81
		public bool AllowOAuthOverHttp
		{
			get
			{
				return this.m_AllowOAuthOverHttp;
			}
			set
			{
				this.m_AllowOAuthOverHttp = value;
			}
		}

		// Token: 0x170055B1 RID: 21937
		// (get) Token: 0x06011829 RID: 71721 RVA: 0x006CCD8A File Offset: 0x006CAF8A
		// (set) Token: 0x0601182A RID: 71722 RVA: 0x006CCD92 File Offset: 0x006CAF92
		public bool BypassIdentityProviderForAppWebs
		{
			get
			{
				return this.m_BypassIdentityProviderForAppWebs;
			}
			set
			{
				this.m_BypassIdentityProviderForAppWebs = value;
			}
		}

		// Token: 0x170055B2 RID: 21938
		// (get) Token: 0x0601182B RID: 71723 RVA: 0x006CCD9C File Offset: 0x006CAF9C
		// (set) Token: 0x0601182C RID: 71724 RVA: 0x006CCE00 File Offset: 0x006CB000
		[Obsolete("Do not use this API.")]
		public Type CookieValueHandlerType
		{
			get
			{
				if (null == this.m_CookieHanderType)
				{
					this.m_CookieHanderType = this.GetType(this.m_CookieValueHandlerAssemblyName, this.m_CookieValueHandlerTypeName);
					if (null == this.m_CookieHanderType)
					{
						ULS.SendTraceTag(4849998U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!CookieValueHandlerType: InvalidOperationException while getting CookieHanderType");
						throw new InvalidOperationException();
					}
				}
				return this.m_CookieHanderType;
			}
			set
			{
				if (null == value)
				{
					throw new ArgumentNullException("value");
				}
				if (!value.IsSubclassOf(this.DefaultCookieValueHandlerType))
				{
					throw new ArgumentException(null, "value");
				}
				if (null == value.GetConstructor(new Type[0]))
				{
					throw new MissingMethodException();
				}
				this.m_CookieHanderType = value;
				this.m_CookieValueHandlerAssemblyName = this.m_CookieHanderType.Assembly.FullName;
				this.m_CookieValueHandlerTypeName = this.m_CookieHanderType.FullName;
			}
		}

		// Token: 0x170055B3 RID: 21939
		// (get) Token: 0x0601182D RID: 71725 RVA: 0x006CCE84 File Offset: 0x006CB084
		// (set) Token: 0x0601182E RID: 71726 RVA: 0x006CCF02 File Offset: 0x006CB102
		public string NameIdentifier
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_NameIdentifier))
				{
					if (SPSecurityTokenServiceManager.LocalOrThrow.PidEnabled)
					{
						this.m_NameIdentifier = "00000003-0000-0ff1-ce00-000000000000@" + SPFarm.LocalOrThrow.Id.ToString();
					}
					else
					{
						this.m_NameIdentifier = "microsoft.sharepoint@" + SPFarm.LocalOrThrow.Id.ToString();
					}
				}
				return this.m_NameIdentifier;
			}
			set
			{
				this.m_NameIdentifier = SPUtility.ConvertToLowercasePrintableASCII(CultureInfo.CurrentUICulture, value);
			}
		}

		// Token: 0x170055B4 RID: 21940
		// (get) Token: 0x0601182F RID: 71727 RVA: 0x006CCF15 File Offset: 0x006CB115
		private static bool IsOnlineDeployment
		{
			get
			{
				return 0 == string.CompareOrdinal(SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier, "00000003-0000-0ff1-ce00-000000000000@90140122-8516-11e1-8eff-49304924019b");
			}
		}

		// Token: 0x170055B5 RID: 21941
		// (get) Token: 0x06011830 RID: 71728 RVA: 0x006CCF2E File Offset: 0x006CB12E
		// (set) Token: 0x06011831 RID: 71729 RVA: 0x006CCF36 File Offset: 0x006CB136
		public bool PidEnabled
		{
			get
			{
				return this.m_PidEnabled;
			}
			set
			{
				this.m_PidEnabled = value;
			}
		}

		// Token: 0x170055B6 RID: 21942
		// (get) Token: 0x06011832 RID: 71730 RVA: 0x006CCF3F File Offset: 0x006CB13F
		// (set) Token: 0x06011833 RID: 71731 RVA: 0x006CCF47 File Offset: 0x006CB147
		public bool HybridStsSelectionEnabled
		{
			get
			{
				return this.m_HybridStsSelectionEnabled;
			}
			set
			{
				this.m_HybridStsSelectionEnabled = value;
			}
		}

		// Token: 0x170055B7 RID: 21943
		// (get) Token: 0x06011834 RID: 71732 RVA: 0x006CCF50 File Offset: 0x006CB150
		// (set) Token: 0x06011835 RID: 71733 RVA: 0x006CCF58 File Offset: 0x006CB158
		internal bool DisableCacheOptimizationForIncomingOAuthRequest
		{
			get
			{
				return this.m_DisableCacheOptimizationForIncomingOAuthRequest;
			}
			set
			{
				this.m_DisableCacheOptimizationForIncomingOAuthRequest = value;
			}
		}

		// Token: 0x170055B8 RID: 21944
		// (get) Token: 0x06011836 RID: 71734 RVA: 0x006CCF61 File Offset: 0x006CB161
		// (set) Token: 0x06011837 RID: 71735 RVA: 0x006CCF69 File Offset: 0x006CB169
		public bool WindowsModeIgnoreCache
		{
			get
			{
				return this.m_WindowsModeIgnoreCache;
			}
			set
			{
				this.m_WindowsModeIgnoreCache = value;
			}
		}

		// Token: 0x06011838 RID: 71736 RVA: 0x006CCF74 File Offset: 0x006CB174
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SecurityTokenServiceManagerTypeName", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPDescription", string.Empty);
		}

		// Token: 0x170055B9 RID: 21945
		// (get) Token: 0x06011839 RID: 71737 RVA: 0x006CCFBE File Offset: 0x006CB1BE
		bool IBackupRestore.CanRenameOnRestore
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x170055BA RID: 21946
		// (get) Token: 0x0601183A RID: 71738 RVA: 0x006CCFC1 File Offset: 0x006CB1C1
		// (set) Token: 0x0601183B RID: 71739 RVA: 0x006CCFC4 File Offset: 0x006CB1C4
		bool IBackupRestore.CanSelectForBackup
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return true;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
			}
		}

		// Token: 0x170055BB RID: 21947
		// (get) Token: 0x0601183C RID: 71740 RVA: 0x006CCFC6 File Offset: 0x006CB1C6
		// (set) Token: 0x0601183D RID: 71741 RVA: 0x006CCFC9 File Offset: 0x006CB1C9
		bool IBackupRestore.CanSelectForRestore
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return true;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
			}
		}

		// Token: 0x170055BC RID: 21948
		// (get) Token: 0x0601183E RID: 71742 RVA: 0x006CCFCB File Offset: 0x006CB1CB
		ulong IBackupRestore.DiskSizeRequired
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return 0UL;
			}
		}

		// Token: 0x170055BD RID: 21949
		// (get) Token: 0x0601183F RID: 71743 RVA: 0x006CCFCF File Offset: 0x006CB1CF
		// (set) Token: 0x06011840 RID: 71744 RVA: 0x006CCFD7 File Offset: 0x006CB1D7
		Guid IBackupRestore.Id
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return base.Id;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
				base.Id = value;
			}
		}

		// Token: 0x170055BE RID: 21950
		// (get) Token: 0x06011841 RID: 71745 RVA: 0x006CCFE0 File Offset: 0x006CB1E0
		// (set) Token: 0x06011842 RID: 71746 RVA: 0x006CCFE8 File Offset: 0x006CB1E8
		string IBackupRestore.Name
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return this.Name;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x06011843 RID: 71747 RVA: 0x006CCFF1 File Offset: 0x006CB1F1
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06011844 RID: 71748 RVA: 0x006CCFF4 File Offset: 0x006CB1F4
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06011845 RID: 71749 RVA: 0x006CCFF7 File Offset: 0x006CB1F7
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06011846 RID: 71750 RVA: 0x006CCFFA File Offset: 0x006CB1FA
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06011847 RID: 71751 RVA: 0x006CCFFD File Offset: 0x006CB1FD
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06011848 RID: 71752 RVA: 0x006CD000 File Offset: 0x006CB200
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
		{
			args.CurrentProgress = 50;
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPSecurityTokenServiceManager spsecurityTokenServiceManager = args.Self.IBackupRestore as SPSecurityTokenServiceManager;
			SPSecurityTokenServiceManager local2 = SPSecurityTokenServiceManager.Local;
			bool flag = true;
			if (local2 == null)
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRSecurityTokenServiceManagerNotFound", new object[0]));
				args.ChangePersistedObjectParentId(local.Id);
				spsecurityTokenServiceManager.Update();
			}
			else
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRSecurityTokenServiceManagerFoundAndOverwritten", new object[0]));
				args.MergeSPPersistedObjectState(local2);
				local2.Update();
			}
			args.CurrentProgress = 100;
			return flag;
		}

		// Token: 0x06011849 RID: 71753 RVA: 0x006CD0B4 File Offset: 0x006CB2B4
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x0601184A RID: 71754 RVA: 0x006CD0B8 File Offset: 0x006CB2B8
		internal void SetSigningAndQueuedCertificateReference(string signingCertificateThumbprint, string signingCertificateStoreName, string queuedCertificateThumbprint, string queuedCertificateStoreName, bool skipProvisionInstances)
		{
			SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
			localOrThrow.SetSigningAndQueuedCertificateReference(signingCertificateThumbprint, signingCertificateStoreName, queuedCertificateThumbprint, queuedCertificateStoreName, skipProvisionInstances);
		}

		// Token: 0x0601184B RID: 71755 RVA: 0x006CD0D8 File Offset: 0x006CB2D8
		internal void SetSigningCertificateReference(string storeName, string thumbprint)
		{
			this.SetSigningCertificateReference(storeName, thumbprint, false);
		}

		// Token: 0x0601184C RID: 71756 RVA: 0x006CD0E4 File Offset: 0x006CB2E4
		internal void SetSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
		{
			SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
			localOrThrow.SetSigningCertificateReference(storeName, thumbprint, skipProvisionInstances);
		}

		// Token: 0x0601184D RID: 71757 RVA: 0x006CD100 File Offset: 0x006CB300
		internal void ImportSigningCertificate(X509Certificate2 certificate)
		{
			SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
			localOrThrow.ImportSigningCertificate(certificate);
		}

		// Token: 0x0601184E RID: 71758 RVA: 0x006CD11A File Offset: 0x006CB31A
		internal void QueueSigningCertificateReference(string storeName, string thumbprint)
		{
			this.QueueSigningCertificateReference(storeName, thumbprint, false);
		}

		// Token: 0x0601184F RID: 71759 RVA: 0x006CD128 File Offset: 0x006CB328
		internal void QueueSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
		{
			SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
			localOrThrow.QueueSigningCertificateReference(storeName, thumbprint, skipProvisionInstances);
		}

		// Token: 0x06011850 RID: 71760 RVA: 0x006CD144 File Offset: 0x006CB344
		internal void QueueSigningCertificate(X509Certificate2 certificate)
		{
			SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
			localOrThrow.QueueSigningCertificate(certificate);
		}

		// Token: 0x06011851 RID: 71761 RVA: 0x006CD15E File Offset: 0x006CB35E
		internal void RevokeSigningCertificateReference(string storeName, string thumbprint)
		{
			this.RevokeSigningCertificateReference(storeName, thumbprint, false);
		}

		// Token: 0x06011852 RID: 71762 RVA: 0x006CD16C File Offset: 0x006CB36C
		internal void RevokeSigningCertificateReference(string storeName, string thumbprint, bool skipProvisionInstances)
		{
			SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
			localOrThrow.RevokeSigningCertificateReference(storeName, thumbprint, skipProvisionInstances);
		}

		// Token: 0x06011853 RID: 71763 RVA: 0x006CD188 File Offset: 0x006CB388
		internal void RevokeSigningCertificate(X509Certificate2 certificate)
		{
			this.RevokeSigningCertificate(certificate, false);
		}

		// Token: 0x06011854 RID: 71764 RVA: 0x006CD194 File Offset: 0x006CB394
		internal void RevokeSigningCertificate(X509Certificate2 certificate, bool skipProvisionInstances)
		{
			SPSecurityTokenServiceApplication localOrThrow = SPSecurityTokenServiceApplication.LocalOrThrow;
			localOrThrow.RevokeSigningCertificate(certificate, skipProvisionInstances);
		}

		// Token: 0x06011855 RID: 71765 RVA: 0x006CD1B0 File Offset: 0x006CB3B0
		internal static string RemoveLiveDotComSuffixFromNameIdentifier(string nameIdentifier)
		{
			string text = nameIdentifier;
			if (SPGlobal.IsSPO && nameIdentifier != null && nameIdentifier.EndsWith("@live.com", StringComparison.OrdinalIgnoreCase))
			{
				text = nameIdentifier.Substring(0, nameIdentifier.Length - "@live.com".Length);
			}
			return text;
		}

		// Token: 0x06011856 RID: 71766 RVA: 0x006CD1F4 File Offset: 0x006CB3F4
		internal static string AddLiveDotComSuffixToNameIdentifier(string nameIdentifier)
		{
			string text = nameIdentifier;
			if (SPGlobal.IsSPO && nameIdentifier != null && !nameIdentifier.Contains("@") && !SPGuestSharingHelper.IsAnonymousGuestUsername(nameIdentifier))
			{
				text = nameIdentifier + "@live.com";
			}
			return text;
		}

		// Token: 0x06011857 RID: 71767 RVA: 0x006CD230 File Offset: 0x006CB430
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			SPFarm farm = base.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				string value = farm.InitializationSettings.GetValue<string>("FarmNameIdentifier");
				if (!string.IsNullOrEmpty(value))
				{
					this.NameIdentifier = value;
				}
			}
			this.ConfigureSecurityTokenCookieValueType();
		}

		// Token: 0x06011858 RID: 71768 RVA: 0x006CD286 File Offset: 0x006CB486
		protected override void OnPostCreate()
		{
			base.OnPostCreate();
			this.ConfigureOrgIdNameIdIssuerMappingRule();
		}

		// Token: 0x06011859 RID: 71769 RVA: 0x006CD294 File Offset: 0x006CB494
		private void ConfigureSecurityTokenCookieValueType()
		{
			bool value = base.Farm.InitializationSettings.GetValue<bool>("ConfigureSecurityTokenCookieHandler");
			if (value)
			{
				string value2 = base.Farm.InitializationSettings.GetValue<string>("ConfigureSecurityTokenCookieHandlerAssembly");
				string value3 = base.Farm.InitializationSettings.GetValue<string>("ConfigureSecurityTokenCookieHandlerType");
				this.m_CookieValueHandlerAssemblyName = value2;
				this.m_CookieValueHandlerTypeName = value3;
				ULS.SendTraceTag(4849999U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!ConfigureSecurityTokenCookieValueType: m_CookieValueHandlerAssemblyName {0}", new object[] { this.m_CookieValueHandlerAssemblyName });
				ULS.SendTraceTag(4850000U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!ConfigureSecurityTokenCookieValueType: m_CookieValueHandlerTypeName {0}", new object[] { this.m_CookieValueHandlerTypeName });
			}
		}

		// Token: 0x0601185A RID: 71770 RVA: 0x006CD348 File Offset: 0x006CB548
		private void ConfigureOrgIdNameIdIssuerMappingRule()
		{
			try
			{
				string text = "membership";
				string text2 = "OrgId Rule";
				string text3 = "urn:federation:microsoftonline";
				bool value = base.Farm.InitializationSettings.GetValue<bool>("ConfigureOrgIdNameIdIssuerMappingRule");
				SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping = null;
				if (value)
				{
					SPAuthenticationPipelineClaimMapping[] identityProviderNameMappingRules = this.AuthenticationPipelineClaimMappingRules.GetIdentityProviderNameMappingRules();
					foreach (SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping2 in identityProviderNameMappingRules)
					{
						if (spauthenticationPipelineClaimMapping2.Name == text2)
						{
							spauthenticationPipelineClaimMapping = spauthenticationPipelineClaimMapping2;
							ULS.SendTraceTag(5293218U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!configureOrgIdNameIdIssuerMappingRule: Found Mapping Name {0}", new object[] { spauthenticationPipelineClaimMapping2.Name });
							break;
						}
					}
					if (spauthenticationPipelineClaimMapping == null)
					{
						ULS.SendTraceTag(5293219U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPSecurityTokenServiceManager!configureOrgIdNameIdIssuerMappingRule: Adding IdentityProviderNameMappingRule {0} rpsMembershipProviderName {1} orgIdTargetIdentityProviderName {2}", new object[] { text2, text, text3 });
						this.AuthenticationPipelineClaimMappingRules.AddIdentityProviderNameMappingRule(text2, SPIdentityProviderTypes.Forms, text, text3);
					}
				}
				else
				{
					ULS.SendTraceTag(5293248U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!configureOrgIdNameIdIssuerMappingRule: configureOrgIdNameIdIssuerMappingRule is set to false");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5293249U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Exception  ConfigureOrgIdNameIdIssuerMappingRule{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0601185B RID: 71771 RVA: 0x006CD4A4 File Offset: 0x006CB6A4
		public override void Update()
		{
			base.Update();
			if (!this.m_IsAuthenticationPipelineClaimMappingRulesInitialized)
			{
				ULS.SendTraceTag(1951754U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!AuthenticationPipelineClaimMappingRules: Creating default Windows NameId Issuer Claim Mapping Rule");
				this.AuthenticationPipelineClaimMappingRules.Initialize();
				this.m_IsAuthenticationPipelineClaimMappingRulesInitialized = true;
				base.Update();
				ULS.SendTraceTag(1951755U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!AuthenticationPipelineClaimMappingRules: Created default Windows NameId Issuer Claim Mapping Rule");
			}
		}

		// Token: 0x170055BF RID: 21951
		// (get) Token: 0x0601185C RID: 71772 RVA: 0x006CD504 File Offset: 0x006CB704
		public static SPSecurityTokenServiceManager Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
				}
				SPSecurityTokenService local2 = SPSecurityTokenService.Local;
				if (null == local2)
				{
					throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject", new object[0]));
				}
				SPSecurityTokenServiceManager spsecurityTokenServiceManager = local.GetObject("SecurityTokenServiceManager", local2.Id, typeof(SPSecurityTokenServiceManager)) as SPSecurityTokenServiceManager;
				if (null == spsecurityTokenServiceManager)
				{
					throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceManagerObject", new object[0]));
				}
				return spsecurityTokenServiceManager;
			}
		}

		// Token: 0x0601185D RID: 71773 RVA: 0x006CD59C File Offset: 0x006CB79C
		internal static Microsoft.IdentityModel.Claims.Claim CreateSharePointIdentityClaim(Microsoft.IdentityModel.Claims.Claim claim)
		{
			return SPSecurityTokenServiceManager.CreateSharePointIdentityClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0601185E RID: 71774 RVA: 0x006CD5BB File Offset: 0x006CB7BB
		internal static Microsoft.IdentityModel.Claims.Claim CreateSharePointIdentityClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			return new Microsoft.IdentityModel.Claims.Claim(SPClaimTypes.UserIdentifier, SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claimType, claimValue, claimValueType, claimOriginalIssuer), SPClaimValueTypes.String, "SharePoint", SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService));
		}

		// Token: 0x0601185F RID: 71775 RVA: 0x006CD5E4 File Offset: 0x006CB7E4
		private static bool IncludeEveryoneClaim(SPOriginalIssuerType userType)
		{
			return true;
		}

		// Token: 0x06011860 RID: 71776 RVA: 0x006CD5F4 File Offset: 0x006CB7F4
		private static bool IncludeAllUserClaim(SPOriginalIssuerType userType)
		{
			return true;
		}

		// Token: 0x06011861 RID: 71777 RVA: 0x006CD604 File Offset: 0x006CB804
		internal static List<Microsoft.IdentityModel.Claims.Claim> EnsureSharePointLogonRequestClaims(Microsoft.IdentityModel.Claims.Claim logonIdentityClaim, out SPClaim sharePointIdentityClaim)
		{
			return SPSecurityTokenServiceManager.EnsureSharePointLogonRequestClaims(logonIdentityClaim, null, out sharePointIdentityClaim);
		}

		// Token: 0x06011862 RID: 71778 RVA: 0x006CD610 File Offset: 0x006CB810
		internal static List<Microsoft.IdentityModel.Claims.Claim> EnsureSharePointLogonRequestClaims(Microsoft.IdentityModel.Claims.Claim logonIdentityClaim, IClaimsIdentity inputIdentity, out SPClaim sharePointIdentityClaim)
		{
			List<Microsoft.IdentityModel.Claims.Claim> list = new List<Microsoft.IdentityModel.Claims.Claim>();
			list.Add(new Microsoft.IdentityModel.Claims.Claim(global::System.IdentityModel.Claims.ClaimTypes.NameIdentifier, logonIdentityClaim.Value.ToLowerInvariant(), logonIdentityClaim.ValueType, "SharePoint", logonIdentityClaim.OriginalIssuer));
			Microsoft.IdentityModel.Claims.Claim claim = SPSecurityTokenServiceManager.CreateSharePointIdentityClaim(logonIdentityClaim);
			list.Add(claim);
			sharePointIdentityClaim = new SPClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
			list.Add(new Microsoft.IdentityModel.Claims.Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", sharePointIdentityClaim.Value, SPClaimValueTypes.String, "SharePoint", SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService)));
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(logonIdentityClaim.OriginalIssuer);
			SPOriginalIssuerType sporiginalIssuerType = issuerType;
			SPClaim spclaim;
			if (sporiginalIssuerType != SPOriginalIssuerType.Forms)
			{
				if (sporiginalIssuerType != SPOriginalIssuerType.TrustedProvider)
				{
					if (sporiginalIssuerType != SPOriginalIssuerType.Windows)
					{
						throw new ArgumentException(null, "logonIdentityClaim.OriginalIssuer");
					}
					spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
				}
				else
				{
					spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, SPOriginalIssuers.GetIssuerIdentifier(logonIdentityClaim.OriginalIssuer));
				}
			}
			else
			{
				spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Forms, SPOriginalIssuers.GetIssuerIdentifier(logonIdentityClaim.OriginalIssuer));
			}
			Microsoft.IdentityModel.Claims.Claim claim2 = new Microsoft.IdentityModel.Claims.Claim(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, "SharePoint", spclaim.OriginalIssuer);
			if (SPSecurityTokenServiceManager.IncludeAllUserClaim(issuerType))
			{
				list.Add(claim2);
			}
			else
			{
				ULS.SendTraceTag(22947461U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Skpped adding all user claim.");
			}
			Microsoft.IdentityModel.Claims.Claim claim3 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(claim2);
			if (claim3 != null)
			{
				list.Add(claim3);
			}
			else
			{
				list.Add(SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(claim2));
			}
			bool flag = true;
			if (issuerType == SPOriginalIssuerType.Windows)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAnonymousUsesSid))
				{
					string text = string.Empty;
					Microsoft.IdentityModel.Claims.Claim singleClaim;
					if (inputIdentity == null)
					{
						ULS.SendTraceTag(17085913U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!EnsureSharePointLogonRequestClaims: No InputIdentity passed.");
					}
					else if ((singleClaim = inputIdentity.Claims.GetSingleClaim(SPClaimTypes.PrimarySid)) == null)
					{
						ULS.SendTraceTag(17085914U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceManager!EnsureSharePointLogonRequestClaims: InputIdentity doesn't conatin a PrimarySid claim.");
					}
					else
					{
						ULS.SendTraceTag(17085915U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!EnsureSharePointLogonRequestClaims: Found primary sid claim. Value: '{0}'.", new object[] { singleClaim.Value });
						text = singleClaim.Value;
					}
					if (logonIdentityClaim.Value.Equals("NT Authority\\IUSR", StringComparison.OrdinalIgnoreCase) || SPSecurityTokenServiceManager.AnonymousSecurityIdentifier.ToString().Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(17085916U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "User is anonymous so not adding the authenticated user claim.");
						flag = false;
					}
					else
					{
						ULS.SendTraceTag(17085917U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Adding the authenticated user claim.");
					}
				}
				else if (logonIdentityClaim.Value.Equals("NT Authority\\IUSR", StringComparison.OrdinalIgnoreCase) || logonIdentityClaim.Value.Equals(SPSecurityTokenServiceManager.AnonymousUserName, StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
				}
			}
			else if (SPGuestSharingHelper.IsAnonymousGuestUsername(logonIdentityClaim.Value))
			{
				ULS.SendTraceTag(20329736U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceManager!EnsureSharePointLogonRequestClaims: Do not add IsAuthenticated claim to anonymous guest user.");
				flag = false;
			}
			if (SPSecurityTokenServiceManager.IncludeEveryoneClaim(issuerType))
			{
				SPClaim spclaim2 = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(flag);
				list.Add(new Microsoft.IdentityModel.Claims.Claim(spclaim2.ClaimType, spclaim2.Value, spclaim2.ValueType, "SharePoint", spclaim2.OriginalIssuer));
			}
			else
			{
				ULS.SendTraceTag(22947462U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Skpped adding everyone claim.");
			}
			return list;
		}

		// Token: 0x06011863 RID: 71779 RVA: 0x006CD924 File Offset: 0x006CBB24
		internal static void ConfigureTokenHandlerCollection(SPSecurityTokenServiceManager manager, Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollectionManager collectionManager, string key, out Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection tokenHandlerCollection)
		{
			bool flag = key == "OnBehalfOf";
			bool flag2 = key == "ActAs";
			Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection securityTokenHandlerCollection;
			if (collectionManager.ContainsKey(key))
			{
				securityTokenHandlerCollection = collectionManager[key];
			}
			else
			{
				collectionManager[key] = Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection.CreateDefaultSecurityTokenHandlerCollection();
				securityTokenHandlerCollection = collectionManager[key];
			}
			securityTokenHandlerCollection.Configuration.AudienceRestriction.AudienceMode = AudienceUriMode.Never;
			securityTokenHandlerCollection.Configuration.AudienceRestriction.AllowedAudienceUris.Clear();
			List<SecurityToken> list = new List<SecurityToken>();
			list.Add(new X509SecurityToken(manager.LocalLoginProvider.SigningCertificate));
			if (flag)
			{
				foreach (SPTrustedLoginProvider sptrustedLoginProvider in manager.TrustedLoginProviders)
				{
					list.Add(new X509SecurityToken(sptrustedLoginProvider.SigningCertificate));
				}
			}
			SecurityTokenResolver securityTokenResolver = SecurityTokenResolver.CreateDefaultSecurityTokenResolver(list.AsReadOnly(), false);
			securityTokenHandlerCollection.Configuration.IssuerTokenResolver = new Microsoft.IdentityModel.Tokens.IssuerTokenResolver(securityTokenResolver);
			securityTokenHandlerCollection.Configuration.CertificateValidator = SPCertificateValidator.Default;
			securityTokenHandlerCollection.AddOrReplace(new SPSaml11BaseTokenHandler());
			if (flag)
			{
				securityTokenHandlerCollection.Configuration.IssuerNameRegistry = SPIssuerNameRegistry.LoginIssuerNameRegistry;
			}
			else if (flag2)
			{
				securityTokenHandlerCollection.Configuration.IssuerNameRegistry = SPIssuerNameRegistry.ServiceIssuerNameRegistry;
			}
			else
			{
				securityTokenHandlerCollection.Configuration.IssuerNameRegistry = SPIssuerNameRegistry.LocalIssuerNameRegistry;
			}
			tokenHandlerCollection = securityTokenHandlerCollection;
		}

		// Token: 0x06011864 RID: 71780 RVA: 0x006CDA84 File Offset: 0x006CBC84
		public SPLoginProviderBase GetLoginProviderByName(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentNullException("name");
			}
			if (this.LocalLoginProviderOrThrow.Name.Equals(name, StringComparison.OrdinalIgnoreCase) || SPApplicationPrincipalName.SharePointApplicationName.Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1091087U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManagerExtensions!GetProviderByName: Returning Local Issuer for input {0}", new object[] { name });
				return this.LocalLoginProviderOrThrow;
			}
			SPLoginProviderBase providerByName = this.TrustedLoginProviders.GetProviderByName(name);
			if (null != providerByName)
			{
				ULS.SendTraceTag(2360608U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!GetProviderByName: Returning Trusted Login Provider for input {0}", new object[] { name });
				return providerByName;
			}
			ULS.SendTraceTag(2360609U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!GetProviderByName: Searching Trusted Security Token Issuers for input {0}", new object[] { name });
			return this.TrustedSecurityTokenServices.GetProviderByName(name);
		}

		// Token: 0x06011865 RID: 71781 RVA: 0x006CDB58 File Offset: 0x006CBD58
		internal SPTrustedSecurityTokenService GetTrustedSecurityTokenServiceByNameId(string nameId)
		{
			if (string.IsNullOrWhiteSpace(nameId))
			{
				throw new ArgumentNullException("nameId");
			}
			if (this.LocalLoginProviderOrThrow.IsSelfIssuer && SPTrustedNameIdComparer.Matches(this.LocalLoginProviderOrThrow.NameId, nameId))
			{
				ULS.SendTraceTag(2360610U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!GetTrustedSecurityTokenServiceByNameId: Returning Local Issuer for input {0}", new object[] { nameId });
				return this.LocalLoginProviderOrThrow;
			}
			ULS.SendTraceTag(2360611U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceManager!GetTrustedSecurityTokenServiceByNameId: Searching trusted security token issuers for input {0}", new object[] { nameId });
			return this.TrustedSecurityTokenServices.GetProviderByNameId(nameId);
		}

		// Token: 0x170055C0 RID: 21952
		// (get) Token: 0x06011866 RID: 71782 RVA: 0x006CDBEF File Offset: 0x006CBDEF
		internal static SPSecurityTokenServiceManager LocalOrThrow
		{
			get
			{
				return SPSecurityTokenServiceManager.Local;
			}
		}

		// Token: 0x0400B7E2 RID: 47074
		internal const string ObjectName = "SecurityTokenServiceManager";

		// Token: 0x0400B7E3 RID: 47075
		internal const string TrustedTokenMissingIdentityClaimFault = "TrustedMissingIdentityClaim";

		// Token: 0x0400B7E4 RID: 47076
		internal const string UsernamePasswordValidationFault = "FailedToValidateUserNamePassword";

		// Token: 0x0400B7E5 RID: 47077
		private const int DefaultServiceTokenCacheStrongReferenceCapacity = 250;

		// Token: 0x0400B7E6 RID: 47078
		private const int DefaultLogonTokenCacheStrongReferenceCapacity = 250;

		// Token: 0x0400B7E7 RID: 47079
		private const int DefaultServiceTokenCacheWeakReferenceCapacity = 100000;

		// Token: 0x0400B7E8 RID: 47080
		private const int DefaultLogonTokenCacheWeakReferenceCapacity = 100000;

		// Token: 0x0400B7E9 RID: 47081
		private const string s_IUserAccountSecurityIdentifierString = "S-1-5-17";

		// Token: 0x0400B7EA RID: 47082
		private static readonly Guid AuthZenJSTokenCreateRPKillSwitch = new Guid("C00363A9-B742-42A6-AAF9-E7C6B24A1772");

		// Token: 0x0400B7EB RID: 47083
		private static readonly Guid AuthZenMediaFlowServiceKillSwitch = new Guid("5e9beb9d-5255-4e8a-8534-f0ece186e6d6");

		// Token: 0x0400B7EC RID: 47084
		[Persisted]
		private SPLocalLoginProvider m_LocalLoginProvider;

		// Token: 0x0400B7ED RID: 47085
		[Persisted]
		private bool m_UseSessionCookies;

		// Token: 0x0400B7EE RID: 47086
		[Persisted]
		private TimeSpan m_CookieLifetime = TimeSpan.FromDays(5.0);

		// Token: 0x0400B7EF RID: 47087
		[Persisted]
		private TimeSpan m_CookieLifetimeRefreshWindow = TimeSpan.FromDays(4.0);

		// Token: 0x0400B7F0 RID: 47088
		[Persisted]
		private TimeSpan m_WindowsTokenLifetime = TimeSpan.FromHours(10.0);

		// Token: 0x0400B7F1 RID: 47089
		[Persisted]
		private TimeSpan m_TrustedTokenLifetime = TimeSpan.FromHours(10.0);

		// Token: 0x0400B7F2 RID: 47090
		[Persisted]
		private TimeSpan m_FormsTokenLifetime = TimeSpan.FromHours(10.0);

		// Token: 0x0400B7F3 RID: 47091
		[Persisted]
		private TimeSpan m_ImplicitFlowTokenLifetime = TimeSpan.FromDays(30.0);

		// Token: 0x0400B7F4 RID: 47092
		[Persisted]
		private int m_MaxLogonTokenCacheItems = 250;

		// Token: 0x0400B7F5 RID: 47093
		[Persisted]
		private int m_LogonTokenCacheWeakReferenceCapacity = 100000;

		// Token: 0x0400B7F6 RID: 47094
		[Persisted]
		private TimeSpan m_LogonTokenCacheExpirationWindow = TimeSpan.FromMinutes(10.0);

		// Token: 0x0400B7F7 RID: 47095
		[Persisted]
		private TimeSpan m_ServiceTokenLifetime = TimeSpan.FromHours(10.0);

		// Token: 0x0400B7F8 RID: 47096
		[Persisted]
		private TimeSpan m_ServiceTokenCacheExpirationWindow = TimeSpan.FromMinutes(10.0);

		// Token: 0x0400B7F9 RID: 47097
		[Persisted]
		private int m_ServiceTokenCacheStrongReferenceCapacity = 250;

		// Token: 0x0400B7FA RID: 47098
		[Persisted]
		private int m_ServiceTokenCacheWeakReferenceCapacity = 100000;

		// Token: 0x0400B7FB RID: 47099
		[Persisted]
		private TimeSpan m_ApplicationTokenLifetime = TimeSpan.FromHours(36.0);

		// Token: 0x0400B7FC RID: 47100
		[Persisted]
		private TimeSpan m_ApplicationTokenCacheExpirationWindow = TimeSpan.FromMinutes(10.0);

		// Token: 0x0400B7FD RID: 47101
		[Persisted]
		private int m_MinApplicationTokenCacheItems = 250;

		// Token: 0x0400B7FE RID: 47102
		[Persisted]
		private int m_MaxApplicationTokenCacheItems = 100000;

		// Token: 0x0400B7FF RID: 47103
		[Persisted]
		private TimeSpan m_AuthenticatorTokenLifetime = TimeSpan.FromHours(36.0);

		// Token: 0x0400B800 RID: 47104
		[Persisted]
		private TimeSpan m_AuthenticationRealmCacheLifeTime = new TimeSpan(365, 0, 0, 0);

		// Token: 0x0400B801 RID: 47105
		[Persisted]
		private int m_MinAuthenticationRealmCacheItems = 500;

		// Token: 0x0400B802 RID: 47106
		[Persisted]
		private int m_MaxAuthenticationRealmCacheItems = 1000000;

		// Token: 0x0400B803 RID: 47107
		[Persisted]
		private TimeSpan m_LoopbackTokenLifetime = TimeSpan.FromHours(10.0);

		// Token: 0x0400B804 RID: 47108
		[Persisted]
		private TimeSpan m_AppPlusUserWopiTokenLifetime = TimeSpan.FromHours(10.0);

		// Token: 0x0400B805 RID: 47109
		[Persisted]
		private TimeSpan m_ProofTokenLifetime = TimeSpan.FromHours(168.0);

		// Token: 0x0400B806 RID: 47110
		[Persisted]
		private TimeSpan m_IdentityTokenLifetime = TimeSpan.FromMinutes(20.0);

		// Token: 0x0400B807 RID: 47111
		[Persisted]
		private TimeSpan m_ImpersonationTokenLifetime = TimeSpan.FromMinutes(1.0);

		// Token: 0x0400B808 RID: 47112
		[Persisted]
		private TimeSpan m_PreAuthWopiTokenLifetime = TimeSpan.FromMinutes(5.0);

		// Token: 0x0400B809 RID: 47113
		[Persisted]
		private bool m_AllowOAuthOverHttp;

		// Token: 0x0400B80A RID: 47114
		[Persisted]
		private bool m_BypassIdentityProviderForAppWebs = true;

		// Token: 0x0400B80B RID: 47115
		[Persisted]
		private string m_CookieValueHandlerAssemblyName;

		// Token: 0x0400B80C RID: 47116
		[Persisted]
		private string m_CookieValueHandlerTypeName;

		// Token: 0x0400B80D RID: 47117
		private Type m_DefaultCookieHanderType;

		// Token: 0x0400B80E RID: 47118
		private Type m_CookieHanderType;

		// Token: 0x0400B80F RID: 47119
		private SPTrustedLoginProviderCollection m_TrustedLoginProviders;

		// Token: 0x0400B810 RID: 47120
		private SPTrustedAccessProviderCollection m_TrustedAccessProviders;

		// Token: 0x0400B811 RID: 47121
		private SPTrustedSecurityTokenServiceCollection m_TrustedSecurityTokenServices;

		// Token: 0x0400B812 RID: 47122
		[Persisted]
		private Guid m_DefaultTrustedSecurityTokenIssuerId;

		// Token: 0x0400B813 RID: 47123
		[Persisted]
		private bool m_IsAuthenticationPipelineClaimMappingRulesInitialized;

		// Token: 0x0400B814 RID: 47124
		private SPAuthenticationPipelineClaimMappingCollection m_AuthenticationPipelineClaimMappingRules;

		// Token: 0x0400B815 RID: 47125
		private static readonly object s_AnonymousUsernameLockOject = new object();

		// Token: 0x0400B816 RID: 47126
		private static string s_AnonymousUsername;

		// Token: 0x0400B817 RID: 47127
		private static SecurityIdentifier s_AnonymousSecurityIdentifier;

		// Token: 0x0400B818 RID: 47128
		[Persisted]
		private bool m_AllowMetadataOverHttp;

		// Token: 0x0400B819 RID: 47129
		[Persisted]
		private string m_NameIdentifier;

		// Token: 0x0400B81A RID: 47130
		[Persisted]
		private SPMonitoredScopeThreshold m_MonitoredScopeThresholds;

		// Token: 0x0400B81B RID: 47131
		[Persisted]
		private bool m_SuppressModernAuthForOfficeClients = true;

		// Token: 0x0400B81C RID: 47132
		[Persisted]
		private TimeSpan m_SessionCookieLifetime = TimeSpan.FromMinutes(1440.0);

		// Token: 0x0400B81D RID: 47133
		[Persisted]
		private TimeSpan m_SessionCookieLifetimeRefreshWindow = TimeSpan.FromMinutes(1152.0);

		// Token: 0x0400B81E RID: 47134
		[Persisted]
		private bool m_WindowsModeIgnoreCache;

		// Token: 0x0400B81F RID: 47135
		[Persisted]
		private bool m_PidEnabled = true;

		// Token: 0x0400B820 RID: 47136
		[Persisted]
		private bool m_HybridStsSelectionEnabled = true;

		// Token: 0x0400B821 RID: 47137
		[Persisted]
		private bool m_DisableCacheOptimizationForIncomingOAuthRequest;
	}
}
