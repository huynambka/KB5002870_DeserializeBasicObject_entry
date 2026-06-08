using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Processing.Security;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

internal class HybridClaimsConverterMapper : IClaimMappingContext, IClaimDecoder
{
	private TenantClaimMapper customClaimMapper;

	private HybridSpoAclMapper hybridSpoAclMapper;

	private IDictionary<char, string> claimTypeMap;

	private string logLabel;

	public IDictionary<char, string> ClaimTypeMap => claimTypeMap;

	internal HybridClaimsConverterMapper(string logLabel, IDictionary<char, string> claimTypeMap, TenantClaimMapper customClaimMapper, HybridSpoAclMapper hybridSpoAclMapper)
	{
		this.logLabel = logLabel;
		this.claimTypeMap = claimTypeMap;
		this.customClaimMapper = customClaimMapper;
		this.hybridSpoAclMapper = hybridSpoAclMapper;
	}

	public Claim Decode(string encodedClaim, out bool deferred)
	{
		if (customClaimMapper == null)
		{
			deferred = false;
			return null;
		}
		return customClaimMapper.Decode(encodedClaim, out deferred);
	}

	public void DecodeBatch(ClaimsCollection claims, ICollection<string> deferredClaimsGrant, ICollection<string> deferredClaimsDeny)
	{
		if (customClaimMapper != null)
		{
			customClaimMapper.DecodeBatch(claims, deferredClaimsGrant, deferredClaimsDeny);
		}
	}

	public ClaimsCollection Map(IClaimsConverter claimsConverter, ClaimsCollection claims, Guid tenantId, IRecord record)
	{
		if (customClaimMapper != null)
		{
			claims = customClaimMapper.Map(claims);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(36560908u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "{0}: MapAcls - custom claims mapping invoked for <name>{1}</name>", new object[2] { logLabel, tenantId });
			}
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(36560909u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "{0}: MapAcls - custom claims mapping: no mapping for tenant <name>{1}</name>", new object[2] { logLabel, tenantId });
		}
		if (hybridSpoAclMapper == null || (customClaimMapper != null && (customClaimMapper.HybridFeatures & HybridFeaturesFlags.MsodsSidMapping) != 0))
		{
			return claims;
		}
		return hybridSpoAclMapper.Map(tenantId, claims);
	}
}
