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

namespace Microsoft.SharePoint;

internal static class SPAppUtils
{
	internal class AppUIStateWrapper
	{
		private object[] info;

		internal SPAppUIState State => (SPAppUIState)info[0];

		internal string AdminMessage
		{
			get
			{
				if (info[1] != null)
				{
					return (string)info[1];
				}
				return null;
			}
		}

		internal string NonAdminMessage
		{
			get
			{
				if (info[2] != null)
				{
					return (string)info[2];
				}
				return null;
			}
		}

		internal string ClientActionFunction
		{
			get
			{
				if (info[3] != null)
				{
					return (string)info[3];
				}
				return null;
			}
		}

		internal bool CalloutEnabled => (bool)info[4];

		internal bool UninstallEnabled => (bool)info[5];

		internal bool Disabled => (bool)info[6];

		internal bool Updatable => (bool)info[7];

		internal bool HasErrorStyle => (bool)info[8];

		internal bool RetryForRemove => (bool)info[9];

		internal AppUIStateWrapper(SPAppUIState state)
		{
			info = (object[])SPAppUIStateInfo[(int)state];
		}
	}

	internal static object[] SPAppUIStateInfo = new object[44]
	{
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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
		new object[10]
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

	internal static string GetGenericAppThumbnail(SPWeb web)
	{
		string imageName = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(web), "images/spstorefrontappdefault.96x96x32.png");
		return SPUtility.GetImageUrlWithLatestRevIfAppropriate(imageName);
	}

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
				text = GetIconFromCorporateGallery(instance, cca, web);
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

	private static string GetIconFromCorporateGallery(SPAppInstance instance, ISPCorporateCatalogAccessor cca, SPWeb web)
	{
		string imageName = null;
		if (cca == null)
		{
			return null;
		}
		SPAppMetadataDetail sPAppMetadataDetail = null;
		if (instance.App.ProductId != Guid.Empty)
		{
			try
			{
				sPAppMetadataDetail = cca.GetAppDetailsByProductID(instance.App.ProductId);
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(5269147u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "There was an error trying to get the app details for app with product id:{0} and app source:{1} in site with id:{2}." + ex.ToString(), instance.App.ProductId, instance.App.Source, web.ID);
			}
		}
		if (sPAppMetadataDetail == null)
		{
			ULS.SendTraceTag(5269148u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "There was an error trying to get the app details for app icon from site with id:{0}.", web.ID);
		}
		else if (sPAppMetadataDetail.BasicDetails != null)
		{
			imageName = sPAppMetadataDetail.BasicDetails.ThumbnailUrl;
		}
		return SPUtility.GetImageUrlWithLatestRevIfAppropriate(imageName);
	}

	internal static string GetFeatureThumbnail(SPFeature feature, SPWeb web)
	{
		string text = null;
		SPAppDisplayData sPAppDisplayData = null;
		if (feature.Definition != null)
		{
			sPAppDisplayData = feature.Definition.GetAppDisplayData(web.Locale);
		}
		if (sPAppDisplayData != null && sPAppDisplayData.ThumbnailUrl != null)
		{
			text = sPAppDisplayData.ThumbnailUrl.ToString();
			if (!text.StartsWith("http:", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("https:", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = web.Url + "/" + text;
			}
		}
		return SPUtility.GetImageUrlWithLatestRevIfAppropriate(text);
	}

	internal static string GetFriendlyDateTime(DateTime dateTime, SPWeb web)
	{
		return SPUtility.FormatDate(web, DateTime.SpecifyKind(dateTime, DateTimeKind.Utc), SPDateFormat.DateTime, toWebLocalTime: true);
	}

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
					HttpContext current = HttpContext.Current;
					if (SPMobileUtility.IsMobilePageRequest(current, current.Request.Browser))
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
			ULS.SendTraceTag(5269149u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in computing the target url of a list: " + ex.ToString());
			throw;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "ListEdit.aspx?List=" + SPHttpUtility.HtmlUrlAttributeEncode(list.ID.ToString("B").ToUpper());
		}
		return text;
	}

	internal static string GetTarget(SPAppInstance instance, SPWeb web)
	{
		string text = null;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPHttpUtility.HtmlEncode(SPUtility.GetWebLayoutsFolder(web)));
		stringBuilder.Append("appredirect.aspx?instance_id=");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(instance.Id)));
		return stringBuilder.ToString();
	}

	internal static SPAppDisplayData GetAppDisplayData(SPFeature feature, SPWeb web)
	{
		return feature.Definition.GetAppDisplayData(web.Locale);
	}

	internal static string GetServerRelativeUrl(string url, SPWeb web)
	{
		return web.GetServerRelativeUrlFromUrl(url, includeQueryString: false, canonicalizeUrl: false);
	}

	internal static string GetTarget(SPFeature feature, SPWeb web)
	{
		string text = null;
		try
		{
			SPAppDisplayData appDisplayData = GetAppDisplayData(feature, web);
			return GetServerRelativeUrl(appDisplayData.LaunchUrl.ToString(), web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5269150u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception in computing the target url of a feature: " + ex.ToString());
			throw;
		}
	}

	internal static string ResolveAppLaunchUrl(string launchUrl, string remoteAppUrl, string appWebUrl)
	{
		string url = launchUrl;
		url = ReplaceRemoteAppWebTokens(url, remoteAppUrl);
		url = ReplaceAppWebUrlTokens(url, appWebUrl);
		return ReplaceStandardTokens(url, appWebUrl);
	}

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

	private static string ReplaceStandardTokens(string url, string appWebUrl)
	{
		string text = url;
		if (appWebUrl != null && text.Contains("{StandardTokens}"))
		{
			string newValue = "{StandardTokens}&SPAppWebUrl=" + SPHttpUtility.UrlKeyValueEncode(appWebUrl);
			text = text.Replace("{StandardTokens}", newValue);
		}
		return text;
	}

	internal static string GetTarget(TenantAppRecord app)
	{
		return ResolveAppLaunchUrl(app.LaunchUrl, app.RemoteAppUrl, app.AppWebFullUrl);
	}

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
		string target = GetTarget(app);
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(target));
		if (!SPKillSwitch.IsActivated(new Guid("e6215fa5-4cb3-4b40-93a0-c24bcf8d4a9b"), "2/6/2017", "SiteHubNext_FixTenantAppTargetUrl"))
		{
			stringBuilder.Append("&tsapp=1");
		}
		return stringBuilder.ToString();
	}

	internal static AppUIStateWrapper GetUIStateWrapperFromInstance(SPAppInstance instance, SPWeb web)
	{
		return new AppUIStateWrapper(GetUIStateFromInstance(instance, web));
	}

	internal static SPAppUIState GetUIStateFromInstance(SPAppInstance instance, SPWeb web)
	{
		SPApp app = instance.App;
		switch (instance.Status)
		{
		case SPAppInstanceStatus.Installed:
			if (app.IsUpdateAvailable)
			{
				if (instance.App.Source == SPAppSource.Marketplace || instance.App.Source == SPAppSource.CorporateCatalog)
				{
					if (instance.AsyncDownloadApp != null)
					{
						if (instance.AsyncDownloadApp.IsDownloadInvalidated || (instance.AsyncDownloadApp.IsDownloadComplete && instance.AsyncDownloadApp.LastDownloadProgressUpdateUtc.AddSeconds(30.0) < DateTime.UtcNow))
						{
							return SPAppUIState.UpdateDownloadFailed;
						}
						return SPAppUIState.UpdateDownloadInProgress;
					}
					if (instance.WasLastJobCancelled)
					{
						switch (app.SourceState)
						{
						case SPAppSourceState.UpgradeImmediately:
							return SPAppUIState.InstalledProblemWithUpgradeTryAgainImmediately;
						case SPAppSourceState.OK:
							if (instance.WasLastJobManuallyCancelled)
							{
								return SPAppUIState.UpdateManuallyCancelledShowSameAsNormalUpdateAvailable;
							}
							return SPAppUIState.InstalledProblemWithUpgradeTryAgain;
						case SPAppSourceState.Removed:
							return SPAppUIState.InstalledRemoved;
						case SPAppSourceState.Revoked:
							return SPAppUIState.InstalledRevoked;
						}
						break;
					}
					switch (app.SourceState)
					{
					case SPAppSourceState.Flagged:
						return SPAppUIState.InstalledFlaggedUpdateAvailable;
					case SPAppSourceState.OK:
						return SPAppUIState.InstalledNormalUpdateAvailable;
					case SPAppSourceState.Removed:
						return SPAppUIState.InstalledRemovedUpdateAvailable;
					case SPAppSourceState.Revoked:
						return SPAppUIState.InstalledRevokedUpdateAvailable;
					case SPAppSourceState.UpgradeImmediately:
						return SPAppUIState.InstalledUpdateImmediatelyUpdateAvailable;
					case SPAppSourceState.Withdrawn:
						return SPAppUIState.InstalledWithdrawnUpdateAvailable;
					}
					break;
				}
				return SPAppUIState.InstalledOk;
			}
			return app.SourceState switch
			{
				SPAppSourceState.Flagged => SPAppUIState.InstalledFlagged, 
				SPAppSourceState.Removed => SPAppUIState.InstalledRemoved, 
				SPAppSourceState.Revoked => SPAppUIState.InstalledRevoked, 
				SPAppSourceState.Withdrawn => SPAppUIState.InstalledWithdrawn, 
				_ => SPAppUIState.InstalledOk, 
			};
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
			if (instance.InError)
			{
				if (app.SourceState == SPAppSourceState.OK)
				{
					return SPAppUIState.UninstallingInError;
				}
				return SPAppUIState.UninstallingInErrorOMEXSomethingWrongDoSameAsUpdateForOMEX;
			}
			return SPAppUIState.UninstallingNormal;
		case SPAppInstanceStatus.UpgradeCanceling:
			if (instance.InError)
			{
				if (app.SourceState == SPAppSourceState.OK)
				{
					return SPAppUIState.UpgradeStuckCanRetry;
				}
				return SPAppUIState.UpdateHadAnIssueWeAreRollingBack;
			}
			if (instance.WasLastJobManuallyCancelled)
			{
				return SPAppUIState.UserCancelledUpdateRollingBack;
			}
			return SPAppUIState.UpdateHadAnIssueWeAreRollingBack;
		case SPAppInstanceStatus.Upgrading:
			if (instance.InError)
			{
				if (app.SourceState == SPAppSourceState.OK)
				{
					return SPAppUIState.UpgradeStuckCanRetry;
				}
				return SPAppUIState.UpgradeStuckOMEXWantsUnstuckNowCallAdmin;
			}
			return SPAppUIState.UpgradingEverythingGood;
		case SPAppInstanceStatus.Canceling:
			if (instance.InError)
			{
				if (instance.WasLastJobManuallyCancelled)
				{
					return SPAppUIState.UserTriedToRemoveButWeAreStuckOnUninstall;
				}
				return SPAppUIState.SomethingWentWrongThenWeBrokeUninstallAndAreStuck;
			}
			if (instance.WasLastJobManuallyCancelled)
			{
				return SPAppUIState.UserDecidedToRemoveAppEverythingWorking;
			}
			return SPAppUIState.SystemDecidedToRemoveAppEverythingWorking;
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
		case SPAppInstanceStatus.Initialized:
			if (app.IsDownloadInvalidated)
			{
				return SPAppUIState.InitializedDownloadInvalidatedUninstallTryAgain;
			}
			if (app.IsDownloadComplete)
			{
				if (instance.WasLastJobCancelled && instance.LastJobOperation == SPAppJobOperation.Install)
				{
					return SPAppUIState.InitializedInstallFailedCanRetry;
				}
				if (instance.UtcCreationTime.AddSeconds(30.0) < DateTime.UtcNow)
				{
					return SPAppUIState.InitializedDidntInstallRemoveOrInstallShouldWork;
				}
				return SPAppUIState.InstallingInProgress;
			}
			return SPAppUIState.InitializedMiddownload;
		case SPAppInstanceStatus.SecretRolling:
			if (instance.InError)
			{
				return SPAppUIState.SecretRollingInError;
			}
			return SPAppUIState.SecretRolling;
		case SPAppInstanceStatus.Recycled:
			return SPAppUIState.Uninstalled;
		}
		ULS.SendTraceTag(17872529u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "viewlsts.aspx: App has invalid an invalid state that should never occur appinstance id: {0} in site {1}.  Logging offending app info:", instance.Id, (web == null) ? "nowebspecified" : web.ID.ToString("B"));
		SPTenantAppUtils.LogAppInstanceInfo(instance, ULSTraceLevel.High);
		return SPAppUIState.NotPossible;
	}
}
