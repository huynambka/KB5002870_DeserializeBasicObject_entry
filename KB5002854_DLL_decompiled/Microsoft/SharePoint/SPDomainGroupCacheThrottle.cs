using System;
using System.Globalization;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal static class SPDomainGroupCacheThrottle
{
	private static readonly Guid s_ThrottleKillSwitchId = new Guid("E3DFBE54-1D2A-4F5A-972D-B9DE678FC3BC");

	internal static void ChargeMigrationQuota()
	{
		if (!KillSwitchEnabled())
		{
			ChargeQuota(SPResourceKind.DomainGroupCacheMigrationInvalidations, 1);
		}
	}

	internal static void ChargeQuota()
	{
		if (!KillSwitchEnabled())
		{
			ChargeQuota(SPResourceKind.DomainGroupCacheInvalidations, 1);
		}
	}

	internal static void ChargeQuota(SPUser user)
	{
		if (!KillSwitchEnabled() && DoesPrincipalImpactQuota(user))
		{
			ChargeQuota(SPResourceKind.DomainGroupCacheInvalidations, 1);
		}
	}

	internal static void ChargeQuota(string loginName)
	{
		if (!KillSwitchEnabled() && DoesPrincipalImpactQuota(loginName))
		{
			ChargeQuota(SPResourceKind.DomainGroupCacheInvalidations, 1);
		}
	}

	internal static bool KillSwitchEnabled()
	{
		bool flag = false;
		try
		{
			flag = SPKillSwitch.IsActivated(s_ThrottleKillSwitchId, "3/3/2017", "SPIN_Auth_DomainGroupCache");
			if (flag)
			{
				ULS.SendTraceTag(22107910u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "SPDomainGroupCacheThrottle kill switch is enabled. Throttles are disabled.");
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(22107911u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "SPDomainGroupCacheThrottle failed. Exception: '{0}'.", ex);
		}
		return flag;
	}

	internal static void LogIfMigrationThrottleQuotaExceeded()
	{
		if (KillSwitchEnabled())
		{
			return;
		}
		ULS.SendTraceTag(22107912u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Checking quota for migration-instigated domain group cache operations.");
		try
		{
			SPAggregateResourceTally.CheckCurrent(SPResourceKind.DomainGroupCacheMigrationInvalidations, 1);
		}
		catch (SPResourceBudgetExceededException ex)
		{
			ULS.SendTraceTag(22107913u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Domain group cache resource budget for migration-instigated operations exceeded. Exception: '{0}'.", ex);
		}
	}

	internal static void ThrowIfThrottleQuotaExceeded()
	{
		if (KillSwitchEnabled())
		{
			return;
		}
		ULS.SendTraceTag(22107914u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Checking quota for domain group cache operations, not in the scope of a single principal.");
		try
		{
			SPAggregateResourceTally.CheckCurrent(SPResourceKind.DomainGroupCacheInvalidations, 1);
		}
		catch (SPResourceBudgetExceededException)
		{
			ULS.SendTraceTag(22107915u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Domain group cache resource budget exceeded.");
			throw;
		}
	}

	internal static void ThrowIfThrottleQuotaExceeded(SPUser user)
	{
		if (KillSwitchEnabled() || !DoesPrincipalImpactQuota(user))
		{
			return;
		}
		ULS.SendTraceTag(22107916u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Checking quota for domain group cache operations. User: '{0}'.", user.LoginName);
		try
		{
			SPAggregateResourceTally.CheckCurrent(SPResourceKind.DomainGroupCacheInvalidations, 1);
		}
		catch (SPResourceBudgetExceededException)
		{
			ULS.SendTraceTag(22107917u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Domain group cache resource budget exceeded. User: '{0}'.", user.LoginName);
			throw;
		}
	}

	internal static void ThrowIfThrottleQuotaExceeded(string loginName)
	{
		if (KillSwitchEnabled() || !DoesPrincipalImpactQuota(loginName))
		{
			return;
		}
		ULS.SendTraceTag(22107918u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Checking quota for domain group cache operations. User: '{0}'.", loginName);
		try
		{
			SPAggregateResourceTally.CheckCurrent(SPResourceKind.DomainGroupCacheInvalidations, 1);
		}
		catch (SPResourceBudgetExceededException)
		{
			ULS.SendTraceTag(22107919u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Domain group cache resource budget exceeded. User: '{0}'.", loginName);
			throw;
		}
	}

	private static void ChargeQuota(SPResourceKind resourceKind, int operationCount)
	{
		try
		{
			ULS.SendTraceTag(22107920u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Charging domain group cache invalidation quota. Resource: '{0}', Operation count: '{1}'.", resourceKind.ToString(), operationCount.ToString(CultureInfo.InvariantCulture));
			SPAggregateResourceTally.ChargeCurrent(resourceKind, operationCount);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22107921u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "ChargeQuota failed. Exception: '{0}'.", ex);
		}
	}

	private static bool DoesPrincipalImpactQuota(SPUser user)
	{
		bool result = false;
		if (user == null)
		{
			ULS.SendTraceTag(22107922u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "DoesPrincipalImpactQuota returns false because supplied user is null.");
		}
		else if (!user.IsDomainGroup)
		{
			ULS.SendTraceTag(22107923u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DoesPrincipalImpactQuota returns false because supplied user is not a domain group.");
		}
		else
		{
			ULS.SendTraceTag(22107924u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DoesPrincipalImpactQuota returns true because supplied user is a domain group.");
			result = true;
		}
		return result;
	}

	private static bool DoesPrincipalImpactQuota(string loginName)
	{
		bool result = false;
		try
		{
			if (string.IsNullOrWhiteSpace(loginName))
			{
				ULS.SendTraceTag(22107925u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "DoesPrincipalImpactQuota returns false because supplied loginName is null or contains only white space. LoginName: '{0}'.", loginName ?? "Null");
			}
			else if (!SPClaimEncodingManager.IsEncodedClaimNonUser(loginName))
			{
				ULS.SendTraceTag(22107926u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DoesPrincipalImpactQuota returns false because supplied loginName is not an encoded non-user claim. LoginName: '{0}'.", loginName);
			}
			else
			{
				ULS.SendTraceTag(22107927u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DoesPrincipalImpactQuota returns true because supplied login name represents a domain group. LoginName: '{0}'.", loginName);
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(22107928u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "DoesPrincipalImpactQuota failed. Exception: '{0}'.", ex);
		}
		return result;
	}
}
