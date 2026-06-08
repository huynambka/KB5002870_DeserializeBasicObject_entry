using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

// Token: 0x02000FCF RID: 4047
internal class SPOneTimeUserLogger
{
	// Token: 0x0600A428 RID: 42024 RVA: 0x00423BBE File Offset: 0x00421DBE
	internal SPOneTimeUserLogger()
	{
		this.m_logged = 0;
	}

	// Token: 0x0600A429 RID: 42025 RVA: 0x00423BCD File Offset: 0x00421DCD
	internal void Log(HttpContext context, string userName)
	{
		if (Interlocked.CompareExchange(ref this.m_logged, 1, 0) == 0)
		{
			this.LogInternal(context, userName);
		}
	}

	// Token: 0x0600A42A RID: 42026 RVA: 0x00423BE8 File Offset: 0x00421DE8
	private void LogInternal(HttpContext context, string userName)
	{
		SPFarm local = SPFarm.Local;
		SPWebApplication context2 = SPWebApplication.Context;
		List<string> list = null;
		if (local != null && local.UserLicensingEnabled && context2 != null && context2.UseClaimsAuthentication)
		{
			context2.GetUserLicensesFromClaims(out list);
			if (list.Count == 0)
			{
				list.Add("Unlicensed");
			}
		}
		else
		{
			list = new List<string>();
			SPOneTimeUserLogger.EnsureDefaultServerLicense(local);
			if (!string.IsNullOrEmpty(SPOneTimeUserLogger.s_defaultServerLicense))
			{
				list.Add(SPOneTimeUserLogger.s_defaultServerLicense);
			}
		}
		if (list != null && list.Count > 0)
		{
			List<Guid> associatedIds = local.UserLicensableEntityMappingManager.GetAssociatedIds(list);
			if (associatedIds == null || associatedIds.Count <= 0)
			{
				return;
			}
			object obj = associatedIds.ToArray();
			string text = ((context.Request != null) ? context.Request.UserHostAddress : string.Empty);
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				requestAny.Request.ReportUALLicense(ref obj, userName, text);
				return;
			}
		}
		ULS.SendTraceTag(1943751U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to report available licenses for the current user: {0}", new object[] { userName });
	}

	// Token: 0x0600A42B RID: 42027 RVA: 0x00423D0C File Offset: 0x00421F0C
	private static void EnsureDefaultServerLicense(SPFarm contextFarm)
	{
		if (string.IsNullOrEmpty(SPOneTimeUserLogger.s_defaultServerLicense) && contextFarm != null && contextFarm.Products != null)
		{
			SPOneTimeUserLogger.s_defaultServerLicense = "Foundation";
			foreach (Guid guid in contextFarm.Products)
			{
				if (guid.Equals(SPOneTimeUserLogger.OfficeServerPremium) || guid.Equals(SPOneTimeUserLogger.OfficeServerPremiumTrial))
				{
					SPOneTimeUserLogger.s_defaultServerLicense = "Enterprise";
					break;
				}
				if (guid.Equals(SPOneTimeUserLogger.OfficeServerStandard) || guid.Equals(SPOneTimeUserLogger.OfficeServerStandardTrial))
				{
					SPOneTimeUserLogger.s_defaultServerLicense = "Standard";
					break;
				}
			}
		}
	}

	// Token: 0x0600A42C RID: 42028 RVA: 0x00423DD4 File Offset: 0x00421FD4
	internal static SPOneTimeUserLogger Factory(string username)
	{
		return new SPOneTimeUserLogger();
	}

	// Token: 0x04005E48 RID: 24136
	private int m_logged;

	// Token: 0x04005E49 RID: 24137
	private static string s_defaultServerLicense;

	// Token: 0x04005E4A RID: 24138
	private static Guid OfficeServerStandard = ServerLicenseStates.MOSS_Bypass.Acid;

	// Token: 0x04005E4B RID: 24139
	private static Guid OfficeServerStandardTrial = ServerLicenseStates.MOSS_BypassTrial180.Acid;

	// Token: 0x04005E4C RID: 24140
	private static Guid OfficeServerPremium = ServerLicenseStates.MOSSPremium_Bypass.Acid;

	// Token: 0x04005E4D RID: 24141
	private static Guid OfficeServerPremiumTrial = ServerLicenseStates.MOSSPremium_BypassTrial180.Acid;
}
