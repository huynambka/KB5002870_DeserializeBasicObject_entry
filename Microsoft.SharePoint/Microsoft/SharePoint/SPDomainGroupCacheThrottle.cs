using System;
using System.Globalization;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DEF RID: 7663
	internal static class SPDomainGroupCacheThrottle
	{
		// Token: 0x06012EC1 RID: 77505 RVA: 0x00747BF2 File Offset: 0x00745DF2
		internal static void ChargeMigrationQuota()
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				return;
			}
			SPDomainGroupCacheThrottle.ChargeQuota(SPResourceKind.DomainGroupCacheMigrationInvalidations, 1);
		}

		// Token: 0x06012EC2 RID: 77506 RVA: 0x00747C04 File Offset: 0x00745E04
		internal static void ChargeQuota()
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				return;
			}
			SPDomainGroupCacheThrottle.ChargeQuota(SPResourceKind.DomainGroupCacheInvalidations, 1);
		}

		// Token: 0x06012EC3 RID: 77507 RVA: 0x00747C16 File Offset: 0x00745E16
		internal static void ChargeQuota(SPUser user)
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				return;
			}
			if (SPDomainGroupCacheThrottle.DoesPrincipalImpactQuota(user))
			{
				SPDomainGroupCacheThrottle.ChargeQuota(SPResourceKind.DomainGroupCacheInvalidations, 1);
			}
		}

		// Token: 0x06012EC4 RID: 77508 RVA: 0x00747C30 File Offset: 0x00745E30
		internal static void ChargeQuota(string loginName)
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				return;
			}
			if (SPDomainGroupCacheThrottle.DoesPrincipalImpactQuota(loginName))
			{
				SPDomainGroupCacheThrottle.ChargeQuota(SPResourceKind.DomainGroupCacheInvalidations, 1);
			}
		}

		// Token: 0x06012EC5 RID: 77509 RVA: 0x00747C4C File Offset: 0x00745E4C
		internal static bool KillSwitchEnabled()
		{
			bool flag = false;
			try
			{
				flag = SPKillSwitch.IsActivated(SPDomainGroupCacheThrottle.s_ThrottleKillSwitchId, "3/3/2017", "SPIN_Auth_DomainGroupCache");
				if (flag)
				{
					ULS.SendTraceTag(22107910U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "SPDomainGroupCacheThrottle kill switch is enabled. Throttles are disabled.");
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(22107911U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "SPDomainGroupCacheThrottle failed. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012EC6 RID: 77510 RVA: 0x00747CC4 File Offset: 0x00745EC4
		internal static void LogIfMigrationThrottleQuotaExceeded()
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				return;
			}
			ULS.SendTraceTag(22107912U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Checking quota for migration-instigated domain group cache operations.");
			try
			{
				SPAggregateResourceTally.CheckCurrent(SPResourceKind.DomainGroupCacheMigrationInvalidations, 1);
			}
			catch (SPResourceBudgetExceededException ex)
			{
				ULS.SendTraceTag(22107913U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Domain group cache resource budget for migration-instigated operations exceeded. Exception: '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x06012EC7 RID: 77511 RVA: 0x00747D30 File Offset: 0x00745F30
		internal static void ThrowIfThrottleQuotaExceeded()
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				return;
			}
			ULS.SendTraceTag(22107914U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Checking quota for domain group cache operations, not in the scope of a single principal.");
			try
			{
				SPAggregateResourceTally.CheckCurrent(SPResourceKind.DomainGroupCacheInvalidations, 1);
			}
			catch (SPResourceBudgetExceededException)
			{
				ULS.SendTraceTag(22107915U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Domain group cache resource budget exceeded.");
				throw;
			}
		}

		// Token: 0x06012EC8 RID: 77512 RVA: 0x00747D90 File Offset: 0x00745F90
		internal static void ThrowIfThrottleQuotaExceeded(SPUser user)
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				return;
			}
			if (SPDomainGroupCacheThrottle.DoesPrincipalImpactQuota(user))
			{
				ULS.SendTraceTag(22107916U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Checking quota for domain group cache operations. User: '{0}'.", new object[] { user.LoginName });
				try
				{
					SPAggregateResourceTally.CheckCurrent(SPResourceKind.DomainGroupCacheInvalidations, 1);
				}
				catch (SPResourceBudgetExceededException)
				{
					ULS.SendTraceTag(22107917U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Domain group cache resource budget exceeded. User: '{0}'.", new object[] { user.LoginName });
					throw;
				}
			}
		}

		// Token: 0x06012EC9 RID: 77513 RVA: 0x00747E18 File Offset: 0x00746018
		internal static void ThrowIfThrottleQuotaExceeded(string loginName)
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				return;
			}
			if (SPDomainGroupCacheThrottle.DoesPrincipalImpactQuota(loginName))
			{
				ULS.SendTraceTag(22107918U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Checking quota for domain group cache operations. User: '{0}'.", new object[] { loginName });
				try
				{
					SPAggregateResourceTally.CheckCurrent(SPResourceKind.DomainGroupCacheInvalidations, 1);
				}
				catch (SPResourceBudgetExceededException)
				{
					ULS.SendTraceTag(22107919U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Domain group cache resource budget exceeded. User: '{0}'.", new object[] { loginName });
					throw;
				}
			}
		}

		// Token: 0x06012ECA RID: 77514 RVA: 0x00747E98 File Offset: 0x00746098
		private static void ChargeQuota(SPResourceKind resourceKind, int operationCount)
		{
			try
			{
				ULS.SendTraceTag(22107920U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Charging domain group cache invalidation quota. Resource: '{0}', Operation count: '{1}'.", new object[]
				{
					resourceKind.ToString(),
					operationCount.ToString(CultureInfo.InvariantCulture)
				});
				SPAggregateResourceTally.ChargeCurrent(resourceKind, operationCount);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22107921U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "ChargeQuota failed. Exception: '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x06012ECB RID: 77515 RVA: 0x00747F20 File Offset: 0x00746120
		private static bool DoesPrincipalImpactQuota(SPUser user)
		{
			bool flag = false;
			if (user == null)
			{
				ULS.SendTraceTag(22107922U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "DoesPrincipalImpactQuota returns false because supplied user is null.");
			}
			else if (!user.IsDomainGroup)
			{
				ULS.SendTraceTag(22107923U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DoesPrincipalImpactQuota returns false because supplied user is not a domain group.");
			}
			else
			{
				ULS.SendTraceTag(22107924U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DoesPrincipalImpactQuota returns true because supplied user is a domain group.");
				flag = true;
			}
			return flag;
		}

		// Token: 0x06012ECC RID: 77516 RVA: 0x00747F84 File Offset: 0x00746184
		private static bool DoesPrincipalImpactQuota(string loginName)
		{
			bool flag = false;
			try
			{
				if (string.IsNullOrWhiteSpace(loginName))
				{
					ULS.SendTraceTag(22107925U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "DoesPrincipalImpactQuota returns false because supplied loginName is null or contains only white space. LoginName: '{0}'.", new object[] { loginName ?? "Null" });
				}
				else if (!SPClaimEncodingManager.IsEncodedClaimNonUser(loginName))
				{
					ULS.SendTraceTag(22107926U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DoesPrincipalImpactQuota returns false because supplied loginName is not an encoded non-user claim. LoginName: '{0}'.", new object[] { loginName });
				}
				else
				{
					ULS.SendTraceTag(22107927U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "DoesPrincipalImpactQuota returns true because supplied login name represents a domain group. LoginName: '{0}'.", new object[] { loginName });
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(22107928U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "DoesPrincipalImpactQuota failed. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0400C658 RID: 50776
		private static readonly Guid s_ThrottleKillSwitchId = new Guid("E3DFBE54-1D2A-4F5A-972D-B9DE678FC3BC");
	}
}
