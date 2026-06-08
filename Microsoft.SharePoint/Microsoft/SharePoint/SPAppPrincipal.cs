using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001267 RID: 4711
	[ClientCallableType(Name = "AppPrincipal", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "a19a4c61-d4c0-4100-9d47-a04be33af6f1", ObjectIdentityPropertyName = "Microsoft.SharePoint.SPObjectFactory.GetCanonicalId", FactoryType = typeof(SPObjectFactory))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipal
	{
		// Token: 0x0600BAA2 RID: 47778 RVA: 0x004BC8BE File Offset: 0x004BAABE
		internal SPAppPrincipal(SPAppPrincipalInfo appPrincipalInfo, SPAppPrincipalIdentityProvider identityProvider, string nameIdentifier)
		{
			if (appPrincipalInfo == null)
			{
				throw new ArgumentNullException("appPrincipalInfo");
			}
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			this.m_AppPrincipalInfo = appPrincipalInfo;
			this.m_IdentityProvider = identityProvider;
			this.m_NameIdentifier = nameIdentifier;
		}

		// Token: 0x170037BE RID: 14270
		// (get) Token: 0x0600BAA3 RID: 47779 RVA: 0x004BC8FC File Offset: 0x004BAAFC
		internal SPAppPrincipalInfo AppPrincipalInfo
		{
			get
			{
				return this.m_AppPrincipalInfo;
			}
		}

		// Token: 0x170037BF RID: 14271
		// (get) Token: 0x0600BAA4 RID: 47780 RVA: 0x004BC904 File Offset: 0x004BAB04
		internal SPAppPrincipalIdentityProvider IdentityProvider
		{
			get
			{
				return this.m_IdentityProvider;
			}
		}

		// Token: 0x170037C0 RID: 14272
		// (get) Token: 0x0600BAA5 RID: 47781 RVA: 0x004BC90C File Offset: 0x004BAB0C
		[ClientCallable]
		public string NameIdentifier
		{
			get
			{
				return this.m_NameIdentifier;
			}
		}

		// Token: 0x170037C1 RID: 14273
		// (get) Token: 0x0600BAA6 RID: 47782 RVA: 0x004BC914 File Offset: 0x004BAB14
		public string EncodedNameIdentifier
		{
			get
			{
				return this.m_IdentityProvider.BuildEncodedClaimValue(this.m_NameIdentifier);
			}
		}

		// Token: 0x170037C2 RID: 14274
		// (get) Token: 0x0600BAA7 RID: 47783 RVA: 0x004BC927 File Offset: 0x004BAB27
		[ClientCallable]
		public string DisplayName
		{
			get
			{
				return this.m_AppPrincipalInfo.Title;
			}
		}

		// Token: 0x170037C3 RID: 14275
		// (get) Token: 0x0600BAA8 RID: 47784 RVA: 0x004BC934 File Offset: 0x004BAB34
		[ClientCallable]
		internal ReadOnlyCollection<string> EndpointAuthorities
		{
			get
			{
				return this.m_AppPrincipalInfo.EndpointAuthorities;
			}
		}

		// Token: 0x170037C4 RID: 14276
		// (get) Token: 0x0600BAA9 RID: 47785 RVA: 0x004BC944 File Offset: 0x004BAB44
		[ClientCallable]
		internal ReadOnlyCollection<Uri> RedirectAddresses
		{
			get
			{
				List<Uri> list = new List<Uri>();
				if (this.m_AppPrincipalInfo.RedirectUrl != null)
				{
					list.Add(this.m_AppPrincipalInfo.RedirectUrl);
				}
				return list.AsReadOnly();
			}
		}

		// Token: 0x04006DF9 RID: 28153
		private SPAppPrincipalInfo m_AppPrincipalInfo;

		// Token: 0x04006DFA RID: 28154
		private SPAppPrincipalIdentityProvider m_IdentityProvider;

		// Token: 0x04006DFB RID: 28155
		private string m_NameIdentifier;
	}
}
