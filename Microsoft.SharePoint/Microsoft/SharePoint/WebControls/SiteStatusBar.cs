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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002427 RID: 9255
	[NonVisualControl]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SiteStatusBar : WebControl
	{
		// Token: 0x06016BFB RID: 93179 RVA: 0x008AF044 File Offset: 0x008AD244
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			SPWeb web = SPContext.Current.Web;
			if (web == null)
			{
				return;
			}
			SPSite site = web.Site;
			if (!SPUtility.IsSearchCrawlerRequest(this.Page.Request) && site.NeedsB2BUpgrade)
			{
				SPSiteUpgradeManager.QueueSiteForUpgrade(site);
			}
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this.Context.Request, "IsDlg")))
			{
				return;
			}
			string siteStatusBarScript = SiteStatusBar.GetSiteStatusBarScript(web, this.ClientID, "");
			if (!string.IsNullOrEmpty(siteStatusBarScript))
			{
				SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), this.ClientID + "statusbar", siteStatusBarScript);
			}
		}

		// Token: 0x06016BFC RID: 93180 RVA: 0x008AF0E0 File Offset: 0x008AD2E0
		internal static string GetSiteStatusBarScript(SPWeb web, string controlID, string closeHandlingCode = "")
		{
			string text = "\r\n                function ExtendReminder()\r\n                {{\r\n                var xmlhttp = new XMLHttpRequest();\r\n                xmlhttp.open('POST', '{5}/_api/site/ExtendUpgradeReminderDate', true);\r\n                xmlhttp.setRequestHeader('x-requestdigest', document.forms[MSOWebPartPageFormName]['__REQUESTDIGEST'].value);\r\n                xmlhttp.onreadystatechange = function() {{ \r\n                    if(xmlhttp.readyState == 4 && xmlhttp.status == 200) {{ document.getElementById('status_preview'+'{3}').style.display='none'; }} \r\n                }}\r\n                xmlhttp.send();\r\n                return false;\r\n                }}\r\n            \r\n                function LaunchPreview()\r\n                {{\r\n                \r\n                var st = document.getElementById('status_preview' + '{3}');\r\n                if(st != null)\r\n                {{\r\n                    st.style.display = '';\r\n                    return;\r\n                }}\r\n                \r\n                st = document.createElement(\"div\");\r\n                st.id = \"status_preview\" + \"{3}\";\r\n                var rg = [];\r\n                rg.push(\"<div style='font-family: \\\"Segoe UI\\\", Tahoma, sans-serif; font-size:13px; min-height:24px; background: #f8d4d4; color:#4c4c4c; border:1px solid #f5a6a7;  padding:12px 14px 6px;'>\");\r\n                rg.push(\"<div id='\");\r\n                rg.push(st.id);\r\n                rg.push(\"_hiddenPriMsg\");\r\n                rg.push(\"' style='position:absolute; top:-2000px; width:1px; height:1px; overflow:hidden; z-index:3; word-wrap:normal;'>\");\r\n                rg.push(\"{0}\");\r\n                rg.push(\"</div>\");\r\n            \r\n                rg.push(\"<a id='sitestatusclose' href='#' style=\\\"text-decoration: none; padding:3px 5px; float:\");\r\n                if(document.documentElement.dir == 'rtl')\r\n                    rg.push(\"left;\\\"\");\r\n                else\r\n                    rg.push(\"right;\\\"\");\r\n                rg.push(\"onClick=\\\"document.getElementById('status_preview'+'{3}').style.display='none'; {6}; return false;\\\" title='{2}'><img style='border:0px;' src='/{4}/images/exit.png' title=''></a>\");\r\n                rg.push(\"<span id='\");\r\n                rg.push(\"status_preview\");\r\n                rg.push(\"_body\");\r\n                rg.push(\"' >\");\r\n                rg.push(\"{1}\");\r\n                rg.push(\"</span>\");\r\n                rg.push(\"</div>\");\r\n                st.innerHTML = rg.join(\"\");\r\n                st.setAttribute(\"role\", \"alert\");   // ARIA\r\n                st.setAttribute(\"aria-relevant\", \"all\");\r\n                st.setAttribute(\"aria-live\", \"polite\");\r\n                document.body.insertBefore(st, document.body.childNodes[0]);\r\n                }}\r\n                LaunchPreview();\r\n                ";
			string text2 = "\r\n                function LaunchQuotaStatus()\r\n                {{\r\n                var st = document.getElementById('status_quota' + '{0}');\r\n                if(typeof(st) != 'undefined' && st != null)\r\n                {{\r\n                    try\r\n                    {{\r\n                        st.parentNode.removeChild(st);\r\n                    }}\r\n                    catch(e)\r\n                    {{\r\n                    }}\r\n                }}\r\n                st = document.createElement(\"div\");\r\n                st.id = \"status_quota\" + \"{0}\";\r\n                var rg = [];\r\n\r\n                rg.push(\"<a id='sitequotastatusclose' href='#' style=\\\"text-decoration: none; padding:2px 5px 0px 5px; float:\");\r\n                if(document.documentElement.dir == 'rtl')\r\n                    rg.push(\"left;\\\"\");\r\n                else\r\n                    rg.push(\"right;\\\"\");\r\n                rg.push(\"onClick=\\\"document.getElementById('status_quota'+'{0}').style.display='none'; {2}; return false;\\\" title='{3}'><img style='border:0px;' src='/{4}/images/exit.png' title=''></a>\");\r\n\r\n                rg.push(\"{1}\");\r\n                st.innerHTML = rg.join(\"\");\r\n                st.setAttribute(\"role\", \"alert\");   // ARIA\r\n                st.setAttribute(\"aria-relevant\", \"all\");\r\n                st.setAttribute(\"aria-live\", \"polite\");\r\n                document.body.insertBefore(st, document.body.childNodes[0]);\r\n                }}\r\n                LaunchQuotaStatus();               \r\n                ";
			string text3 = string.Empty;
			string text4 = string.Empty;
			bool flag = false;
			text4 = SiteStatusBar.GetSiteQuotaStatusMessage(web, controlID, out flag);
			if (!web.Site.HideSystemStatusBar)
			{
				text3 = SiteStatusBar.GetStatus(web);
			}
			string text5 = string.Empty;
			if (!string.IsNullOrEmpty(text3))
			{
				text5 += string.Format(CultureInfo.CurrentUICulture, text, new object[]
				{
					SPHttpUtility.HtmlEncode(SPResource.GetString("SiteStatusBarImportant", new object[0])),
					text3,
					HttpUtility.HtmlAttributeEncode(SPResource.GetString("ButtonTextClose", new object[0])),
					controlID,
					SPUtility.ContextLayoutsFolder,
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(web.Site.Url, false)),
					closeHandlingCode
				});
			}
			if (flag)
			{
				text5 += string.Format(CultureInfo.InvariantCulture, text2, new object[]
				{
					controlID,
					text4,
					closeHandlingCode,
					HttpUtility.HtmlAttributeEncode(SPResource.GetString("ButtonTextClose", new object[0])),
					SPUtility.ContextLayoutsFolder
				});
			}
			return text5;
		}

		// Token: 0x06016BFD RID: 93181 RVA: 0x008AF210 File Offset: 0x008AD410
		internal static string GetSiteQuotaStatusMessage(SPWeb web, string controlID, out bool isOverDiskWarning)
		{
			SPSite site = web.Site;
			string text = string.Empty;
			string text2 = "<div id='status_warning{1}'><div style=\\\"font-family: {3}; font-size:{4}; min-height:{5}; background: {0}; color:#4c4c4c; border-style:none; padding:2px 14px 2px;\\\">{2}</div></div>";
			string text3 = SPResource.GetString("SPQuotaBannerFontFamily", new object[0]).Replace('"', '\'');
			isOverDiskWarning = false;
			if (SPGlobal.IsSPO && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration && site.SiteSubscription.DiskUsedMB > site.SiteSubscription.StoragePurchasedMB)
			{
				text = string.Format(CultureInfo.InvariantCulture, text2, new object[]
				{
					SiteStatusBar.redBackgroundColor,
					controlID,
					SiteStatusBar.BuildTenantLockString(),
					text3,
					SiteStatusBar.bannerFontSize,
					SiteStatusBar.bannerHeight
				});
				isOverDiskWarning = true;
			}
			else if (site.IsOverQuota && web.DoesUserHavePermissions(SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo))
			{
				text = string.Format(CultureInfo.InvariantCulture, text2, new object[]
				{
					SiteStatusBar.redBackgroundColor,
					controlID,
					SiteStatusBar.BuildQuotaStatusString(web, true),
					text3,
					SiteStatusBar.bannerFontSize,
					SiteStatusBar.bannerHeight
				});
				isOverDiskWarning = true;
			}
			else if (site.IsOverDiskWarning && web.DoesUserHavePermissions(SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo))
			{
				text = string.Format(CultureInfo.InvariantCulture, text2, new object[]
				{
					SiteStatusBar.yellowBackgroundColor,
					controlID,
					SiteStatusBar.BuildQuotaStatusString(web, false),
					text3,
					SiteStatusBar.bannerFontSize,
					SiteStatusBar.bannerHeight
				});
				isOverDiskWarning = true;
			}
			return text;
		}

		// Token: 0x06016BFE RID: 93182 RVA: 0x008AF394 File Offset: 0x008AD594
		private static string BuildTenantLockString()
		{
			string text = SPHttpUtility.HtmlEncode(SPResource.GetString("SiteStatusBarOverQuotaTitle", new object[0]));
			string text2 = SPHttpUtility.HtmlEncode(SPResource.GetString("TenantOverStoragePurchasedSiteHeader", new object[0]));
			string text3 = "<a href='#' onclick='RedirectToBuyQuotaPage()'>";
			string text4 = string.Format(text2, text3, "</a>");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<span style='font-weight:bold;'>");
			stringBuilder.Append(text);
			stringBuilder.Append(" </span><span>");
			stringBuilder.Append(text4);
			stringBuilder.Append("</span>");
			return stringBuilder.ToString();
		}

		// Token: 0x06016BFF RID: 93183 RVA: 0x008AF428 File Offset: 0x008AD628
		private static void AppendUpgradingStatusString(SPSite site, StringBuilder status)
		{
			status.Append(SPResource.GetString("SiteStatusBarMessageUpgrading", new object[0]));
			if (!string.IsNullOrEmpty(site.WebApplication.UpgradeMaintenanceLink))
			{
				status.Append(string.Concat(new string[]
				{
					" <a style='color:#7f2626;' href='",
					SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(site.WebApplication.UpgradeMaintenanceLink, false)),
					"'>",
					SPResource.GetString("SiteStatusBarMoreInformation", new object[0]),
					"</a>"
				}));
			}
		}

		// Token: 0x06016C00 RID: 93184 RVA: 0x008AF4B8 File Offset: 0x008AD6B8
		private static string BuildQuotaStatusString(SPWeb web, bool isOverQuota)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = web.Url + "/" + SPUtility.GetLayoutsFolder(web) + "/RecycleBin.aspx";
			string text4 = SPHttpUtility.HtmlEncode(SPResource.GetString("SiteStatusBarDescriptionShared", new object[0]));
			text4 = string.Format(CultureInfo.InvariantCulture, text4, new object[]
			{
				string.Concat(new string[]
				{
					"<a href='",
					SPHttpUtility.HtmlUrlAttributeEncode(text3),
					"' title='",
					HttpUtility.HtmlAttributeEncode(SPResource.GetString("SiteStatusBarLinkTitle", new object[0])),
					"'>"
				}),
				"</a>"
			});
			if (web.WebTemplateId == 21)
			{
				string text5 = null;
				string text6 = null;
				bool flag;
				DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SPOQuotaNotifications, null, Guid.Empty, out flag);
				if (flag)
				{
					string text7 = web.Url + "/" + SPUtility.GetLayoutsFolder(web) + "/storman.aspx";
					string text8 = web.Url + "/" + SPUtility.GetLayoutsFolder(web) + "/AdminRecycleBin.aspx";
					text5 = string.Format(CultureInfo.InvariantCulture, "<a onclick='{0}' href='{1}' 'title='{2}'>", new object[]
					{
						HttpUtility.HtmlAttributeEncode("javascript:SP.QoS.WriteUserEngagement('SPOQuotaNotification_RecycleBinClicked');"),
						SPHttpUtility.HtmlUrlAttributeEncode(text8),
						HttpUtility.HtmlAttributeEncode(SPResource.GetString("SiteStatusBarLinkTitle", new object[0]))
					});
					text6 = string.Format(CultureInfo.InvariantCulture, "<a onclick='{0}' href='{1}' 'title='{2}'>", new object[]
					{
						HttpUtility.HtmlAttributeEncode("javascript:SP.QoS.WriteUserEngagement('SPOQuotaNotification_ViewStorageClicked');"),
						SPHttpUtility.HtmlUrlAttributeEncode(text7),
						HttpUtility.HtmlAttributeEncode(SPResource.GetString("OneDriveStatusBarStorageMetricsLinkTitle", new object[0]))
					});
				}
				if (isOverQuota)
				{
					if (flag)
					{
						return string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("OneDriveOverQuotaMessage", new object[0])), new object[] { "<span class='ms-bold'>", "</span>", text5, "</a>", text6, "</a>" });
					}
					text = SPResource.GetString("SiteStatusBarOverQuotaTitle", new object[0]);
					text2 = SPResource.GetString("SiteStatusBarOverQuotaDescriptionSkyDrivePro", new object[0]);
				}
				else
				{
					if (flag)
					{
						return string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("OneDriveOverThresholdMessage", new object[0])), new object[] { "<span class='ms-bold'>", "</span>", text5, "</a>", text6, "</a>" });
					}
					text = SPResource.GetString("SiteStatusBarOverThresholdTitle", new object[0]);
					text2 = SPResource.GetString("SiteStatusBarOverThresholdDescriptionSkyDrivePro", new object[0]);
				}
			}
			else if (isOverQuota)
			{
				text = SPResource.GetString("SiteStatusBarOverQuotaTitle", new object[0]);
				text2 = SPResource.GetString("SiteStatusBarOverQuotaDescriptionOther", new object[0]);
			}
			else
			{
				text = SPResource.GetString("SiteStatusBarOverThresholdTitle", new object[0]);
				text2 = SPResource.GetString("SiteStatusBarOverThresholdDescriptionOther", new object[0]);
			}
			return string.Concat(new string[]
			{
				"<span style='font-weight:bold;'>",
				SPHttpUtility.HtmlEncode(text),
				" </span><span>",
				SPHttpUtility.HtmlEncode(text2),
				" ",
				text4,
				"</span>"
			});
		}

		// Token: 0x06016C01 RID: 93185 RVA: 0x008AF816 File Offset: 0x008ADA16
		private static string GetSiteUpgradePageAHref(SPSite site)
		{
			return "<a style='color:#7f2626;' href='" + SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(SPUrlUtility.CombineUrl(site.Url, SPUtility.GetLayoutsFolder(site) + "/"), false)) + "siteupgrade.aspx'>";
		}

		// Token: 0x06016C02 RID: 93186 RVA: 0x008AF850 File Offset: 0x008ADA50
		private static void AppendUpgradeScheduledStatusString(SPSite site, StringBuilder status)
		{
			status.Append(SPResource.GetString("StatusBarMessageUpgradeScheduled", new object[]
			{
				SiteStatusBar.GetSiteUpgradePageAHref(site),
				"</a>"
			}));
		}

		// Token: 0x06016C03 RID: 93187 RVA: 0x008AF888 File Offset: 0x008ADA88
		private static void AppendUpgradeReminderStatusString(SPSite site, bool upgradeRequired, StringBuilder status)
		{
			if (upgradeRequired)
			{
				status.Append(SPResource.GetString("StatusBarMessageUpgradeRequired", new object[]
				{
					SiteStatusBar.GetSiteUpgradePageAHref(site),
					"</a>"
				}));
				return;
			}
			status.Append(SPResource.GetString("StatusBarMessageUpgradeAvailable", new object[]
			{
				SiteStatusBar.GetSiteUpgradePageAHref(site),
				"</a>",
				"<a href='' style='color:#7f2626;' onclick='return ExtendReminder();'>",
				"</a>"
			}));
		}

		// Token: 0x06016C04 RID: 93188 RVA: 0x008AF900 File Offset: 0x008ADB00
		private static void AppendMaintenanceStatusString(SPSite site, SPMaintenanceWindow maintenanceWindow, StringBuilder status)
		{
			if (site.MaintenanceMode)
			{
				status.Append(SPResource.GetString("SiteStatusBarMessageMaintenanceMode", new object[0]));
				if (!string.IsNullOrEmpty(site.WebApplication.ReadOnlyMaintenanceLink))
				{
					status.Append(string.Concat(new string[]
					{
						" <a style='color:#7f2626;' href='",
						SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(site.WebApplication.ReadOnlyMaintenanceLink, false)),
						"'>",
						SPResource.GetString("SiteStatusBarMoreInformation", new object[0]),
						"</a>"
					}));
					return;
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
						status.Append(SPResource.GetString("SiteStatusBarMaintenanceWarningOneDay", new object[]
						{
							string.Concat(new string[]
							{
								"<span title='",
								maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture),
								"'>",
								dateTime.ToString("t", CultureInfo.CurrentCulture),
								"</span>"
							}),
							string.Concat(new string[]
							{
								"<span title='",
								maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture),
								"'>",
								dateTime2.ToString("t", CultureInfo.CurrentCulture),
								"</span>"
							})
						}));
					}
					else
					{
						status.Append(SPResource.GetString("SiteStatusBarMaintenanceWarningMultiDay", new object[]
						{
							"<span title='" + maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture) + "'>",
							dateTime.Date.ToString("m", CultureInfo.CurrentCulture),
							dateTime.ToString("t", CultureInfo.CurrentCulture),
							"</span>",
							"<span title='" + maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture) + "'>",
							dateTime2.Date.ToString("m", CultureInfo.CurrentCulture),
							dateTime2.ToString("t", CultureInfo.CurrentCulture),
							"</span>"
						}));
					}
				}
				else if (maintenanceWindow.MaintenanceStartDate.Date == maintenanceWindow.MaintenanceEndDate.Date)
				{
					if (DateTime.Today == maintenanceWindow.MaintenanceStartDate.Date)
					{
						status.Append(SPResource.GetString("SiteStatusBarMaintenancePlannedToday", new object[]
						{
							string.Concat(new string[]
							{
								"<span title='",
								maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture),
								"'>",
								dateTime.ToString("t", CultureInfo.CurrentCulture),
								"</span>"
							}),
							string.Concat(new string[]
							{
								"<span title='",
								maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture),
								"'>",
								dateTime2.ToString("t", CultureInfo.CurrentCulture),
								"</span>"
							})
						}));
					}
					else
					{
						status.Append(SPResource.GetString("SiteStatusBarMaintenancePlannedSameDay", new object[]
						{
							"<span title='" + maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture) + "'>",
							dateTime.Date.ToString("m", CultureInfo.CurrentCulture),
							dateTime.ToString("t", CultureInfo.CurrentCulture),
							"</span>",
							string.Concat(new string[]
							{
								"<span title='",
								maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture),
								"'>",
								dateTime2.ToString("t", CultureInfo.CurrentCulture),
								"</span>"
							})
						}));
					}
				}
				else
				{
					status.Append(SPResource.GetString("SiteStatusBarMaintenancePlannedMultiDay", new object[]
					{
						"<span title='" + maintenanceStartDate.ToString("r", CultureInfo.CurrentCulture) + "'>",
						dateTime.Date.ToString("m", CultureInfo.CurrentCulture),
						dateTime.ToString("t", CultureInfo.CurrentCulture),
						"</span>",
						"<span title='" + maintenanceEndDate.ToString("r", CultureInfo.CurrentCulture) + "'>",
						dateTime2.Date.ToString("m", CultureInfo.CurrentCulture),
						dateTime2.ToString("t", CultureInfo.CurrentCulture),
						"</span>"
					}));
				}
				if (duration != TimeSpan.Zero)
				{
					string text;
					if (duration < TimeSpan.Zero)
					{
						text = SPResource.GetString("SiteStatusBarMaintenanceDurationTemporary", new object[0]);
					}
					else
					{
						int num = ((duration.Days > 0) ? 0 : ((duration.TotalMinutes < 1.0) ? 1 : duration.Minutes));
						text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("SiteStatusBarMaintenanceDuration", new object[0]), new object[]
						{
							string.Format(CultureInfo.CurrentCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString("NumberOfDays", new object[0]), SPResource.GetString("NumberOfDaysIntervals", new object[0]), duration.Days), new object[] { duration.Days }),
							string.Format(CultureInfo.CurrentCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString("NumberOfHours", new object[0]), SPResource.GetString("NumberOfHoursIntervals", new object[0]), duration.Hours), new object[] { duration.Hours }),
							string.Format(CultureInfo.CurrentCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString("NumberOfMinutes", new object[0]), SPResource.GetString("NumberOfMinutesIntervals", new object[0]), num), new object[] { num })
						});
					}
					status.Append(text);
					if (!string.IsNullOrEmpty(maintenanceLink))
					{
						status.Append(string.Concat(new string[]
						{
							" <a style='color:#7f2626;' href='",
							SPHttpUtility.HtmlEncode(SPHttpUtility.UrlPathEncode(maintenanceLink, false)),
							"'>",
							SPResource.GetString("SiteStatusBarMoreInformation", new object[0]),
							"</a>"
						}));
						return;
					}
				}
			}
			else if (site.MoveState != SPMoveState.NotStarted)
			{
				if (SPMoveState.InProgress == site.MoveState)
				{
					status.Append(SPResource.GetString("SiteStatusBarMessageMoving", new object[0]));
					return;
				}
				if (SPMoveState.Complete == site.MoveState)
				{
					SPWebTemplate.WebTemplate rootWebTemplateId = site.RootWebTemplateId;
					if (rootWebTemplateId != (SPWebTemplate.WebTemplate)301)
					{
						status.Append(SPResource.GetString("SiteStatusBarMessageMoving", new object[0]));
						return;
					}
					status.Append(SPResource.GetString("SiteStatusBarMessageMoved", new object[0]));
					return;
				}
			}
			else
			{
				if (site.ReadOnlyMode)
				{
					status.Append(SPResource.GetString("SiteStatusBarMessageReadOnly", new object[0]));
					return;
				}
				if (site.Archived)
				{
					status.Append(SPResource.GetString("SiteStatusBarMessageArchived", new object[0]));
					return;
				}
				status.Append(SPResource.GetString("SiteStatusBarMessageReadOnly", new object[0]));
			}
		}

		// Token: 0x06016C05 RID: 93189 RVA: 0x008B0158 File Offset: 0x008AE358
		private static bool UserIsSiteAdmin(SPWeb web)
		{
			bool flag = false;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				flag = web.UserIsSiteAdmin;
			}
			return flag;
		}

		// Token: 0x06016C06 RID: 93190 RVA: 0x008B0194 File Offset: 0x008AE394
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
				stringBuilder.Append(SPResource.GetString("SiteStatusBarMessageEval", new object[] { dateTime }));
				flag = true;
			}
			if (site.Upgrading)
			{
				if (flag)
				{
					stringBuilder.Append("<br>");
				}
				SiteStatusBar.AppendUpgradingStatusString(site, stringBuilder);
			}
			else if (web.IsLockedForAppUpgrade)
			{
				if (flag)
				{
					stringBuilder.Append("<br>");
				}
				stringBuilder.Append(SPResource.GetString("SiteStatusBarReadOnlyForAppUpgrade", new object[0]));
			}
			else if (site.ReadOnly || maintenanceWindow != null)
			{
				if (flag)
				{
					stringBuilder.Append("<br>");
				}
				SiteStatusBar.AppendMaintenanceStatusString(site, maintenanceWindow, stringBuilder);
			}
			else if (site.CompatibilityLevel < 15 && SiteStatusBar.UserIsSiteAdmin(web))
			{
				if (site.UpgradeScheduled)
				{
					if (flag)
					{
						stringBuilder.Append("<br>");
					}
					SiteStatusBar.AppendUpgradeScheduledStatusString(site, stringBuilder);
				}
				else if (site.AllowSelfServiceUpgrade)
				{
					uint upgradeReminderDelay = site.WebApplication.UpgradeReminderDelay;
					if (upgradeReminderDelay == 0U || site.UpgradeReminderDate < DateTime.Now)
					{
						if (flag)
						{
							stringBuilder.Append("<br>");
						}
						SiteStatusBar.AppendUpgradeReminderStatusString(site, upgradeReminderDelay == 0U, stringBuilder);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400E88E RID: 59534
		private static readonly string redBackgroundColor = "#f8d4d4";

		// Token: 0x0400E88F RID: 59535
		private static readonly string yellowBackgroundColor = "#fff19d";

		// Token: 0x0400E890 RID: 59536
		private static readonly string bannerFontSize = "13px";

		// Token: 0x0400E891 RID: 59537
		private static readonly string bannerHeight = "18px";
	}
}
