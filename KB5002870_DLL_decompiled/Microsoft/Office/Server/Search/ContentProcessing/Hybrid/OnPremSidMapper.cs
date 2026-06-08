using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;
using System.Text;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.Office.Server.Search.ContentProcessing.Hybrid;

public sealed class OnPremSidMapper : ISidMapper
{
	private const long LogStatisticsInterval = 1000L;

	private readonly ISidLookupService lookupService;

	private readonly string label;

	private long successCount;

	private long lookupFailedCount;

	private long invalidInputCount;

	private long lookupTime;

	public OnPremSidMapper(string label, ISidLookupService lookupService)
	{
		this.label = label;
		this.lookupService = lookupService;
	}

	public string Map(byte[] spClaimBytes, Guid tenantId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		SortedSet<string> sortedSet = new SortedSet<string>();
		try
		{
			ClaimsCollection val = DecodeClaims(spClaimBytes);
			foreach (ClaimsCollectionEntry item in val)
			{
				Claim claim = item.Claim;
				if (claim != null && SecurityConstants.IsSidClaim(claim.ClaimType))
				{
					SecurityIdentifier sid = new SecurityIdentifier(claim.Value);
					AdUserInfo adUserInfo = lookupService.Lookup(tenantId, sid);
					if (adUserInfo != null)
					{
						sortedSet.Add(CreatePersonFieldValue(adUserInfo));
						successCount++;
					}
					else
					{
						lookupFailedCount++;
					}
				}
				else
				{
					invalidInputCount++;
				}
			}
		}
		catch (Exception ex)
		{
			if (!(ex is ArgumentNullException) && !(ex is ArgumentException))
			{
				throw;
			}
			invalidInputCount++;
			ULS.SendTraceTag(20797520u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid: SidMapper({0}) unable to map SID for tenant <name>{1}</name>: {2}.", new object[3] { label, tenantId, ex });
		}
		finally
		{
			stopwatch.Stop();
			lookupTime += stopwatch.ElapsedMilliseconds;
			if (successCount + invalidInputCount + lookupFailedCount >= 1000)
			{
				ULS.SendTraceTag(20797521u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Hybrid: SidMapper({0}) Success:{1} NotFound:{2} Error:{3} Duration:{4}ms", new object[5] { label, successCount, lookupFailedCount, invalidInputCount, lookupTime });
				successCount = 0L;
				invalidInputCount = 0L;
				lookupFailedCount = 0L;
				lookupTime = 0L;
			}
		}
		return string.Join(";", sortedSet);
	}

	private static ClaimsCollection DecodeClaims(byte[] claimBytes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0010: Expected O, but got Unknown
		ClaimsCollection val = new ClaimsCollection();
		try
		{
			SpClaimsUtils.DecodeSpClaims(claimBytes, val);
			return val;
		}
		catch (EvaluationException ex)
		{
			EvaluationException ex2 = ex;
			if (ex2.ErrorId == 3102)
			{
				throw new ArgumentException("Invalid claim byte array input", (Exception)(object)ex2);
			}
			throw;
		}
	}

	private static string CreatePersonFieldValue(AdUserInfo user)
	{
		if (string.IsNullOrEmpty(user.DisplayName) || string.IsNullOrEmpty(user.Mail) || string.IsNullOrEmpty(user.UserPrincipalName) || user.OnPremisesSecurityIdentifier == null)
		{
			throw new ArgumentException("Incomplete user information");
		}
		string text = CreateMembershipCompactClaim(user);
		return $"{user.Mail} | {user.DisplayName} | {HexEncoded(text)} {text}";
	}

	private static string CreateMembershipCompactClaim(AdUserInfo user)
	{
		return $"i:0#.f|membership|{user.UserPrincipalName}";
	}

	private static string HexEncoded(string value)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		return string.Join(string.Empty, bytes.Select((byte b) => b.ToString("X2")));
	}
}
