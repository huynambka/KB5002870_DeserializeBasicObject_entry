using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.RemoteApp;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle;

internal abstract class SPAppLifecycleEventCalloutTask : IsolationInvariantTask
{
	private SPAppLifecycleEventCalloutTaskState state = new SPAppLifecycleEventCalloutTaskState();

	protected virtual bool ShouldIgnoreEventReceiverException => false;

	protected override ITaskData TaskState
	{
		get
		{
			return state;
		}
		set
		{
			state = (SPAppLifecycleEventCalloutTaskState)value;
		}
	}

	public abstract SPRemoteEventType EventType { get; }

	public abstract bool ShouldCalloutOnDeploy { get; }

	public abstract bool ShouldCalloutOnRollback { get; }

	public override int GetEstimatedDurationMinutes()
	{
		return 5;
	}

	public override TaskSuccess Rollback()
	{
		SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(TaskContext.Current.Session, base.SiteId, base.WebId, base.AppInstanceId, 0);
		TaskSuccess result = new BooleanTaskSuccess(s: true);
		if (ShouldCalloutOnRollback)
		{
			try
			{
				result = CallRemoteEventReceiver(appInstanceById);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2188688u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Remote Event Receiver call during task {0} of job {1} when rolling back AppInstance {2} on Site {3} threw an exception: {4}.", base.DatabaseTaskId, base.JobId, base.AppInstanceId, base.SiteId, ex.ToString());
				if (!base.IsLastRetry || !ShouldIgnoreEventReceiverException)
				{
					throw;
				}
			}
		}
		if (GetType() == typeof(SPAppOnUninstallingCalloutTask))
		{
			UnregisterOAuthAppId(appInstanceById, deleteAutoDeployedAppPrincipal: true);
		}
		else if (GetType() == typeof(SPAppOnInstalledCalloutTask))
		{
			UnregisterOAuthAppId(appInstanceById, deleteAutoDeployedAppPrincipal: false);
		}
		return result;
	}

	private void RegisterOAuthAppId(SPAppInstance instance)
	{
		string appPrincipalId = instance.AppPrincipalId;
		Guid productId = instance.App.ProductId;
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_AppManagement");
		SPAppLicenseManager.RegisterAppIdForProductId(productId, appPrincipalId, base.AppInstanceId);
		AppRegistrationAdmin.PutAppPrincipalAppInstance(appPrincipalId, base.AppInstanceId, productId, instance.App.AssetId, instance.App.ContentMarket, instance.App.Source);
		PopErrorFromContext();
	}

	private void UnregisterOAuthAppId(SPAppInstance instance, bool deleteAutoDeployedAppPrincipal)
	{
		string appPrincipalId = instance.AppPrincipalId;
		Guid productId = instance.App.ProductId;
		if (string.IsNullOrEmpty(appPrincipalId))
		{
			ULS.SendTraceTag(2413080u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "OAuthAppId is null for app instance {0} with product id {1}, do not call UnregisterAppIdForProductId", base.AppInstanceId, productId);
		}
		else
		{
			SPAppLicenseManager.UnregisterAppIdForProductId(productId, appPrincipalId, base.AppInstanceId);
		}
		if (deleteAutoDeployedAppPrincipal)
		{
			SqlSession session = TaskContext.Current.Session;
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_AppManagement");
			SPAppPrincipalPermissionsManager.CleanupAppPrincipalPermissionsOnAppUninstall(session, base.SiteId, base.WebId, base.AppInstanceId, appPrincipalId, deleteAutoDeployedAppPrincipal);
			PopErrorFromContext();
		}
	}

	public override TaskSuccess Deploy()
	{
		PushContentDBErrorToContext();
		SPAppInstance byId = SPAppInstance.GetById(base.SiteId, base.WebId, base.AppInstanceId);
		PopErrorFromContext();
		if (GetType() == typeof(SPAppOnInstalledCalloutTask))
		{
			RegisterOAuthAppId(byId);
		}
		if (ShouldCalloutOnDeploy)
		{
			return CallRemoteEventReceiver(byId);
		}
		return new BooleanTaskSuccess(s: true);
	}

	private TaskSuccess CallRemoteEventReceiver(SPAppInstance instance)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppLifecycleEventCalloutTask : CallRemoteEventReceiver - siteId '{0}', databaseTaskId '{1}'", new object[2] { base.SiteId, base.DatabaseTaskId })))
		{
			Uri tokenizedUrl = GetTokenizedUrl();
			Uri url = FixupUrl(tokenizedUrl);
			return CallRemoteEventReceiver(url, instance);
		}
	}

	private TaskSuccess CallRemoteEventReceiver(Uri url, SPAppInstance instance)
	{
		if (url == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		GetWebUrls(instance, out var hostWebFullUrl, out var appWebFullUrl);
		SPApp previousAppVersion = instance.GetPreviousAppVersion();
		SPAppLifecycleRemoteEventProperties lifecycleProperties = new SPAppLifecycleRemoteEventProperties(instance.App.Version, previousAppVersion?.Version, instance.App.ProductId, instance.App.AssetId, instance.App.ContentMarket);
		SPUserToken userToken = null;
		if (base.User != null)
		{
			userToken = base.User.UserToken;
		}
		ULS.SendTraceTag(7659906u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppLifecycleEventCalloutTask:CallRemoteEventReceiver: Firing event {0} for app instance {1} with status {2}", EventType, instance.Id, instance.Status);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Callout_Transient");
		SPEventReceiverStatus sPEventReceiverStatus = SPEventManager.RunRemoteAppLifecycleEventReceiver(base.SiteId, userToken, url.AbsoluteUri, instance.AppPrincipalId, EventType, hostWebFullUrl, appWebFullUrl, lifecycleProperties);
		PopErrorFromContext();
		if (sPEventReceiverStatus == SPEventReceiverStatus.Continue)
		{
			return new BooleanTaskSuccess(s: true);
		}
		TaskSuccess taskSuccess = new BooleanTaskSuccess(s: false);
		taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.App, GetType(), "AppLifecycleError_Callout_Unsuccessful");
		return taskSuccess;
	}

	private void GetWebUrls(SPAppInstance instance, out Uri hostWebFullUrl, out Uri appWebFullUrl)
	{
		hostWebFullUrl = null;
		appWebFullUrl = null;
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite != null)
		{
			using (sPSite)
			{
				SPWeb sPWeb = null;
				try
				{
					sPWeb = sPSite.OpenWeb(base.WebId);
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(2242691u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppLifecycleEventCalloutTask: GetWebUrl: Web '{0}' doesn't exist", base.WebId);
				}
				if (sPWeb != null)
				{
					using (sPWeb)
					{
						hostWebFullUrl = new Uri(sPWeb.Url, UriKind.Absolute);
						ULS.SendTraceTag(1845184u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppLifecycleEventCalloutTask: GetWebUrl: set hostWebFullUrl to '{0}'. {1}", hostWebFullUrl, TaskContext.Current.ToString());
					}
				}
			}
			appWebFullUrl = instance.AppWebFullUrl;
			if (appWebFullUrl != null)
			{
				ULS.SendTraceTag(1845185u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppLifecycleEventCalloutTask: GetWebUrl: set appWebFullUrl to '{0}'. {1}", instance.AppWebFullUrl, TaskContext.Current.ToString());
			}
		}
		PopErrorFromContext();
	}

	internal static bool IsAppLifecycleEvent(SPRemoteEventType eventType)
	{
		if (eventType != SPRemoteEventType.AppInstalled && eventType != SPRemoteEventType.AppUninstalling)
		{
			return eventType == SPRemoteEventType.AppUpgraded;
		}
		return true;
	}

	public abstract Uri GetTokenizedUrl();
}
