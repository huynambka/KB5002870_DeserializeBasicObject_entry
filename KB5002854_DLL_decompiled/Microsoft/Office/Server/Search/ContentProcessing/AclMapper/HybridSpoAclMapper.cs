using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class HybridSpoAclMapper : AbstractAclMapper
{
	private class HybridMappingCacheLock
	{
	}

	protected class HybridMappingContext : MappingContext
	{
		private readonly HybridSpoAclMapper aclMapper;

		internal HybridMappingContext(HybridSpoAclMapper aclMapper, Guid tenantId)
			: base(aclMapper, tenantId)
		{
			this.aclMapper = aclMapper;
		}

		private Claim CreateEveryoneExceptExternalUsersClaim()
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			return new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", string.Format(CultureInfo.InvariantCulture, "spo-grid-all-users/{0}", new object[1] { base.TenantId }), "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "Forms:rolemanager");
		}

		private bool HandleSharepointEveryoneOrAllUsersClaim(ClaimsCollectionEntry entry, ClaimsCollection result)
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Expected O, but got Unknown
			if ("http://sharepoint.microsoft.com/claims/2009/08/isauthenticated".Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase) && "http://www.w3.org/2001/XMLSchema#string".Equals(entry.Claim.ValueType, StringComparison.OrdinalIgnoreCase) && "true".Equals(entry.Claim.Value, StringComparison.OrdinalIgnoreCase) && "SharePoint".Equals(entry.Claim.Issuer, StringComparison.OrdinalIgnoreCase) && "SecurityTokenService".Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
			{
				result.AddEntryAndNormalize(new ClaimsCollectionEntry(CreateEveryoneExceptExternalUsersClaim(), entry.IsDeny));
				return true;
			}
			if ("http://schemas.microsoft.com/sharepoint/2009/08/claims/identityprovider".Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase))
			{
				if ("http://www.w3.org/2001/XMLSchema#string".Equals(entry.Claim.ValueType, StringComparison.OrdinalIgnoreCase) && "windows".Equals(entry.Claim.Value, StringComparison.OrdinalIgnoreCase) && "SharePoint".Equals(entry.Claim.Issuer, StringComparison.OrdinalIgnoreCase) && "SecurityTokenService".Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
				{
					result.AddEntryAndNormalize(new ClaimsCollectionEntry(CreateEveryoneExceptExternalUsersClaim(), entry.IsDeny));
				}
				return true;
			}
			return false;
		}

		private bool HandleSpecialSids(string sid, ClaimsCollectionEntry entry, ClaimsCollection result)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			if (EveryoneSids.Contains(sid))
			{
				result.AddEntryAndNormalize(new ClaimsCollectionEntry(CreateEveryoneExceptExternalUsersClaim(), entry.IsDeny));
				return true;
			}
			if (SidsToKeep.Contains(sid))
			{
				result.AddEntryAndNormalize(entry);
				return true;
			}
			if (SidsToDrop.Contains(sid))
			{
				return true;
			}
			return false;
		}

		internal override Cache<string, Tuple<Claim, bool>> GetCache()
		{
			Cache<string, Tuple<Claim, bool>> cache = (base.UseGroupIds ? msodsMappingCache : spodsMappingCache);
			if (cache == null)
			{
				lock (mappingCacheLock)
				{
					if (base.UseGroupIds)
					{
						if (msodsMappingCache == null)
						{
							msodsMappingCache = new Cache<string, Tuple<Claim, bool>>(cacheSize);
						}
						cache = msodsMappingCache;
					}
					else
					{
						if (spodsMappingCache == null)
						{
							spodsMappingCache = new Cache<string, Tuple<Claim, bool>>(cacheSize);
						}
						cache = spodsMappingCache;
					}
				}
			}
			return cache;
		}

		internal override bool PreProcessClaimsEntry(ClaimsCollectionEntry entry, ClaimsCollection result, ref string sid)
		{
			if (HandleSharepointEveryoneOrAllUsersClaim(entry, result))
			{
				return true;
			}
			if (!SecurityConstants.IsSidClaim(entry.Claim.ClaimType))
			{
				result.AddEntryAndNormalize(entry);
				return true;
			}
			sid = entry.Claim.Value;
			if (sid == null)
			{
				return true;
			}
			sid = sid.ToUpper();
			if (HandleSpecialSids(sid, entry, result))
			{
				return true;
			}
			return false;
		}

		internal override Claim GenerateClaimFromSearchResult(IDirectorySearchResult searchResult)
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected O, but got Unknown
			string property = searchResult.GetProperty(aclMapper.WindowsLiveNetIdPropertyName);
			if (property != null)
			{
				return new Claim(aclMapper.MappedUserClaimType, property, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", aclMapper.MappedUserClaimIssuer);
			}
			string propertyName;
			string text;
			string text2;
			if (!base.UseGroupIds)
			{
				propertyName = aclMapper.ObjectSidPropertyName;
				text = aclMapper.MappedGroupClaimType;
				text2 = aclMapper.MappedGroupClaimIssuer;
			}
			else
			{
				propertyName = aclMapper.MsOnlineObjectIdPropertyName;
				text = aclMapper.MappedGroupIdClaimType;
				text2 = aclMapper.MappedGroupIdClaimIssuer;
			}
			string property2 = searchResult.GetProperty(propertyName);
			if (property2 == null)
			{
				return null;
			}
			return new Claim(text, property2, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", text2);
		}
	}

	private static int cacheSize = AclMapperFactory.DefaultCacheSize;

	private static readonly HybridMappingCacheLock mappingCacheLock = new HybridMappingCacheLock();

	private static Cache<string, Tuple<Claim, bool>> spodsMappingCache = null;

	private static Cache<string, Tuple<Claim, bool>> msodsMappingCache = null;

	private static readonly HashSet<string> SidsToKeep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static readonly HashSet<string> EveryoneSids = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "S-1-1-0", "S-1-5-11" };

	private static readonly HashSet<string> SidsToDrop = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"S-1-0", "S-1-0-0", "S-1-1", "S-1-2", "S-1-2-0", "S-1-2-1", "S-1-3", "S-1-3-0", "S-1-3-1", "S-1-3-2",
		"S-1-3-3", "S-1-3-4", "S-1-5-80-0", "S-1-4", "S-1-5", "S-1-5-1", "S-1-5-2", "S-1-5-3", "S-1-5-4", "S-1-5-6",
		"S-1-5-7", "S-1-5-8", "S-1-5-9", "S-1-5-10", "S-1-5-12", "S-1-5-13", "S-1-5-14", "S-1-5-15", "S-1-5-17", "S-1-5-18",
		"S-1-5-19", "S-1-5-20", "S-1-5-32-544", "S-1-5-32-545", "S-1-5-32-546", "S-1-5-32-547", "S-1-5-32-548", "S-1-5-32-549", "S-1-5-32-550", "S-1-5-32-551",
		"S-1-5-32-552", "S-1-5-64-10", "S-1-5-64-14", "S-1-5-64-21", "S-1-5-80", "S-1-5-80-0", "S-1-5-83-0", "S-1-16-0", "S-1-16-4096", "S-1-16-8192",
		"S-1-16-8448", "S-1-16-12288", "S-1-16-16384", "S-1-16-20480", "S-1-16-28672", "S-1-5-32-554", "S-1-5-32-555", "S-1-5-32-556", "S-1-5-32-557", "S-1-5-32-558",
		"S-1-5-32-559", "S-1-5-32-560", "S-1-5-32-561", "S-1-5-32-562", "S-1-5-32-569", "S-1-5-32-573", "S-1-5-32-574", "S-1-5-32-575", "S-1-5-32-576", "S-1-5-32-577",
		"S-1-5-32-578", "S-1-5-32-579", "S-1-5-32-580"
	};

	internal readonly string MappedUserClaimType;

	internal readonly string MappedGroupClaimType;

	internal readonly string MappedGroupIdClaimType;

	internal readonly string MappedUserClaimIssuer;

	internal readonly string MappedGroupClaimIssuer;

	internal readonly string MappedGroupIdClaimIssuer;

	private readonly string OnPremSecurityIdPropertyName;

	private readonly string ObjectSidPropertyName;

	private readonly string WindowsLiveNetIdPropertyName;

	private readonly string MsOnlineObjectIdPropertyName;

	public static void ClearMappingCache()
	{
		lock (mappingCacheLock)
		{
			spodsMappingCache = null;
			msodsMappingCache = null;
		}
	}

	public HybridSpoAclMapper(IDirectorySearcher activeDirectorySearcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, int cacheSize, int groupIdStateCacheSize, bool useLdapS, bool allowUnmappedSids, int maxSidsPerQuery, string mappedUserClaimType, string mappedGroupClaimType, string mappedGroupIdClaimType, string mappedUserClaimIssuer, string mappedGroupClaimIssuer, string mappedGroupIdClaimIssuer, string onPremSidPropertyName, string objectSidPropertyName, string windowsLiveIdPropertyName, string msOnlineObjectIdPropertyName)
		: base(activeDirectorySearcher, tenantIdMapper, sidEncoder, nodeLocal, groupIdStateCacheSize, useLdapS, allowUnmappedSids, allowUnmappedDenyClaims: true, maxSidsPerQuery, onPremSidPropertyName)
	{
		MappedUserClaimType = mappedUserClaimType ?? "http://sharepoint.microsoft.com/claims/2009/08/provideruserkey";
		MappedGroupClaimType = mappedGroupClaimType ?? "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
		MappedGroupIdClaimType = mappedGroupIdClaimType ?? "http://schemas.microsoft.com/office/2015/11/groupobjectid";
		MappedUserClaimIssuer = mappedUserClaimIssuer ?? "Forms:membership";
		MappedGroupClaimIssuer = mappedGroupClaimIssuer ?? "Forms:rolemanager";
		MappedGroupIdClaimIssuer = mappedGroupIdClaimIssuer ?? "ClaimProvider:Tenant";
		OnPremSecurityIdPropertyName = onPremSidPropertyName;
		ObjectSidPropertyName = objectSidPropertyName;
		WindowsLiveNetIdPropertyName = windowsLiveIdPropertyName;
		MsOnlineObjectIdPropertyName = msOnlineObjectIdPropertyName;
		propertiesToGetFromActiveDirectory = new Dictionary<string, SpoDsSearchResult.PropertyType>();
		propertiesToGetFromActiveDirectory[objectSidPropertyName] = SpoDsSearchResult.PropertyType.SidProperty;
		if (!objectSidPropertyName.Equals(onPremSidPropertyName))
		{
			propertiesToGetFromActiveDirectory[onPremSidPropertyName] = SpoDsSearchResult.PropertyType.SidProperty;
		}
		propertiesToGetFromActiveDirectory[windowsLiveIdPropertyName] = SpoDsSearchResult.PropertyType.StringProperty;
		propertiesToGetFromActiveDirectory[msOnlineObjectIdPropertyName] = SpoDsSearchResult.PropertyType.GuidProperty;
		if (cacheSize != 0 && cacheSize != AclMapperFactory.DefaultCacheSize)
		{
			HybridSpoAclMapper.cacheSize = cacheSize;
		}
	}

	public HybridSpoAclMapper(IDirectorySearcher activeDirectorySearcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, bool allowUnmappedSids)
		: this(activeDirectorySearcher, tenantIdMapper, sidEncoder, nodeLocal, AclMapperFactory.DefaultCacheSize, AclMapperFactory.DefaultCacheSize, useLdapS: false, allowUnmappedSids, AclMapperFactory.DefaultMaxSidsPerQuery, null, null, null, null, null, null, "msOnline-OnPremiseSecurityIdentifier", "objectSid", "spo-windowslivenetid", "msOnline-ObjectId")
	{
	}

	public HybridSpoAclMapper(IDirectorySearcher activeDirectorySearcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, bool allowUnmappedSids, int maxSidsPerQuery)
		: this(activeDirectorySearcher, tenantIdMapper, sidEncoder, nodeLocal, AclMapperFactory.DefaultCacheSize, AclMapperFactory.DefaultCacheSize, useLdapS: false, allowUnmappedSids, maxSidsPerQuery, null, null, null, null, null, null, "msOnline-OnPremiseSecurityIdentifier", "objectSid", "spo-windowslivenetid", "msOnline-ObjectId")
	{
	}

	protected override MappingContext GetMappingContext(Guid tenantId)
	{
		return new HybridMappingContext(this, tenantId);
	}
}
