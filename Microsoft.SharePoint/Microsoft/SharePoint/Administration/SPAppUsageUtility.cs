using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000749 RID: 1865
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPAppUsageUtility
	{
		// Token: 0x0600489E RID: 18590 RVA: 0x00239855 File Offset: 0x00237A55
		internal static void SetCustomErrorVariables(int resetTimeMins, DateTime lastResetTime)
		{
			SPAppUsageUtility.customErrorResetTimeMins = resetTimeMins;
			SPAppUsageUtility.customErrorLastResetTime = lastResetTime;
		}

		// Token: 0x0600489F RID: 18591 RVA: 0x00239863 File Offset: 0x00237A63
		public static void LogEvent(Guid appId, Guid appInstanceId, AppUsageEventId eventId, string value, string installLocation)
		{
			SPAppUsageUtility.LogEvent(SPContext.Current.Site.ID, SPContext.Current.Web.ID, appId, appInstanceId, eventId, value, installLocation);
		}

		// Token: 0x060048A0 RID: 18592 RVA: 0x00239890 File Offset: 0x00237A90
		internal static void LogEvent(SPAppUsageEntry appUsageEntry)
		{
			if (SPAppUsageProvider.Local == null || !SPAppUsageProvider.Local.Enabled)
			{
				return;
			}
			SPUsageManager local = SPUsageManager.Local;
			if (local == null)
			{
				ULS.SendTraceTag(843929U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.High, "SPAppUsageUtility.LogEvent: SPUsageManager.Local found to be null. Logging of entry failed");
				return;
			}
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
			SPAppUsageUtility.LogAnalyticsEvent(appUsageEntry);
		}

		// Token: 0x060048A1 RID: 18593 RVA: 0x00239974 File Offset: 0x00237B74
		internal static void LogEvent(Guid siteId, Guid webId, Guid appId, Guid appInstanceId, AppUsageEventId eventId, string value, string installLocation)
		{
			SPAppUsageEntry spappUsageEntry = new SPAppUsageEntry(siteId, webId, (int)eventId, value, appId, appInstanceId, installLocation);
			SPAppUsageUtility.LogEvent(spappUsageEntry);
		}

		// Token: 0x060048A2 RID: 18594 RVA: 0x00239998 File Offset: 0x00237B98
		internal static LogAppErrorResult LogCustomAppError(string error)
		{
			ULS.SendTraceTag(1392865U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Verbose, "SPAppUsageUtility.LogCustomAppError is called");
			SQM.DpIncrementOne(SQMDP.DATAID_APPMONDEVAPICOUNT);
			if (string.IsNullOrEmpty(error))
			{
				throw new ArgumentException(SPResource.GetString("CustomAppErrorNullEmptyParam", new object[0]), "error");
			}
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ContextSiteNotFound", new object[0]));
			}
			if (SPAppUsageUtility.CheckCustomErrorCount())
			{
				if (SPAppRequestContext.Current == null || SPAppRequestContext.Current.AppIdentifier == null)
				{
					ULS.SendTraceTag(2623296U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.High, "App context not found");
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppContextUnavailable", new object[0])), false);
				}
				string appIdentifier = SPAppRequestContext.Current.AppIdentifier;
				SPWeb web = SPContext.Current.Web;
				if (!web.IsAppWeb || web.AppInstanceId == Guid.Empty || string.Compare(web.OAuthAppId, appIdentifier, StringComparison.Ordinal) != 0)
				{
					ULS.SendTraceTag(2623297U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, "LogCustomAppError: either not appweb or appidentifier didn't match");
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppContextUnavailable", new object[0])), false);
				}
				if (error.Length > 1024)
				{
					error = error.Substring(0, 1024);
				}
				SPAppInstance byId = SPAppInstance.GetById(web.Site.ID, web.ParentWeb.ID, web.AppInstanceId);
				SPAppUsageUtility.LogEvent(web.Site.ID, web.ParentWeb.ID, byId.App.ProductId, web.AppInstanceId, AppUsageEventId.RunTimeError, error, web.ParentWeb.NonHostHeaderUrl);
				Interlocked.Increment(ref SPAppUsageUtility.customErrorCount);
				return LogAppErrorResult.Success;
			}
			Interlocked.Increment(ref SPAppUsageUtility.customErrorCount);
			return LogAppErrorResult.ErrorsThrottled;
		}

		// Token: 0x060048A3 RID: 18595 RVA: 0x00239B70 File Offset: 0x00237D70
		internal static LogAppErrorResult LogCustomRemoteAppError(Guid productId, string error)
		{
			ULS.SendTraceTag(2623298U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Verbose, "SPAppUsageUtility.LogCustomRemoteAppError is called");
			SQM.DpIncrementOne(SQMDP.DATAID_APPMONDEVAPICOUNT);
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ContextSiteNotFound", new object[0]));
			}
			SPWeb web = SPContext.Current.Web;
			if (string.IsNullOrEmpty(error))
			{
				throw new ArgumentException(SPResource.GetString("CustomAppErrorNullEmptyParam", new object[0]), "error");
			}
			if (productId == Guid.Empty)
			{
				throw new ArgumentException(null, "productId");
			}
			if (SPAppRequestContext.Current == null || SPAppRequestContext.Current.AppIdentifier == null)
			{
				ULS.SendTraceTag(2623299U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.High, "App context not found");
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppContextUnavailable", new object[0])), false);
			}
			if (!SPAppUsageUtility.CheckCustomErrorCount())
			{
				Interlocked.Increment(ref SPAppUsageUtility.customErrorCount);
				return LogAppErrorResult.ErrorsThrottled;
			}
			string appIdentifier = SPAppRequestContext.Current.AppIdentifier;
			SPAppInstance spappInstance = null;
			SPSite site = web.Site;
			SqlSession sqlSession = site.SqlSession;
			IList<SPAppInstance> appInstancesForApp = SprocWrappers.GetAppInstancesForApp(sqlSession, site.ID, web.ID, productId, Thread.CurrentThread.CurrentUICulture.LCID);
			if (appInstancesForApp != null && appInstancesForApp.Count == 1)
			{
				spappInstance = appInstancesForApp[0];
			}
			if (spappInstance == null)
			{
				ULS.SendTraceTag(2623300U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, "SPAppUsageUtility.LogCustomRemoteAppError: instance couldn't be found with given productId {0}", new object[] { productId });
				return LogAppErrorResult.AccessDenied;
			}
			if (string.Compare(spappInstance.AppPrincipalId, appIdentifier, StringComparison.Ordinal) != 0)
			{
				ULS.SendTraceTag(2623301U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, "LogCustomRemoteAppError: appidentifier doesn't match");
				return LogAppErrorResult.AccessDenied;
			}
			if (error.Length > 1024)
			{
				error = error.Substring(0, 1024);
			}
			SPAppUsageUtility.LogEvent(web.Site.ID, web.ID, spappInstance.App.ProductId, spappInstance.Id, AppUsageEventId.RunTimeError, error, web.NonHostHeaderUrl);
			Interlocked.Increment(ref SPAppUsageUtility.customErrorCount);
			return LogAppErrorResult.Success;
		}

		// Token: 0x060048A4 RID: 18596 RVA: 0x00239D78 File Offset: 0x00237F78
		internal static bool CheckCustomErrorCount()
		{
			if (SPAppUsageUtility.customErrorCount / 1000 > SPAppUsageUtility.noOfThousands)
			{
				SPAppUsageUtility.noOfThousands = SPAppUsageUtility.customErrorCount / 1000;
				ULS.SendTraceTag(1392866U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppUsageUtility.LogCustomAppError: Custom errors reached {0} thousands", new object[] { SPAppUsageUtility.noOfThousands }));
			}
			SPSite site = SPContext.Current.Site;
			int customAppErrorLimit = site.WebApplication.CustomAppErrorLimit;
			if (SPAppUsageUtility.customErrorCount < customAppErrorLimit)
			{
				return true;
			}
			bool flag2;
			lock (SPAppUsageUtility.customErrorLock)
			{
				if (DateTime.UtcNow.AddMinutes((double)(-1 * SPAppUsageUtility.customErrorResetTimeMins)) < SPAppUsageUtility.customErrorLastResetTime)
				{
					if (!SPAppUsageUtility.loggedToULSForReachingLimit)
					{
						ULS.SendTraceTag(1392867U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPAppUsageUtility.LogCustomAppError: custom errors reached the limit of {0} No more custom errors from this api will be logged", new object[] { customAppErrorLimit }));
						SPAppUsageUtility.loggedToULSForReachingLimit = true;
					}
					flag2 = false;
				}
				else
				{
					ULS.SendTraceTag(1392896U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppUsageUtility.LogCustomAppError: Resetting time. Total errors in the last session are {0}", new object[] { SPAppUsageUtility.customErrorCount }));
					SPAppUsageUtility.loggedToULSForReachingLimit = false;
					SPAppUsageUtility.noOfThousands = 0;
					SPAppUsageUtility.customErrorLastResetTime = DateTime.UtcNow;
					SPAppUsageUtility.customErrorCount = 0;
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x00239EEC File Offset: 0x002380EC
		internal static void LogAnalyticsEvent(SPAppUsageEntry appUsageEntry)
		{
			using (SPSite spsite = new SPSite(appUsageEntry.SiteId))
			{
				AppAnalyticsEventId appAnalyticsEventId;
				switch (appUsageEntry.EventId)
				{
				case 2:
					appAnalyticsEventId = AppAnalyticsEventId.AppInstallError;
					break;
				case 3:
					appAnalyticsEventId = AppAnalyticsEventId.AppUpgradeError;
					break;
				case 4:
					appAnalyticsEventId = AppAnalyticsEventId.AppRunTimeError;
					break;
				default:
					ULS.SendTraceTag(1663118U, ULSCat.msoulscat_WSS_AppMonitoring, ULSTraceLevel.Unexpected, "SPAppUsageUtility.LogAnalyticsEvent: unexpected value for SPAppUsageEntry.EventId");
					return;
				}
				SPAppAnalyticsUtility.LogInstanceEvent(spsite, appAnalyticsEventId, appUsageEntry.AppId, appUsageEntry.AppInstanceId);
			}
		}

		// Token: 0x060048A6 RID: 18598 RVA: 0x00239F84 File Offset: 0x00238184
		internal static string SelectMostSevereError(SPAppInstance instance)
		{
			IList<SPAppInstanceErrorDetails> errorDetails = instance.GetErrorDetails();
			SPAppInstanceErrorDetails spappInstanceErrorDetails = null;
			foreach (SPAppInstanceErrorDetails spappInstanceErrorDetails2 in errorDetails)
			{
				if (spappInstanceErrorDetails == null || spappInstanceErrorDetails.ErrorType < spappInstanceErrorDetails2.ErrorType)
				{
					spappInstanceErrorDetails = spappInstanceErrorDetails2;
				}
			}
			if (spappInstanceErrorDetails != null)
			{
				return spappInstanceErrorDetails.ErrorDetail;
			}
			return null;
		}

		// Token: 0x04002D7A RID: 11642
		private static int customErrorResetTimeMins = 1440;

		// Token: 0x04002D7B RID: 11643
		private static int customErrorCount = 0;

		// Token: 0x04002D7C RID: 11644
		private static DateTime customErrorLastResetTime = DateTime.UtcNow;

		// Token: 0x04002D7D RID: 11645
		private static object customErrorLock = new object();

		// Token: 0x04002D7E RID: 11646
		private static bool loggedToULSForReachingLimit = false;

		// Token: 0x04002D7F RID: 11647
		private static int noOfThousands = 0;
	}
}
