using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Utilities;
using Microsoft.SharePoint.FederatedDirectory;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public abstract class AbstractAclMapper
{
	private class GroupIdStateCacheLock
	{
	}

	protected abstract class MappingContext
	{
		private readonly Guid tenantId;

		private readonly string tenantIdAsString;

		private AbstractAclMapper abstractAclMapper;

		private bool? useGroupIds;

		private Cache<string, Tuple<Claim, bool>> cache;

		internal Guid TenantId => tenantId;

		protected AbstractAclMapper AbstractAclMapper => abstractAclMapper;

		internal bool UseGroupIds
		{
			get
			{
				if (useGroupIds.HasValue)
				{
					return useGroupIds.Value;
				}
				bool flag = AbstractAclMapper.UseGroupId(tenantId);
				useGroupIds = flag;
				return flag;
			}
		}

		internal Cache<string, Tuple<Claim, bool>> Cache
		{
			get
			{
				if (cache == null)
				{
					cache = GetCache();
				}
				return cache;
			}
		}

		internal abstract Cache<string, Tuple<Claim, bool>> GetCache();

		protected MappingContext(AbstractAclMapper aclMapper, Guid tenantId)
		{
			abstractAclMapper = aclMapper;
			this.tenantId = tenantId;
			tenantIdAsString = tenantId.ToString();
			cache = null;
		}

		internal abstract bool PreProcessClaimsEntry(ClaimsCollectionEntry entry, ClaimsCollection result, ref string sid);

		internal abstract Claim GenerateClaimFromSearchResult(IDirectorySearchResult searchResult);

		private string MakeKey(string sid)
		{
			if (SPKillSwitch.IsActivated(AclMappingPrefixCacheKeyKillSwitch, "2017-07-05", "AclMappingPrefixCacheKeyKillSwitch"))
			{
				return sid;
			}
			return tenantIdAsString + ":" + sid;
		}

		internal CacheEntry<string, Tuple<Claim, bool>> GetFromCache(string sid)
		{
			return Cache.Get(MakeKey(sid), 0L);
		}

		internal void UpdateCache(string sid, Claim claim, bool isDeny)
		{
			Cache.Update(MakeKey(sid), new Tuple<Claim, bool>(claim, isDeny), 0L);
		}
	}

	protected IDictionary<string, SpoDsSearchResult.PropertyType> propertiesToGetFromActiveDirectory;

	protected readonly IDirectorySearcher activeDirectorySearcher;

	protected readonly ITenantIdMapper tenantIdMapper;

	protected readonly INodeLocal nodeLocal;

	protected readonly ISidEncoder sidEncoder;

	protected readonly bool useLdapS;

	protected readonly bool allowUnmappedSids;

	protected readonly bool allowUnmappedDenyClaims;

	protected readonly int maxSidsPerQuery;

	protected readonly string keyPropertyName;

	private static GroupIdStateCacheLock groupIdStateCacheLock = new GroupIdStateCacheLock();

	private static TimedMemoryCache<Guid, GroupIdState?> groupIdStateCache;

	private static Stopwatch cacheStopwatch;

	private static readonly Guid GroupIdStateLookupKillSwitch2 = new Guid("D5517843-66BF-4061-B832-F4CB5B2FF1C0");

	private static readonly Guid AclMappingPrefixCacheKeyKillSwitch = new Guid("9391932A-8599-4D8A-993C-4A2285E01D3D");

	private static readonly Guid DefaultPartitionId = new Guid("0c37852b-34d0-418e-91c6-2ac25af4be5b");

	protected int SidLookups;

	protected int SidCacheHits;

	protected int SidCacheMisses;

	protected int SidMappingFailures;

	protected int LdapLookups;

	protected long LdapLookupTime;

	internal GroupIdState? GroupIdStateOverride;

	protected AbstractAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, int groupIdStateCacheSize, bool useLdapS, bool allowUnmappedSids, bool allowUnmappedDenyClaims, int maxSidsPerQuery, string keyPropertyName)
	{
		this.keyPropertyName = keyPropertyName;
		activeDirectorySearcher = searcher;
		this.tenantIdMapper = tenantIdMapper;
		this.sidEncoder = sidEncoder;
		this.nodeLocal = nodeLocal;
		this.useLdapS = useLdapS;
		this.allowUnmappedSids = allowUnmappedSids;
		this.allowUnmappedDenyClaims = allowUnmappedDenyClaims;
		this.maxSidsPerQuery = maxSidsPerQuery;
		if (groupIdStateCache != null)
		{
			return;
		}
		lock (groupIdStateCacheLock)
		{
			if (groupIdStateCache == null)
			{
				groupIdStateCache = new TimedMemoryCache<Guid, GroupIdState?>(groupIdStateCacheSize, AclMapperFactory.DefaultGroupIdStateCacheLifetime);
				cacheStopwatch = new Stopwatch();
				cacheStopwatch.Start();
			}
		}
	}

	protected AbstractAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, bool allowUnmappedSids, bool allowUnmappedDenyClaims, string keyPropertyName)
		: this(searcher, tenantIdMapper, sidEncoder, nodeLocal, AclMapperFactory.DefaultCacheSize, useLdapS: false, allowUnmappedSids, allowUnmappedDenyClaims, AclMapperFactory.DefaultMaxSidsPerQuery, keyPropertyName)
	{
	}

	protected AbstractAclMapper(IDirectorySearcher searcher, ITenantIdMapper tenantIdMapper, ISidEncoder sidEncoder, INodeLocal nodeLocal, bool allowUnmappedSids, bool allowUnmappedDenyClaims, int maxSidsPerQuery, string keyPropertyName)
		: this(searcher, tenantIdMapper, sidEncoder, nodeLocal, AclMapperFactory.DefaultCacheSize, useLdapS: false, allowUnmappedSids, allowUnmappedDenyClaims, maxSidsPerQuery, keyPropertyName)
	{
	}

	protected abstract MappingContext GetMappingContext(Guid tenantId);

	public ClaimsCollection Map(Guid tenantId, ClaimsCollection claims)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		MappingContext mappingContext = GetMappingContext(tenantId);
		ClaimsCollection result = new ClaimsCollection();
		Dictionary<string, ClaimsCollectionEntry> dictionary = new Dictionary<string, ClaimsCollectionEntry>();
		foreach (ClaimsCollectionEntry claim in claims)
		{
			string sid = "";
			if (!mappingContext.PreProcessClaimsEntry(claim, result, ref sid))
			{
				SidLookups++;
				if (!FetchClaimFromCache(mappingContext, claim, sid, result))
				{
					AddClaimsToMap(dictionary, claim, sid);
				}
			}
		}
		if (dictionary.Count > 0)
		{
			LookupClaimsInActiveDirectory(dictionary, mappingContext, result);
		}
		return result;
	}

	private void LookupClaimsInActiveDirectory(Dictionary<string, ClaimsCollectionEntry> claimsToMap, MappingContext mappingContext, ClaimsCollection result)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Stopwatch stopwatch = new Stopwatch();
		bool flag = false;
		int count = claimsToMap.Count;
		int num = 0;
		stopwatch.Start();
		LdapLookups++;
		try
		{
			string text = tenantIdMapper.GetActiveDirectoryOrgUnit(mappingContext.TenantId);
			if (Guid.Empty.Equals(mappingContext.TenantId) && string.IsNullOrEmpty(text))
			{
				foreach (KeyValuePair<string, ClaimsCollectionEntry> item in claimsToMap)
				{
					result.AddEntry(item.Value);
				}
				num = count;
			}
			else
			{
				if (string.IsNullOrEmpty(text))
				{
					throw new DirectoryObjectNotFoundException($"No directory context available for ACL mapping for tenant {mappingContext.TenantId}.Tenant not active on farm?)");
				}
				if (text.IndexOf('/') < 0)
				{
					text = PrefixFqdn(text);
				}
				string ldapLocation = (useLdapS ? "LDAPS://" : "LDAP://") + text;
				ClaimsCollection val = ActiveDirectoryLookup(ldapLocation, mappingContext, claimsToMap);
				result.UnionWith(val);
				num = val.Count;
			}
			flag = true;
		}
		finally
		{
			stopwatch.Stop();
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			LdapLookupTime += elapsedMilliseconds;
			ULS.SendTraceTag(17040914u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "ACL Mapper:  Directory lookup for tenant <name>{0}</name>:  {1} claims, {2} results in {3} ms ({4})", new object[5]
			{
				mappingContext.TenantId,
				count,
				num,
				elapsedMilliseconds,
				flag ? "success" : "exception"
			});
			ULS.SendTraceTag(17040915u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "ACL Mapper:  SID Lookups: {0}, Cache hits: {1}, Cache misses: {2} Failing: {3};   LDAP lookups: {4}, avg: {5} ms", new object[6]
			{
				SidLookups,
				SidCacheHits,
				SidCacheMisses,
				SidMappingFailures,
				LdapLookups,
				LdapLookupTime / LdapLookups
			});
		}
	}

	private ClaimsCollection ActiveDirectoryLookup(string ldapLocation, MappingContext mappingContext, Dictionary<string, ClaimsCollectionEntry> claimsToLookup)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ClaimsCollection val = new ClaimsCollection();
		IEnumerable<string> enumerable = BuildFilter(claimsToLookup);
		foreach (string item in enumerable)
		{
			ActiveDirectoryLookupBatch(ldapLocation, mappingContext, item, val, claimsToLookup);
		}
		if (claimsToLookup.Count != 0)
		{
			if (!allowUnmappedSids)
			{
				throw new MissingSpodsResponseException("Not all SIDs have been mapped. Failing document.");
			}
			foreach (KeyValuePair<string, ClaimsCollectionEntry> item2 in claimsToLookup)
			{
				mappingContext.UpdateCache(item2.Key, item2.Value.Claim, isDeny: false);
				if (!allowUnmappedDenyClaims && item2.Value.IsDeny)
				{
					throw new MissingSpodsResponseException("A deny claim was not mapped. Failing document.");
				}
				val.AddClaim(item2.Value.Claim, item2.Value.IsDeny);
			}
		}
		return val;
	}

	private void ActiveDirectoryLookupBatch(string ldapLocation, MappingContext mappingContext, string queryFilter, ClaimsCollection mappedClaims, IDictionary<string, ClaimsCollectionEntry> claimsToLookup)
	{
		List<string> list = new List<string>();
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(17182862u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "ActiveDirectoryLookupBatch: ldapLocation = <name>{0}</name>, queryFilter = <name>{1}</name>", new object[2] { ldapLocation, queryFilter });
		}
		IEnumerable<IDirectorySearchResult> enumerable = ((string.IsNullOrEmpty(queryFilter) || !(queryFilter != "(|)")) ? new IDirectorySearchResult[0] : activeDirectorySearcher.Execute(ldapLocation, queryFilter, propertiesToGetFromActiveDirectory));
		foreach (IDirectorySearchResult item in enumerable)
		{
			string property = item.GetProperty(keyPropertyName);
			if (property == null)
			{
				ULS.SendTraceTag(17040916u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "{0} not found in the SPODS result", new object[1] { keyPropertyName });
				return;
			}
			property = property.ToUpper();
			if (!claimsToLookup.TryGetValue(property, out var value))
			{
				ULS.SendTraceTag(17040917u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "SPODS result contained a unknown SID");
				return;
			}
			Claim val = mappingContext.GenerateClaimFromSearchResult(item);
			if (val == null)
			{
				list.Add(property);
				continue;
			}
			mappedClaims.AddClaim(val, value.IsDeny);
			claimsToLookup.Remove(property);
			mappingContext.UpdateCache(property, val, isDeny: true);
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			if (list.Count != 0)
			{
				ULS.SendTraceTag(17040918u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Received ActiveDirectory response(s) without an '" + keyPropertyName + "' value. SIDs: {0}", new object[1] { string.Join(", ", list) });
			}
			if (claimsToLookup.Count != 0)
			{
				ULS.SendTraceTag(17040919u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Found unmapped SIDs: {0}", new object[1] { string.Join(", ", claimsToLookup.Keys) });
			}
		}
		SidMappingFailures += claimsToLookup.Count;
	}

	protected bool FetchClaimFromCache(MappingContext mappingContext, ClaimsCollectionEntry entry, string sid, ClaimsCollection result)
	{
		CacheEntry<string, Tuple<Claim, bool>> fromCache = mappingContext.GetFromCache(sid);
		if (fromCache == null)
		{
			SidCacheMisses++;
			return false;
		}
		SidCacheHits++;
		bool item = fromCache.Value.Item2;
		if (entry.IsDeny && !allowUnmappedDenyClaims && !item)
		{
			throw new MissingSpodsResponseException("A deny claim was not mapped. Failing document.");
		}
		entry.Claim = fromCache.Value.Item1;
		result.AddEntryAndNormalize(entry);
		return true;
	}

	public static string PrefixFqdn(string activeDirectoryOrgUnit)
	{
		int num = PushTenantHandler.SkipFqdnPrefix(activeDirectoryOrgUnit);
		if (num > 0)
		{
			return activeDirectoryOrgUnit;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num2 = 0;
		int num3;
		while ((num3 = activeDirectoryOrgUnit.IndexOf(",dc=", num2, StringComparison.OrdinalIgnoreCase)) >= num2)
		{
			num3 += ",dc=".Length;
			num2 = activeDirectoryOrgUnit.IndexOf(',', num3);
			if (num2 < 0)
			{
				num2 = activeDirectoryOrgUnit.Length;
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('.');
			}
			stringBuilder.Append(activeDirectoryOrgUnit.Substring(num3, num2 - num3));
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Append('/').Append(activeDirectoryOrgUnit);
			return stringBuilder.ToString();
		}
		return activeDirectoryOrgUnit;
	}

	protected IEnumerable<string> BuildFilter(Dictionary<string, ClaimsCollectionEntry> claimsToLookup)
	{
		List<string> list = new List<string>(1);
		StringBuilder stringBuilder = null;
		int num = maxSidsPerQuery;
		foreach (ClaimsCollectionEntry value in claimsToLookup.Values)
		{
			if (num >= maxSidsPerQuery)
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
				}
				else
				{
					list.Add(BuildFilterEnd(stringBuilder));
				}
				BuildFilterStart(stringBuilder);
				num = 0;
			}
			BuildFilterAppend(stringBuilder, value);
			num++;
		}
		if (stringBuilder != null)
		{
			list.Add(BuildFilterEnd(stringBuilder));
		}
		return list;
	}

	private void BuildFilterStart(StringBuilder filterBuilder)
	{
		filterBuilder.Clear();
		filterBuilder.Append("(|");
	}

	private void BuildFilterAppend(StringBuilder filterBuilder, ClaimsCollectionEntry entry)
	{
		string value;
		try
		{
			value = sidEncoder.EncodeSid(entry.Claim.Value);
		}
		catch (ArgumentException)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(17182863u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "BuildFilterAppend ArgumentException");
			}
			return;
		}
		filterBuilder.Append("(");
		filterBuilder.Append(keyPropertyName);
		filterBuilder.Append("=");
		filterBuilder.Append(value);
		filterBuilder.Append(")");
	}

	private string BuildFilterEnd(StringBuilder filterBuilder)
	{
		filterBuilder.Append(")");
		return filterBuilder.ToString();
	}

	protected static void AddClaimsToMap(IDictionary<string, ClaimsCollectionEntry> claimsToMap, ClaimsCollectionEntry entry, string sid)
	{
		if (claimsToMap.TryGetValue(sid, out var value))
		{
			if (value.IsDeny != entry.IsDeny)
			{
				value.IsDeny = true;
			}
		}
		else
		{
			claimsToMap.Add(sid, entry);
		}
	}

	public GroupIdState GetGroupIdState(Guid siteSubscriptionId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		if (GroupIdStateOverride.HasValue)
		{
			return GroupIdStateOverride.Value;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		CacheEntry<Guid, GroupIdState?> cacheEntry = groupIdStateCache.Get(siteSubscriptionId, cacheStopwatch.ElapsedMilliseconds);
		if (cacheEntry != null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(18957443u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Tenant {0} group ID state from cache: {1} (Lookup time: {2} ms)", new object[3] { siteSubscriptionId, cacheEntry.Value, stopwatch.ElapsedMilliseconds });
			}
			stopwatch.Stop();
			return ReturnState(cacheEntry.Value);
		}
		GroupIdState? val;
		if (SPKillSwitch.IsActivated(GroupIdStateLookupKillSwitch2, "2016-12-08", "GroupIdStateLookup2"))
		{
			stopwatch.Stop();
			val = null;
		}
		else if (siteSubscriptionId.Equals(Guid.Empty) || siteSubscriptionId.Equals(DefaultPartitionId))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(19965773u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Tenant {0} group ID state fallback to SidTokenGroups since default/null site subscription ID", new object[1] { siteSubscriptionId });
			}
			stopwatch.Stop();
			val = (GroupIdState)0;
		}
		else if (!SearchAdminUtils.IsSpo())
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(19965774u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Tenant {0} group ID state fallback to SidTokenGroups since not on SPO", new object[1] { siteSubscriptionId });
			}
			stopwatch.Stop();
			val = (GroupIdState)0;
		}
		else
		{
			stopwatch.Stop();
			Stopwatch stopwatch2 = new Stopwatch();
			stopwatch2.Start();
			val = AclMapperHelper.GetGroupIdState(siteSubscriptionId, nodeLocal);
			ULS.SendTraceTag(18957444u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Get and cache group ID migration state for tenant {0} = {1}, time: {2} ms", new object[3] { siteSubscriptionId, val, stopwatch2.ElapsedMilliseconds });
			stopwatch2.Stop();
		}
		groupIdStateCache.Update(siteSubscriptionId, val, cacheStopwatch.ElapsedMilliseconds);
		return ReturnState(val);
	}

	private GroupIdState ReturnState(GroupIdState? state)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!state.HasValue)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSGroupIdStateThrowIfFailure))
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSGroupIdStateThrowTransientFailure))
				{
					throw new MissingMigrationStateException("Could not get group ID migration state for tenant");
				}
				throw new EvaluationException("Could not get group ID migration state for tenant");
			}
			return (GroupIdState)0;
		}
		return state.Value;
	}

	public bool UseGroupId(Guid siteSubscriptionId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		GroupIdState groupIdState = GetGroupIdState(siteSubscriptionId);
		if ((int)groupIdState != 2 && (int)groupIdState != 3 && (int)groupIdState != 4)
		{
			return (int)groupIdState == 5;
		}
		return true;
	}
}
