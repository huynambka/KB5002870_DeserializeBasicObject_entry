using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class MsoSpoAclMapper : AbstractAclMapper
{
	private class MsoSpoMappingCacheLock
	{
	}

	protected class MsoSpoMappingContext : MappingContext
	{
		private readonly MsoSpoAclMapper aclMapper;

		internal MsoSpoMappingContext(MsoSpoAclMapper aclMapper, Guid tenantId)
			: base(aclMapper, tenantId)
		{
			this.aclMapper = aclMapper;
		}

		internal override Cache<string, Tuple<Claim, bool>> GetCache()
		{
			Cache<string, Tuple<Claim, bool>> mappingCache = MsoSpoAclMapper.mappingCache;
			if (mappingCache == null)
			{
				lock (mappingCacheLock)
				{
					if (MsoSpoAclMapper.mappingCache == null)
					{
						MsoSpoAclMapper.mappingCache = new Cache<string, Tuple<Claim, bool>>(cacheSize);
					}
					mappingCache = MsoSpoAclMapper.mappingCache;
				}
			}
			return mappingCache;
		}

		internal override bool PreProcessClaimsEntry(ClaimsCollectionEntry entry, ClaimsCollection result, ref string objectId)
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Expected O, but got Unknown
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Expected O, but got Unknown
			if (!aclMapper.IsMsoDsObjectId(entry) && !aclMapper.IsMsoDsGroupId(entry))
			{
				result.AddEntryAndNormalize(entry);
				return true;
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSGroupIdStateDontMapObjectId) && !base.UseGroupIds)
			{
				objectId = entry.Claim.Value;
				if (objectId == null)
				{
					return true;
				}
				objectId = objectId.ToUpper();
				return false;
			}
			if (aclMapper.IsMsoDsObjectId(entry) || aclMapper.IsMsoDsGroupIdWrongIssuer(entry))
			{
				result.AddEntryAndNormalize(new ClaimsCollectionEntry(new Claim(aclMapper.MsoDsGroupIdClaimType, entry.Claim.Value, entry.Claim.ValueType, entry.Claim.Issuer, aclMapper.MsoDsClaimIssuer), entry.IsDeny));
				return true;
			}
			result.AddEntryAndNormalize(entry);
			return true;
		}

		internal override Claim GenerateClaimFromSearchResult(IDirectorySearchResult searchResult)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			string property = searchResult.GetProperty(aclMapper.ObjectSidPropertyName);
			if (property == null)
			{
				return null;
			}
			return new Claim(aclMapper.SpoDsClaimType, property, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", aclMapper.SpoDsClaimIssuer);
		}
	}

	private static int cacheSize = AclMapperFactory.DefaultCacheSize;

	private static readonly MsoSpoMappingCacheLock mappingCacheLock = new MsoSpoMappingCacheLock();

	private static Cache<string, Tuple<Claim, bool>> mappingCache = null;

	internal readonly string SpoDsClaimType;

	internal readonly string MsoDsClaimType;

	internal readonly string MsoDsGroupIdClaimType;

	internal readonly string SpoDsClaimIssuer;

	internal readonly string MsoDsClaimIssuer;

	internal readonly bool DisableMsoSpoAclMapper;

	private readonly string ObjectSidPropertyName;

	public static void ClearMappingCache()
	{
		lock (mappingCacheLock)
		{
			mappingCache = null;
		}
	}

	public MsoSpoAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, int cacheSize, int groupIdStateCacheSize, bool useLdapS, bool allowUnmappedSids, int maxSidsPerQuery, string msoDsClaimType, string msoDsGroupIdClaimType, string spoDsClaimType, string msoDsClaimIssuer, string spoDsClaimIssuer, string objectSidPropertyName, string msodsObjectIdPropertyName, bool disableMsoSpoAclMapper)
		: base(searcher, tenantIdMapper, sidEncoder, nodeLocal, groupIdStateCacheSize, useLdapS, allowUnmappedSids, allowUnmappedDenyClaims: false, maxSidsPerQuery, msodsObjectIdPropertyName)
	{
		SpoDsClaimType = spoDsClaimType ?? "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
		MsoDsClaimType = msoDsClaimType ?? "http://schemas.microsoft.com/ws/2008/06/identity/claims/group";
		MsoDsGroupIdClaimType = msoDsGroupIdClaimType ?? "http://schemas.microsoft.com/office/2015/11/groupobjectid";
		SpoDsClaimIssuer = spoDsClaimIssuer ?? "Forms:rolemanager";
		MsoDsClaimIssuer = msoDsClaimIssuer ?? "ClaimProvider:Tenant";
		DisableMsoSpoAclMapper = disableMsoSpoAclMapper;
		ObjectSidPropertyName = objectSidPropertyName;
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
			MsoSpoAclMapper.cacheSize = cacheSize;
		}
	}

	public MsoSpoAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, bool allowUnmappedSids)
		: this(searcher, tenantIdMapper, sidEncoder, nodeLocal, AclMapperFactory.DefaultCacheSize, AclMapperFactory.DefaultCacheSize, useLdapS: false, allowUnmappedSids, AclMapperFactory.DefaultMaxSidsPerQuery, null, null, null, null, null, "objectSid", "msOnline-ObjectId", disableMsoSpoAclMapper: false)
	{
	}

	public MsoSpoAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, bool allowUnmappedSids, int maxSidsPerQuery)
		: this(searcher, tenantIdMapper, sidEncoder, nodeLocal, AclMapperFactory.DefaultCacheSize, AclMapperFactory.DefaultCacheSize, useLdapS: false, allowUnmappedSids, maxSidsPerQuery, null, null, null, null, null, "objectSid", "msOnline-ObjectId", disableMsoSpoAclMapper: false)
	{
	}

	protected override MappingContext GetMappingContext(Guid tenantId)
	{
		return new MsoSpoMappingContext(this, tenantId);
	}

	internal bool IsMsoDsObjectId(ClaimsCollectionEntry entry)
	{
		if (MsoDsClaimType.Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase))
		{
			if (!MsoDsClaimIssuer.Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
			{
				return SpoDsClaimIssuer.Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	internal bool IsMsoDsGroupId(ClaimsCollectionEntry entry)
	{
		if (MsoDsGroupIdClaimType.Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase))
		{
			if (!MsoDsClaimIssuer.Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
			{
				return SpoDsClaimIssuer.Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	internal bool IsMsoDsGroupIdWrongIssuer(ClaimsCollectionEntry entry)
	{
		if (MsoDsGroupIdClaimType.Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase))
		{
			return SpoDsClaimIssuer.Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
