using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

internal class SPOneTimeUserLogger
{
	private int m_logged;

	private static string s_defaultServerLicense;

	private static Guid OfficeServerStandard = ServerLicenseStates.MOSS_Bypass.Acid;

	private static Guid OfficeServerStandardTrial = ServerLicenseStates.MOSS_BypassTrial180.Acid;

	private static Guid OfficeServerPremium = ServerLicenseStates.MOSSPremium_Bypass.Acid;

	private static Guid OfficeServerPremiumTrial = ServerLicenseStates.MOSSPremium_BypassTrial180.Acid;

	internal SPOneTimeUserLogger()
	{
		m_logged = 0;
	}

	internal void Log(HttpContext context, string userName)
	{
		if (Interlocked.CompareExchange(ref m_logged, 1, 0) == 0)
		{
			LogInternal(context, userName);
		}
	}

	private void LogInternal(HttpContext context, string userName)
	{
		SPFarm local = SPFarm.Local;
		SPWebApplication context2 = SPWebApplication.Context;
		List<string> licenses = null;
		if (local != null && local.UserLicensingEnabled && context2 != null && context2.UseClaimsAuthentication)
		{
			context2.GetUserLicensesFromClaims(out licenses);
			if (licenses.Count == 0)
			{
				licenses.Add("Unlicensed");
			}
		}
		else
		{
			licenses = new List<string>();
			EnsureDefaultServerLicense(local);
			if (!string.IsNullOrEmpty(s_defaultServerLicense))
			{
				licenses.Add(s_defaultServerLicense);
			}
		}
		if (licenses != null && licenses.Count > 0)
		{
			List<Guid> associatedIds = local.UserLicensableEntityMappingManager.GetAssociatedIds(licenses);
			if (associatedIds != null && associatedIds.Count > 0)
			{
				object pvarRoleIds = associatedIds.ToArray();
				string bstrIPAddr = ((context.Request != null) ? context.Request.UserHostAddress : string.Empty);
				using SPRequestAny sPRequestAny = SPFarm.RequestAny;
				sPRequestAny.Request.ReportUALLicense(ref pvarRoleIds, userName, bstrIPAddr);
			}
		}
		else
		{
			ULS.SendTraceTag(1943751u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to report available licenses for the current user: {0}", userName);
		}
	}

	private static void EnsureDefaultServerLicense(SPFarm contextFarm)
	{
		if (!string.IsNullOrEmpty(s_defaultServerLicense) || !(contextFarm != null) || contextFarm.Products == null)
		{
			return;
		}
		s_defaultServerLicense = "Foundation";
		foreach (Guid product in contextFarm.Products)
		{
			if (product.Equals(OfficeServerPremium) || product.Equals(OfficeServerPremiumTrial))
			{
				s_defaultServerLicense = "Enterprise";
				break;
			}
			if (product.Equals(OfficeServerStandard) || product.Equals(OfficeServerStandardTrial))
			{
				s_defaultServerLicense = "Standard";
				break;
			}
		}
	}

	internal static SPOneTimeUserLogger Factory(string username)
	{
		return new SPOneTimeUserLogger();
	}
}
