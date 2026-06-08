using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Microsoft.Ceres.Common.Utils;

namespace Microsoft.Office.Server.Search.WebServices.Authentication;

public static class AuthenticationExtensions
{
	public static string GetAuthenticatedRealm(this IPrincipal principal)
	{
		if (!(principal is ClaimsPrincipal claimsPrincipal))
		{
			return null;
		}
		if (claimsPrincipal.Identity == null || !claimsPrincipal.Identity.IsAuthenticated)
		{
			return null;
		}
		if (!(claimsPrincipal.Identity is ClaimsIdentity claimsIdentity))
		{
			return null;
		}
		foreach (Claim claim in claimsIdentity.Claims)
		{
			if (claim.Type == "http://schemas.microsoft.com/identity/claims/tenantid" && !string.IsNullOrWhiteSpace(claim.Value))
			{
				return claim.Value;
			}
			if (claim.Type == "aud" && !string.IsNullOrWhiteSpace(claim.Value))
			{
				string[] array = claim.Value.Split('@');
				if (array.Length == 2 && !string.IsNullOrEmpty(array[1]))
				{
					return array[1];
				}
			}
		}
		return null;
	}

	public static string GetApplicationId(this IPrincipal principal)
	{
		if (!(principal is ClaimsPrincipal claimsPrincipal))
		{
			return null;
		}
		if (claimsPrincipal.Identity == null || !claimsPrincipal.Identity.IsAuthenticated)
		{
			return null;
		}
		if (!(claimsPrincipal.Identity is ClaimsIdentity claimsIdentity))
		{
			return null;
		}
		foreach (Claim claim in claimsIdentity.Claims)
		{
			if (claim.Type == "appid" && !string.IsNullOrEmpty(claim.Value))
			{
				return claim.Value;
			}
			if (claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" && !string.IsNullOrEmpty(claim.Value) && claim.Value.Contains('@'))
			{
				return claim.Value.Split('@').FirstOrDefault();
			}
		}
		return null;
	}

	public static void SetRestrictedCertificateValidation(IList<string> restrictedThumbprints)
	{
		Verify.NotNull<IList<string>>(restrictedThumbprints);
		ServicePointManager.ServerCertificateValidationCallback = delegate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
		{
			if (errors != SslPolicyErrors.None || chain == null || chain.ChainElements == null)
			{
				return false;
			}
			for (int i = 1; i < chain.ChainElements.Count; i++)
			{
				X509ChainElement x509ChainElement = chain.ChainElements[i];
				if (x509ChainElement != null && x509ChainElement.Certificate != null)
				{
					string actualThumbprint = x509ChainElement.Certificate.GetCertHashString();
					if (restrictedThumbprints.Any((string knownThumbprint) => string.Equals(knownThumbprint, actualThumbprint, StringComparison.OrdinalIgnoreCase)))
					{
						return true;
					}
				}
			}
			return false;
		};
	}
}
