using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public abstract class AbstractContextClaimMapper : IClaimDecoder
{
	private AbstractClaimMapperFactory _owner;

	protected AbstractClaimMapperFactory Owner => _owner;

	public abstract IDictionary<char, string> ClaimTypeMap { get; }

	protected AbstractContextClaimMapper(AbstractClaimMapperFactory owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		_owner = owner;
	}

	protected virtual ClaimsCollectionEntry SubstituteClaim(ClaimsCollectionEntry entry)
	{
		return entry;
	}

	protected virtual bool ShouldMap(Claim claim)
	{
		return claim != null;
	}

	protected abstract void LookupClaims(IDictionary<Claim, ClaimsCollectionEntry> claimsToMap, ClaimsCollection result);

	public ClaimsCollection Map(ClaimsCollection claims)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		if (claims == null)
		{
			return null;
		}
		ClaimsCollection val = new ClaimsCollection();
		Dictionary<Claim, ClaimsCollectionEntry> dictionary = new Dictionary<Claim, ClaimsCollectionEntry>((IEqualityComparer<Claim>)ClaimsComparer.OrdinalIgnoreCase);
		int num = 0;
		foreach (ClaimsCollectionEntry claim in claims)
		{
			ClaimsCollectionEntry val2 = SubstituteClaim(claim);
			if (val2 == null || val2.Claim == null)
			{
				if (claim.IsDeny)
				{
					throw new UnmappableClaimException("Hybrid ACL mapping: Deny ACE with ignored hybrid claim.");
				}
			}
			else if (!ShouldMap(val2.Claim))
			{
				if (val2.IsDeny && "http://searchinternal/customunmapped".Equals(val2.Claim.ClaimType, StringComparison.OrdinalIgnoreCase))
				{
					throw new UnmappableClaimException("Hybrid ACL mapping:  Deny ACE with unknown/unmappable hybrid claim.");
				}
				val.AddEntryAndNormalize(val2);
			}
			else
			{
				num++;
				AddMappedEntry(dictionary, val2);
			}
		}
		_owner.RecordClaimLookupStatistics(num);
		if (dictionary.Count > 0)
		{
			LookupClaims(dictionary, val);
		}
		return val;
	}

	protected internal static void AddMappedEntry(IDictionary<Claim, ClaimsCollectionEntry> claimsToMap, ClaimsCollectionEntry entry)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		if (claimsToMap == null)
		{
			throw new ArgumentNullException("claimsToMap");
		}
		if (entry == null)
		{
			throw new ArgumentNullException("entry");
		}
		if (claimsToMap.TryGetValue(entry.Claim, out var value))
		{
			if (value.IsDeny != entry.IsDeny)
			{
				value.IsDeny = true;
			}
		}
		else
		{
			ClaimsCollectionEntry value2 = new ClaimsCollectionEntry((Claim)null, entry.IsDeny);
			claimsToMap.Add(entry.Claim, value2);
		}
	}

	public abstract Claim Decode(string encodedClaim, out bool deferred);

	public abstract void DecodeBatch(ClaimsCollection claims, ICollection<string> deferredClaimsGrant, ICollection<string> deferredClaimsDeny);
}
