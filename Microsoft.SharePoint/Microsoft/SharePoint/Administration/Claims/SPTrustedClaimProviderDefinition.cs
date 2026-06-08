using System;
using System.ComponentModel;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B8C RID: 7052
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTrustedClaimProviderDefinition : SPClaimProviderDefinition
	{
		// Token: 0x060118EA RID: 71914 RVA: 0x006D018D File Offset: 0x006CE38D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPTrustedClaimProviderDefinition()
		{
		}

		// Token: 0x060118EB RID: 71915 RVA: 0x006D0195 File Offset: 0x006CE395
		public SPTrustedClaimProviderDefinition(SPClaimProviderDefinitionArguments arguments, SPTrustedLoginProvider trustedLoginProvider)
			: base(arguments)
		{
			if (null == trustedLoginProvider)
			{
				throw new ArgumentNullException("trustedLoginProvider");
			}
			this.m_TrustedLoginProviderName = trustedLoginProvider.Name;
			this.m_TrustedLoginProvider = trustedLoginProvider;
		}

		// Token: 0x170055E9 RID: 21993
		// (get) Token: 0x060118EC RID: 71916 RVA: 0x006D01C8 File Offset: 0x006CE3C8
		private SPTrustedLoginProvider TrustedLoginProvider
		{
			get
			{
				if (null == this.m_TrustedLoginProvider)
				{
					SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
					this.m_TrustedLoginProvider = localOrThrow.TrustedLoginProviders[this.m_TrustedLoginProviderName];
				}
				return this.m_TrustedLoginProvider;
			}
		}

		// Token: 0x170055EA RID: 21994
		// (get) Token: 0x060118ED RID: 71917 RVA: 0x006D0206 File Offset: 0x006CE406
		internal string TrustedLoginProviderName
		{
			get
			{
				return this.m_TrustedLoginProviderName;
			}
		}

		// Token: 0x060118EE RID: 71918 RVA: 0x006D0210 File Offset: 0x006CE410
		protected internal override void CheckTypeForClaimProviderInheritance(Type type)
		{
			if (!type.IsSubclassOf(typeof(SPTrustedCustomClaimProvider)))
			{
				throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionNotAClaimProvider", new object[0]));
			}
			ConstructorInfo constructor = type.GetConstructor(new Type[]
			{
				typeof(string),
				typeof(SPTrustedLoginProvider)
			});
			if (constructor == null)
			{
				throw new MissingMethodException(SPResource.GetString("ClaimProviderExceptionNoValidContructor", new object[] { type.ToString() }));
			}
		}

		// Token: 0x060118EF RID: 71919 RVA: 0x006D0298 File Offset: 0x006CE498
		protected override SPClaimProvider CreateClaimProvider()
		{
			SPClaimProvider spclaimProvider = null;
			Type type = null;
			try
			{
				type = base.ClaimProviderType;
			}
			catch (SPClaimProviderException)
			{
			}
			if (null != type)
			{
				spclaimProvider = (SPClaimProvider)Activator.CreateInstance(type, new object[] { base.DisplayName, this.TrustedLoginProvider });
			}
			if (spclaimProvider != null)
			{
				spclaimProvider.DisplayName = base.DisplayName;
			}
			return spclaimProvider;
		}

		// Token: 0x0400B8C1 RID: 47297
		[Persisted]
		private string m_TrustedLoginProviderName;

		// Token: 0x0400B8C2 RID: 47298
		private SPTrustedLoginProvider m_TrustedLoginProvider;
	}
}
