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

namespace Microsoft.SharePoint.ApplicationServices;

[Guid("C26835D2-EEAC-4141-92DE-79B538FFA4A7")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAuthenticationPipelineClaimMappingCollection : SPPersistedChildCollection<SPAuthenticationPipelineClaimMapping>
{
	private const string WindowsNameIdIssuerExternalValue = "urn:office:idp:activedirectory";

	private const string WindowsDefaultMappingRuleName = "WindowsMappingRule";

	internal SPAuthenticationPipelineClaimMappingCollection(SPSecurityTokenServiceManager parent)
		: base((SPPersistedObject)parent, (Comparison<SPAuthenticationPipelineClaimMapping>)CompareClaimMappings)
	{
	}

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
		ULS.SendTraceTag(1951699u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "AddIdentityProviderNameMappingRule: ruleName:'{0}', identityProviderType:'{1}', identityProviderIdentifier:'{2}', mappedNameIdIssuerClaimValue:'{3}'");
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		SPClaim sPClaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(identityProviderType, identityProviderIdentifier);
		if (sPClaim == null)
		{
			ULS.SendTraceTag(1951701u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't find identityprovider with name:'{0}' and identifier:'{1}'", identityProviderType, identityProviderIdentifier);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "IdentityProviderNotFound"));
		}
		SPAuthenticationPipelineClaimMapping sPAuthenticationPipelineClaimMapping = new SPAuthenticationPipelineClaimMapping(ruleName, localOrThrow);
		sPAuthenticationPipelineClaimMapping.SetInternalClaimTypeValue(sPClaim.ClaimType);
		sPAuthenticationPipelineClaimMapping.SetInternalClaimValueValue(sPClaim.Value);
		sPAuthenticationPipelineClaimMapping.SetExternalClaimTypeValue(SPClaimTypes.NameIdIssuer);
		sPAuthenticationPipelineClaimMapping.SetExternalClaimValueValue(mappedNameIdIssuerClaimValue);
		Add(sPAuthenticationPipelineClaimMapping);
		sPAuthenticationPipelineClaimMapping.Update();
		ULS.SendTraceTag(1951702u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "AddIdentityProviderNameMappingRule: Successfully added NameIdIssuer mapping rule.");
		return sPAuthenticationPipelineClaimMapping;
	}

	internal SPAuthenticationPipelineClaimMapping[] GetIdentityProviderNameMappingRules()
	{
		List<SPAuthenticationPipelineClaimMapping> list = new List<SPAuthenticationPipelineClaimMapping>();
		using (IEnumerator<SPAuthenticationPipelineClaimMapping> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPAuthenticationPipelineClaimMapping current = enumerator.Current;
				if (SPClaimTypes.Equals(SPClaimTypes.NameIdIssuer, current.ExternalClaimType))
				{
					list.Add(current);
				}
			}
		}
		return list.ToArray();
	}

	internal static Claim CreateExternalIdentityProviderClaim(Claim identityProvider)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (identityProvider == null)
		{
			throw new ArgumentNullException("identityProvider");
		}
		return new Claim(SPClaimTypes.NameIdIssuer, identityProvider.Value, identityProvider.ValueType, identityProvider.Issuer, identityProvider.OriginalIssuer);
	}

	internal static Claim CreateInternalIdentityProviderClaim(Claim identityProvider)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (identityProvider == null)
		{
			throw new ArgumentNullException("identityProvider");
		}
		return new Claim(SPClaimTypes.IdentityProvider, identityProvider.Value, identityProvider.ValueType, identityProvider.Issuer, identityProvider.OriginalIssuer);
	}

	internal void Initialize()
	{
		ProvisionDefaultMappings();
	}

	private void ProvisionDefaultMappings()
	{
		AddIdentityProviderNameMappingRule("WindowsMappingRule", SPIdentityProviderTypes.Windows, null, "urn:office:idp:activedirectory");
	}

	private static int CompareClaimMappings(SPAuthenticationPipelineClaimMapping x, SPAuthenticationPipelineClaimMapping y)
	{
		return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
	}
}
