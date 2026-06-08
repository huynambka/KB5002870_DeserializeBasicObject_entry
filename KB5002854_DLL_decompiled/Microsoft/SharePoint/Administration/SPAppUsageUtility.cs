using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPAppUsageUtility
{
	private static int customErrorResetTimeMins = 1440;

	private static int customErrorCount = 0;

	private static DateTime customErrorLastResetTime = DateTime.UtcNow;

	private static object customErrorLock = new object();

	private static bool loggedToULSForReachingLimit = false;

	private static int noOfThousands = 0;

	internal static void SetCustomErrorVariables(int resetTimeMins, DateTime lastResetTime)
	{
		customErrorResetTimeMins = resetTimeMins;
		customErrorLastResetTime = lastResetTime;
	}

	public static void LogEvent(Guid appId, Guid appInstanceId, AppUsageEventId eventId, string value, string installLocation)
	{
		LogEvent(SPContext.Current.Site.ID, SPContext.Current.Web.ID, appId, appInstanceId, eventId, value, installLocation);
	}

	internal static void LogEvent(SPAppUsageEntry appUsageEntry)
	{
		if (SPAppUsageProvider.Local == null || !SPAppUsageProvider.Local.Enabled)
		{
			return;
		}
		SPUsageManager local = SPUsageManager.Local;
		if (local == null)
		{
			ULS.SendTraceTag(843929u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.High, "SPAppUsageUtility.LogEvent: SPUsageManager.Local found to be null. Logging of entry failed");
		}
		else
		{
			if (!local.LoggingEnabled)
			{
				return;
			}
			if (appUsageEntry.SiteSubscriptionId == Guid.Empty)
			{
				if (SPContext.Current != null)
				{
					if (SPContext.Current.SiteSubscription != null)
					{
						appUsageEntry.SiteSubscriptionId = SPContext.Current.SiteSubscription.Id.Id;
					}
				}
				else if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null)
				{
					appUsageEntry.SiteSubscriptionId = SPServiceContext.Current.SiteSubscriptionId.Id;
				}
			}
			appUsageEntry.CorrelationId = ULS.CorrelationGetVisibleID();
			local.LogUsage(appUsageEntry);
			LogAnalyticsEvent(appUsageEntry);
		}
	}

	internal static void LogEvent(Guid siteId, Guid webId, Guid appId, Guid appInstanceId, AppUsageEventId eventId, string value, string installLocation)
	{
		SPAppUsageEntry appUsageEntry = new SPAppUsageEntry(siteId, webId, (int)eventId, value, appId, appInstanceId, installLocation);
		LogEvent(appUsageEntry);
	}

	internal static LogAppErrorResult LogCustomAppError(string error)
	{
		ULS.SendTraceTag(1392865u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Verbose, "SPAppUsageUtility.LogCustomAppError is called");
		SQM.DpIncrementOne(SQMDP.DATAID_APPMONDEVAPICOUNT);
		if (string.IsNullOrEmpty(error))
		{
			throw new ArgumentException(SPResource.GetString("CustomAppErrorNullEmptyParam"), "error");
		}
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ContextSiteNotFound"));
		}
		if (CheckCustomErrorCount())
		{
			if (SPAppRequestContext.Current == null || SPAppRequestContext.Current.AppIdentifier == null)
			{
				ULS.SendTraceTag(2623296u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.High, "App context not found");
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppContextUnavailable")));
			}
			string appIdentifier = SPAppRequestContext.Current.AppIdentifier;
			SPWeb web = SPContext.Current.Web;
			if (!web.IsAppWeb || web.AppInstanceId == Guid.Empty || string.Compare(web.OAuthAppId, appIdentifier, StringComparison.Ordinal) != 0)
			{
				ULS.SendTraceTag(2623297u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, "LogCustomAppError: either not appweb or appidentifier didn't match");
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppContextUnavailable")));
			}
			if (error.Length > 1024)
			{
				error = error.Substring(0, 1024);
			}
			SPAppInstance byId = SPAppInstance.GetById(web.Site.ID, web.ParentWeb.ID, web.AppInstanceId);
			LogEvent(web.Site.ID, web.ParentWeb.ID, byId.App.ProductId, web.AppInstanceId, AppUsageEventId.RunTimeError, error, web.ParentWeb.NonHostHeaderUrl);
			Interlocked.Increment(ref customErrorCount);
			return LogAppErrorResult.Success;
		}
		Interlocked.Increment(ref customErrorCount);
		return LogAppErrorResult.ErrorsThrottled;
	}

	internal static LogAppErrorResult LogCustomRemoteAppError(Guid productId, string error)
	{
		ULS.SendTraceTag(2623298u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Verbose, "SPAppUsageUtility.LogCustomRemoteAppError is called");
		SQM.DpIncrementOne(SQMDP.DATAID_APPMONDEVAPICOUNT);
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ContextSiteNotFound"));
		}
		SPWeb web = SPContext.Current.Web;
		if (string.IsNullOrEmpty(error))
		{
			throw new ArgumentException(SPResource.GetString("CustomAppErrorNullEmptyParam"), "error");
		}
		if (productId == Guid.Empty)
		{
			throw new ArgumentException(null, "productId");
		}
		if (SPAppRequestContext.Current == null || SPAppRequestContext.Current.AppIdentifier == null)
		{
			ULS.SendTraceTag(2623299u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.High, "App context not found");
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppContextUnavailable")));
		}
		if (CheckCustomErrorCount())
		{
			string appIdentifier = SPAppRequestContext.Current.AppIdentifier;
			SPAppInstance sPAppInstance = null;
			SPSite site = web.Site;
			SqlSession sqlSession = site.SqlSession;
			IList<SPAppInstance> appInstancesForApp = SprocWrappers.GetAppInstancesForApp(sqlSession, site.ID, web.ID, productId, Thread.CurrentThread.CurrentUICulture.LCID);
			if (appInstancesForApp != null && appInstancesForApp.Count == 1)
			{
				sPAppInstance = appInstancesForApp[0];
			}
			if (sPAppInstance == null)
			{
				ULS.SendTraceTag(2623300u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, "SPAppUsageUtility.LogCustomRemoteAppError: instance couldn't be found with given productId {0}", productId);
				return LogAppErrorResult.AccessDenied;
			}
			if (string.Compare(sPAppInstance.AppPrincipalId, appIdentifier, StringComparison.Ordinal) != 0)
			{
				ULS.SendTraceTag(2623301u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, "LogCustomRemoteAppError: appidentifier doesn't match");
				return LogAppErrorResult.AccessDenied;
			}
			if (error.Length > 1024)
			{
				error = error.Substring(0, 1024);
			}
			LogEvent(web.Site.ID, web.ID, sPAppInstance.App.ProductId, sPAppInstance.Id, AppUsageEventId.RunTimeError, error, web.NonHostHeaderUrl);
			Interlocked.Increment(ref customErrorCount);
			return LogAppErrorResult.Success;
		}
		Interlocked.Increment(ref customErrorCount);
		return LogAppErrorResult.ErrorsThrottled;
	}

	internal static bool CheckCustomErrorCount()
	{
		if (customErrorCount / 1000 > noOfThousands)
		{
			noOfThousands = customErrorCount / 1000;
			ULS.SendTraceTag(1392866u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppUsageUtility.LogCustomAppError: Custom errors reached {0} thousands", new object[1] { noOfThousands }));
		}
		SPSite site = SPContext.Current.Site;
		int customAppErrorLimit = site.WebApplication.CustomAppErrorLimit;
		if (customErrorCount < customAppErrorLimit)
		{
			return true;
		}
		lock (customErrorLock)
		{
			if (DateTime.UtcNow.AddMinutes(-1 * customErrorResetTimeMins) < customErrorLastResetTime)
			{
				if (!loggedToULSForReachingLimit)
				{
					ULS.SendTraceTag(1392867u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPAppUsageUtility.LogCustomAppError: custom errors reached the limit of {0} No more custom errors from this api will be logged", new object[1] { customAppErrorLimit }));
					loggedToULSForReachingLimit = true;
				}
				return false;
			}
			ULS.SendTraceTag(1392896u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppUsageUtility.LogCustomAppError: Resetting time. Total errors in the last session are {0}", new object[1] { customErrorCount }));
			loggedToULSForReachingLimit = false;
			noOfThousands = 0;
			customErrorLastResetTime = DateTime.UtcNow;
			customErrorCount = 0;
			return true;
		}
	}

	internal static void LogAnalyticsEvent(SPAppUsageEntry appUsageEntry)
	{
		using SPSite site = new SPSite(appUsageEntry.SiteId);
		AppAnalyticsEventId eventId;
		switch (appUsageEntry.EventId)
		{
		case 2:
			eventId = AppAnalyticsEventId.AppInstallError;
			break;
		case 3:
			eventId = AppAnalyticsEventId.AppUpgradeError;
			break;
		case 4:
			eventId = AppAnalyticsEventId.AppRunTimeError;
			break;
		default:
			ULS.SendTraceTag(1663118u, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Unexpected, "SPAppUsageUtility.LogAnalyticsEvent: unexpected value for SPAppUsageEntry.EventId");
			return;
		}
		SPAppAnalyticsUtility.LogInstanceEvent(site, eventId, appUsageEntry.AppId, appUsageEntry.AppInstanceId);
	}

	internal static string SelectMostSevereError(SPAppInstance instance)
	{
		IList<SPAppInstanceErrorDetails> errorDetails = instance.GetErrorDetails();
		SPAppInstanceErrorDetails sPAppInstanceErrorDetails = null;
		foreach (SPAppInstanceErrorDetails item in errorDetails)
		{
			if (sPAppInstanceErrorDetails == null || sPAppInstanceErrorDetails.ErrorType < item.ErrorType)
			{
				sPAppInstanceErrorDetails = item;
			}
		}
		return sPAppInstanceErrorDetails?.ErrorDetail;
	}
}
