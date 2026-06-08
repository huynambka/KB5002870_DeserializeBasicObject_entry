using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x0200127D RID: 4733
	internal sealed class SPAppPrincipalToken
	{
		// Token: 0x0600BB91 RID: 48017 RVA: 0x004C1450 File Offset: 0x004BF650
		private SPAppPrincipalToken(string appPrincipal, bool isHostHeaderAppPrincipal, string appPrincipalPerms)
		{
			if (string.IsNullOrEmpty(appPrincipal))
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.m_appPrincipal = appPrincipal;
			this.m_isHostHeaderAppPrincipal = isHostHeaderAppPrincipal;
			this.m_originalAppPrincipal = this.m_appPrincipal;
			this.m_originalIsHostHeaderAppPrincipal = this.m_isHostHeaderAppPrincipal;
			this.m_siteIdAppPrincipalIdDictionary = new Dictionary<Guid, int>();
			this.m_appPrincipalPerms = appPrincipalPerms;
		}

		// Token: 0x170037F8 RID: 14328
		// (get) Token: 0x0600BB92 RID: 48018 RVA: 0x004C14AE File Offset: 0x004BF6AE
		public string Name
		{
			get
			{
				return this.m_appPrincipal;
			}
		}

		// Token: 0x170037F9 RID: 14329
		// (get) Token: 0x0600BB93 RID: 48019 RVA: 0x004C14B6 File Offset: 0x004BF6B6
		public string AppPrincipalPerms
		{
			get
			{
				return this.m_appPrincipalPerms;
			}
		}

		// Token: 0x170037FA RID: 14330
		// (get) Token: 0x0600BB94 RID: 48020 RVA: 0x004C14BE File Offset: 0x004BF6BE
		internal bool IsHostHeaderAppPrincipal
		{
			get
			{
				return this.m_isHostHeaderAppPrincipal;
			}
		}

		// Token: 0x170037FB RID: 14331
		// (get) Token: 0x0600BB95 RID: 48021 RVA: 0x004C14C6 File Offset: 0x004BF6C6
		internal AppPrincipalType AppPrincipalType
		{
			get
			{
				if (!this.m_isHostHeaderAppPrincipal)
				{
					return AppPrincipalType.AppPrincipalType_AppName;
				}
				return AppPrincipalType.AppPrincipalType_HostName;
			}
		}

		// Token: 0x170037FC RID: 14332
		// (get) Token: 0x0600BB96 RID: 48022 RVA: 0x004C14D3 File Offset: 0x004BF6D3
		internal string OriginalName
		{
			get
			{
				return this.m_originalAppPrincipal;
			}
		}

		// Token: 0x170037FD RID: 14333
		// (get) Token: 0x0600BB97 RID: 48023 RVA: 0x004C14DB File Offset: 0x004BF6DB
		internal bool OriginalIsHostHeaderAppPrincipal
		{
			get
			{
				return this.m_originalIsHostHeaderAppPrincipal;
			}
		}

		// Token: 0x170037FE RID: 14334
		// (get) Token: 0x0600BB98 RID: 48024 RVA: 0x004C14E3 File Offset: 0x004BF6E3
		internal Dictionary<Guid, int> SiteIdAppPrincipalIdDictionary
		{
			get
			{
				return this.m_siteIdAppPrincipalIdDictionary;
			}
		}

		// Token: 0x0600BB99 RID: 48025 RVA: 0x004C14EB File Offset: 0x004BF6EB
		public static SPAppPrincipalToken FromAppPrincipalName(string name)
		{
			return SPAppPrincipalToken.FromAppPrincipalName(name, string.Empty);
		}

		// Token: 0x0600BB9A RID: 48026 RVA: 0x004C14F8 File Offset: 0x004BF6F8
		internal static SPAppPrincipalToken FromAppPrincipalName(string name, string appPrincipalPerms)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			name = name.ToUpperInvariant();
			return new SPAppPrincipalToken(name, false, appPrincipalPerms);
		}

		// Token: 0x0600BB9B RID: 48027 RVA: 0x004C151D File Offset: 0x004BF71D
		public static SPAppPrincipalToken FromHostHeaderName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			name = name.ToUpperInvariant();
			return new SPAppPrincipalToken(name, true, string.Empty);
		}

		// Token: 0x0600BB9C RID: 48028 RVA: 0x004C1546 File Offset: 0x004BF746
		public static SPAppPrincipalToken FromHostHeaderName(string name, string appPrincipalPerms)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			name = name.ToUpperInvariant();
			return new SPAppPrincipalToken(name, true, appPrincipalPerms);
		}

		// Token: 0x0600BB9D RID: 48029 RVA: 0x004C156C File Offset: 0x004BF76C
		internal void SetResolvedHostHeaderAppIdentifier(string appIdentifier)
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				throw new ArgumentNullException("appIdentifier");
			}
			ULS.SendTraceTag(2413123U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Set the resolved app principal name to {0}. Its original value is {1}", new object[] { appIdentifier, this.m_originalAppPrincipal });
			this.m_appPrincipal = appIdentifier.ToUpperInvariant();
			this.m_isHostHeaderAppPrincipal = false;
		}

		// Token: 0x04006E57 RID: 28247
		private Dictionary<Guid, int> m_siteIdAppPrincipalIdDictionary;

		// Token: 0x04006E58 RID: 28248
		private bool m_isHostHeaderAppPrincipal;

		// Token: 0x04006E59 RID: 28249
		private string m_appPrincipal;

		// Token: 0x04006E5A RID: 28250
		private string m_appPrincipalPerms;

		// Token: 0x04006E5B RID: 28251
		private bool m_originalIsHostHeaderAppPrincipal;

		// Token: 0x04006E5C RID: 28252
		private string m_originalAppPrincipal;
	}
}
