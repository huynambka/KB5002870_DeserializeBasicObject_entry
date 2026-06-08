using System;
using System.Globalization;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationDelegationUserPrincipal
{
	private string m_NameIdentifier;

	private string m_IdentityProvider;

	internal string NameIdentifier
	{
		get
		{
			return m_NameIdentifier;
		}
		private set
		{
			m_NameIdentifier = value;
		}
	}

	internal string IdentityProvider
	{
		get
		{
			return m_IdentityProvider;
		}
		private set
		{
			m_IdentityProvider = value;
		}
	}

	internal string DiagnosticString => string.Format(CultureInfo.InvariantCulture, "NameId: '{0}', NameIdIssuer: '{1}'", new object[2] { m_NameIdentifier, m_IdentityProvider });

	private SPApplicationDelegationUserPrincipal()
	{
	}

	internal static SPApplicationDelegationUserPrincipal Create(SPIdentityContext identityContext)
	{
		if (identityContext == null)
		{
			throw new ArgumentNullException("identityContext");
		}
		if (identityContext.IsElevated || identityContext.IsAppOnly)
		{
			ULS.SendTraceTag(2397663u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationDelegationUserPrincipal: Identity is elevated/apponly, can't create SPApplicationDelegationUserPrincipal. IdentityContext: [IsElevated: {0}], [IsAppOnly: {1}]", identityContext.IsElevated, identityContext.IsAppOnly);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoValidClaimsForApplicationContextTokenRequest"));
		}
		string text = null;
		string text2 = null;
		foreach (Claim userDelegationCreationClaim in identityContext.GetUserDelegationCreationClaims())
		{
			if (text == null && SPClaimTypes.Equals(userDelegationCreationClaim.ClaimType, "nameId"))
			{
				text = userDelegationCreationClaim.Value;
			}
			else if (text2 == null && SPClaimTypes.Equals(userDelegationCreationClaim.ClaimType, "identityProvider"))
			{
				text2 = userDelegationCreationClaim.Value;
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(2397664u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationDelegationUserPrincipal: Identity is doesn't contain a nameid claim");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoValidClaimsForApplicationContextTokenRequest"));
		}
		if (string.IsNullOrWhiteSpace(text2))
		{
			ULS.SendTraceTag(2397665u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationDelegationUserPrincipal: Identity is doesn't contain a nameidIssuer claim");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoValidClaimsForApplicationContextTokenRequest"));
		}
		return FromNameIdentifier(text, text2);
	}

	internal static SPApplicationDelegationUserPrincipal FromNameIdentifier(string nameId, string identityProvider)
	{
		if (string.IsNullOrWhiteSpace(nameId))
		{
			throw new ArgumentNullException("nameId");
		}
		if (string.IsNullOrWhiteSpace(identityProvider))
		{
			throw new ArgumentNullException("identityProvider");
		}
		SPApplicationDelegationUserPrincipal sPApplicationDelegationUserPrincipal = new SPApplicationDelegationUserPrincipal();
		sPApplicationDelegationUserPrincipal.NameIdentifier = nameId;
		sPApplicationDelegationUserPrincipal.IdentityProvider = identityProvider;
		return sPApplicationDelegationUserPrincipal;
	}
}
