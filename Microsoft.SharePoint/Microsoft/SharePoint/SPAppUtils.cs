using System;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200128C RID: 4748
	internal static class SPAppUtils
	{
		// Token: 0x0600BC2B RID: 48171 RVA: 0x004C40D0 File Offset: 0x004C22D0
		internal static string GetListThumbnailAddress(SPList list, SPWeb web, SPOutOfBoxAppCatalog appCatalog)
		{
			SPListTemplateType baseTemplate = list.BaseTemplate;
			string text = appCatalog.GetHighResolutionImageUrl(list.ImageUrl, baseTemplate);
			if (text == null)
			{
				text = list.ImageUrl;
			}
			if (text == null)
			{
				text = SPUtility.GetWebLayoutsFolder(web) + "blank.gif";
			}
			return SPUtility.GetImageUrlWithLatestRevIfAppropriate(text);
		}

		// Token: 0x0600BC2C RID: 48172 RVA: 0x004C4118 File Offset: 0x004C2318
		internal static string GetGenericAppThumbnail(SPWeb web)
		{
			string text = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(web), "images/spstorefrontappdefault.96x96x32.png");
			return SPUtility.GetImageUrlWithLatestRevIfAppropriate(text);
		}

		// Token: 0x0600BC2D RID: 48173 RVA: 0x004C4140 File Offset: 0x004C2340
		internal static string GetIconUrlForUI(SPAppInstance instance, ISPCorporateCatalogAccessor cca, SPWeb web)
		{
			string iconUrlRelative = instance.IconUrlRelative;
			string text = null;
			if (iconUrlRelative != null && instance.Status == SPAppInstanceStatus.Installed)
			{
				string text2 = web.ServerRelativeUrl;
				if (!text2.EndsWith("/", StringComparison.Ordinal))
				{
					text2 += "/";
				}
				text = text2 + SPUtility.GetLayoutsFolder(web) + "/" + iconUrlRelative;
			}
			else
			{
				if (cca != null && !instance.InError && (instance.Status == SPAppInstanceStatus.Installing || instance.Status == SPAppInstanceStatus.Uninstalling || instance.Status == SPAppInstanceStatus.Upgrading || instance.Status == SPAppInstanceStatus.UpgradeCanceling) && instance.App.Source == SPAppSource.CorporateCatalog)
				{
					text = SPAppUtils.GetIconFromCorporateGallery(instance, cca, web);
				}
				if (string.IsNullOrEmpty(text))
				{
					string iconFallbackUrlAbsolute = instance.App.IconFallbackUrlAbsolute;
					if (iconFallbackUrlAbsolute == null)
					{
						return null;
					}
					text = iconFallbackUrlAbsolute;
				}
			}
			return SPUtility.GetImageUrlWithLatestRevIfAppropriate(text);
		}

		// Token: 0x0600BC2E RID: 48174 RVA: 0x004C4204 File Offset: 0x004C2404
		private static string GetIconFromCorporateGallery(SPAppInstance instance, ISPCorporateCatalogAccessor cca, SPWeb web)
		{
			string text = null;
			if (cca == null)
			{
				return null;
			}
			SPAppMetadataDetail spappMetadataDetail = null;
			if (instance.App.ProductId != Guid.Empty)
			{
				try
				{
					spappMetadataDetail = cca.GetAppDetailsByProductID(instance.App.ProductId);
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(5269147U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "There was an error trying to get the app details for app with product id:{0} and app source:{1} in site with id:{2}." + ex.ToString(), new object[]
					{
						instance.App.ProductId,
						instance.App.Source,
						web.ID
					});
				}
			}
			if (spappMetadataDetail == null)
			{
				ULS.SendTraceTag(5269148U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "There was an error trying to get the app details for app icon from site with id:{0}.", new object[] { web.ID });
			}
			else if (spappMetadataDetail.BasicDetails != null)
			{
				text = spappMetadataDetail.BasicDetails.ThumbnailUrl;
			}
			text = SPUtility.GetImageUrlWithLatestRevIfAppropriate(text);
			return text;
		}

		// Token: 0x0600BC2F RID: 48175 RVA: 0x004C4310 File Offset: 0x004C2510
		internal static string GetFeatureThumbnail(SPFeature feature, SPWeb web)
		{
			string text = null;
			SPAppDisplayData spappDisplayData = null;
			if (feature.Definition != null)
			{
				spappDisplayData = feature.Definition.GetAppDisplayData(web.Locale);
			}
			if (spappDisplayData != null && spappDisplayData.ThumbnailUrl != null)
			{
				text = spappDisplayData.ThumbnailUrl.ToString();
				if (!text.StartsWith("http:", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("https:", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = web.Url + "/" + text;
				}
			}
			return SPUtility.GetImageUrlWithLatestRevIfAppropriate(text);
		}

		// Token: 0x0600BC30 RID: 48176 RVA: 0x004C43A0 File Offset: 0x004C25A0
		internal static string GetFriendlyDateTime(DateTime dateTime, SPWeb web)
		{
			return SPUtility.FormatDate(web, DateTime.SpecifyKind(dateTime, DateTimeKind.Utc), SPDateFormat.DateTime, true);
		}

		// Token: 0x0600BC31 RID: 48177 RVA: 0x004C43C0 File Offset: 0x004C25C0
		internal static string GetTarget(SPList list)
		{
			string text = null;
			try
			{
				if (list.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					text = list.RootFolderUrl;
				}
				else
				{
					text = list.DefaultViewUrl;
					if (SPContext.Current != null)
					{
						HttpContext httpContext = HttpContext.Current;
						if (SPMobileUtility.IsMobilePageRequest(httpContext, httpContext.Request.Browser))
						{
							string mobileDefaultViewUrl = list.MobileDefaultViewUrl;
							if (!string.IsNullOrEmpty(mobileDefaultViewUrl))
							{
								text = mobileDefaultViewUrl;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5269149U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in computing the target url of a list: " + ex.ToString());
				throw;
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "ListEdit.aspx?List=" + SPHttpUtility.HtmlUrlAttributeEncode(list.ID.ToString("B").ToUpper());
			}
			return text;
		}

		// Token: 0x0600BC32 RID: 48178 RVA: 0x004C4484 File Offset: 0x004C2684
		internal static string GetTarget(SPAppInstance instance, SPWeb web)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPHttpUtility.HtmlEncode(SPUtility.GetWebLayoutsFolder(web)));
			stringBuilder.Append("appredirect.aspx?instance_id=");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(instance.Id)));
			return stringBuilder.ToString();
		}

		// Token: 0x0600BC33 RID: 48179 RVA: 0x004C44D8 File Offset: 0x004C26D8
		internal static SPAppDisplayData GetAppDisplayData(SPFeature feature, SPWeb web)
		{
			return feature.Definition.GetAppDisplayData(web.Locale);
		}

		// Token: 0x0600BC34 RID: 48180 RVA: 0x004C44F8 File Offset: 0x004C26F8
		internal static string GetServerRelativeUrl(string url, SPWeb web)
		{
			return web.GetServerRelativeUrlFromUrl(url, false, false);
		}

		// Token: 0x0600BC35 RID: 48181 RVA: 0x004C4510 File Offset: 0x004C2710
		internal static string GetTarget(SPFeature feature, SPWeb web)
		{
			string text = null;
			try
			{
				SPAppDisplayData appDisplayData = SPAppUtils.GetAppDisplayData(feature, web);
				text = SPAppUtils.GetServerRelativeUrl(appDisplayData.LaunchUrl.ToString(), web);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5269150U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in computing the target url of a feature: " + ex.ToString());
				throw;
			}
			return text;
		}

		// Token: 0x0600BC36 RID: 48182 RVA: 0x004C4570 File Offset: 0x004C2770
		internal static string ResolveAppLaunchUrl(string launchUrl, string remoteAppUrl, string appWebUrl)
		{
			string text = SPAppUtils.ReplaceRemoteAppWebTokens(launchUrl, remoteAppUrl);
			text = SPAppUtils.ReplaceAppWebUrlTokens(text, appWebUrl);
			return SPAppUtils.ReplaceStandardTokens(text, appWebUrl);
		}

		// Token: 0x0600BC37 RID: 48183 RVA: 0x004C4598 File Offset: 0x004C2798
		private static string ReplaceRemoteAppWebTokens(string url, string remoteAppUrl)
		{
			string text = url;
			if (remoteAppUrl != null)
			{
				text = text.Replace("{RemoteAppUrl}", SPHttpUtility.UrlKeyValueEncode(remoteAppUrl));
				text = text.Replace("~remoteAppUrl", remoteAppUrl);
			}
			return text;
		}

		// Token: 0x0600BC38 RID: 48184 RVA: 0x004C45CC File Offset: 0x004C27CC
		private static string ReplaceAppWebUrlTokens(string url, string appWebUrl)
		{
			string text = url;
			if (appWebUrl != null)
			{
				text = text.Replace("{AppWebUrl}", SPHttpUtility.UrlKeyValueEncode(appWebUrl));
				text = text.Replace("~appWebUrl", appWebUrl);
			}
			return text;
		}

		// Token: 0x0600BC39 RID: 48185 RVA: 0x004C4600 File Offset: 0x004C2800
		private static string ReplaceStandardTokens(string url, string appWebUrl)
		{
			string text = url;
			if (appWebUrl != null && text.Contains("{StandardTokens}"))
			{
				string text2 = "{StandardTokens}&SPAppWebUrl=" + SPHttpUtility.UrlKeyValueEncode(appWebUrl);
				text = text.Replace("{StandardTokens}", text2);
			}
			return text;
		}

		// Token: 0x0600BC3A RID: 48186 RVA: 0x004C4640 File Offset: 0x004C2840
		internal static string GetTarget(TenantAppRecord app)
		{
			return SPAppUtils.ResolveAppLaunchUrl(app.LaunchUrl, app.RemoteAppUrl, app.AppWebFullUrl);
		}

		// Token: 0x0600BC3B RID: 48187 RVA: 0x004C4668 File Offset: 0x004C2868
		internal static string GetClickTarget(TenantAppRecord app, SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentException(null, "web");
			}
			string url = web.Url;
			if (url == null)
			{
				throw new InvalidOperationException();
			}
			StringBuilder stringBuilder = new StringBuilder(url);
			if (!url.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(SPUtility.GetLayoutsFolder(web));
			stringBuilder.Append("/appredirect.aspx?client_id=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(app.OAuthId));
			stringBuilder.Append("&redirect_uri=");
			string target = SPAppUtils.GetTarget(app);
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(target));
			if (!SPKillSwitch.IsActivated(new Guid("e6215fa5-4cb3-4b40-93a0-c24bcf8d4a9b"), "2/6/2017", "SiteHubNext_FixTenantAppTargetUrl"))
			{
				stringBuilder.Append("&tsapp=1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600BC3C RID: 48188 RVA: 0x004C472D File Offset: 0x004C292D
		internal static SPAppUtils.AppUIStateWrapper GetUIStateWrapperFromInstance(SPAppInstance instance, SPWeb web)
		{
			return new SPAppUtils.AppUIStateWrapper(SPAppUtils.GetUIStateFromInstance(instance, web));
		}

		// Token: 0x0600BC3D RID: 48189 RVA: 0x004C473C File Offset: 0x004C293C
		internal static SPAppUIState GetUIStateFromInstance(SPAppInstance instance, SPWeb web)
		{
			SPApp app = instance.App;
			switch (instance.Status)
			{
			case SPAppInstanceStatus.Installing:
			case SPAppInstanceStatus.Restoring:
				if (instance.InError)
				{
					return SPAppUIState.InstallingSomeTroubleCanRetryMightNeedAdmin;
				}
				return SPAppUIState.InstallingInProgress;
			case SPAppInstanceStatus.Uninstalling:
			case SPAppInstanceStatus.Recycling:
			case SPAppInstanceStatus.RestoreCanceling:
				if (!instance.InError)
				{
					return SPAppUIState.UninstallingNormal;
				}
				if (app.SourceState == SPAppSourceState.OK)
				{
					return SPAppUIState.UninstallingInError;
				}
				return SPAppUIState.UninstallingInErrorOMEXSomethingWrongDoSameAsUpdateForOMEX;
			case SPAppInstanceStatus.Installed:
				if (!app.IsUpdateAvailable)
				{
					switch (app.SourceState)
					{
					case SPAppSourceState.Removed:
						return SPAppUIState.InstalledRemoved;
					case SPAppSourceState.Revoked:
						return SPAppUIState.InstalledRevoked;
					case SPAppSourceState.Withdrawn:
						return SPAppUIState.InstalledWithdrawn;
					case SPAppSourceState.Flagged:
						return SPAppUIState.InstalledFlagged;
					}
					return SPAppUIState.InstalledOk;
				}
				if (instance.App.Source != SPAppSource.Marketplace && instance.App.Source != SPAppSource.CorporateCatalog)
				{
					return SPAppUIState.InstalledOk;
				}
				if (instance.AsyncDownloadApp != null)
				{
					if (instance.AsyncDownloadApp.IsDownloadInvalidated || (instance.AsyncDownloadApp.IsDownloadComplete && instance.AsyncDownloadApp.LastDownloadProgressUpdateUtc.AddSeconds(30.0) < DateTime.UtcNow))
					{
						return SPAppUIState.UpdateDownloadFailed;
					}
					return SPAppUIState.UpdateDownloadInProgress;
				}
				else if (instance.WasLastJobCancelled)
				{
					switch (app.SourceState)
					{
					case SPAppSourceState.UpgradeImmediately:
						return SPAppUIState.InstalledProblemWithUpgradeTryAgainImmediately;
					case SPAppSourceState.Removed:
						return SPAppUIState.InstalledRemoved;
					case SPAppSourceState.Revoked:
						return SPAppUIState.InstalledRevoked;
					case SPAppSourceState.OK:
						if (instance.WasLastJobManuallyCancelled)
						{
							return SPAppUIState.UpdateManuallyCancelledShowSameAsNormalUpdateAvailable;
						}
						return SPAppUIState.InstalledProblemWithUpgradeTryAgain;
					}
				}
				else
				{
					switch (app.SourceState)
					{
					case SPAppSourceState.UpgradeImmediately:
						return SPAppUIState.InstalledUpdateImmediatelyUpdateAvailable;
					case SPAppSourceState.Removed:
						return SPAppUIState.InstalledRemovedUpdateAvailable;
					case SPAppSourceState.Revoked:
						return SPAppUIState.InstalledRevokedUpdateAvailable;
					case SPAppSourceState.OK:
						return SPAppUIState.InstalledNormalUpdateAvailable;
					case SPAppSourceState.Withdrawn:
						return SPAppUIState.InstalledWithdrawnUpdateAvailable;
					case SPAppSourceState.Flagged:
						return SPAppUIState.InstalledFlaggedUpdateAvailable;
					}
				}
				break;
			case SPAppInstanceStatus.Canceling:
				if (instance.InError)
				{
					if (instance.WasLastJobManuallyCancelled)
					{
						return SPAppUIState.UserTriedToRemoveButWeAreStuckOnUninstall;
					}
					return SPAppUIState.SomethingWentWrongThenWeBrokeUninstallAndAreStuck;
				}
				else
				{
					if (instance.WasLastJobManuallyCancelled)
					{
						return SPAppUIState.UserDecidedToRemoveAppEverythingWorking;
					}
					return SPAppUIState.SystemDecidedToRemoveAppEverythingWorking;
				}
				break;
			case SPAppInstanceStatus.Upgrading:
				if (!instance.InError)
				{
					return SPAppUIState.UpgradingEverythingGood;
				}
				if (app.SourceState == SPAppSourceState.OK)
				{
					return SPAppUIState.UpgradeStuckCanRetry;
				}
				return SPAppUIState.UpgradeStuckOMEXWantsUnstuckNowCallAdmin;
			case SPAppInstanceStatus.Initialized:
				if (app.IsDownloadInvalidated)
				{
					return SPAppUIState.InitializedDownloadInvalidatedUninstallTryAgain;
				}
				if (!app.IsDownloadComplete)
				{
					return SPAppUIState.InitializedMiddownload;
				}
				if (instance.WasLastJobCancelled && instance.LastJobOperation == SPAppJobOperation.Install)
				{
					return SPAppUIState.InitializedInstallFailedCanRetry;
				}
				if (instance.UtcCreationTime.AddSeconds(30.0) < DateTime.UtcNow)
				{
					return SPAppUIState.InitializedDidntInstallRemoveOrInstallShouldWork;
				}
				return SPAppUIState.InstallingInProgress;
			case SPAppInstanceStatus.UpgradeCanceling:
				if (instance.InError)
				{
					if (app.SourceState == SPAppSourceState.OK)
					{
						return SPAppUIState.UpgradeStuckCanRetry;
					}
					return SPAppUIState.UpdateHadAnIssueWeAreRollingBack;
				}
				else
				{
					if (instance.WasLastJobManuallyCancelled)
					{
						return SPAppUIState.UserCancelledUpdateRollingBack;
					}
					return SPAppUIState.UpdateHadAnIssueWeAreRollingBack;
				}
				break;
			case SPAppInstanceStatus.Disabling:
				if (app.SourceState == SPAppSourceState.Removed)
				{
					return SPAppUIState.InstalledRemoved;
				}
				if (instance.InError)
				{
					return SPAppUIState.SomethingWentWrongKillbitting;
				}
				return SPAppUIState.WeAreMidKillingAnApp;
			case SPAppInstanceStatus.Disabled:
				if (app.SourceState == SPAppSourceState.Removed)
				{
					return SPAppUIState.InstalledRemoved;
				}
				return SPAppUIState.Disabled;
			case SPAppInstanceStatus.SecretRolling:
				if (instance.InError)
				{
					return SPAppUIState.SecretRollingInError;
				}
				return SPAppUIState.SecretRolling;
			case SPAppInstanceStatus.Recycled:
				return SPAppUIState.Uninstalled;
			}
			ULS.SendTraceTag(17872529U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "viewlsts.aspx: App has invalid an invalid state that should never occur appinstance id: {0} in site {1}.  Logging offending app info:", new object[]
			{
				instance.Id,
				(web == null) ? "nowebspecified" : web.ID.ToString("B")
			});
			SPTenantAppUtils.LogAppInstanceInfo(instance, ULSTraceLevel.High);
			return SPAppUIState.NotPossible;
		}

		// Token: 0x04006EDA RID: 28378
		internal static object[] SPAppUIStateInfo = new object[]
		{
			new object[]
			{
				SPAppUIState.Uninstalled,
				null,
				null,
				null,
				false,
				false,
				false,
				false,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledOk,
				null,
				null,
				null,
				true,
				true,
				false,
				false,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledFailedUpdateTryAgain,
				"allapps_appUpdateAvailable",
				null,
				"handleUpdateApp",
				true,
				true,
				false,
				false,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledNormalUpdateAvailable,
				"allapps_appUpdateAvailable",
				null,
				"handleUpdateApp",
				true,
				true,
				false,
				false,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledProblemWithUpgradeTryAgain,
				"allapps_appUpdateAvailable",
				null,
				"handleUpdateApp",
				true,
				true,
				false,
				false,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.UpdateManuallyCancelledShowSameAsNormalUpdateAvailable,
				"allapps_appUpdateAvailable",
				null,
				"handleUpdateApp",
				true,
				true,
				false,
				false,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.UserCancelledUpdateRollingBack,
				"allapps_manualCancellingAppUpdate",
				"allapps_manualCancellingAppUpdate",
				null,
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.InitializedMiddownload,
				"allapps_appDownloading",
				"allapps_appDownloading",
				null,
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.InitializedDidntInstallRemoveOrInstallShouldWork,
				"allapps_installFailedMessage",
				"allapps_installFailedMessageNonAdmin",
				"handleRetryInstallApp",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InitializedInstallFailedCanRetry,
				"allapps_installFailedMessage",
				"allapps_installFailedMessageNonAdmin",
				"handleRetryInstallApp",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstallingSomeTroubleCanRetryMightNeedAdmin,
				"allapps_installFailedMessage",
				"allapps_installFailedMessageNonAdmin",
				"handleRetryInstallAppFromError",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.UpgradeStuckCanRetry,
				"allapps_upgradeFailedAppMessage",
				"allapps_upgradeFailedAppMessageNonAdmin",
				"handleRetryUpdateAppFromError",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.UpgradeStuckOMEXWantsUnstuckNowCallAdmin,
				"allapps_somethingWentWrongUpdating",
				"allapps_upgradeFailedAppMessageNonAdmin",
				"handleUpdateApp",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InitializedDownloadInvalidatedUninstallTryAgain,
				"allapps_appRetryDownload",
				"allapps_appRetryDownloadNonAdmin",
				"handleRetryDownload",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.SomethingWentWrongThenWeBrokeUninstallAndAreStuck,
				"allapps_installFailedMessage",
				"allapps_installFailedMessageNonAdmin",
				"handleRetryInstallAppFromError",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.SystemDecidedToRemoveAppEverythingWorking,
				"allapps_installFailedMessage",
				"allapps_installFailedMessageNonAdmin",
				"handleRetryInstallApp",
				true,
				false,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.UninstallingInError,
				"allapps_uninstallingErrorAppMessage",
				"allapps_uninstallingErrorAppMessageNonAdmin",
				"handleRetryUninstallApp",
				true,
				true,
				true,
				false,
				true,
				true
			},
			new object[]
			{
				SPAppUIState.UserTriedToRemoveButWeAreStuckOnUninstall,
				"allapps_uninstallingErrorAppMessage",
				"allapps_uninstallingErrorAppMessageNonAdmin",
				"handleRetryUninstallApp",
				true,
				true,
				true,
				false,
				true,
				true
			},
			new object[]
			{
				SPAppUIState.UninstallingInErrorOMEXSomethingWrongDoSameAsUpdateForOMEX,
				"allapps_uninstallingErrorAppMessageTrySoon",
				"allapps_uninstallingErrorAppMessageNonAdmin",
				null,
				true,
				true,
				true,
				false,
				true,
				true
			},
			new object[]
			{
				SPAppUIState.InstalledProblemWithUpgradeTryAgainImmediately,
				"allapps_somethingWentWrongUpdating",
				null,
				"handleUpdateApp",
				true,
				true,
				false,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.UpdateHadAnIssueWeAreRollingBack,
				"allapps_autoCancellingAppUpdate",
				"allapps_autoCancellingAppUpdateNonAdmin",
				null,
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledFlagged,
				"allapps_flagged",
				"allapps_flagged",
				"handleSeeAppProblemDetails",
				true,
				true,
				false,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledWithdrawnUpdateAvailable,
				"allapps_installedWithdrawnUpdateAvailable",
				"allapps_installedWithdrawnUpdateAvailableNonAdmin",
				"handleSeeAppProblemDetails",
				true,
				true,
				false,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledWithdrawn,
				"allapps_withdrawn",
				"allapps_withdrawn",
				"handleSeeAppProblemDetails",
				true,
				true,
				false,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledFlaggedUpdateAvailable,
				"allapps_updaterequired",
				"allapps_updaterequiredNonAdmin",
				"handleUpdateApp",
				true,
				true,
				false,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledUpdateImmediatelyUpdateAvailable,
				"allapps_updaterequired",
				"allapps_updaterequiredNonAdmin",
				"handleUpdateApp",
				true,
				true,
				false,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledRevoked,
				"allapps_revoked",
				"allapps_revoked",
				"handleSeeAppProblemDetails",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledRevokedUpdateAvailable,
				"allapps_revoked",
				"allapps_revoked",
				"handleSeeAppProblemDetails",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.SomethingWentWrongKillbitting,
				"allapps_killbitFailed",
				"allapps_revokedNoLink",
				"handleRetryKillbitFromError",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.WeAreMidKillingAnApp,
				"allapps_revoked",
				"allapps_revoked",
				"handleSeeAppProblemDetails",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.Disabled,
				"allapps_revoked",
				"allapps_revoked",
				"handleSeeAppProblemDetails",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledRemoved,
				"allapps_removed",
				"allapps_removed",
				"handleSeeAppProblemDetails",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstalledRemovedUpdateAvailable,
				"allapps_removed",
				"allapps_removed",
				"handleSeeAppProblemDetails",
				true,
				true,
				true,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.InstallingInProgress,
				"allapps_installingAppMessage",
				"allapps_installingAppMessageNonAdmin",
				"handleCancelInstall",
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.RegisteringInstall,
				"allapps_installingAppMessage",
				"allapps_installingAppMessageNonAdmin",
				"handleCancelInstall",
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.UninstallingNormal,
				"allapps_uninstallingAppMessage",
				"allapps_uninstallingAppMessage",
				null,
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.UserDecidedToRemoveAppEverythingWorking,
				"allapps_uninstallingAppMessage",
				"allapps_uninstallingAppMessage",
				null,
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.NotPossible,
				"allapps_notPossible",
				"allapps_notPossible",
				null,
				true,
				true,
				false,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.UpgradingEverythingGood,
				"allapps_upgradingAppMessage",
				"allapps_upgradingAppMessageNonAdmin",
				"handleCancelUpdate",
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.RegisteringUpdate,
				"allapps_upgradingAppMessage",
				"allapps_upgradingAppMessageNonAdmin",
				"handleCancelUpdate",
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.UpdateDownloadInProgress,
				"allapps_upgradingAsync",
				"allapps_upgradingAsync",
				null,
				true,
				false,
				true,
				true,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.UpdateDownloadFailed,
				"allapps_upgradingAsyncDownloadFailed",
				null,
				"handleRetryDownload",
				true,
				true,
				false,
				false,
				true,
				false
			},
			new object[]
			{
				SPAppUIState.SecretRolling,
				null,
				null,
				null,
				true,
				false,
				false,
				false,
				false,
				false
			},
			new object[]
			{
				SPAppUIState.SecretRollingInError,
				null,
				null,
				null,
				true,
				true,
				false,
				false,
				false,
				false
			}
		};

		// Token: 0x0200128D RID: 4749
		internal class AppUIStateWrapper
		{
			// Token: 0x0600BC3F RID: 48191 RVA: 0x004C5CE6 File Offset: 0x004C3EE6
			internal AppUIStateWrapper(SPAppUIState state)
			{
				this.info = (object[])SPAppUtils.SPAppUIStateInfo[(int)state];
			}

			// Token: 0x1700383B RID: 14395
			// (get) Token: 0x0600BC40 RID: 48192 RVA: 0x004C5D00 File Offset: 0x004C3F00
			internal SPAppUIState State
			{
				get
				{
					return (SPAppUIState)this.info[0];
				}
			}

			// Token: 0x1700383C RID: 14396
			// (get) Token: 0x0600BC41 RID: 48193 RVA: 0x004C5D0F File Offset: 0x004C3F0F
			internal string AdminMessage
			{
				get
				{
					if (this.info[1] != null)
					{
						return (string)this.info[1];
					}
					return null;
				}
			}

			// Token: 0x1700383D RID: 14397
			// (get) Token: 0x0600BC42 RID: 48194 RVA: 0x004C5D2A File Offset: 0x004C3F2A
			internal string NonAdminMessage
			{
				get
				{
					if (this.info[2] != null)
					{
						return (string)this.info[2];
					}
					return null;
				}
			}

			// Token: 0x1700383E RID: 14398
			// (get) Token: 0x0600BC43 RID: 48195 RVA: 0x004C5D45 File Offset: 0x004C3F45
			internal string ClientActionFunction
			{
				get
				{
					if (this.info[3] != null)
					{
						return (string)this.info[3];
					}
					return null;
				}
			}

			// Token: 0x1700383F RID: 14399
			// (get) Token: 0x0600BC44 RID: 48196 RVA: 0x004C5D60 File Offset: 0x004C3F60
			internal bool CalloutEnabled
			{
				get
				{
					return (bool)this.info[4];
				}
			}

			// Token: 0x17003840 RID: 14400
			// (get) Token: 0x0600BC45 RID: 48197 RVA: 0x004C5D6F File Offset: 0x004C3F6F
			internal bool UninstallEnabled
			{
				get
				{
					return (bool)this.info[5];
				}
			}

			// Token: 0x17003841 RID: 14401
			// (get) Token: 0x0600BC46 RID: 48198 RVA: 0x004C5D7E File Offset: 0x004C3F7E
			internal bool Disabled
			{
				get
				{
					return (bool)this.info[6];
				}
			}

			// Token: 0x17003842 RID: 14402
			// (get) Token: 0x0600BC47 RID: 48199 RVA: 0x004C5D8D File Offset: 0x004C3F8D
			internal bool Updatable
			{
				get
				{
					return (bool)this.info[7];
				}
			}

			// Token: 0x17003843 RID: 14403
			// (get) Token: 0x0600BC48 RID: 48200 RVA: 0x004C5D9C File Offset: 0x004C3F9C
			internal bool HasErrorStyle
			{
				get
				{
					return (bool)this.info[8];
				}
			}

			// Token: 0x17003844 RID: 14404
			// (get) Token: 0x0600BC49 RID: 48201 RVA: 0x004C5DAB File Offset: 0x004C3FAB
			internal bool RetryForRemove
			{
				get
				{
					return (bool)this.info[9];
				}
			}

			// Token: 0x04006EDB RID: 28379
			private object[] info;
		}
	}
}
