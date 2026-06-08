using System;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityServices;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001003 RID: 4099
	internal class SPIdentityClaimSet
	{
		// Token: 0x0600A653 RID: 42579 RVA: 0x0043937A File Offset: 0x0043757A
		private SPIdentityClaimSet()
		{
		}

		// Token: 0x17003288 RID: 12936
		// (get) Token: 0x0600A654 RID: 42580 RVA: 0x00439382 File Offset: 0x00437582
		// (set) Token: 0x0600A655 RID: 42581 RVA: 0x0043938A File Offset: 0x0043758A
		public Claim NameId { get; private set; }

		// Token: 0x17003289 RID: 12937
		// (get) Token: 0x0600A656 RID: 42582 RVA: 0x00439393 File Offset: 0x00437593
		// (set) Token: 0x0600A657 RID: 42583 RVA: 0x0043939B File Offset: 0x0043759B
		public Claim Upn { get; private set; }

		// Token: 0x1700328A RID: 12938
		// (get) Token: 0x0600A658 RID: 42584 RVA: 0x004393A4 File Offset: 0x004375A4
		// (set) Token: 0x0600A659 RID: 42585 RVA: 0x004393AC File Offset: 0x004375AC
		public Claim Smtp { get; private set; }

		// Token: 0x1700328B RID: 12939
		// (get) Token: 0x0600A65A RID: 42586 RVA: 0x004393B5 File Offset: 0x004375B5
		// (set) Token: 0x0600A65B RID: 42587 RVA: 0x004393BD File Offset: 0x004375BD
		public Claim Sip { get; private set; }

		// Token: 0x1700328C RID: 12940
		// (get) Token: 0x0600A65C RID: 42588 RVA: 0x004393C6 File Offset: 0x004375C6
		// (set) Token: 0x0600A65D RID: 42589 RVA: 0x004393CE File Offset: 0x004375CE
		public Claim NameIdIssuer { get; private set; }

		// Token: 0x1700328D RID: 12941
		// (get) Token: 0x0600A65E RID: 42590 RVA: 0x004393D7 File Offset: 0x004375D7
		// (set) Token: 0x0600A65F RID: 42591 RVA: 0x004393DF File Offset: 0x004375DF
		private Claim EncodedUPN { get; set; }

		// Token: 0x1700328E RID: 12942
		// (get) Token: 0x0600A660 RID: 42592 RVA: 0x004393E8 File Offset: 0x004375E8
		// (set) Token: 0x0600A661 RID: 42593 RVA: 0x004393F0 File Offset: 0x004375F0
		public bool IsAppOnly { get; private set; }

		// Token: 0x1700328F RID: 12943
		// (get) Token: 0x0600A662 RID: 42594 RVA: 0x004393F9 File Offset: 0x004375F9
		public static SPIdentityClaimSet Current
		{
			get
			{
				return SPIdentityClaimSet.CreateFromClaimsIdentity(SPSecurityContext.GetClaimsIdentityFromContext());
			}
		}

		// Token: 0x0600A663 RID: 42595 RVA: 0x00439408 File Offset: 0x00437608
		public static SPIdentityClaimSet CreateFromEncodedUpn(string encodedUpn)
		{
			if (string.IsNullOrWhiteSpace(encodedUpn))
			{
				throw new ArgumentNullException("encodedUpn");
			}
			SPIdentityClaimSet spidentityClaimSet = new SPIdentityClaimSet();
			spidentityClaimSet.InitializeFromEncodedUpnClaim(encodedUpn);
			return spidentityClaimSet;
		}

		// Token: 0x0600A664 RID: 42596 RVA: 0x00439438 File Offset: 0x00437638
		public static SPIdentityClaimSet CreateFromClaimsIdentity(IClaimsIdentity claimsIdentity)
		{
			if (claimsIdentity == null)
			{
				throw new ArgumentNullException("claimsIdentity");
			}
			SPIdentityClaimSet spidentityClaimSet = new SPIdentityClaimSet();
			spidentityClaimSet.InitializeFromClaimIdentity(claimsIdentity);
			return spidentityClaimSet;
		}

		// Token: 0x0600A665 RID: 42597 RVA: 0x00439464 File Offset: 0x00437664
		private void InitializeFromEncodedUpnClaim(string encodedUpnSuffixClaim)
		{
			if (encodedUpnSuffixClaim == null)
			{
				throw new ArgumentNullException("encodedUpnSuffixClaim");
			}
			if (string.IsNullOrWhiteSpace(encodedUpnSuffixClaim))
			{
				throw new ArgumentException(null, "encodedUpnSuffixClaim");
			}
			try
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(encodedUpnSuffixClaim);
				string providerUserKey = SPClaimProviderManager.GetProviderUserKey(encodedUpnSuffixClaim);
				SPClaim spclaim2 = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(providerUserKey);
				this.NameId = new Claim(SPClaimTypes.NameId, spclaim2.Value, SPClaimValueTypes.String, spclaim.OriginalIssuer, spclaim.OriginalIssuer);
				Claim claim = new Claim(SPClaimTypes.IdentityProvider, spclaim.OriginalIssuer, SPClaimValueTypes.String, spclaim.OriginalIssuer, spclaim.OriginalIssuer);
				this.NameIdIssuer = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(claim);
				if (this.NameIdIssuer == null)
				{
					ULS.SendTraceTag(1951709U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Identity provider of claim type:'{0}' and claim value:'{1}' doesn't have any matching authentication claim mapping rules. Settting NameIdIssuer to un-mapped identityprovider claim", new object[] { claim.ClaimType, claim.Value });
					this.NameIdIssuer = SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(claim);
				}
				this.EncodedUPN = new Claim(SPClaimTypes.UserPrincipalName, encodedUpnSuffixClaim, SPClaimValueTypes.String, spclaim.OriginalIssuer, spclaim.OriginalIssuer);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1951710U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Failed to set NameId and NameIdIssuer. Exception:'{0}'", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x0600A666 RID: 42598 RVA: 0x004395A8 File Offset: 0x004377A8
		private void InitializeFromClaimIdentity(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (!identity.IsAuthenticated)
			{
				this.NameId = SPIdentityClaimSet.AnonymousNameId;
				this.NameIdIssuer = SPIdentityClaimSet.EmptyNameIdIssuer;
				ULS.SendTraceTag(1951711U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Identity is not authenticated, setting NameId='{0}'", new object[] { this.NameId });
				return;
			}
			if (SPApplicationOnlyIdentity.IsSharePointApplicationIdentity(identity))
			{
				this.IsAppOnly = true;
				this.NameId = SPIdentityClaimSet.AppOnlyNameId;
				this.NameIdIssuer = SPIdentityClaimSet.EmptyNameIdIssuer;
				ULS.SendTraceTag(1951712U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Identity is application only, setting NameId='{0}'", new object[] { this.NameId });
				return;
			}
			foreach (Claim claim in identity.Claims)
			{
				if (this.NameId == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameId))
				{
					this.NameId = claim;
				}
				else if (this.Upn == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.UserPrincipalName))
				{
					this.Upn = claim;
				}
				else if (this.Smtp == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.SMTP))
				{
					this.Smtp = claim;
				}
				else if (this.Sip == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.SIP))
				{
					this.Sip = claim;
				}
				else if (this.NameIdIssuer == null && SPClaimTypes.Equals(claim.ClaimType, SPClaimTypes.NameIdIssuer))
				{
					this.NameIdIssuer = claim;
				}
			}
			if (this.NameId == null)
			{
				ULS.SendTraceTag(1951713U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", new object[] { SPClaimTypes.NameId });
			}
			if (this.NameIdIssuer == null)
			{
				ULS.SendTraceTag(1951714U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", new object[] { SPClaimTypes.NameIdIssuer });
			}
			if (this.Upn == null)
			{
				ULS.SendTraceTag(1951715U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", new object[] { SPClaimTypes.UserPrincipalName });
			}
			if (this.Smtp == null)
			{
				ULS.SendTraceTag(1951744U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", new object[] { SPClaimTypes.SMTP });
			}
			if (this.Sip == null)
			{
				ULS.SendTraceTag(1951745U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPIdentityClaims: Couldn't find claim of type '{0}'", new object[] { SPClaimTypes.SIP });
			}
			this.EncodedUPN = identity.Claims.GetSingleClaim(identity.NameClaimType);
		}

		// Token: 0x0600A667 RID: 42599 RVA: 0x00439854 File Offset: 0x00437A54
		internal string CreateEncodedUpn()
		{
			if (this.EncodedUPN == null)
			{
				throw new InvalidOperationException("Encoded Upn is not set");
			}
			return this.EncodedUPN.Value;
		}

		// Token: 0x04005FED RID: 24557
		private static Claim AnonymousNameId = new Claim(SPClaimTypes.NameId, "@", SPClaimValueTypes.String);

		// Token: 0x04005FEE RID: 24558
		private static Claim AppOnlyNameId = new Claim(SPClaimTypes.NameId, string.Empty, SPClaimValueTypes.String);

		// Token: 0x04005FEF RID: 24559
		private static Claim EmptyNameIdIssuer = new Claim(SPClaimTypes.NameIdIssuer, string.Empty, SPClaimValueTypes.String);
	}
}
