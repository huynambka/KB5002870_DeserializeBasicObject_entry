using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("2F6021FE-810A-453c-9255-C25BC574BBC1")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTrustedLoginProviderCollection : SPTrustedProviderCollection<SPTrustedLoginProvider>
{
	internal SPTrustedLoginProviderCollection(SPSecurityTokenServiceManager parent)
		: base(parent)
	{
	}

	public override SPTrustedLoginProvider Add(SPTrustedLoginProvider newProvider)
	{
		if (null == newProvider)
		{
			throw new ArgumentNullException("newProvider");
		}
		SPTrustedLoginProvider result = null;
		SPClaimProvider claimProvider = null;
		if (newProvider.ClaimProvider != null && newProvider.ClaimProvider is SPTrustedClaimProvider && SPClaimProviderManager.Local.IsClaimProviderNameInUse(newProvider.ClaimProvider.Name, out claimProvider) && claimProvider.GetType() != newProvider.ClaimProvider.GetType())
		{
			throw new ArgumentException(SPResource.GetString("TrustedProviderNameAlreadyInUse"));
		}
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		SPLoginProviderBase loginProviderByName = localOrThrow.GetLoginProviderByName(newProvider.Name);
		if (null != loginProviderByName)
		{
			throw new ArgumentException(SPResource.GetString("DuplicateName"), "newProvider");
		}
		bool flag = true;
		foreach (SPTrustedLoginProvider item in GetProvidersBySigningCertificate(newProvider.SigningCertificate))
		{
			if (item.Id == newProvider.Id)
			{
				flag = false;
				result = newProvider;
				break;
			}
			if (string.IsNullOrEmpty(item.RegisteredIssuerName) || string.IsNullOrEmpty(newProvider.RegisteredIssuerName))
			{
				flag = false;
				throw new ArgumentException(SPResource.GetString("TrustedProviderCertificate"));
			}
			if (string.Equals(item.RegisteredIssuerName, newProvider.RegisteredIssuerName, StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
				throw new ArgumentException(SPResource.GetString("TrustedProviderCertificate"));
			}
		}
		if (flag)
		{
			result = base.Add(newProvider);
		}
		return result;
	}
}
