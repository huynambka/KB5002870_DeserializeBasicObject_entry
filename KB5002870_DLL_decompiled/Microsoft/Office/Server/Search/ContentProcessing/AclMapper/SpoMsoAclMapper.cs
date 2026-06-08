using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class SpoMsoAclMapper : AbstractAclMapper
{
	private class SpoMsoMappingCacheLock
	{
	}

	protected class SpoMsoMappingContext : MappingContext
	{
		private readonly SpoMsoAclMapper aclMapper;

		private readonly string groupIdClaimType;

		private readonly string otherGroupIdClaimType;

		private readonly string groupIdClaimIssuer;

		private readonly string otherGroupIdClaimIssuer;

		internal SpoMsoMappingContext(SpoMsoAclMapper aclMapper, Guid tenantId)
			: base(aclMapper, tenantId)
		{
			this.aclMapper = aclMapper;
			groupIdClaimType = aclMapper.MsoDsGroupIdClaimType;
			otherGroupIdClaimType = aclMapper.MsoDsClaimType;
			groupIdClaimIssuer = aclMapper.MsoDsClaimIssuer;
			otherGroupIdClaimIssuer = aclMapper.SpoDsClaimIssuer;
		}

		internal override Cache<string, Tuple<Claim, bool>> GetCache()
		{
			Cache<string, Tuple<Claim, bool>> mappingCache = SpoMsoAclMapper.mappingCache;
			if (mappingCache == null)
			{
				lock (mappingCacheLock)
				{
					if (SpoMsoAclMapper.mappingCache == null)
					{
						SpoMsoAclMapper.mappingCache = new Cache<string, Tuple<Claim, bool>>(cacheSize);
					}
					mappingCache = SpoMsoAclMapper.mappingCache;
				}
			}
			return mappingCache;
		}

		internal override bool PreProcessClaimsEntry(ClaimsCollectionEntry entry, ClaimsCollection result, ref string sid)
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Expected O, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Expected O, but got Unknown
			if (!aclMapper.IsSpoDsSid(entry))
			{
				bool flag = otherGroupIdClaimType.Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase);
				bool flag2 = flag || groupIdClaimType.Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase);
				bool flag3 = otherGroupIdClaimIssuer.Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
				bool flag4 = flag3 || groupIdClaimIssuer.Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
				if (flag2 && flag4 && (flag || flag3))
				{
					result.AddEntryAndNormalize(new ClaimsCollectionEntry(new Claim(groupIdClaimType, entry.Claim.Value, entry.Claim.ValueType, entry.Claim.Issuer, groupIdClaimIssuer), entry.IsDeny));
				}
				else
				{
					result.AddEntryAndNormalize(entry);
				}
				return true;
			}
			sid = entry.Claim.Value;
			if (sid == null)
			{
				return true;
			}
			sid = sid.ToUpper();
			return false;
		}

		internal override Claim GenerateClaimFromSearchResult(IDirectorySearchResult searchResult)
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			string property = searchResult.GetProperty(aclMapper.MsodsObjectIdPropertyName);
			if (property == null)
			{
				return null;
			}
			return new Claim(groupIdClaimType, property, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", groupIdClaimIssuer);
		}
	}

	private static int cacheSize = AclMapperFactory.DefaultCacheSize;

	private static readonly SpoMsoMappingCacheLock mappingCacheLock = new SpoMsoMappingCacheLock();

	private static Cache<string, Tuple<Claim, bool>> mappingCache = null;

	internal readonly string SpoDsClaimType;

	internal readonly string MsoDsClaimType;

	internal readonly string MsoDsGroupIdClaimType;

	internal readonly string SpoDsClaimIssuer;

	internal readonly string MsoDsClaimIssuer;

	private readonly string MsodsObjectIdPropertyName;

	public static void ClearMappingCache()
	{
		lock (mappingCacheLock)
		{
			mappingCache = null;
		}
	}

	public SpoMsoAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, int cacheSize, int groupIdStateCacheSize, bool useLdapS, bool allowUnmappedSids, int maxSidsPerQuery, string msoDsClaimType, string msoDsGroupIdClaimType, string spoDsClaimType, string msoDsClaimIssuer, string spoDsClaimIssuer, string objectSidPropertyName, string msodsObjectIdPropertyName)
		: base(searcher, tenantIdMapper, sidEncoder, nodeLocal, groupIdStateCacheSize, useLdapS, allowUnmappedSids, allowUnmappedDenyClaims: false, maxSidsPerQuery, objectSidPropertyName)
	{
		SpoDsClaimType = spoDsClaimType ?? "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
		MsoDsClaimType = msoDsClaimType ?? "http://schemas.microsoft.com/ws/2008/06/identity/claims/group";
		MsoDsGroupIdClaimType = msoDsGroupIdClaimType ?? "http://schemas.microsoft.com/office/2015/11/groupobjectid";
		SpoDsClaimIssuer = spoDsClaimIssuer ?? "Forms:rolemanager";
		MsoDsClaimIssuer = msoDsClaimIssuer ?? "ClaimProvider:Tenant";
		MsodsObjectIdPropertyName = msodsObjectIdPropertyName;
		propertiesToGetFromActiveDirectory = new Dictionary<string, SpoDsSearchResult.PropertyType>
		{
			{
				objectSidPropertyName,
				SpoDsSearchResult.PropertyType.SidProperty
			},
			{
				msodsObjectIdPropertyName,
				SpoDsSearchResult.PropertyType.GuidProperty
			}
		};
		if (cacheSize != 0 && cacheSize != AclMapperFactory.DefaultCacheSize)
		{
			SpoMsoAclMapper.cacheSize = cacheSize;
		}
	}

	public SpoMsoAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, bool allowUnmappedSids)
		: this(searcher, tenantIdMapper, sidEncoder, nodeLocal, AclMapperFactory.DefaultCacheSize, AclMapperFactory.DefaultCacheSize, useLdapS: false, allowUnmappedSids, AclMapperFactory.DefaultMaxSidsPerQuery, null, null, null, null, null, "objectSid", "msOnline-ObjectId")
	{
	}

	public SpoMsoAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, bool allowUnmappedSids, int maxSidsPerQuery)
		: this(searcher, tenantIdMapper, sidEncoder, nodeLocal, AclMapperFactory.DefaultCacheSize, AclMapperFactory.DefaultCacheSize, useLdapS: false, allowUnmappedSids, maxSidsPerQuery, null, null, null, null, null, "objectSid", "msOnline-ObjectId")
	{
	}

	protected override MappingContext GetMappingContext(Guid tenantId)
	{
		return new SpoMsoMappingContext(this, tenantId);
	}

	private bool IsSpoDsSid(ClaimsCollectionEntry entry)
	{
		if (SpoDsClaimType.Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase) && SpoDsClaimIssuer.Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
		{
			return !entry.Claim.Value.StartsWith("spo-grid-all-users", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
