using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B97 RID: 7063
	[Guid("2F6021FE-810A-453c-9255-C25BC574BBC1")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTrustedLoginProviderCollection : SPTrustedProviderCollection<SPTrustedLoginProvider>
	{
		// Token: 0x06011943 RID: 72003 RVA: 0x006D1BA3 File Offset: 0x006CFDA3
		internal SPTrustedLoginProviderCollection(SPSecurityTokenServiceManager parent)
			: base(parent)
		{
		}

		// Token: 0x06011944 RID: 72004 RVA: 0x006D1BAC File Offset: 0x006CFDAC
		public override SPTrustedLoginProvider Add(SPTrustedLoginProvider newProvider)
		{
			if (null == newProvider)
			{
				throw new ArgumentNullException("newProvider");
			}
			SPTrustedLoginProvider sptrustedLoginProvider = null;
			SPClaimProvider spclaimProvider = null;
			if (newProvider.ClaimProvider != null && newProvider.ClaimProvider is SPTrustedClaimProvider && SPClaimProviderManager.Local.IsClaimProviderNameInUse(newProvider.ClaimProvider.Name, out spclaimProvider) && spclaimProvider.GetType() != newProvider.ClaimProvider.GetType())
			{
				throw new ArgumentException(SPResource.GetString("TrustedProviderNameAlreadyInUse", new object[0]));
			}
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			SPLoginProviderBase loginProviderByName = localOrThrow.GetLoginProviderByName(newProvider.Name);
			if (null != loginProviderByName)
			{
				throw new ArgumentException(SPResource.GetString("DuplicateName", new object[0]), "newProvider");
			}
			bool flag = true;
			foreach (SPTrustedLoginProvider sptrustedLoginProvider2 in base.GetProvidersBySigningCertificate(newProvider.SigningCertificate))
			{
				if (sptrustedLoginProvider2.Id == newProvider.Id)
				{
					flag = false;
					sptrustedLoginProvider = newProvider;
					break;
				}
				if (string.IsNullOrEmpty(sptrustedLoginProvider2.RegisteredIssuerName) || string.IsNullOrEmpty(newProvider.RegisteredIssuerName))
				{
					flag = false;
					throw new ArgumentException(SPResource.GetString("TrustedProviderCertificate", new object[0]));
				}
				if (string.Equals(sptrustedLoginProvider2.RegisteredIssuerName, newProvider.RegisteredIssuerName, StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
					throw new ArgumentException(SPResource.GetString("TrustedProviderCertificate", new object[0]));
				}
			}
			if (flag)
			{
				sptrustedLoginProvider = base.Add(newProvider);
			}
			return sptrustedLoginProvider;
		}
	}
}
