using System;
using System.Globalization;
using System.Web.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPIdentityClaimResolver
{
	internal static bool TryGetIdentityProviderValue(ClaimCollection inputClaims, out string identityProviderValue)
	{
		bool result = false;
		identityProviderValue = string.Empty;
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(inputClaims, SPServerToServerProtocolConstants.InternalNameIdentifierIssuerClaimType);
		if (singleClaim != null)
		{
			identityProviderValue = singleClaim.Value;
			if (identityProviderValue != null)
			{
				result = true;
			}
		}
		return result;
	}

	internal static void EnsureOriginalUserLogonClaims(Uri contextUri, SPClaim sharePointIdentityClaim, Claim logonIdentity, IClaimsIdentity outputIdentity)
	{
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Invalid comparison between I4 and Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		if (null == contextUri)
		{
			throw new ArgumentNullException("contextUri");
		}
		if (sharePointIdentityClaim == null)
		{
			throw new ArgumentNullException("sharePointIdentityClaim");
		}
		if (logonIdentity == null)
		{
			throw new ArgumentNullException("logonIdentity");
		}
		if (outputIdentity == null)
		{
			throw new ArgumentNullException("outputIdentity");
		}
		Claim val = null;
		string originalIssuer = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(sharePointIdentityClaim.Value).OriginalIssuer;
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(contextUri);
		if (settingsForContext == null)
		{
			ULS.SendTraceTag(2205125u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not get SPIisSettings for url '{0}'.", new object[1] { contextUri });
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "IISSettingsNotFound", new object[0]));
		}
		if (settingsForContext.UseWindowsClaimsAuthenticationProvider && originalIssuer.Equals(SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase))
		{
			val = SPClaimCollectionExtensions.GetSingleClaim(outputIdentity.Claims, SPClaimTypes.UserLogonName);
			if (val == null)
			{
				ULS.SendTraceTag(1156292u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Adding the UserLogonName claim that is missing in mapped Windows identities.");
				outputIdentity.Claims.Add(new Claim(SPClaimTypes.UserLogonName, logonIdentity.Value, SPClaimValueTypes.String, "SharePoint", SPOriginalIssuers.Format((SPOriginalIssuerType)119)));
			}
		}
		else if (settingsForContext.UseFormsClaimsAuthenticationProvider && originalIssuer.Equals(SPFormsOriginalIssuerBuilder.CreateOriginalIssuerFromContext(contextUri, SPClaimTypes.UserLogonName), StringComparison.OrdinalIgnoreCase))
		{
			val = SPClaimCollectionExtensions.GetSingleClaim(outputIdentity.Claims, SPClaimTypes.UserLogonName);
			if (val == null)
			{
				ULS.SendTraceTag(1156293u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Adding the UserLogonName claim that is missing in mapped Forms identities.");
				outputIdentity.Claims.Add(new Claim(SPClaimTypes.UserLogonName, logonIdentity.Value, SPClaimValueTypes.String, "SharePoint", originalIssuer));
			}
			string roleProvider = settingsForContext.FormsClaimsAuthenticationProvider.RoleProvider;
			if (!string.IsNullOrEmpty(roleProvider))
			{
				RoleProvider roleProvider2 = Roles.Providers[roleProvider];
				if (roleProvider2 != null)
				{
					string[] rolesForUser = roleProvider2.GetRolesForUser(logonIdentity.Value);
					if (rolesForUser != null)
					{
						string text = SPFormsOriginalIssuerBuilder.CreateOriginalIssuerFromContext(contextUri, SPClaimTypes.Role);
						ULS.SendTraceTag(1156294u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Adding Roles for the mapped Forms identity");
						string[] array = rolesForUser;
						foreach (string text2 in array)
						{
							outputIdentity.Claims.Add(new Claim(SPClaimTypes.Role, text2, SPClaimValueTypes.String, (string)null, text));
						}
					}
					else
					{
						ULS.SendTraceTag(1156295u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "No roles were added for the mapped Forms identity. [UserIdentity: {0}], [RoleProviderName: {1}], [ContextUri: {2}]", new object[3] { val, roleProvider, contextUri });
					}
				}
				else
				{
					ULS.SendTraceTag(1156296u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "No role provider found. [RoleProviderName: {0}], [ContextUri: {1}]", new object[2] { roleProvider, contextUri });
				}
			}
			else
			{
				ULS.SendTraceTag(2409421u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "No Role provider for forms authentication. [ContextUri: {0}]", new object[1] { contextUri });
			}
		}
		else if (116 == (int)SPOriginalIssuers.GetIssuerType(originalIssuer))
		{
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(originalIssuer);
			SPLoginProviderBase loginProviderByName = local.GetLoginProviderByName(issuerIdentifier);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)loginProviderByName)
			{
				val = SPClaimCollectionExtensions.GetSingleClaim(outputIdentity.Claims, loginProviderByName.IdentityClaimTypeInformation.MappedClaimType);
				if (val == null)
				{
					ULS.SendTraceTag(1156297u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Adding the {0} claim that is missing in Trusted mapped identities.", new object[1] { loginProviderByName.IdentityClaimTypeInformation.MappedClaimType });
					outputIdentity.Claims.Add(new Claim(loginProviderByName.IdentityClaimTypeInformation.MappedClaimType, logonIdentity.Value, SPClaimValueTypes.String, "SharePoint", SPOriginalIssuers.Format((SPOriginalIssuerType)116, issuerIdentifier)));
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1156298u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Could not add the original user logon claim to the previously mapped identity. Authorization might fail.");
		}
	}
}
