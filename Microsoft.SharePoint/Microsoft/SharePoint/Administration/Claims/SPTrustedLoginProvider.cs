using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B94 RID: 7060
	[Guid("63CE7235-3B49-43cf-B0D0-99967FAB0390")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTrustedLoginProvider : SPLoginProviderBase
	{
		// Token: 0x06011911 RID: 71953 RVA: 0x006D0C72 File Offset: 0x006CEE72
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedLoginProvider()
		{
		}

		// Token: 0x06011912 RID: 71954 RVA: 0x006D0C7C File Offset: 0x006CEE7C
		public SPTrustedLoginProvider(SPPersistedObject parent, string name, string description, Uri providerUri, string providerRealm, string[] claimTypes, string identityClaimType)
			: this(parent, name, description, providerUri, providerRealm, claimTypes, new SPTrustedClaimTypeInformation(identityClaimType, identityClaimType))
		{
		}

		// Token: 0x06011913 RID: 71955 RVA: 0x006D0CA4 File Offset: 0x006CEEA4
		public SPTrustedLoginProvider(SPPersistedObject parent, string name, string description, Uri providerUri, string providerRealm, string[] claimTypes, SPTrustedClaimTypeInformation identityClaimType)
			: base(parent, name, description)
		{
			if (null == providerUri)
			{
				throw new ArgumentNullException("providerUri");
			}
			if (providerRealm == null)
			{
				throw new ArgumentNullException("providerRealm");
			}
			this.m_ProviderUri = providerUri;
			this.m_ProviderRealm = providerRealm;
			this.m_ProviderRealms = new Dictionary<Uri, string>();
			base.ClaimInformation = new SPTrustedClaimInformation(claimTypes, identityClaimType);
			identityClaimType.SetIdentityClaimStatus(true);
		}

		// Token: 0x170055F3 RID: 22003
		// (get) Token: 0x06011914 RID: 71956 RVA: 0x006D0D10 File Offset: 0x006CEF10
		internal override SPClaimProvider ClaimProvider
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_ClaimProviderName))
				{
					if (this.m_ClaimProvider == null)
					{
						SPClaimProviderDefinition claimProvider = SPClaimProviderManager.Local.GetClaimProvider(this.m_ClaimProviderName);
						if (claimProvider != null)
						{
							this.m_ClaimProvider = claimProvider.ClaimProvider;
						}
						else
						{
							ULS.SendTraceTag(5326146U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Trusted login provider is configured to use claim provider but it is not found in configuration. LoginProvider: '{0}', ClaimProvider: '{1}'.", new object[] { this.Name, this.m_ClaimProviderName });
						}
					}
				}
				else if (this.m_ClaimProvider == null)
				{
					this.m_ClaimProvider = new SPTrustedClaimProvider(this.Name, base.ClaimInformation);
				}
				return this.m_ClaimProvider;
			}
		}

		// Token: 0x06011915 RID: 71957 RVA: 0x006D0DAC File Offset: 0x006CEFAC
		internal void CopyFrom(SPTrustedLoginProvider settings)
		{
			if (null == settings)
			{
				throw new ArgumentNullException("settings");
			}
			if (!string.Equals(this.Name, settings.Name, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(null, "settings");
			}
			base.ClaimInformation.CopyFrom(settings);
			base.Description = settings.Description;
			base.SigningCertificate = settings.SigningCertificate;
			this.m_ProviderUri = settings.ProviderUri;
			this.m_ProviderSignOutUri = settings.ProviderSignOutUri;
			this.m_ProviderRealm = settings.DefaultProviderRealm;
			this.m_ProviderRealms = new Dictionary<Uri, string>(settings.ProviderRealms);
			this.m_ClaimProviderName = settings.ClaimProviderName;
		}

		// Token: 0x170055F4 RID: 22004
		// (get) Token: 0x06011916 RID: 71958 RVA: 0x006D0E52 File Offset: 0x006CF052
		// (set) Token: 0x06011917 RID: 71959 RVA: 0x006D0E5A File Offset: 0x006CF05A
		public Uri ProviderUri
		{
			get
			{
				return this.m_ProviderUri;
			}
			set
			{
				if (null == value)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ProviderUri = value;
			}
		}

		// Token: 0x170055F5 RID: 22005
		// (get) Token: 0x06011918 RID: 71960 RVA: 0x006D0E77 File Offset: 0x006CF077
		// (set) Token: 0x06011919 RID: 71961 RVA: 0x006D0E7F File Offset: 0x006CF07F
		public Uri ProviderSignOutUri
		{
			get
			{
				return this.m_ProviderSignOutUri;
			}
			set
			{
				this.m_ProviderSignOutUri = value;
			}
		}

		// Token: 0x170055F6 RID: 22006
		// (get) Token: 0x0601191A RID: 71962 RVA: 0x006D0E88 File Offset: 0x006CF088
		// (set) Token: 0x0601191B RID: 71963 RVA: 0x006D0E90 File Offset: 0x006CF090
		public string DefaultProviderRealm
		{
			get
			{
				return this.m_ProviderRealm;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ProviderRealm = value;
			}
		}

		// Token: 0x170055F7 RID: 22007
		// (get) Token: 0x0601191C RID: 71964 RVA: 0x006D0EA7 File Offset: 0x006CF0A7
		public Dictionary<Uri, string> ProviderRealms
		{
			get
			{
				return this.m_ProviderRealms;
			}
		}

		// Token: 0x170055F8 RID: 22008
		// (get) Token: 0x0601191D RID: 71965 RVA: 0x006D0EAF File Offset: 0x006CF0AF
		public IEnumerable<string> ClaimTypes
		{
			get
			{
				return base.ClaimInformation.ClaimTypes;
			}
		}

		// Token: 0x170055F9 RID: 22009
		// (get) Token: 0x0601191E RID: 71966 RVA: 0x006D0EBC File Offset: 0x006CF0BC
		public bool HasClaimTypeInformation
		{
			get
			{
				return base.ClaimInformation.HasClaimTypeInformation;
			}
		}

		// Token: 0x170055FA RID: 22010
		// (get) Token: 0x0601191F RID: 71967 RVA: 0x006D0EC9 File Offset: 0x006CF0C9
		public IEnumerable<SPTrustedClaimTypeInformation> ClaimTypeInformation
		{
			get
			{
				return base.ClaimInformation.ClaimTypeInformation;
			}
		}

		// Token: 0x170055FB RID: 22011
		// (get) Token: 0x06011920 RID: 71968 RVA: 0x006D0ED6 File Offset: 0x006CF0D6
		// (set) Token: 0x06011921 RID: 71969 RVA: 0x006D0EE0 File Offset: 0x006CF0E0
		public string ClaimProviderName
		{
			get
			{
				return this.m_ClaimProviderName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				if (!local.DoesClaimProviderExist(value))
				{
					throw new ArgumentException(SPResource.GetString("ClaimProviderDoesNotExist", new object[] { value }));
				}
				this.m_ClaimProviderName = value;
				this.m_ClaimProvider = null;
			}
		}

		// Token: 0x170055FC RID: 22012
		// (get) Token: 0x06011922 RID: 71970 RVA: 0x006D0F34 File Offset: 0x006CF134
		// (set) Token: 0x06011923 RID: 71971 RVA: 0x006D0F3C File Offset: 0x006CF13C
		public bool UseWReplyParameter
		{
			get
			{
				return this.m_UseWReplyParameter;
			}
			set
			{
				this.m_UseWReplyParameter = value;
			}
		}

		// Token: 0x170055FD RID: 22013
		// (get) Token: 0x06011924 RID: 71972 RVA: 0x006D0F45 File Offset: 0x006CF145
		// (set) Token: 0x06011925 RID: 71973 RVA: 0x006D0F4D File Offset: 0x006CF14D
		public bool UseWHomeRealmParameter
		{
			get
			{
				return this.m_UseWHomeRealmParameter;
			}
			set
			{
				this.m_UseWHomeRealmParameter = value;
			}
		}

		// Token: 0x170055FE RID: 22014
		// (get) Token: 0x06011926 RID: 71974 RVA: 0x006D0F56 File Offset: 0x006CF156
		// (set) Token: 0x06011927 RID: 71975 RVA: 0x006D0F60 File Offset: 0x006CF160
		public string GroupClaimType
		{
			get
			{
				return this.m_GroupClaimType;
			}
			set
			{
				if (SPClaimTypes.Equals(value, SPClaimTypes.GroupSid) || SPClaimTypes.Equals(value, SPClaimTypes.Role) || string.IsNullOrEmpty(value))
				{
					this.m_GroupClaimType = value;
					return;
				}
				ULS.SendTraceTag(24262352U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Cannot set GroupClaimType with claim type '{0}'", new object[] { value });
				throw new ArgumentOutOfRangeException(null, value);
			}
		}

		// Token: 0x170055FF RID: 22015
		// (get) Token: 0x06011928 RID: 71976 RVA: 0x006D0FC0 File Offset: 0x006CF1C0
		// (set) Token: 0x06011929 RID: 71977 RVA: 0x006D0FC8 File Offset: 0x006CF1C8
		public override string RegisteredIssuerName
		{
			get
			{
				return base.RegisteredIssuerName;
			}
			internal set
			{
				if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value))
				{
					SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
					foreach (SPTrustedLoginProvider sptrustedLoginProvider in localOrThrow.TrustedLoginProviders.GetProvidersBySigningCertificate(base.SigningCertificate))
					{
						if (sptrustedLoginProvider.Id != base.Id)
						{
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate", new object[0]));
						}
					}
					base.RegisteredIssuerName = null;
					return;
				}
				if (string.IsNullOrEmpty(this.RegisteredIssuerName) || !string.Equals(this.RegisteredIssuerName, value, StringComparison.Ordinal))
				{
					SPSecurityTokenServiceManager localOrThrow2 = SPSecurityTokenServiceManager.LocalOrThrow;
					foreach (SPTrustedLoginProvider sptrustedLoginProvider2 in localOrThrow2.TrustedLoginProviders.GetProvidersBySigningCertificate(base.SigningCertificate))
					{
						if (sptrustedLoginProvider2.Id != base.Id && string.IsNullOrEmpty(sptrustedLoginProvider2.RegisteredIssuerName))
						{
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate", new object[0]));
						}
						if (sptrustedLoginProvider2.Id != base.Id && string.Equals(value, sptrustedLoginProvider2.RegisteredIssuerName, StringComparison.OrdinalIgnoreCase))
						{
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedProviderCertificate", new object[0]));
						}
					}
					base.RegisteredIssuerName = value;
				}
			}
		}

		// Token: 0x0601192A RID: 71978 RVA: 0x006D115C File Offset: 0x006CF35C
		public bool IsInUse()
		{
			bool flag = false;
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			foreach (SPWebApplication spwebApplication in localOrThrow.Services.GetValue<SPWebService>(string.Empty).WebApplications)
			{
				foreach (SPIisSettings spiisSettings in spwebApplication.IisSettings.Values)
				{
					if (spiisSettings.GetTrustedAuthenticationProvider(this.Name) != null)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				foreach (SPClaimProviderDefinition spclaimProviderDefinition in local.ClaimProviders)
				{
					SPTrustedClaimProviderDefinition sptrustedClaimProviderDefinition;
					if ((sptrustedClaimProviderDefinition = spclaimProviderDefinition as SPTrustedClaimProviderDefinition) != null && sptrustedClaimProviderDefinition.TrustedLoginProviderName != null && string.Equals(this.Name, sptrustedClaimProviderDefinition.TrustedLoginProviderName, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601192B RID: 71979 RVA: 0x006D128C File Offset: 0x006CF48C
		public override void Delete()
		{
			if (this.IsInUse())
			{
				throw new InvalidOperationException(SPResource.GetString("TrustedProviderCannotDeleteIsInUse", new object[0]));
			}
			base.Delete();
		}

		// Token: 0x0601192C RID: 71980 RVA: 0x006D12B4 File Offset: 0x006CF4B4
		public override void Update()
		{
			base.Update();
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			local.Update();
		}

		// Token: 0x0601192D RID: 71981 RVA: 0x006D12D4 File Offset: 0x006CF4D4
		public void AddCustomClaimProvider(SPClaimProviderDefinitionArguments arguments)
		{
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			SPClaimProviderDefinition spclaimProviderDefinition = null;
			try
			{
				spclaimProviderDefinition = new SPClaimProviderDefinition(arguments);
				if (!spclaimProviderDefinition.IsValid)
				{
					spclaimProviderDefinition = null;
				}
			}
			catch (SPClaimProviderException)
			{
				spclaimProviderDefinition = null;
			}
			catch (MissingMethodException)
			{
				spclaimProviderDefinition = null;
			}
			if (spclaimProviderDefinition == null)
			{
				spclaimProviderDefinition = new SPTrustedClaimProviderDefinition(arguments, this);
			}
			if (spclaimProviderDefinition != null)
			{
				spclaimProviderDefinition.IsUsedByDefault = false;
				spclaimProviderDefinition.IsVisible = true;
				spclaimProviderDefinition.IsEnabled = true;
				this.m_ClaimProviderName = spclaimProviderDefinition.ClaimProvider.Name;
				this.m_ClaimProvider = null;
				local.AddClaimProvider(spclaimProviderDefinition);
				local.Update();
			}
			this.Update();
		}

		// Token: 0x0400B8D1 RID: 47313
		[Persisted]
		private Uri m_ProviderUri;

		// Token: 0x0400B8D2 RID: 47314
		[Persisted]
		private Uri m_ProviderSignOutUri;

		// Token: 0x0400B8D3 RID: 47315
		[Persisted]
		private string m_ProviderRealm;

		// Token: 0x0400B8D4 RID: 47316
		[Persisted]
		private Dictionary<Uri, string> m_ProviderRealms;

		// Token: 0x0400B8D5 RID: 47317
		[Persisted]
		private bool m_UseWReplyParameter;

		// Token: 0x0400B8D6 RID: 47318
		[Persisted]
		private bool m_UseWHomeRealmParameter;

		// Token: 0x0400B8D7 RID: 47319
		[Persisted]
		private string m_ClaimProviderName;

		// Token: 0x0400B8D8 RID: 47320
		private SPClaimProvider m_ClaimProvider;

		// Token: 0x0400B8D9 RID: 47321
		[Persisted]
		private string m_GroupClaimType;
	}
}
