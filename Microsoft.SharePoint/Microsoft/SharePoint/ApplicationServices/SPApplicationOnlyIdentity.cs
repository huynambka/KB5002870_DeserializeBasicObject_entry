using System;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FFA RID: 4090
	internal class SPApplicationOnlyIdentity
	{
		// Token: 0x17003277 RID: 12919
		// (get) Token: 0x0600A5FB RID: 42491 RVA: 0x00437E76 File Offset: 0x00436076
		internal static Claim SharePointApplicationOnlyNameId
		{
			get
			{
				if (SPApplicationOnlyIdentity.s_SharePointApplicationOnlyNameId == null)
				{
					SPApplicationOnlyIdentity.s_SharePointApplicationOnlyNameId = SPApplicationOnlyIdentity.CreateSharePointApplicationNameIdentifier();
				}
				return SPApplicationOnlyIdentity.s_SharePointApplicationOnlyNameId;
			}
		}

		// Token: 0x0600A5FC RID: 42492 RVA: 0x00437E90 File Offset: 0x00436090
		public static IClaimsIdentity Create(IClaimsIdentity actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			IClaimsIdentity claimsIdentity = SPApplicationOnlyIdentity.CreateSharePointApplicationIdentity(actor.AuthenticationType);
			claimsIdentity.Actor = actor;
			return claimsIdentity;
		}

		// Token: 0x0600A5FD RID: 42493 RVA: 0x00437EC0 File Offset: 0x004360C0
		private static bool IsServiceAssertedAppV1(ClaimCollection claims)
		{
			if (claims == null)
			{
				return false;
			}
			Claim singleClaim = claims.GetSingleClaim("ver");
			return singleClaim != null && singleClaim.Value.Equals("service_asserted_app_v1", StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x0600A5FE RID: 42494 RVA: 0x00437EF4 File Offset: 0x004360F4
		public static IClaimsIdentity Create(IClaimsIdentity actor, ClaimCollection claims)
		{
			IClaimsIdentity claimsIdentity = SPApplicationOnlyIdentity.Create(actor);
			if (SPApplicationOnlyIdentity.IsServiceAssertedAppV1(claims))
			{
				ULS.SendTraceTag(21084289U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Service Asserted App V1 token, Save claims for later use to set identity.");
				foreach (Claim claim in claims)
				{
					if (claimsIdentity.Claims.GetSingleClaim(claim.ClaimType) == null || string.IsNullOrEmpty(claimsIdentity.Claims.GetSingleClaim(claim.ClaimType).Value))
					{
						string sharePointApplicationName = SPApplicationPrincipalName.SharePointApplicationName;
						Claim claim2 = new Claim(claim.ClaimType, claim.Value, SPClaimValueTypes.String, sharePointApplicationName, sharePointApplicationName);
						claimsIdentity.Claims.Add(claim2);
					}
				}
			}
			return claimsIdentity;
		}

		// Token: 0x0600A5FF RID: 42495 RVA: 0x00437FC0 File Offset: 0x004361C0
		public static IClaimsIdentity CreateIdentity(Claim nameIdentifierClaim, string authenticationType)
		{
			if (nameIdentifierClaim == null)
			{
				throw new ArgumentNullException("nameIdentifierClaim");
			}
			if (string.IsNullOrWhiteSpace(authenticationType))
			{
				throw new ArgumentException(null, "authenticationType");
			}
			IClaimsIdentity claimsIdentity = new ClaimsIdentity(authenticationType);
			claimsIdentity.NameClaimType = nameIdentifierClaim.ClaimType;
			SPApplicationOnlyIdentity.FillClaimsIdentity(claimsIdentity, nameIdentifierClaim);
			return claimsIdentity;
		}

		// Token: 0x0600A600 RID: 42496 RVA: 0x0043800C File Offset: 0x0043620C
		public static bool IsSharePointApplicationIdentity(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			Claim sharePointApplicationOnlyNameId = SPApplicationOnlyIdentity.SharePointApplicationOnlyNameId;
			string name = identity.Name;
			return !string.IsNullOrWhiteSpace(name) && sharePointApplicationOnlyNameId.Value == name;
		}

		// Token: 0x0600A601 RID: 42497 RVA: 0x0043804C File Offset: 0x0043624C
		public static bool IsSharePointApplicationIdentity(SPUserToken userToken)
		{
			if (userToken == null)
			{
				throw new ArgumentNullException("userToken");
			}
			byte[] sid = userToken.GetSid();
			return SPManagedCodeInterop.IsSharePointAppOnlyAccount(sid);
		}

		// Token: 0x0600A602 RID: 42498 RVA: 0x00438074 File Offset: 0x00436274
		public static bool IsApplicationOnlyIdentity(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (identity.Actor != null)
			{
				return false;
			}
			Claim singleClaim = identity.Claims.GetSingleClaim("isuser");
			bool flag;
			return singleClaim == null || (bool.TryParse(singleClaim.Value, out flag) && !flag);
		}

		// Token: 0x0600A603 RID: 42499 RVA: 0x004380C4 File Offset: 0x004362C4
		public static bool IsSharePointApplicationClaimUserName(string value)
		{
			if (value == null)
			{
				ULS.SendTraceTag(16798557U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(16798558U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			bool flag = false;
			string text = null;
			string text2 = null;
			try
			{
				text = SPUtility.GetProviderName(value);
				text2 = SPUtility.GetAccountName(value);
			}
			catch (Exception)
			{
				flag = false;
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(16798559U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The value is not a claims user name since it has no provider.");
				flag = false;
			}
			else if (!string.Equals(text, "i", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(16798560U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The value is not a claims user name.");
				flag = false;
			}
			else if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(16798561U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "The value is not a claims user name.");
				flag = false;
			}
			else
			{
				try
				{
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(text2);
					flag = SPApplicationOnlyIdentity.IsSharePointApplicationNameClaim(spclaim);
				}
				catch (Exception)
				{
					ULS.SendTraceTag(16798562U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Exception decoding the claims user name.");
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600A604 RID: 42500 RVA: 0x00438200 File Offset: 0x00436400
		public static bool IsSharePointApplicationNameClaim(SPClaim claim)
		{
			if (claim == null)
			{
				ULS.SendTraceTag(6590752U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claim is null.");
				throw new ArgumentNullException("claim");
			}
			return SPApplicationOnlyIdentity.IsSharePointApplicationNameClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A605 RID: 42501 RVA: 0x00438250 File Offset: 0x00436450
		public static bool IsSharePointApplicationNameClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				ULS.SendTraceTag(6590753U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimType is null.");
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				ULS.SendTraceTag(6590754U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimValue is null.");
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				ULS.SendTraceTag(6590755U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimValueType is null.");
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				ULS.SendTraceTag(6590784U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimOriginalIssuer is null.");
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPServerToServerProtocolConstants.InternalNameIdClaimType, claimType) && SPClaim.EqualClaimValues("app@sharepoint", claimValue) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType))
			{
				string sharePointApplicationName = SPApplicationPrincipalName.SharePointApplicationName;
				string text = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, sharePointApplicationName);
				flag = SPOriginalIssuers.Equals(text, claimOriginalIssuer);
			}
			return flag;
		}

		// Token: 0x0600A606 RID: 42502 RVA: 0x00438330 File Offset: 0x00436530
		private static void FillClaimsIdentity(IClaimsIdentity identity, Claim nameIdentifierClaim)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (nameIdentifierClaim == null)
			{
				throw new ArgumentNullException("nameIdentifierClaim");
			}
			string issuer = nameIdentifierClaim.Issuer;
			string internalNameIdClaimType = SPServerToServerProtocolConstants.InternalNameIdClaimType;
			string internalNameIdentifierIssuerClaimType = SPServerToServerProtocolConstants.InternalNameIdentifierIssuerClaimType;
			identity.NameClaimType = nameIdentifierClaim.ClaimType;
			Claim claim = new Claim(internalNameIdClaimType, nameIdentifierClaim.Value, nameIdentifierClaim.ValueType, issuer, nameIdentifierClaim.OriginalIssuer);
			identity.Claims.Add(claim);
			Claim claim2 = new Claim(internalNameIdentifierIssuerClaimType, issuer, SPClaimValueTypes.String, issuer, nameIdentifierClaim.OriginalIssuer);
			identity.Claims.Add(claim2);
			ULS.SendTraceTag(1951698U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIncomingIdentityHandler: Created a claims identity with identity claim:{0}, and an identity provider claim:{1}", new object[]
			{
				claim.ToString(),
				claim2.ToString()
			});
		}

		// Token: 0x0600A607 RID: 42503 RVA: 0x004383F5 File Offset: 0x004365F5
		private static Claim CreateSharePointApplicationNameIdentifier()
		{
			return SPApplicationOnlyIdentity.CreateLocallyIssuedNameIdentifier("app@sharepoint");
		}

		// Token: 0x0600A608 RID: 42504 RVA: 0x00438404 File Offset: 0x00436604
		private static Claim CreateLocallyIssuedNameIdentifier(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException(null, "value");
			}
			string sharePointApplicationName = SPApplicationPrincipalName.SharePointApplicationName;
			string text = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, sharePointApplicationName);
			string text2 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(SPServerToServerProtocolConstants.InternalNameIdClaimType, value, SPClaimValueTypes.String, text);
			return new Claim(SPServerToServerProtocolConstants.InternalNameIdClaimType, text2, SPClaimValueTypes.String, sharePointApplicationName, sharePointApplicationName);
		}

		// Token: 0x0600A609 RID: 42505 RVA: 0x0043845C File Offset: 0x0043665C
		private static IClaimsIdentity CreateSharePointApplicationIdentity(string authenticationType)
		{
			if (string.IsNullOrWhiteSpace(authenticationType))
			{
				throw new ArgumentException(null, "authenticationType");
			}
			Claim sharePointApplicationOnlyNameId = SPApplicationOnlyIdentity.SharePointApplicationOnlyNameId;
			return SPApplicationOnlyIdentity.CreateIdentity(sharePointApplicationOnlyNameId, authenticationType);
		}

		// Token: 0x04005FC8 RID: 24520
		internal const string SharePointApplicationOnlyIdentity = "app@sharepoint";

		// Token: 0x04005FC9 RID: 24521
		private static Claim s_SharePointApplicationOnlyNameId;
	}
}
