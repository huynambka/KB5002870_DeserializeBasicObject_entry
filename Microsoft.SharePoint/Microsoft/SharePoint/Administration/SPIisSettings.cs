using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Web.Configuration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000774 RID: 1908
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPIisSettings : SPAutoSerializingObject
	{
		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x06004A67 RID: 19047 RVA: 0x0024550F File Offset: 0x0024370F
		// (set) Token: 0x06004A68 RID: 19048 RVA: 0x00245518 File Offset: 0x00243718
		internal bool ClaimsAuthenticationEnabled
		{
			get
			{
				return this.m_ClaimsAuthenticationEnabled;
			}
			set
			{
				if (value != this.m_ClaimsAuthenticationEnabled)
				{
					this.m_ClaimsAuthenticationEnabled = value;
					if (this.m_ClaimsAuthenticationEnabled)
					{
						SPAuthenticationProvider spauthenticationProvider;
						if (this.m_AuthMode == AuthenticationMode.Forms)
						{
							SPFormsAuthenticationProvider spformsAuthenticationProvider = new SPFormsAuthenticationProvider(this.m_MembershipProvider, this.m_RoleManager);
							spauthenticationProvider = spformsAuthenticationProvider;
						}
						else
						{
							spauthenticationProvider = new SPWindowsAuthenticationProvider
							{
								AllowAnonymous = this.AllowAnonymous,
								UseBasicAuthentication = this.UseBasicAuthentication,
								DisableKerberos = this.DisableKerberos,
								UseWindowsIntegratedAuthentication = this.UseWindowsIntegratedAuthentication
							};
						}
						this.m_AuthMode = AuthenticationMode.Forms;
						this.m_MembershipProvider = "i";
						this.m_RoleManager = "c";
						this.m_ClaimAuthenticationProviders = new Collection<SPAuthenticationProvider>();
						this.m_ClaimProviders = new Collection<string>();
						this.AddClaimsAuthenticationProvider(spauthenticationProvider);
						return;
					}
					SPWindowsAuthenticationProvider spwindowsAuthenticationProvider = null;
					if (this.UseWindowsClaimsAuthenticationProvider)
					{
						spwindowsAuthenticationProvider = this.WindowsClaimsAuthenticationProvider;
					}
					this.AuthenticationMode = AuthenticationMode.Windows;
					this.m_MembershipProvider = null;
					this.m_RoleManager = null;
					this.m_ClaimAuthenticationProviders = null;
					this.m_ClaimProviders = null;
					if (spwindowsAuthenticationProvider != null)
					{
						this.AllowAnonymous = spwindowsAuthenticationProvider.AllowAnonymous;
						this.UseBasicAuthentication = spwindowsAuthenticationProvider.UseBasicAuthentication;
						this.DisableKerberos = spwindowsAuthenticationProvider.DisableKerberos;
						this.UseWindowsIntegratedAuthentication = spwindowsAuthenticationProvider.UseWindowsIntegratedAuthentication;
					}
				}
			}
		}

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x06004A69 RID: 19049 RVA: 0x0024563E File Offset: 0x0024383E
		internal string MembershipProviderName
		{
			get
			{
				return this.m_MembershipProvider;
			}
		}

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x06004A6A RID: 19050 RVA: 0x00245646 File Offset: 0x00243846
		internal string RoleManagerName
		{
			get
			{
				return this.m_RoleManager;
			}
		}

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x06004A6B RID: 19051 RVA: 0x002457EC File Offset: 0x002439EC
		internal IEnumerable<string> TrustedClaimsAuthenticationProviderNames
		{
			get
			{
				foreach (SPAuthenticationProvider spauthenticationProvider in this.GetClaimsAuthenticationProviders(typeof(SPTrustedAuthenticationProvider)))
				{
					SPTrustedAuthenticationProvider provider = (SPTrustedAuthenticationProvider)spauthenticationProvider;
					yield return provider.LoginProviderName;
				}
				yield break;
			}
		}

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x06004A6C RID: 19052 RVA: 0x002459A8 File Offset: 0x00243BA8
		internal IEnumerable<SPTrustedLoginProvider> TrustedClaimsAuthenticationProviders
		{
			get
			{
				foreach (SPAuthenticationProvider spauthenticationProvider in this.GetClaimsAuthenticationProviders(typeof(SPTrustedAuthenticationProvider)))
				{
					SPTrustedAuthenticationProvider provider = (SPTrustedAuthenticationProvider)spauthenticationProvider;
					yield return provider.LoginProvider;
				}
				yield break;
			}
		}

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x06004A6D RID: 19053 RVA: 0x002459C5 File Offset: 0x00243BC5
		internal bool IsAnonymousOnly
		{
			get
			{
				return this.AllowAnonymous && this.m_ClaimsAuthenticationEnabled && (this.m_ClaimAuthenticationProviders == null || this.m_ClaimAuthenticationProviders.Count == 0);
			}
		}

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x06004A6E RID: 19054 RVA: 0x002459F1 File Offset: 0x00243BF1
		internal Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x06004A6F RID: 19055 RVA: 0x00245A00 File Offset: 0x00243C00
		internal Uri GetClaimsAuthenticationLoginRedirectionUrl(bool skipMultilogonPage)
		{
			if (!this.m_ClaimsAuthenticationEnabled)
			{
				throw new InvalidOperationException();
			}
			Uri uri = this.ClaimsAuthenticationRedirectionUrl;
			if (null == uri && this.m_ClaimAuthenticationProviders != null)
			{
				if (this.m_ClaimAuthenticationProviders.Count == 1)
				{
					uri = this.m_ClaimAuthenticationProviders[0].AuthenticationRedirectionUrl;
				}
				else if (!skipMultilogonPage)
				{
					uri = new Uri("/_login/default.aspx", UriKind.Relative);
				}
			}
			return uri;
		}

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x06004A70 RID: 19056 RVA: 0x00245A65 File Offset: 0x00243C65
		// (set) Token: 0x06004A71 RID: 19057 RVA: 0x00245A6D File Offset: 0x00243C6D
		public AuthenticationMode AuthenticationMode
		{
			get
			{
				return this.m_AuthMode;
			}
			set
			{
				if (this.UseClaimsAuthentication && AuthenticationMode.Forms != value)
				{
					throw new InvalidOperationException();
				}
				if (this.m_AuthMode != value)
				{
					this.Details["AuthenticationMode"] = Convert.ToString(value);
					this.m_AuthMode = value;
				}
			}
		}

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x06004A72 RID: 19058 RVA: 0x00245AAC File Offset: 0x00243CAC
		// (set) Token: 0x06004A73 RID: 19059 RVA: 0x00245AB4 File Offset: 0x00243CB4
		[Obsolete("Use of forms based authentication has been moved to claims authentication only.", false)]
		public string MembershipProvider
		{
			get
			{
				return this.m_MembershipProvider;
			}
			set
			{
				if (AuthenticationMode.Windows == this.AuthenticationMode)
				{
					if (value != null)
					{
						throw new ArgumentException();
					}
				}
				else
				{
					SPIisSettings.ValidateProviderName(value);
				}
				this.m_MembershipProvider = value;
			}
		}

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x06004A74 RID: 19060 RVA: 0x00245AD5 File Offset: 0x00243CD5
		// (set) Token: 0x06004A75 RID: 19061 RVA: 0x00245ADD File Offset: 0x00243CDD
		[Obsolete("Use of forms based authentication has been moved to claims authentication only.", false)]
		public string RoleManager
		{
			get
			{
				return this.m_RoleManager;
			}
			set
			{
				if (AuthenticationMode.Windows == this.AuthenticationMode)
				{
					if (value != null)
					{
						throw new ArgumentException();
					}
				}
				else if (!string.IsNullOrEmpty(value))
				{
					SPIisSettings.ValidateProviderName(value);
				}
				this.m_RoleManager = value;
			}
		}

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x06004A76 RID: 19062 RVA: 0x00245B06 File Offset: 0x00243D06
		// (set) Token: 0x06004A77 RID: 19063 RVA: 0x00245B0E File Offset: 0x00243D0E
		public bool AllowAnonymous
		{
			get
			{
				return this.m_AllowAnonymous;
			}
			set
			{
				if (this.m_AllowAnonymous != value)
				{
					this.m_bSecurityPolicyChanged = true;
					this.Details["AllowAnonymous"] = Convert.ToString(value);
					this.m_AllowAnonymous = value;
				}
			}
		}

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x06004A78 RID: 19064 RVA: 0x00245B3D File Offset: 0x00243D3D
		internal bool SecurityPolicyChanged
		{
			get
			{
				return this.m_bSecurityPolicyChanged;
			}
		}

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x06004A79 RID: 19065 RVA: 0x00245B45 File Offset: 0x00243D45
		// (set) Token: 0x06004A7A RID: 19066 RVA: 0x00245B4D File Offset: 0x00243D4D
		public bool EnableClientIntegration
		{
			get
			{
				return this.m_EnableClientIntegration;
			}
			set
			{
				if (this.m_EnableClientIntegration != value)
				{
					this.Details["EnableClientIntegration"] = Convert.ToString(value);
					this.m_EnableClientIntegration = value;
				}
			}
		}

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06004A7B RID: 19067 RVA: 0x00245B75 File Offset: 0x00243D75
		public Collection<SPServerBinding> ServerBindings
		{
			get
			{
				return this.m_ServerBindings;
			}
		}

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06004A7C RID: 19068 RVA: 0x00245B7D File Offset: 0x00243D7D
		public Collection<SPSecureBinding> SecureBindings
		{
			get
			{
				return this.m_SecureBindings;
			}
		}

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x06004A7D RID: 19069 RVA: 0x00245B88 File Offset: 0x00243D88
		// (set) Token: 0x06004A7E RID: 19070 RVA: 0x00245BB5 File Offset: 0x00243DB5
		public bool UseWindowsIntegratedAuthentication
		{
			get
			{
				bool flag;
				if (this.UseWindowsClaimsAuthenticationProvider)
				{
					flag = this.WindowsClaimsAuthenticationProvider.UseWindowsIntegratedAuthentication;
				}
				else
				{
					flag = this.m_UseIntegratedAuthentication;
				}
				return flag;
			}
			set
			{
				if (this.UseWindowsIntegratedAuthentication != value)
				{
					this.Details["UseWindowsIntegratedAuthentication"] = Convert.ToString(value);
					if (this.UseWindowsClaimsAuthenticationProvider)
					{
						this.WindowsClaimsAuthenticationProvider.UseWindowsIntegratedAuthentication = value;
						return;
					}
					this.m_UseIntegratedAuthentication = value;
				}
			}
		}

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x06004A7F RID: 19071 RVA: 0x00245BF4 File Offset: 0x00243DF4
		// (set) Token: 0x06004A80 RID: 19072 RVA: 0x00245C21 File Offset: 0x00243E21
		public bool UseBasicAuthentication
		{
			get
			{
				bool flag;
				if (this.UseWindowsClaimsAuthenticationProvider)
				{
					flag = this.WindowsClaimsAuthenticationProvider.UseBasicAuthentication;
				}
				else
				{
					flag = this.m_UseBasicAuthentication;
				}
				return flag;
			}
			set
			{
				if (this.UseBasicAuthentication != value)
				{
					this.Details["UseBasicAuthentication"] = Convert.ToString(value);
					if (this.UseWindowsClaimsAuthenticationProvider)
					{
						this.WindowsClaimsAuthenticationProvider.UseBasicAuthentication = value;
						return;
					}
					this.m_UseBasicAuthentication = value;
				}
			}
		}

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x06004A81 RID: 19073 RVA: 0x00245C60 File Offset: 0x00243E60
		// (set) Token: 0x06004A82 RID: 19074 RVA: 0x00245C8D File Offset: 0x00243E8D
		public bool DisableKerberos
		{
			get
			{
				bool flag;
				if (this.UseWindowsClaimsAuthenticationProvider)
				{
					flag = this.WindowsClaimsAuthenticationProvider.DisableKerberos;
				}
				else
				{
					flag = this.m_DisableKerberos;
				}
				return flag;
			}
			set
			{
				if (this.DisableKerberos != value)
				{
					this.Details["DisableKerberos"] = Convert.ToString(value);
					if (this.UseWindowsClaimsAuthenticationProvider)
					{
						this.WindowsClaimsAuthenticationProvider.DisableKerberos = value;
						return;
					}
					this.m_DisableKerberos = value;
				}
			}
		}

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x06004A83 RID: 19075 RVA: 0x00245CCC File Offset: 0x00243ECC
		internal SPIisVirtualDirectory.AuthorizationFlags AuthorizationFlags
		{
			get
			{
				SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = (SPIisVirtualDirectory.AuthorizationFlags)0;
				if (this.UseWindowsClaimsAuthenticationProvider)
				{
					authorizationFlags |= this.WindowsClaimsAuthenticationProvider.AuthorizationFlags;
				}
				else if (this.AuthenticationMode == AuthenticationMode.Windows)
				{
					if (this.m_UseIntegratedAuthentication)
					{
						authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.NTLM;
					}
					if (this.m_UseBasicAuthentication)
					{
						authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Basic;
					}
					if (this.m_AllowAnonymous)
					{
						authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
					}
				}
				else
				{
					authorizationFlags = SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
				}
				if (this.m_ClaimsAuthenticationEnabled)
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
				}
				return authorizationFlags;
			}
		}

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x06004A84 RID: 19076 RVA: 0x00245D31 File Offset: 0x00243F31
		public string ServerComment
		{
			get
			{
				return this.m_ServerComment;
			}
		}

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06004A85 RID: 19077 RVA: 0x00245D3C File Offset: 0x00243F3C
		// (set) Token: 0x06004A86 RID: 19078 RVA: 0x00245D80 File Offset: 0x00243F80
		public DirectoryInfo Path
		{
			get
			{
				new FileIOPermission(FileIOPermissionAccess.Read, this.m_Path).Assert();
				DirectoryInfo directoryInfo;
				try
				{
					directoryInfo = new DirectoryInfo(this.m_Path);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				return directoryInfo;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.m_Path = value.ToString();
			}
		}

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06004A87 RID: 19079 RVA: 0x00245D97 File Offset: 0x00243F97
		// (set) Token: 0x06004A88 RID: 19080 RVA: 0x00245D9F File Offset: 0x00243F9F
		public int PreferredInstanceId
		{
			get
			{
				return this.m_PreferredInstanceId;
			}
			set
			{
				this.m_PreferredInstanceId = value;
			}
		}

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06004A89 RID: 19081 RVA: 0x00245DA8 File Offset: 0x00243FA8
		public bool UseClaimsAuthentication
		{
			get
			{
				return this.m_ClaimsAuthenticationEnabled;
			}
		}

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06004A8A RID: 19082 RVA: 0x00245DB0 File Offset: 0x00243FB0
		// (set) Token: 0x06004A8B RID: 19083 RVA: 0x00245DDE File Offset: 0x00243FDE
		public Uri ClaimsAuthenticationRedirectionUrl
		{
			get
			{
				Uri uri;
				if (string.IsNullOrEmpty(this.m_ClaimsAuthenticationRedirectionUrl))
				{
					uri = null;
				}
				else
				{
					uri = new Uri(this.m_ClaimsAuthenticationRedirectionUrl, UriKind.RelativeOrAbsolute);
				}
				return uri;
			}
			set
			{
				if (!this.UseClaimsAuthentication)
				{
					throw new ArgumentException(null, "value");
				}
				if (null == value)
				{
					this.m_ClaimsAuthenticationRedirectionUrl = null;
					return;
				}
				this.m_ClaimsAuthenticationRedirectionUrl = value.ToString();
			}
		}

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06004A8C RID: 19084 RVA: 0x00245E11 File Offset: 0x00244011
		public bool UseFormsClaimsAuthenticationProvider
		{
			get
			{
				return this.m_ClaimsAuthenticationEnabled && this.HasClaimsAuthenticationProvider(typeof(SPFormsAuthenticationProvider));
			}
		}

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06004A8D RID: 19085 RVA: 0x00245E30 File Offset: 0x00244030
		internal bool OnlyUseFormsClaimsAuthenticationProvider
		{
			get
			{
				return this.UseFormsClaimsAuthenticationProvider && this.m_ClaimAuthenticationProviders.Count == 1;
			}
		}

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06004A8E RID: 19086 RVA: 0x00245E58 File Offset: 0x00244058
		public SPFormsAuthenticationProvider FormsClaimsAuthenticationProvider
		{
			get
			{
				return (SPFormsAuthenticationProvider)this.GetClaimsAuthenticationProvider(typeof(SPFormsAuthenticationProvider));
			}
		}

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06004A8F RID: 19087 RVA: 0x00245E6F File Offset: 0x0024406F
		public bool UseTrustedClaimsAuthenticationProvider
		{
			get
			{
				return this.m_ClaimsAuthenticationEnabled && this.HasClaimsAuthenticationProvider(typeof(SPTrustedAuthenticationProvider));
			}
		}

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x06004A90 RID: 19088 RVA: 0x00245E8C File Offset: 0x0024408C
		internal bool OnlyUseTrustedClaimsAuthenticationProvider
		{
			get
			{
				bool flag = false;
				if (this.m_ClaimAuthenticationProviders != null && this.m_ClaimsAuthenticationEnabled)
				{
					foreach (SPAuthenticationProvider spauthenticationProvider in this.m_ClaimAuthenticationProviders)
					{
						if (spauthenticationProvider.GetType() == typeof(SPWindowsAuthenticationProvider))
						{
							flag = false;
							break;
						}
						if (spauthenticationProvider.GetType() == typeof(SPFormsAuthenticationProvider))
						{
							flag = false;
							break;
						}
						if (spauthenticationProvider.GetType() == typeof(SPTrustedAuthenticationProvider))
						{
							flag = true;
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x06004A91 RID: 19089 RVA: 0x00245F38 File Offset: 0x00244138
		internal bool UseSingleTrustedClaimsAuthenticationProvider
		{
			get
			{
				bool flag = false;
				if (this.UseTrustedClaimsAuthenticationProvider)
				{
					int num = 0;
					flag = true;
					foreach (SPAuthenticationProvider spauthenticationProvider in this.GetClaimsAuthenticationProviders(typeof(SPTrustedAuthenticationProvider)))
					{
						SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = (SPTrustedAuthenticationProvider)spauthenticationProvider;
						num++;
						if (num > 1)
						{
							flag = false;
							break;
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x06004A92 RID: 19090 RVA: 0x00245FA8 File Offset: 0x002441A8
		internal SPTrustedAuthenticationProvider SingleTrustedClaimsAuthenticationProvider
		{
			get
			{
				SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = null;
				int num = 0;
				foreach (SPAuthenticationProvider spauthenticationProvider in this.GetClaimsAuthenticationProviders(typeof(SPTrustedAuthenticationProvider)))
				{
					SPTrustedAuthenticationProvider sptrustedAuthenticationProvider2 = (SPTrustedAuthenticationProvider)spauthenticationProvider;
					num++;
					sptrustedAuthenticationProvider = sptrustedAuthenticationProvider2;
					if (num > 1)
					{
						sptrustedAuthenticationProvider = null;
						break;
					}
				}
				return sptrustedAuthenticationProvider;
			}
		}

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x06004A93 RID: 19091 RVA: 0x00246010 File Offset: 0x00244210
		public bool UseWindowsClaimsAuthenticationProvider
		{
			get
			{
				return this.m_ClaimsAuthenticationEnabled && this.HasClaimsAuthenticationProvider(typeof(SPWindowsAuthenticationProvider));
			}
		}

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x06004A94 RID: 19092 RVA: 0x0024602C File Offset: 0x0024422C
		public bool OnlyUseWindowsClaimsAuthenticationProvider
		{
			get
			{
				return this.UseWindowsClaimsAuthenticationProvider && this.m_ClaimAuthenticationProviders.Count == 1;
			}
		}

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x06004A95 RID: 19093 RVA: 0x00246054 File Offset: 0x00244254
		public SPWindowsAuthenticationProvider WindowsClaimsAuthenticationProvider
		{
			get
			{
				return (SPWindowsAuthenticationProvider)this.GetClaimsAuthenticationProvider(typeof(SPWindowsAuthenticationProvider));
			}
		}

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x06004A96 RID: 19094 RVA: 0x0024606B File Offset: 0x0024426B
		public IEnumerable<SPAuthenticationProvider> ClaimsAuthenticationProviders
		{
			get
			{
				return this.m_ClaimAuthenticationProviders;
			}
		}

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x06004A97 RID: 19095 RVA: 0x00246073 File Offset: 0x00244273
		// (set) Token: 0x06004A98 RID: 19096 RVA: 0x0024607C File Offset: 0x0024427C
		public IEnumerable<string> ClaimsProviders
		{
			get
			{
				return this.m_ClaimProviders;
			}
			set
			{
				this.m_ClaimProviders = new Collection<string>();
				if (value != null)
				{
					foreach (string text in value)
					{
						this.m_ClaimProviders.Add(text);
					}
				}
			}
		}

		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x06004A99 RID: 19097 RVA: 0x002460D8 File Offset: 0x002442D8
		// (set) Token: 0x06004A9A RID: 19098 RVA: 0x002460E0 File Offset: 0x002442E0
		public bool ClientObjectModelRequiresUseRemoteAPIsPermission
		{
			get
			{
				return this.m_ClientObjectModelRequiresUseRemoteAPIsPermission;
			}
			set
			{
				if (this.m_ClientObjectModelRequiresUseRemoteAPIsPermission != value)
				{
					this.Details["ClientObjectModelRequiresUseRemoteAPIsPermission"] = Convert.ToString(value);
					this.m_ClientObjectModelRequiresUseRemoteAPIsPermission = value;
				}
			}
		}

		// Token: 0x06004A9B RID: 19099 RVA: 0x00246108 File Offset: 0x00244308
		public static void ValidateProviderName(string name)
		{
			if (string.IsNullOrEmpty(name) || name.Length > 50 || name.IndexOf(':') >= 0 || name.Equals("c", StringComparison.OrdinalIgnoreCase) || name.Equals("i", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x06004A9C RID: 19100 RVA: 0x00246154 File Offset: 0x00244354
		internal void UpdateServerComment(string s)
		{
			this.m_ServerComment = s;
		}

		// Token: 0x06004A9D RID: 19101 RVA: 0x00246160 File Offset: 0x00244360
		internal void CopyFrom(SPIisSettings settings)
		{
			this.AllowAnonymous = settings.AllowAnonymous;
			this.ClientObjectModelRequiresUseRemoteAPIsPermission = settings.ClientObjectModelRequiresUseRemoteAPIsPermission;
			this.ClaimsAuthenticationEnabled = settings.ClaimsAuthenticationEnabled;
			this.m_ClaimAuthenticationProviders = null;
			this.m_ClaimProviders = null;
			if (this.UseClaimsAuthentication)
			{
				this.m_ClaimAuthenticationProviders = new Collection<SPAuthenticationProvider>();
				foreach (SPAuthenticationProvider spauthenticationProvider in settings.ClaimsAuthenticationProviders)
				{
					this.m_ClaimAuthenticationProviders.Add(spauthenticationProvider);
				}
				this.m_ClaimProviders = new Collection<string>();
				foreach (string text in settings.ClaimsProviders)
				{
					this.m_ClaimProviders.Add(text);
				}
			}
			this.AuthenticationMode = settings.AuthenticationMode;
			if (AuthenticationMode.Windows == this.AuthenticationMode)
			{
				this.UseBasicAuthentication = settings.UseBasicAuthentication;
				this.UseWindowsIntegratedAuthentication = settings.UseWindowsIntegratedAuthentication;
				if (this.UseWindowsIntegratedAuthentication)
				{
					this.DisableKerberos = settings.DisableKerberos;
				}
			}
			this.m_MembershipProvider = settings.MembershipProviderName;
			this.m_RoleManager = settings.RoleManagerName;
			if (this.UseClaimsAuthentication)
			{
				this.ClaimsAuthenticationRedirectionUrl = settings.ClaimsAuthenticationRedirectionUrl;
			}
			this.EnableClientIntegration = settings.EnableClientIntegration;
			this.Details.Clear();
			foreach (string text2 in settings.Details.Keys)
			{
				this.Details[text2] = settings.Details[text2];
			}
		}

		// Token: 0x06004A9E RID: 19102 RVA: 0x00246328 File Offset: 0x00244528
		public void AddClaimsAuthenticationProvider(SPAuthenticationProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (this.m_ClaimAuthenticationProviders == null)
			{
				throw new ArgumentException(null, "provider");
			}
			if (this.m_ClaimAuthenticationProviders.Contains(provider, provider.EqualityComparer))
			{
				throw new ArgumentException(null, "provider");
			}
			this.m_ClaimAuthenticationProviders.Add(provider);
		}

		// Token: 0x06004A9F RID: 19103 RVA: 0x00246384 File Offset: 0x00244584
		public void DeleteClaimsAuthenticationProvider(SPAuthenticationProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (this.m_ClaimAuthenticationProviders == null)
			{
				throw new ArgumentException(null, "provider");
			}
			if (this.m_ClaimAuthenticationProviders.Count == 1)
			{
				throw new ArgumentException(null, "provider");
			}
			this.m_ClaimAuthenticationProviders.Remove(provider);
		}

		// Token: 0x06004AA0 RID: 19104 RVA: 0x002463DA File Offset: 0x002445DA
		public Uri GetClaimsAuthenticationLoginRedirectionUrl()
		{
			return this.GetClaimsAuthenticationLoginRedirectionUrl(false);
		}

		// Token: 0x06004AA1 RID: 19105 RVA: 0x002463EC File Offset: 0x002445EC
		public SPIisSettings()
		{
		}

		// Token: 0x06004AA2 RID: 19106 RVA: 0x0024644C File Offset: 0x0024464C
		public SPIisSettings(string serverComment, bool allowAnonymous, bool disableKerberos, SPServerBinding serverBinding, SPSecureBinding secureBinding, DirectoryInfo path)
		{
			if (serverComment == null)
			{
				throw new ArgumentNullException("serverComment");
			}
			this.m_AllowAnonymous = allowAnonymous;
			this.m_DisableKerberos = disableKerberos;
			this.m_ServerBindings = new Collection<SPServerBinding>();
			if (serverBinding != null)
			{
				this.m_ServerBindings.Add(serverBinding);
			}
			this.m_SecureBindings = new Collection<SPSecureBinding>();
			if (secureBinding != null)
			{
				this.m_SecureBindings.Add(secureBinding);
			}
			this.m_ServerComment = serverComment;
			if (path == null)
			{
				this.m_Path = SPAdministrationServiceUtilities.VdirPath;
				if (serverBinding != null)
				{
					this.m_Path = this.m_Path + serverBinding.HostHeader + serverBinding.Port;
				}
				else if (secureBinding != null)
				{
					this.m_Path = this.m_Path + secureBinding.HostHeader + secureBinding.Port;
				}
				if (Directory.Exists(this.m_Path))
				{
					if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
					{
						ULS.SendTraceTag(4318926U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPIisSettings: In IIS Blast mode, using existing directory '{0}'.", new object[] { this.m_Path });
						return;
					}
					string text = this.m_Path + ".backup." + Guid.NewGuid();
					ULS.SendTraceTag(4318927U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPIisSettings: Directory '{0}' exists, renaming to '{1}' and will use directory '{0}'.", new object[] { this.m_Path, text });
					Directory.Move(this.m_Path, text);
					return;
				}
			}
			else
			{
				this.m_Path = path.FullName;
			}
		}

		// Token: 0x06004AA3 RID: 19107 RVA: 0x00246604 File Offset: 0x00244804
		public static SPIisSettings CreateFromExistingWebSite(string serverComment)
		{
			int num;
			if (!SPIisWebSite.LookupByServerComment(serverComment, out num))
			{
				throw new ArgumentException(SPResource.GetString("IisWebSiteDoesNotExist", new object[] { serverComment }));
			}
			SPIisSettings spiisSettings;
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
			{
				spiisSettings = SPIisSettings.CreateFromExistingWebSite(spiisWebSite);
			}
			return spiisSettings;
		}

		// Token: 0x06004AA4 RID: 19108 RVA: 0x00246664 File Offset: 0x00244864
		internal static SPIisSettings CreateFromExistingWebSite(SPIisWebSite site)
		{
			SPIisSettings spiisSettings2;
			using (SPIisVirtualDirectory rootVirtualDirectory = site.RootVirtualDirectory)
			{
				SPIisSettings spiisSettings = new SPIisSettings(site.ServerComment, false, false, null, null, rootVirtualDirectory.Path);
				spiisSettings.PreferredInstanceId = site.InstanceId;
				foreach (string text in site.ServerBindings)
				{
					spiisSettings.ServerBindings.Add(new SPServerBinding(text));
				}
				foreach (string text2 in site.SecureBindings)
				{
					spiisSettings.SecureBindings.Add(new SPSecureBinding(text2));
				}
				if ((rootVirtualDirectory.AuthorizationProtocols & SPIisVirtualDirectory.AuthorizationFlags.NTLM) != (SPIisVirtualDirectory.AuthorizationFlags)0 || rootVirtualDirectory.AuthorizationProtocols == (SPIisVirtualDirectory.AuthorizationFlags)0)
				{
					spiisSettings.UseWindowsIntegratedAuthentication = true;
				}
				else
				{
					spiisSettings.UseWindowsIntegratedAuthentication = false;
				}
				if ((rootVirtualDirectory.AuthorizationProtocols & SPIisVirtualDirectory.AuthorizationFlags.Basic) != (SPIisVirtualDirectory.AuthorizationFlags)0)
				{
					spiisSettings.UseBasicAuthentication = true;
				}
				else
				{
					spiisSettings.UseBasicAuthentication = false;
				}
				if ((rootVirtualDirectory.AuthorizationProtocols & SPIisVirtualDirectory.AuthorizationFlags.Anonymous) != (SPIisVirtualDirectory.AuthorizationFlags)0)
				{
					spiisSettings.AllowAnonymous = true;
				}
				else
				{
					spiisSettings.AllowAnonymous = false;
				}
				string authenticationProviders = rootVirtualDirectory.AuthenticationProviders;
				if (authenticationProviders.Equals("NTLM", StringComparison.InvariantCultureIgnoreCase))
				{
					spiisSettings.m_DisableKerberos = true;
				}
				spiisSettings2 = spiisSettings;
			}
			return spiisSettings2;
		}

		// Token: 0x06004AA5 RID: 19109 RVA: 0x00246798 File Offset: 0x00244998
		internal SPAuthenticationProvider GetClaimsAuthenticationProvider(Type type)
		{
			SPAuthenticationProvider spauthenticationProvider = null;
			if (this.m_ClaimAuthenticationProviders != null)
			{
				foreach (SPAuthenticationProvider spauthenticationProvider2 in this.m_ClaimAuthenticationProviders)
				{
					if (spauthenticationProvider2.GetType() == type)
					{
						spauthenticationProvider = spauthenticationProvider2;
						break;
					}
				}
			}
			return spauthenticationProvider;
		}

		// Token: 0x06004AA6 RID: 19110 RVA: 0x002467FC File Offset: 0x002449FC
		internal SPAuthenticationProvider GetClaimsAuthenticationProvider(string name)
		{
			SPAuthenticationProvider spauthenticationProvider = null;
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (this.m_ClaimAuthenticationProviders == null)
			{
				throw new ArgumentException(null, "name");
			}
			foreach (SPAuthenticationProvider spauthenticationProvider2 in this.m_ClaimAuthenticationProviders)
			{
				if (string.Equals(name, spauthenticationProvider2.Name, StringComparison.OrdinalIgnoreCase))
				{
					spauthenticationProvider = spauthenticationProvider2;
					break;
				}
			}
			return spauthenticationProvider;
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x00246A54 File Offset: 0x00244C54
		internal IEnumerable<SPAuthenticationProvider> GetClaimsAuthenticationProviders(Type type)
		{
			if (null == type)
			{
				throw new ArgumentNullException("type");
			}
			if (this.m_ClaimAuthenticationProviders != null)
			{
				foreach (SPAuthenticationProvider provider in this.m_ClaimAuthenticationProviders)
				{
					if (provider.GetType() == type)
					{
						yield return provider;
					}
				}
			}
			yield break;
		}

		// Token: 0x06004AA8 RID: 19112 RVA: 0x00246A78 File Offset: 0x00244C78
		internal SPTrustedAuthenticationProvider GetTrustedAuthenticationProvider(string trustedLoginProviderName)
		{
			SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = null;
			if (trustedLoginProviderName == null)
			{
				throw new ArgumentNullException("trustedLoginProviderName");
			}
			if (this.m_ClaimAuthenticationProviders != null)
			{
				foreach (SPAuthenticationProvider spauthenticationProvider in this.m_ClaimAuthenticationProviders)
				{
					sptrustedAuthenticationProvider = spauthenticationProvider as SPTrustedAuthenticationProvider;
					if (sptrustedAuthenticationProvider != null && string.Equals(trustedLoginProviderName, sptrustedAuthenticationProvider.LoginProviderName, StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					sptrustedAuthenticationProvider = null;
				}
			}
			return sptrustedAuthenticationProvider;
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x00246AF4 File Offset: 0x00244CF4
		public void ReplaceClaimsAuthenticationProviders(IEnumerable<SPAuthenticationProvider> providers)
		{
			if (providers == null)
			{
				throw new ArgumentNullException("providers");
			}
			if (providers.Count<SPAuthenticationProvider>() == 0 && !this.AllowAnonymous)
			{
				throw new ArgumentException(null, "providers");
			}
			Collection<SPAuthenticationProvider> claimAuthenticationProviders = this.m_ClaimAuthenticationProviders;
			try
			{
				this.m_ClaimAuthenticationProviders = new Collection<SPAuthenticationProvider>();
				foreach (SPAuthenticationProvider spauthenticationProvider in providers)
				{
					this.AddClaimsAuthenticationProvider(spauthenticationProvider);
				}
			}
			catch
			{
				this.m_ClaimAuthenticationProviders = claimAuthenticationProviders;
				throw;
			}
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x00246B90 File Offset: 0x00244D90
		internal bool IsClaimProviderConfigured(string claimProviderName)
		{
			if (string.IsNullOrEmpty(claimProviderName))
			{
				return false;
			}
			if (this.ClaimsAuthenticationProviders != null)
			{
				foreach (SPAuthenticationProvider spauthenticationProvider in this.ClaimsAuthenticationProviders)
				{
					if (spauthenticationProvider.ClaimProviderName == null)
					{
						SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = spauthenticationProvider as SPTrustedAuthenticationProvider;
						if (sptrustedAuthenticationProvider != null && string.Equals(claimProviderName, sptrustedAuthenticationProvider.LoginProvider.ClaimProvider.Name, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
					else if (string.Equals(claimProviderName, spauthenticationProvider.ClaimProviderName, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			if (this.ClaimsProviders != null)
			{
				foreach (string text in this.ClaimsProviders)
				{
					if (string.Equals(claimProviderName, text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x00246C84 File Offset: 0x00244E84
		private bool HasClaimsAuthenticationProvider(Type type)
		{
			bool flag = false;
			if (this.m_ClaimAuthenticationProviders != null)
			{
				foreach (SPAuthenticationProvider spauthenticationProvider in this.m_ClaimAuthenticationProviders)
				{
					if (spauthenticationProvider.GetType() == type)
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06004AAC RID: 19116 RVA: 0x00246CE8 File Offset: 0x00244EE8
		internal object MarshalForAdminService()
		{
			object[] array = new object[14];
			array[0] = this.ServerComment;
			array[1] = this.Path.ToString();
			object[] array2 = new object[this.ServerBindings.Count];
			for (int i = 0; i < this.ServerBindings.Count; i++)
			{
				array2[i] = new object[]
				{
					this.ServerBindings[i].Port,
					this.ServerBindings[i].HostHeader
				};
			}
			array[2] = array2;
			object[] array3 = new object[this.SecureBindings.Count];
			for (int j = 0; j < this.SecureBindings.Count; j++)
			{
				array3[j] = new object[]
				{
					this.SecureBindings[j].Port,
					this.SecureBindings[j].HostHeader
				};
			}
			array[3] = array3;
			array[4] = this.AllowAnonymous;
			array[5] = this.UseWindowsIntegratedAuthentication;
			array[6] = this.DisableKerberos;
			array[7] = this.UseBasicAuthentication;
			array[8] = this.PreferredInstanceId;
			array[9] = this.EnableClientIntegration;
			array[10] = this.AuthenticationMode;
			array[11] = this.UseClaimsAuthentication;
			array[12] = this.ClaimsAuthenticationRedirectionUrl;
			object[] array4 = null;
			if (this.m_ClaimAuthenticationProviders != null)
			{
				array4 = new object[this.m_ClaimAuthenticationProviders.Count];
				for (int k = 0; k < this.m_ClaimAuthenticationProviders.Count; k++)
				{
					array4[k] = this.m_ClaimAuthenticationProviders[k].MarshalForAdminService;
				}
			}
			array[13] = array4;
			return array;
		}

		// Token: 0x04002E32 RID: 11826
		private bool m_bSecurityPolicyChanged;

		// Token: 0x04002E33 RID: 11827
		[Persisted]
		private AuthenticationMode m_AuthMode = AuthenticationMode.Windows;

		// Token: 0x04002E34 RID: 11828
		[Persisted]
		private string m_MembershipProvider;

		// Token: 0x04002E35 RID: 11829
		[Persisted]
		private string m_RoleManager;

		// Token: 0x04002E36 RID: 11830
		[Persisted]
		private bool m_AllowAnonymous;

		// Token: 0x04002E37 RID: 11831
		[Persisted]
		private bool m_EnableClientIntegration = true;

		// Token: 0x04002E38 RID: 11832
		[Persisted]
		private Collection<SPServerBinding> m_ServerBindings;

		// Token: 0x04002E39 RID: 11833
		[Persisted]
		private Collection<SPSecureBinding> m_SecureBindings;

		// Token: 0x04002E3A RID: 11834
		[Persisted]
		private string m_ServerComment;

		// Token: 0x04002E3B RID: 11835
		[Persisted]
		private string m_Path;

		// Token: 0x04002E3C RID: 11836
		[Persisted]
		private bool m_UseIntegratedAuthentication = true;

		// Token: 0x04002E3D RID: 11837
		[Persisted]
		private bool m_UseBasicAuthentication;

		// Token: 0x04002E3E RID: 11838
		[Persisted]
		private bool m_DisableKerberos;

		// Token: 0x04002E3F RID: 11839
		[Persisted]
		private int m_PreferredInstanceId;

		// Token: 0x04002E40 RID: 11840
		[Persisted]
		private bool m_ClaimsAuthenticationEnabled;

		// Token: 0x04002E41 RID: 11841
		[Persisted]
		private string m_ClaimsAuthenticationRedirectionUrl;

		// Token: 0x04002E42 RID: 11842
		[Persisted]
		private Collection<SPAuthenticationProvider> m_ClaimAuthenticationProviders;

		// Token: 0x04002E43 RID: 11843
		[Persisted]
		private bool m_ClientObjectModelRequiresUseRemoteAPIsPermission = true;

		// Token: 0x04002E44 RID: 11844
		[Persisted]
		private Collection<string> m_ClaimProviders;

		// Token: 0x04002E45 RID: 11845
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x02000775 RID: 1909
		private enum MarshalIndex
		{
			// Token: 0x04002E49 RID: 11849
			ServerComment,
			// Token: 0x04002E4A RID: 11850
			Path,
			// Token: 0x04002E4B RID: 11851
			ServerBindings,
			// Token: 0x04002E4C RID: 11852
			SecureBindings,
			// Token: 0x04002E4D RID: 11853
			AllowAnonymous,
			// Token: 0x04002E4E RID: 11854
			UseIntegrated,
			// Token: 0x04002E4F RID: 11855
			DisableKerberos,
			// Token: 0x04002E50 RID: 11856
			UseBasic,
			// Token: 0x04002E51 RID: 11857
			PreferredInstanceId,
			// Token: 0x04002E52 RID: 11858
			EnableClientIntegration,
			// Token: 0x04002E53 RID: 11859
			AuthenticationMode,
			// Token: 0x04002E54 RID: 11860
			ClaimsAuthenticationMode,
			// Token: 0x04002E55 RID: 11861
			ClaimsAuthenticationUrl,
			// Token: 0x04002E56 RID: 11862
			ClaimsAuthenticationProviders,
			// Token: 0x04002E57 RID: 11863
			Count
		}

		// Token: 0x02000776 RID: 1910
		private enum BindingIndex
		{
			// Token: 0x04002E59 RID: 11865
			Port,
			// Token: 0x04002E5A RID: 11866
			HostHeader
		}
	}
}
