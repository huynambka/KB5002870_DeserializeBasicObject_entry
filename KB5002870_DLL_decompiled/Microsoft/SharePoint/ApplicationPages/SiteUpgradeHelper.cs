using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.SiteHealth;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal static class SiteUpgradeHelper
{
	private static HashSet<int> globalInstalledLCIDs = null;

	private static object s_Lock = new object();

	private static string ProgressHtml = "<span id=\"lroProgressText\"></span><br /><br />";

	private static string ProgressText = "\r\n            <script>\r\n                lroMarkerSpan = document.getElementById('lroProgressText');\r\n                if (lroMarkerSpan != null)\r\n                {{\r\n                    if (lroMarkerSpan != null)\r\n                    {{\r\n                        lroMarkerSpan.innerHTML = '{0}';\r\n                    }}\r\n                }}\r\n            </script>\r\n        ";

	private static HashSet<int> GlobalInstalledLCIDs
	{
		get
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			if (globalInstalledLCIDs == null)
			{
				lock (s_Lock)
				{
					if (globalInstalledLCIDs == null)
					{
						globalInstalledLCIDs = new HashSet<int>();
						SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
						foreach (SPLanguage item in (SPBaseCollection)globalInstalledLanguages)
						{
							SPLanguage val = item;
							globalInstalledLCIDs.Add(val.LCID);
						}
					}
				}
			}
			return globalInstalledLCIDs;
		}
	}

	public static string GetResourceString(string strId, params object[] values)
	{
		string text = HttpContext.GetGlobalResourceObject("wss", strId, CultureInfo.CurrentUICulture) as string;
		return SPUtility.SubstituteArgumentValues(text, values);
	}

	public static void PerformPreUpgradeSiteHealthCheck(SPSite site)
	{
		PerformSiteHealthCheckCore(site, upgrade: true, "siteupgradestatus.aspx");
	}

	public static void PerformSiteHealthCheck(SPSite site)
	{
		PerformSiteHealthCheckCore(site, upgrade: false, "sitehealthcheckresults.aspx");
	}

	public static bool MissingLanguagePack(SPSite site)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPWeb item in (SPBaseCollection)site.AllWebs)
		{
			SPWeb val = item;
			SPWeb val2 = val;
			try
			{
				if (!GlobalInstalledLCIDs.Contains((int)val.Language))
				{
					return true;
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		return false;
	}

	private static void PerformSiteHealthCheckCore(SPSite site, bool upgrade, string passedRedirectPage)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		bool repair = upgrade;
		SPStatefulLongOperation.Begin(SPHttpUtility.HtmlEncode(GetResourceString("sitehealthcheck_pleasewait")), ProgressHtml, (BeginStatefulOperation)delegate(SPStatefulLongOperation _spStatefulLongOperation)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			bool passedAll = true;
			_spStatefulLongOperation.Run((RunStatefulOperation)delegate(SPLongOperationState spLongOperationState)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected O, but got Unknown
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				SPSite val = new SPSite(site.ID);
				try
				{
					SPSiteHealthChecker val2 = new SPSiteHealthChecker(val);
					SPSiteHealthSummary val3 = val2.Test(Guid.Empty, repair, true, spLongOperationState, ProgressText);
					passedAll = val3.FailedErrorCount == 0;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			string text = (passedAll ? passedRedirectPage : "sitehealthcheckresults.aspx");
			if (upgrade && passedAll)
			{
				SPSiteUpgradeManager.QueueSiteCollectionForUpgrade(site, (SPSiteUpgradeType)1, false, (byte)10);
				if (site.WebApplication.SiteUpgradeThrottleSettings.CanUpgradeInProcess(site))
				{
					SPInProcSiteUpgradeSession.TryUpgradeSiteInProc(site, (SPSiteUpgradeType)1);
				}
			}
			((SPLongOperation)_spStatefulLongOperation).End(text);
			((SPLongOperation)_spStatefulLongOperation).Dispose();
		});
	}
}
