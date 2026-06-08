using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Utilities;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class TenantClaimMapper : AbstractContextClaimMapper
{
	private class WorkListEntry
	{
		internal string EncodedClaim;

		internal Claim Claim;

		internal bool IsDeny;
	}

	internal const string GroupTypePrefix = "group:";

	internal const string UserTypePrefix = "user:";

	internal const string SidPrefix = "s-";

	internal const string MappingFunctionOnPremSid = "$onPremSid";

	internal const string MappingFunctionUser = "$user";

	internal const string MappingFunctionGroup = "$group";

	internal const string PatternVariableSuffix = "$suffix";

	private const string NullSid = "S-1-0";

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

	private readonly InstrumentedCache<Claim, Claim> _claimCache;

	private readonly InstrumentedCache<string, Claim> _decoderCache;

	private readonly Stopwatch _cacheClock;

	private readonly IDictionary<string, int> _mapCounts;

	private readonly IDictionary<string, Claim> _ruleMap;

	private readonly IDirectoryConnector _directoryConnector;

	private readonly HybridFeaturesFlags _hybridFeatures;

	private static Claim _removedSidClaim;

	private Claim _everyoneExceptExternalUsersClaim;

	public Guid TenantId { get; protected set; }

	public HybridFeaturesFlags HybridFeatures => _hybridFeatures;

	protected internal AbstractTenantClaimMapperFactory MyOwner => base.Owner as AbstractTenantClaimMapperFactory;

	internal static Claim RemovedSidClaim
	{
		get
		{
			if (_removedSidClaim == null)
			{
				_removedSidClaim = CreateSidClaim("S-1-0");
			}
			return _removedSidClaim;
		}
	}

	public Claim EveryoneExceptExternalUsersClaim
	{
		get
		{
			if (_everyoneExceptExternalUsersClaim == null)
			{
				_everyoneExceptExternalUsersClaim = CreateEveryoneExceptExternalUsersClaim();
			}
			return _everyoneExceptExternalUsersClaim;
		}
	}

	public override IDictionary<char, string> ClaimTypeMap => null;

	public static Claim CreateUserIdentityClaim(string puid)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		return new Claim("http://sharepoint.microsoft.com/claims/2009/08/provideruserkey", puid, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "Forms:membership");
	}

	public static Claim CreateGroupObjectIdClaim(string objectId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		return new Claim("http://schemas.microsoft.com/office/2015/11/groupobjectid", objectId, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "ClaimProvider:Tenant");
	}

	public static Claim CreateSidClaim(string sid)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		return new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid", sid, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "Windows");
	}

	public static Claim CreateUnmappedCustomClaim(string claim)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		return new Claim("http://searchinternal/customunmapped", claim, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "searchinternal");
	}

	internal static bool IsIgnored(Claim claim)
	{
		if ("http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid".Equals(claim.ClaimType, StringComparison.OrdinalIgnoreCase))
		{
			return "S-1-0".Equals(claim.Value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static Claim CreateEncodedSharePointClaim(string encodedClaim)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		return new Claim("http://schemas.microsoft.com/sharepoint/encodedclaimtype", encodedClaim, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "ClaimProvider");
	}

	public Claim CreateEveryoneExceptExternalUsersClaim()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		return new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", string.Format(CultureInfo.InvariantCulture, "spo-grid-all-users/{0}", new object[1] { TenantId }), "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "Forms:rolemanager");
	}

	private ClaimsCollectionEntry SubstituteSharepointEveryoneOrAllUsersClaim(ClaimsCollectionEntry entry)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		if ("http://sharepoint.microsoft.com/claims/2009/08/isauthenticated".Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase) && "http://www.w3.org/2001/XMLSchema#string".Equals(entry.Claim.ValueType, StringComparison.OrdinalIgnoreCase) && "true".Equals(entry.Claim.Value, StringComparison.OrdinalIgnoreCase) && "SharePoint".Equals(entry.Claim.Issuer, StringComparison.OrdinalIgnoreCase) && "SecurityTokenService".Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
		{
			return new ClaimsCollectionEntry(EveryoneExceptExternalUsersClaim, entry.IsDeny);
		}
		if ("http://schemas.microsoft.com/sharepoint/2009/08/claims/identityprovider".Equals(entry.Claim.ClaimType, StringComparison.OrdinalIgnoreCase))
		{
			if ("http://www.w3.org/2001/XMLSchema#string".Equals(entry.Claim.ValueType, StringComparison.OrdinalIgnoreCase) && "windows".Equals(entry.Claim.Value, StringComparison.OrdinalIgnoreCase) && "SharePoint".Equals(entry.Claim.Issuer, StringComparison.OrdinalIgnoreCase) && "SecurityTokenService".Equals(entry.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
			{
				return new ClaimsCollectionEntry(EveryoneExceptExternalUsersClaim, entry.IsDeny);
			}
			return null;
		}
		return entry;
	}

	internal TenantClaimMapper(AbstractTenantClaimMapperFactory owner, Guid tenantId, HybridFeaturesFlags hybridFeatures, IDictionary<string, int> mapCounts, IDictionary<string, Claim> ruleMap, IDirectoryConnector directoryConnector)
		: base(owner)
	{
		TenantId = tenantId;
		_hybridFeatures = hybridFeatures;
		_mapCounts = mapCounts;
		_ruleMap = ruleMap;
		_directoryConnector = directoryConnector;
		_cacheClock = new Stopwatch();
		_cacheClock.Start();
		if (_mapCounts != null)
		{
			int num = _mapCounts.Sum((KeyValuePair<string, int> m) => m.Value);
			int num2 = Math.Min(Math.Max(num * owner.ClaimCacheSizeRatio / 100, owner.ClaimCacheMinSize), owner.ClaimCacheMaxSize);
			long num3 = (long)owner.ClaimCacheLifetime * 60L * 1000;
			_claimCache = new InstrumentedCache<Claim, Claim>(num2, num3, (IEqualityComparer<Claim>)ClaimsComparer.OrdinalIgnoreCase);
			ULS.SendTraceTag(17360717u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Custom Claims Mapping: new TenantClaimMapper for tenant={0}: cacheSize={1}, cacheLifeTime={2}, totalCount={3}", new object[4] { tenantId, num2, num3, num });
		}
		if (_ruleMap != null)
		{
			int claimCacheMaxSize = owner.ClaimCacheMaxSize;
			long num4 = (long)owner.ClaimCacheLifetime * 60L * 1000;
			_decoderCache = new InstrumentedCache<string, Claim>(claimCacheMaxSize, num4, StringComparer.OrdinalIgnoreCase);
			ULS.SendTraceTag(34616720u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid Claim Mapping: new TenantClaimMapper for tenant={0}: cacheSize={1}, cacheLifeTime={2}", new object[3] { tenantId, claimCacheMaxSize, num4 });
		}
	}

	protected override ClaimsCollectionEntry SubstituteClaim(ClaimsCollectionEntry entry)
	{
		if (IsIgnored(entry.Claim))
		{
			return null;
		}
		return SubstituteSharepointEveryoneOrAllUsersClaim(entry);
	}

	protected override bool ShouldMap(Claim claim)
	{
		if (claim == null || _mapCounts == null || (HybridFeatures & HybridFeaturesFlags.CustomClaimsMapping) == 0)
		{
			return false;
		}
		return _mapCounts.ContainsKey(claim.ClaimType);
	}

	protected override void LookupClaims(IDictionary<Claim, ClaimsCollectionEntry> claimsToMap, ClaimsCollection result)
	{
		if (claimsToMap == null)
		{
			throw new ArgumentNullException("claimsToMap");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (_claimCache == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		Stopwatch stopwatch = new Stopwatch();
		foreach (KeyValuePair<Claim, ClaimsCollectionEntry> item in claimsToMap)
		{
			Claim key = item.Key;
			if (key != null)
			{
				CacheEntry<Claim, Claim> cacheEntry = _claimCache.Get2(key, _cacheClock.ElapsedMilliseconds);
				if (cacheEntry != null)
				{
					num++;
					item.Value.Claim = cacheEntry.Value;
				}
				else
				{
					num2++;
					stopwatch.Start();
					Claim val = MyOwner.LookupClaim(TenantId, key);
					stopwatch.Stop();
					_claimCache.Update2(key, val, stopwatch.ElapsedMilliseconds, _cacheClock.ElapsedMilliseconds);
					item.Value.Claim = val;
				}
				if (item.Value.Claim != null)
				{
					result.AddEntryAndNormalize(item.Value);
				}
			}
		}
		MyOwner.RecordClaimLookupStatistics(num, num2, stopwatch.ElapsedMilliseconds);
	}

	public override Claim Decode(string encodedClaim, out bool deferred)
	{
		if (_decoderCache == null || _ruleMap == null || encodedClaim == null)
		{
			deferred = false;
			return null;
		}
		bool flag = (HybridFeatures & HybridFeaturesFlags.MsodsSidMapping) != 0 && encodedClaim.StartsWith("s-", StringComparison.OrdinalIgnoreCase);
		if (flag)
		{
			if (EveryoneSids.Contains(encodedClaim))
			{
				deferred = false;
				return EveryoneExceptExternalUsersClaim;
			}
			if (SidsToDrop.Contains(encodedClaim))
			{
				deferred = false;
				return RemovedSidClaim;
			}
		}
		CacheEntry<string, Claim> cacheEntry = _decoderCache.Get2(encodedClaim, _cacheClock.ElapsedMilliseconds);
		if (cacheEntry != null)
		{
			MyOwner.RecordClaimDecodeStatisticsPre(1, 0);
			deferred = false;
			return cacheEntry.Value;
		}
		if (flag)
		{
			MyOwner.RecordClaimDecodeStatisticsPre(0, 1);
			deferred = true;
			return null;
		}
		foreach (KeyValuePair<string, Claim> item in _ruleMap)
		{
			if (encodedClaim.StartsWith(item.Key))
			{
				MyOwner.RecordClaimDecodeStatisticsPre(0, 1);
				deferred = true;
				return null;
			}
		}
		deferred = false;
		return null;
	}

	private Claim DecodeFinal(string inputClaim, IDictionary<string, string> lookupList)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		if ((HybridFeatures & HybridFeaturesFlags.MsodsSidMapping) != 0 && inputClaim.StartsWith("s-", StringComparison.OrdinalIgnoreCase))
		{
			string text = "$onPremSid(" + inputClaim + ")";
			Claim result = CreateSidClaim(text);
			lookupList[text] = null;
			return result;
		}
		foreach (KeyValuePair<string, Claim> item in _ruleMap)
		{
			if (inputClaim.StartsWith(item.Key))
			{
				string stringValue = inputClaim.Substring(item.Key.Length);
				string text2 = item.Value.Value.Replace("$suffix", AbstractMsodsDirectoryConnector.EscapeTemplateLiteral(stringValue));
				Claim result2 = new Claim(item.Value.ClaimType, text2, item.Value.ValueType, item.Value.Issuer, item.Value.OriginalIssuer);
				lookupList[text2] = null;
				return result2;
			}
		}
		return null;
	}

	public override void DecodeBatch(ClaimsCollection claims, ICollection<string> deferredClaimsGrant, ICollection<string> deferredClaimsDeny)
	{
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected O, but got Unknown
		if (_decoderCache == null || _ruleMap == null)
		{
			return;
		}
		int num = deferredClaimsGrant?.Count ?? 0;
		int num2 = deferredClaimsDeny?.Count ?? 0;
		ICollection<WorkListEntry> collection = new List<WorkListEntry>(num + num2);
		IDictionary<string, string> dictionary = new Dictionary<string, string>(num + num2);
		if (deferredClaimsGrant != null)
		{
			foreach (string item in deferredClaimsGrant)
			{
				Claim val = DecodeFinal(item, dictionary);
				if (val != null)
				{
					collection.Add(new WorkListEntry
					{
						EncodedClaim = item,
						Claim = val,
						IsDeny = false
					});
				}
			}
		}
		if (deferredClaimsDeny != null)
		{
			foreach (string item2 in deferredClaimsDeny)
			{
				Claim val2 = DecodeFinal(item2, dictionary);
				if (val2 != null)
				{
					collection.Add(new WorkListEntry
					{
						EncodedClaim = item2,
						Claim = val2,
						IsDeny = true
					});
				}
			}
		}
		if (num + num2 != collection.Count)
		{
			ULS.SendTraceTag(34927872u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid Claim Mapping: Tenant={0}: (internal error) ACL contained {1} grant and {2} deny claims that were deferred, but only {3} were recognized in second stage.", new object[4] { TenantId, num, num2, collection.Count });
		}
		if (collection.Count <= 0)
		{
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			_directoryConnector.LookupBatch(dictionary);
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			MyOwner.RecordClaimDecodeStatisticsPost(elapsedMilliseconds);
			int num3 = 0;
			int num4 = 0;
			foreach (WorkListEntry item3 in collection)
			{
				bool flag = false;
				string value = item3.Claim.Value;
				Claim val3;
				if (dictionary.TryGetValue(value, out var value2) && value2 != null)
				{
					if (value.StartsWith("$onPremSid"))
					{
						if (value2.StartsWith("group:", StringComparison.OrdinalIgnoreCase))
						{
							val3 = CreateGroupObjectIdClaim(value2.Substring("group:".Length));
						}
						else
						{
							if (!value2.StartsWith("user:", StringComparison.OrdinalIgnoreCase))
							{
								string text = $"Hybrid Claim Mapping: Tenant={TenantId}: OnPremisesSecurityIdentifier did not resolve to known directory object type: Input claim: <name>{item3.EncodedClaim}</name>, mapped to: <name>{value2}</name>";
								ULS.SendTraceTag(36716957u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, text);
								throw new UnmappableClaimException(text);
							}
							val3 = CreateUserIdentityClaim(value2.Substring("user:".Length));
						}
					}
					else
					{
						val3 = new Claim(item3.Claim.ClaimType, value2, item3.Claim.ValueType, item3.Claim.Issuer, item3.Claim.OriginalIssuer);
					}
					flag = true;
					num3++;
				}
				else
				{
					string text2 = $"Hybrid Claim Mapping: Tenant={TenantId}: Unknown/unmappable hybrid claim: <name>{item3.EncodedClaim}</name>";
					ULS.SendTraceTag(36716958u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, text2);
					val3 = CreateUnmappedCustomClaim(item3.EncodedClaim);
					num4++;
				}
				_decoderCache.Update2(item3.EncodedClaim, val3, elapsedMilliseconds, _cacheClock.ElapsedMilliseconds);
				if (val3 != null)
				{
					claims.AddClaimAndNormalize(val3, item3.IsDeny);
				}
				if (!flag && item3.IsDeny)
				{
					string text3 = $"Hybrid Claim Mapping: Tenant={TenantId}: Deny ACE with unknown/unmappable hybrid claim: <name>{item3.EncodedClaim}</name>";
					ULS.SendTraceTag(36716959u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, text3);
					throw new UnmappableClaimException(text3);
				}
			}
			ULS.SendTraceTag(34927873u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid Claim Mapping: Tenant={0}: Directory lookup: time={1}, claims mapped={2} unmapped={3}, cache {4}", new object[5] { TenantId, elapsedMilliseconds, num3, num4, _decoderCache.Statistics });
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(34927874u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Hybrid Claim Mapping: Tenant={0}: Exception during directory lookup, time={1}, exception={2}", new object[3]
			{
				TenantId,
				stopwatch.ElapsedMilliseconds,
				Logs.ExceptionInfo(ex3)
			});
			throw;
		}
	}
}
