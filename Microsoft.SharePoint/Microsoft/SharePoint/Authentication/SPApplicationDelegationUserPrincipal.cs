using System;
using System.Globalization;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x02001023 RID: 4131
	internal sealed class SPApplicationDelegationUserPrincipal
	{
		// Token: 0x0600A70B RID: 42763 RVA: 0x0043B6C8 File Offset: 0x004398C8
		private SPApplicationDelegationUserPrincipal()
		{
		}

		// Token: 0x0600A70C RID: 42764 RVA: 0x0043B6D0 File Offset: 0x004398D0
		internal static SPApplicationDelegationUserPrincipal Create(SPIdentityContext identityContext)
		{
			if (identityContext == null)
			{
				throw new ArgumentNullException("identityContext");
			}
			if (identityContext.IsElevated || identityContext.IsAppOnly)
			{
				ULS.SendTraceTag(2397663U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationDelegationUserPrincipal: Identity is elevated/apponly, can't create SPApplicationDelegationUserPrincipal. IdentityContext: [IsElevated: {0}], [IsAppOnly: {1}]", new object[] { identityContext.IsElevated, identityContext.IsAppOnly });
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoValidClaimsForApplicationContextTokenRequest", new object[0]));
			}
			string text = null;
			string text2 = null;
			foreach (Claim claim in identityContext.GetUserDelegationCreationClaims())
			{
				if (text == null && SPClaimTypes.Equals(claim.ClaimType, "nameId"))
				{
					text = claim.Value;
				}
				else if (text2 == null && SPClaimTypes.Equals(claim.ClaimType, "identityProvider"))
				{
					text2 = claim.Value;
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(2397664U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationDelegationUserPrincipal: Identity is doesn't contain a nameid claim");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoValidClaimsForApplicationContextTokenRequest", new object[0]));
			}
			if (string.IsNullOrWhiteSpace(text2))
			{
				ULS.SendTraceTag(2397665U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationDelegationUserPrincipal: Identity is doesn't contain a nameidIssuer claim");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoValidClaimsForApplicationContextTokenRequest", new object[0]));
			}
			return SPApplicationDelegationUserPrincipal.FromNameIdentifier(text, text2);
		}

		// Token: 0x0600A70D RID: 42765 RVA: 0x0043B848 File Offset: 0x00439A48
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
			return new SPApplicationDelegationUserPrincipal
			{
				NameIdentifier = nameId,
				IdentityProvider = identityProvider
			};
		}

		// Token: 0x170032BB RID: 12987
		// (get) Token: 0x0600A70E RID: 42766 RVA: 0x0043B890 File Offset: 0x00439A90
		// (set) Token: 0x0600A70F RID: 42767 RVA: 0x0043B898 File Offset: 0x00439A98
		internal string NameIdentifier
		{
			get
			{
				return this.m_NameIdentifier;
			}
			private set
			{
				this.m_NameIdentifier = value;
			}
		}

		// Token: 0x170032BC RID: 12988
		// (get) Token: 0x0600A710 RID: 42768 RVA: 0x0043B8A1 File Offset: 0x00439AA1
		// (set) Token: 0x0600A711 RID: 42769 RVA: 0x0043B8A9 File Offset: 0x00439AA9
		internal string IdentityProvider
		{
			get
			{
				return this.m_IdentityProvider;
			}
			private set
			{
				this.m_IdentityProvider = value;
			}
		}

		// Token: 0x170032BD RID: 12989
		// (get) Token: 0x0600A712 RID: 42770 RVA: 0x0043B8B4 File Offset: 0x00439AB4
		internal string DiagnosticString
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "NameId: '{0}', NameIdIssuer: '{1}'", new object[] { this.m_NameIdentifier, this.m_IdentityProvider });
			}
		}

		// Token: 0x04006087 RID: 24711
		private string m_NameIdentifier;

		// Token: 0x04006088 RID: 24712
		private string m_IdentityProvider;
	}
}
