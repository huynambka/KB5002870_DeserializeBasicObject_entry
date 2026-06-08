using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteStatusBar : WebControl
{
	private static readonly string redBackgroundColor = "#f8d4d4";

	private static readonly string yellowBackgroundColor = "#fff19d";

	private static readonly string bannerFontSize = "13px";

	private static readonly string bannerHeight = "18px";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		SPWeb web = SPContext.Current.Web;
		if (web == null)
		{
			return;
		}
		SPSite site = web.Site;
		if (!SPUtility.IsSearchCrawlerRequest(Page.Request) && site.NeedsB2BUpgrade)
		{
			SPSiteUpgradeManager.QueueSiteForUpgrade(site);
		}
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Context.Request, "IsDlg")))
		{
			string siteStatusBarScript = GetSiteStatusBarScript(web, ClientID);
			if (!string.IsNullOrEmpty(siteStatusBarScript))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), ClientID + "statusbar", siteStatusBarScript);
			}
		}
	}

	internal static string GetSiteStatusBarScript(SPWeb web, string controlID, string closeHandlingCode = "")
	{
		string format = "\r\n                function ExtendReminder()\r\n                {{\r\n                var xmlhttp = new XMLHttpRequest();\r\n                xmlhttp.open('POST', '{5}/_api/site/ExtendUpgradeReminderDate', true);\r\n                xmlhttp.setRequestHeader('x-requestdigest', document.forms[MSOWebPartPageFormName]['__REQUESTDIGEST'].value);\r\n                xmlhttp.onreadystatechange = function() {{ \r\n                    if(xmlhttp.readyState == 4 && xmlhttp.status == 200) {{ document.getElementById('status_preview'+'{3}').style.display='none'; }} \r\n                }}\r\n                xmlhttp.send();\r\n                return false;\r\n                }}\r\n            \r\n                function LaunchPreview()\r\n                {{\r\n                \r\n                var st = document.getElementById('status_preview' + '{3}');\r\n                if(st != null)\r\n                {{\r\n                    st.style.display = '';\r\n                    return;\r\n                }}\r\n                \r\n                st = document.createElement(\"div\");\r\n                st.id = \"status_preview\" + \"{3}\";\r\n                var rg = [];\r\n                rg.push(\"<div style='font-family: \\\"Segoe UI\\\", Tahoma, sans-serif; font-size:13px; min-height:24px; background: #f8d4d4; color:#4c4c4c; border:1px solid #f5a6a7;  padding:12px 14px 6px;'>\");\r\n                rg.push(\"<div id='\");\r\n                rg.push(st.id);\r\n                rg.push(\"_hiddenPriMsg\");\r\n                rg.push(\"' style='position:absolute; top:-2000px; width:1px; height:1px; overflow:hidden; z-index:3; word-wrap:normal;'>\");\r\n                rg.push(\"{0}\");\r\n                rg.push(\"</div>\");\r\n            \r\n                rg.push(\"<a id='sitestatusclose' href='#' style=\\\"text-decoration: none; padding:3px 5px; float:\");\r\n                if(document.documentElement.dir == 'rtl')\r\n                    rg.push(\"left;\\\"\");\r\n                else\r\n                    rg.push(\"right;\\\"\");\r\n                rg.push(\"onClick=\\\"document.getElementById('status_preview'+'{3}').style.display='none'; {6}; return false;\\\" title='{2}'><img style='border:0px;' src='/{4}/images/exit.png' title=''></a>\");\r\n                rg.push(\"<span id='\");\r\n                rg.push(\"status_preview\");\r\n                rg.push(\"_body\");\r\n                rg.push(\"' >\");\r\n                rg.push(\"{1}\");\r\n                rg.push(\"</span>\");\r\n                rg.push(\"</div>\");\r\n                st.innerHTML = rg.join(\"\");\r\n                st.setAttribute(\"role\", \"alert\");   // ARIA\r\n                st.setAttribute(\"aria-relevant\", \"all\");\r\n                st.setAttribute(\"aria-live\", \"polite\");\r\n                document.body.insertBefore(st, document.body.childNodes[0]);\r\n                }}\r\n                LaunchPreview();\r\n                ";
		string format2 = "\r\n                function LaunchQuotaStatus()\r\n                {{\r\n                var st = document.getElementById('status_quota' + '{0}');\r\n                if(typeof(st) != 'undefined' && st != null)\r\n                {{\r\n                    try\r\n                    {{\r\n                        st.parentNode.removeChild(st);\r\n                    }}\r\n                    catch(e)\r\n                    {{\r\n                    }}\r\n                }}\r\n                st = document.createElement(\"div\");\r\n                st.id = \"status_quota\" + \"{0}\";\r\n                var rg = [];\r\n\r\n                rg.push(\"<a id='sitequotastatusclose' href='#' style=\\\"text-decoration: none; padding:2px 5px 0px 5px; float:\");\r\n                if(document.documentElement.dir == 'rtl')\r\n                    rg.push(\"left;\\\"\");\r\n                else\r\n                    rg.push(\"right;\\\"\");\r\n                rg.push(\"onClick=\\\"document.getElementById('status_quota'+'{0}').style.display='none'; {2}; return false;\\\" title='{3}'><img style='border:0px;' src='/{4}/images/exit.png' title=''></a>\");\r\n\r\n                rg.push(\"{1}\");\r\n                st.innerHTML = rg.join(\"\");\r\n                st.setAttribute(\"role\", \"alert\");   // ARIA\r\n                st.setAttribute(\"aria-relevant\", \"all\");\r\n                st.setAttribute(\"aria-live\", \"polite\");\r\n                document.body.insertBefore(st, document.body.childNodes[0]);\r\n                }}\r\n                LaunchQuotaStatus();               \r\n                ";
		string text = string.Empty;
		string empty = string.Empty;
		bool isOverDiskWarning = false;
		empty = GetSiteQuotaStatusMessage(web, controlID, out isOverDiskWarning);
		if (!web.Site.HideSystemStatusBar)
		{
			text = GetStatus(web);
		}
		string text2 = string.Empty;
		if (!string.IsNullOrEmpty(text))
		{
			text2 += string.Format(CultureInfo.CurrentUICulture, format, SPHttpUtility.HtmlEncode(SPResource.GetString("SiteStatusBarImportant")), text, HttpUtility.HtmlAttributeEncode(SPResource.GetString("ButtonTextClose")), controlID, SPUtility.ContextLayoutsFolder, SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(web.Site.Url, allowHashParameter: false)), closeHandlingCode);
		}
		if (isOverDiskWarning)
		{
			text2 += string.Format(CultureInfo.InvariantCulture, format2, controlID, empty, closeHandlingCode, HttpUtility.HtmlAttributeEncode(SPResource.GetString("ButtonTextClose")), SPUtility.ContextLayoutsFolder);
		}
		return text2;
	}

	internal static string GetSiteQuotaStatusMessage(SPWeb web, string controlID, out bool isOverDiskWarning)
	{
		SPSite site = web.Site;
		string result = string.Empty;
		string format = "<div id='status_warning{1}'><div style=\\\"font-family: {3}; font-size:{4}; min-height:{5}; background: {0}; color:#4c4c4c; border-style:none; padding:2px 14px 2px;\\\">{2}</div></div>";
		string text = SPResource.GetString("SPQuotaBannerFontFamily").Replace('"', '\'');
		isOverDiskWarning = false;
		if (SPGlobal.IsSPO && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration && site.SiteSubscription.DiskUsedMB > site.SiteSubscription.StoragePurchasedMB)
		{
			result = string.Format(CultureInfo.InvariantCulture, format, redBackgroundColor, controlID, BuildTenantLockString(), text, bannerFontSize, bannerHeight);
			isOverDiskWarning = true;
		}
		else if (site.IsOverQuota && web.DoesUserHavePermissions(SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo))
		{
			result = string.Format(CultureInfo.InvariantCulture, format, redBackgroundColor, controlID, BuildQuotaStatusString(web, isOverQuota: true), text, bannerFontSize, bannerHeight);
			isOverDiskWarning = true;
		}
		else if (site.IsOverDiskWarning && web.DoesUserHavePermissions(SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo))
		{
			result = string.Format(CultureInfo.InvariantCulture, format, yellowBackgroundColor, controlID, BuildQuotaStatusString(web, isOverQuota: false), text, bannerFontSize, bannerHeight);
			isOverDiskWarning = true;
		}
		return result;
	}

	private static string BuildTenantLockString()
	{
		string value = SPHttpUtility.HtmlEncode(SPResource.GetString("SiteStatusBarOverQuotaTitle"));
		string format = SPHttpUtility.HtmlEncode(SPResource.GetString("TenantOverStoragePurchasedSiteHeader"));
		string arg = "<a href='#' onclick='RedirectToBuyQuotaPage()'>";
		string value2 = string.Format(format, arg, "</a>");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<span style='font-weight:bold;'>");
		stringBuilder.Append(value);
		stringBuilder.Append(" </span><span>");
		stringBuilder.Append(value2);
		stringBuilder.Append("</span>");
		return stringBuilder.ToString();
	}

	private static void AppendUpgradingStatusString(SPSite site, StringBuilder status)
	{
		status.Append(SPResource.GetString("SiteStatusBarMessageUpgrading"));
		if (!string.IsNullOrEmpty(site.WebApplication.UpgradeMaintenanceLink))
		{
			status.Append(" <a style='color:#7f2626;' href='" + SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(site.WebApplication.UpgradeMaintenanceLink, allowHashParameter: false)) + "'>" + SPResource.GetString("SiteStatusBarMoreInformation") + "</a>");
		}
	}

	private static string BuildQuotaStatusString(SPWeb web, bool isOverQuota)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string urlAttributeToEncode = web.Url + "/" + SPUtility.GetLayoutsFolder(web) + "/RecycleBin.aspx";
		string format = SPHttpUtility.HtmlEncode(SPResource.GetString("SiteStatusBarDescriptionShared"));
		format = string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			"<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode) + "' title='" + HttpUtility.HtmlAttributeEncode(SPResource.GetString("SiteStatusBarLinkTitle")) + "'>",
			"</a>"
		});
		if (web.WebTemplateId == 21)
		{
			string text = null;
			string text2 = null;
			DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SPOQuotaNotifications, null, Guid.Empty, out var isEnabled);
			if (isEnabled)
			{
				string urlAttributeToEncode2 = web.Url + "/" + SPUtility.GetLayoutsFolder(web) + "/storman.aspx";
				string urlAttributeToEncode3 = web.Url + "/" + SPUtility.GetLayoutsFolder(web) + "/AdminRecycleBin.aspx";
				text = string.Format(CultureInfo.InvariantCulture, "<a onclick='{0}' href='{1}' 'title='{2}'>", new object[3]
				{
					HttpUtility.HtmlAttributeEncode("javascript:SP.QoS.WriteUserEngagement('SPOQuotaNotification_RecycleBinClicked');"),
					SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode3),
					HttpUtility.HtmlAttributeEncode(SPResource.GetString("SiteStatusBarLinkTitle"))
				});
				text2 = string.Format(CultureInfo.InvariantCulture, "<a onclick='{0}' href='{1}' 'title='{2}'>", new object[3]
				{
					HttpUtility.HtmlAttributeEncode("javascript:SP.QoS.WriteUserEngagement('SPOQuotaNotification_ViewStorageClicked');"),
					SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode2),
					HttpUtility.HtmlAttributeEncode(SPResource.GetString("OneDriveStatusBarStorageMetricsLinkTitle"))
				});
			}
			if (isOverQuota)
			{
				if (isEnabled)
				{
					return string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("OneDriveOverQuotaMessage")), "<span class='ms-bold'>", "</span>", text, "</a>", text2, "</a>");
				}
				empty = SPResource.GetString("SiteStatusBarOverQuotaTitle");
				empty2 = SPResource.GetString("SiteStatusBarOverQuotaDescriptionSkyDrivePro");
			}
			else
			{
				if (isEnabled)
				{
					return string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("OneDriveOverThresholdMessage")), "<span class='ms-bold'>", "</span>", text, "</a>", text2, "</a>");
				}
				empty = SPResource.GetString("SiteStatusBarOverThresholdTitle");
				empty2 = SPResource.GetString("SiteStatusBarOverThresholdDescriptionSkyDrivePro");
			}
		}
		else if (isOverQuota)
		{
			empty = SPResource.GetString("SiteStatusBarOverQuotaTitle");
			empty2 = SPResource.GetString("SiteStatusBarOverQuotaDescriptionOther");
		}
		else
		{
			empty = SPResource.GetString("SiteStatusBarOverThresholdTitle");
			empty2 = SPResource.GetString("SiteStatusBarOverThresholdDescriptionOther");
		}
		return "<span style='font-weight:bold;'>" + SPHttpUtility.HtmlEncode(empty) + " </span><span>" + SPHttpUtility.HtmlEncode(empty2) + " " + format + "</span>";
	}

	private static string GetSiteUpgradePageAHref(SPSite site)
	{
		return "<a style='color:#7f2626;' href='" + SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(SPUrlUtility.CombineUrl(site.Url, SPUtility.GetLayoutsFolder(site) + "/"), allowHashParameter: false)) + "siteupgrade.aspx'>";
	}

	private static void AppendUpgradeScheduledStatusString(SPSite site, StringBuilder status)
	{
		status.Append(SPResource.GetString("StatusBarMessageUpgradeScheduled", GetSiteUpgradePageAHref(site), "</a>"));
	}

	private static void AppendUpgradeReminderStatusString(SPSite site, bool upgradeRequired, StringBuilder status)
	{
		if (upgradeRequired)
		{
			status.Append(SPResource.GetString("StatusBarMessageUpgradeRequired", GetSiteUpgradePageAHref(site), "</a>"));
		}
		else
		{
			status.Append(SPResource.GetString("StatusBarMessageUpgradeAvailable", GetSiteUpgradePageAHref(site), "</a>", "<a href='' style='color:#7f2626;' onclick='return ExtendReminder();'>", "</a>"));
		}
	}

	private static void AppendMaintenanceStatusString(SPSite site, SPMaintenanceWindow maintenanceWindow, StringBuilder status)
	{
		if (site.MaintenanceMode)
		{
			status.Append(SPResource.GetString("SiteStatusBarMessageMaintenanceMode"));
			if (!string.IsNullOrEmpty(site.WebApplication.ReadOnlyMaintenanceLink))
			{
				status.Append(" <a style='color:#7f2626;' href='" + SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(site.WebApplication.ReadOnlyMaintenanceLink, allowHashParameter: false)) + "'>" + SPResource.GetString("SiteStatusBarMoreInformation") + "</a>");
			}
		}
		else if (maintenanceWindow != null)
		{
			SPMaintenanceWindowType maintenanceType = maintenanceWindow.MaintenanceType;
			TimeSpan duration = maintenanceWindow.Duration;
			DateTime maintenanceStartDate = maintenanceWindow.MaintenanceStartDate;
			DateTime maintenanceEndDate = maintenanceWindow.MaintenanceEndDate;
			DateTime dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(maintenanceStartDate);
			DateTime dateTime2 = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(maintenanceEndDate);
			string maintenanceLink = maintenanceWindow.MaintenanceLink;
			if (maintenanceType == SPMaintenanceWindowType.MaintenanceWarning)
			{
				if (maintenanceWindow.MaintenanceStartDate.Date == maintenanceWindow.MaintenanceEndDate.Date)
				{
					status.Append(SPResource.GetString("SiteStatusBarMaintenanceWarningOneDay", "<span title='" + maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture) + "'>" + dateTime.ToString("t", CultureInfo.CurrentCulture) + "</span>", "<span title='" + maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture) + "'>" + dateTime2.ToString("t", CultureInfo.CurrentCulture) + "</span>"));
				}
				else
				{
					status.Append(SPResource.GetString("SiteStatusBarMaintenanceWarningMultiDay", "<span title='" + maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture) + "'>", dateTime.Date.ToString("m", CultureInfo.CurrentCulture), dateTime.ToString("t", CultureInfo.CurrentCulture), "</span>", "<span title='" + maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture) + "'>", dateTime2.Date.ToString("m", CultureInfo.CurrentCulture), dateTime2.ToString("t", CultureInfo.CurrentCulture), "</span>"));
				}
			}
			else if (maintenanceWindow.MaintenanceStartDate.Date == maintenanceWindow.MaintenanceEndDate.Date)
			{
				if (DateTime.Today == maintenanceWindow.MaintenanceStartDate.Date)
				{
					status.Append(SPResource.GetString("SiteStatusBarMaintenancePlannedToday", "<span title='" + maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture) + "'>" + dateTime.ToString("t", CultureInfo.CurrentCulture) + "</span>", "<span title='" + maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture) + "'>" + dateTime2.ToString("t", CultureInfo.CurrentCulture) + "</span>"));
				}
				else
				{
					status.Append(SPResource.GetString("SiteStatusBarMaintenancePlannedSameDay", "<span title='" + maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture) + "'>", dateTime.Date.ToString("m", CultureInfo.CurrentCulture), dateTime.ToString("t", CultureInfo.CurrentCulture), "</span>", "<span title='" + maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture) + "'>" + dateTime2.ToString("t", CultureInfo.CurrentCulture) + "</span>"));
				}
			}
			else
			{
				status.Append(SPResource.GetString("SiteStatusBarMaintenancePlannedMultiDay", "<span title='" + maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture) + "'>", dateTime.Date.ToString("m", CultureInfo.CurrentCulture), dateTime.ToString("t", CultureInfo.CurrentCulture), "</span>", "<span title='" + maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture) + "'>", dateTime2.Date.ToString("m", CultureInfo.CurrentCulture), dateTime2.ToString("t", CultureInfo.CurrentCulture), "</span>"));
			}
			if (duration != TimeSpan.Zero)
			{
				string text = null;
				if (duration < TimeSpan.Zero)
				{
					text = SPResource.GetString("SiteStatusBarMaintenanceDurationTemporary");
				}
				else
				{
					int num = ((duration.Days <= 0) ? ((duration.TotalMinutes < 1.0) ? 1 : duration.Minutes) : 0);
					text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("SiteStatusBarMaintenanceDuration"), new object[3]
					{
						string.Format(CultureInfo.CurrentCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString("NumberOfDays"), SPResource.GetString("NumberOfDaysIntervals"), duration.Days), new object[1] { duration.Days }),
						string.Format(CultureInfo.CurrentCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString("NumberOfHours"), SPResource.GetString("NumberOfHoursIntervals"), duration.Hours), new object[1] { duration.Hours }),
						string.Format(CultureInfo.CurrentCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString("NumberOfMinutes"), SPResource.GetString("NumberOfMinutesIntervals"), num), new object[1] { num })
					});
				}
				status.Append(text);
				if (!string.IsNullOrEmpty(maintenanceLink))
				{
					status.Append(" <a style='color:#7f2626;' href='" + SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(maintenanceLink, allowHashParameter: false)) + "'>" + SPResource.GetString("SiteStatusBarMoreInformation") + "</a>");
				}
			}
		}
		else if (site.MoveState != SPMoveState.NotStarted)
		{
			if (SPMoveState.InProgress == site.MoveState)
			{
				status.Append(SPResource.GetString("SiteStatusBarMessageMoving"));
			}
			else if (SPMoveState.Complete == site.MoveState)
			{
				SPWebTemplate.WebTemplate rootWebTemplateId = site.RootWebTemplateId;
				if (rootWebTemplateId != (SPWebTemplate.WebTemplate)301)
				{
					status.Append(SPResource.GetString("SiteStatusBarMessageMoving"));
				}
				else
				{
					status.Append(SPResource.GetString("SiteStatusBarMessageMoved"));
				}
			}
		}
		else if (site.ReadOnlyMode)
		{
			status.Append(SPResource.GetString("SiteStatusBarMessageReadOnly"));
		}
		else if (site.Archived)
		{
			status.Append(SPResource.GetString("SiteStatusBarMessageArchived"));
		}
		else
		{
			status.Append(SPResource.GetString("SiteStatusBarMessageReadOnly"));
		}
	}

	private static bool UserIsSiteAdmin(SPWeb web)
	{
		bool flag = false;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			return web.UserIsSiteAdmin;
		}
	}

	internal static string GetStatus(SPWeb web)
	{
		SPSite site = web.Site;
		SPContentDatabase contentDatabase = site.ContentDatabase;
		DateTime utcNow = DateTime.UtcNow;
		SPMaintenanceWindow maintenanceWindow = contentDatabase.GetMaintenanceWindow(utcNow);
		StringBuilder stringBuilder = new StringBuilder(512);
		bool flag = false;
		if (site.IsEvalSite)
		{
			DateTime dateTime = SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(site.ExpirationDate);
			stringBuilder.Append(SPResource.GetString("SiteStatusBarMessageEval", dateTime));
			flag = true;
		}
		if (site.Upgrading)
		{
			if (flag)
			{
				stringBuilder.Append("<br>");
			}
			AppendUpgradingStatusString(site, stringBuilder);
		}
		else if (web.IsLockedForAppUpgrade)
		{
			if (flag)
			{
				stringBuilder.Append("<br>");
			}
			stringBuilder.Append(SPResource.GetString("SiteStatusBarReadOnlyForAppUpgrade"));
		}
		else if (site.ReadOnly || maintenanceWindow != null)
		{
			if (flag)
			{
				stringBuilder.Append("<br>");
			}
			AppendMaintenanceStatusString(site, maintenanceWindow, stringBuilder);
		}
		else if (site.CompatibilityLevel < 15 && UserIsSiteAdmin(web))
		{
			if (site.UpgradeScheduled)
			{
				if (flag)
				{
					stringBuilder.Append("<br>");
				}
				AppendUpgradeScheduledStatusString(site, stringBuilder);
			}
			else if (site.AllowSelfServiceUpgrade)
			{
				uint upgradeReminderDelay = site.WebApplication.UpgradeReminderDelay;
				if (upgradeReminderDelay == 0 || site.UpgradeReminderDate < DateTime.Now)
				{
					if (flag)
					{
						stringBuilder.Append("<br>");
					}
					AppendUpgradeReminderStatusString(site, upgradeReminderDelay == 0, stringBuilder);
				}
			}
		}
		return stringBuilder.ToString();
	}
}
