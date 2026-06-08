using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppPrincipalIdentityProvider", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "{3cc457ae-d404-4747-8b95-c6f86bfd1842}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPrincipalIdentityProvider
{
	private static SPAppPrincipalIdentityProvider InternalIdentityProvider = new SPAppPrincipalIdentityProvider(SPAppPrincipalIdentityProviderType.Internal);

	private static SPAppPrincipalIdentityProvider ExternalIdentityProvider = new SPAppPrincipalIdentityProvider(SPAppPrincipalIdentityProviderType.External);

	private static SPAppPrincipalIdentityProvider NativeIdentityProvider = new SPAppPrincipalIdentityProvider(SPAppPrincipalIdentityProviderType.Native);

	private SPAppPrincipalIdentityProviderType m_IdentityProviderType;

	public static SPAppPrincipalIdentityProvider Internal => InternalIdentityProvider;

	[ClientCallable]
	public static SPAppPrincipalIdentityProvider External => ExternalIdentityProvider;

	internal static SPAppPrincipalIdentityProvider Native => NativeIdentityProvider;

	internal SPAppPrincipalIdentityProviderType IdentityProviderType => m_IdentityProviderType;

	private string IdentityProviderShortName
	{
		get
		{
			string result = string.Empty;
			ValidateIdentityProviderType(m_IdentityProviderType);
			if (m_IdentityProviderType == SPAppPrincipalIdentityProviderType.Internal)
			{
				result = "ms.sp.int";
			}
			else if (SPAppPrincipalIdentityProviderType.External == m_IdentityProviderType)
			{
				result = "ms.sp.ext";
			}
			else if (SPAppPrincipalIdentityProviderType.Native == m_IdentityProviderType)
			{
				result = "ms.sp.ntv";
			}
			return result;
		}
	}

	private SPAppPrincipalIdentityProvider(SPAppPrincipalIdentityProviderType identityProviderType)
	{
		ValidateIdentityProviderType(identityProviderType);
		m_IdentityProviderType = identityProviderType;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0} identity provider]", new object[1] { IdentityProviderType.ToString() });
	}

	private static void ValidateIdentityProviderType(SPAppPrincipalIdentityProviderType identityProviderType)
	{
		if (identityProviderType != SPAppPrincipalIdentityProviderType.Internal && SPAppPrincipalIdentityProviderType.External != identityProviderType && SPAppPrincipalIdentityProviderType.Native != identityProviderType)
		{
			throw new ArgumentOutOfRangeException("identityProviderType");
		}
	}

	private bool IsIdentityProviderFor(string originalIssuer)
	{
		if (string.IsNullOrWhiteSpace(originalIssuer))
		{
			throw new ArgumentNullException("originalIssuer");
		}
		if (!SPOriginalIssuers.IsValidIssuer(originalIssuer))
		{
			ULS.SendTraceTag(3526919u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Unrecognized app principal identity provider original issuer: '{0}'", originalIssuer);
			throw new ArgumentException(null, "originalIssuer");
		}
		bool result = true;
		string issuerIdentifier;
		if (SPOriginalIssuers.GetIssuerType(originalIssuer) != SPOriginalIssuerType.TrustedProvider)
		{
			ULS.SendTraceTag(3526920u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Unrecognized app principal identity provider original issuer: '{0}'. Not Trusted Provider type.", originalIssuer);
			result = false;
		}
		else if ((issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(originalIssuer)) == null)
		{
			ULS.SendTraceTag(3526921u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Unrecognized app principal identity provider original issuer: '{0}'. No Issuer Identifier.", originalIssuer);
			result = false;
		}
		else if (!string.Equals(IdentityProviderShortName, issuerIdentifier, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(3526922u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "app principal identity provider doesn't match. Original issuer: '{0}', Identity Provider Type: '{1}'", originalIssuer, IdentityProviderType);
			result = false;
		}
		return result;
	}

	internal static SPAppPrincipalIdentityProvider GetAppPrincipalIdentityProviderForOriginalIssuer(string originalIssuer)
	{
		if (string.IsNullOrWhiteSpace(originalIssuer))
		{
			throw new ArgumentNullException("originalIssuer");
		}
		if (External.IsIdentityProviderFor(originalIssuer))
		{
			return External;
		}
		if (Internal.IsIdentityProviderFor(originalIssuer))
		{
			return Internal;
		}
		if (Native.IsIdentityProviderFor(originalIssuer))
		{
			return Native;
		}
		ULS.SendTraceTag(3526923u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Unrecognized app principal identity provider original issuer: '{0}'", originalIssuer);
		throw new ArgumentException(null, "originalIssuer");
	}

	internal string BuildEncodedClaimValue(string appIdentifier, string realm)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		if (string.IsNullOrEmpty(realm))
		{
			throw new ArgumentNullException("realm");
		}
		string nameIdentifier = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[2] { appIdentifier, realm });
		return BuildEncodedClaimValue(nameIdentifier);
	}

	internal string BuildEncodedClaimValue(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		string text = null;
		if (m_IdentityProviderType == SPAppPrincipalIdentityProviderType.Internal)
		{
			text = "ms.sp.int";
		}
		else if (SPAppPrincipalIdentityProviderType.External == m_IdentityProviderType)
		{
			text = "ms.sp.ext";
		}
		else
		{
			if (SPAppPrincipalIdentityProviderType.Native != m_IdentityProviderType)
			{
				throw new InvalidOperationException("Invalid identity provider.");
			}
			text = "ms.sp.ntv";
		}
		string claimOriginalIssuer = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, text);
		string user = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPServerToServerProtocolConstants.InternalNameIdClaimType, nameIdentifier, SPClaimValueTypes.String, claimOriginalIssuer);
		return SPUtility.FormatAccountName("i", user);
	}
}
