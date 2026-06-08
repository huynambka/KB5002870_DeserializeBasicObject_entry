using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FFF RID: 4095
	[Guid("C26835D2-EEAC-4141-92DE-79B538FFA4A7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAuthenticationPipelineClaimMappingCollection : SPPersistedChildCollection<SPAuthenticationPipelineClaimMapping>
	{
		// Token: 0x0600A635 RID: 42549 RVA: 0x00438B1D File Offset: 0x00436D1D
		internal SPAuthenticationPipelineClaimMappingCollection(SPSecurityTokenServiceManager parent)
			: base(parent, new Comparison<SPAuthenticationPipelineClaimMapping>(SPAuthenticationPipelineClaimMappingCollection.CompareClaimMappings))
		{
		}

		// Token: 0x0600A636 RID: 42550 RVA: 0x00438B34 File Offset: 0x00436D34
		public SPAuthenticationPipelineClaimMapping AddIdentityProviderNameMappingRule(string ruleName, string identityProviderType, string identityProviderIdentifier, string mappedNameIdIssuerClaimValue)
		{
			if (string.IsNullOrWhiteSpace(ruleName))
			{
				throw new ArgumentNullException("ruleName");
			}
			if (string.IsNullOrWhiteSpace(identityProviderType))
			{
				throw new ArgumentNullException("identityProviderType");
			}
			if (string.IsNullOrWhiteSpace(mappedNameIdIssuerClaimValue))
			{
				throw new ArgumentException(null, "mappedNameIdIssuerClaimValue");
			}
			ULS.SendTraceTag(1951699U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "AddIdentityProviderNameMappingRule: ruleName:'{0}', identityProviderType:'{1}', identityProviderIdentifier:'{2}', mappedNameIdIssuerClaimValue:'{3}'");
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			SPClaim spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(identityProviderType, identityProviderIdentifier);
			if (spclaim == null)
			{
				ULS.SendTraceTag(1951701U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't find identityprovider with name:'{0}' and identifier:'{1}'", new object[] { identityProviderType, identityProviderIdentifier });
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "IdentityProviderNotFound", new object[0]));
			}
			SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping = new SPAuthenticationPipelineClaimMapping(ruleName, localOrThrow);
			spauthenticationPipelineClaimMapping.SetInternalClaimTypeValue(spclaim.ClaimType);
			spauthenticationPipelineClaimMapping.SetInternalClaimValueValue(spclaim.Value);
			spauthenticationPipelineClaimMapping.SetExternalClaimTypeValue(SPClaimTypes.NameIdIssuer);
			spauthenticationPipelineClaimMapping.SetExternalClaimValueValue(mappedNameIdIssuerClaimValue);
			this.Add(spauthenticationPipelineClaimMapping);
			spauthenticationPipelineClaimMapping.Update();
			ULS.SendTraceTag(1951702U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "AddIdentityProviderNameMappingRule: Successfully added NameIdIssuer mapping rule.");
			return spauthenticationPipelineClaimMapping;
		}

		// Token: 0x0600A637 RID: 42551 RVA: 0x00438C3C File Offset: 0x00436E3C
		internal SPAuthenticationPipelineClaimMapping[] GetIdentityProviderNameMappingRules()
		{
			List<SPAuthenticationPipelineClaimMapping> list = new List<SPAuthenticationPipelineClaimMapping>();
			foreach (SPAuthenticationPipelineClaimMapping spauthenticationPipelineClaimMapping in this)
			{
				if (SPClaimTypes.Equals(SPClaimTypes.NameIdIssuer, spauthenticationPipelineClaimMapping.ExternalClaimType))
				{
					list.Add(spauthenticationPipelineClaimMapping);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A638 RID: 42552 RVA: 0x00438CA4 File Offset: 0x00436EA4
		internal static Claim CreateExternalIdentityProviderClaim(Claim identityProvider)
		{
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			return new Claim(SPClaimTypes.NameIdIssuer, identityProvider.Value, identityProvider.ValueType, identityProvider.Issuer, identityProvider.OriginalIssuer);
		}

		// Token: 0x0600A639 RID: 42553 RVA: 0x00438CD6 File Offset: 0x00436ED6
		internal static Claim CreateInternalIdentityProviderClaim(Claim identityProvider)
		{
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			return new Claim(SPClaimTypes.IdentityProvider, identityProvider.Value, identityProvider.ValueType, identityProvider.Issuer, identityProvider.OriginalIssuer);
		}

		// Token: 0x0600A63A RID: 42554 RVA: 0x00438D08 File Offset: 0x00436F08
		internal void Initialize()
		{
			this.ProvisionDefaultMappings();
		}

		// Token: 0x0600A63B RID: 42555 RVA: 0x00438D10 File Offset: 0x00436F10
		private void ProvisionDefaultMappings()
		{
			this.AddIdentityProviderNameMappingRule("WindowsMappingRule", SPIdentityProviderTypes.Windows, null, "urn:office:idp:activedirectory");
		}

		// Token: 0x0600A63C RID: 42556 RVA: 0x00438D29 File Offset: 0x00436F29
		private static int CompareClaimMappings(SPAuthenticationPipelineClaimMapping x, SPAuthenticationPipelineClaimMapping y)
		{
			return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x04005FE1 RID: 24545
		private const string WindowsNameIdIssuerExternalValue = "urn:office:idp:activedirectory";

		// Token: 0x04005FE2 RID: 24546
		private const string WindowsDefaultMappingRuleName = "WindowsMappingRule";
	}
}
