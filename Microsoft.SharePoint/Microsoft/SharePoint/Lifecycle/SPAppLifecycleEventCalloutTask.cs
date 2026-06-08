using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.RemoteApp;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006E8 RID: 1768
	internal abstract class SPAppLifecycleEventCalloutTask : IsolationInvariantTask
	{
		// Token: 0x060044E6 RID: 17638 RVA: 0x00220342 File Offset: 0x0021E542
		public override int GetEstimatedDurationMinutes()
		{
			return 5;
		}

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x060044E7 RID: 17639 RVA: 0x00220345 File Offset: 0x0021E545
		protected virtual bool ShouldIgnoreEventReceiverException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060044E8 RID: 17640 RVA: 0x00220348 File Offset: 0x0021E548
		public override TaskSuccess Rollback()
		{
			SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(TaskContext.Current.Session, base.SiteId, base.WebId, base.AppInstanceId, 0);
			TaskSuccess taskSuccess = new BooleanTaskSuccess(true);
			if (this.ShouldCalloutOnRollback)
			{
				try
				{
					taskSuccess = this.CallRemoteEventReceiver(appInstanceById);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2188688U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Remote Event Receiver call during task {0} of job {1} when rolling back AppInstance {2} on Site {3} threw an exception: {4}.", new object[]
					{
						base.DatabaseTaskId,
						base.JobId,
						base.AppInstanceId,
						base.SiteId,
						ex.ToString()
					});
					if (!base.IsLastRetry || !this.ShouldIgnoreEventReceiverException)
					{
						throw;
					}
				}
			}
			if (base.GetType() == typeof(SPAppOnUninstallingCalloutTask))
			{
				this.UnregisterOAuthAppId(appInstanceById, true);
			}
			else if (base.GetType() == typeof(SPAppOnInstalledCalloutTask))
			{
				this.UnregisterOAuthAppId(appInstanceById, false);
			}
			return taskSuccess;
		}

		// Token: 0x060044E9 RID: 17641 RVA: 0x00220458 File Offset: 0x0021E658
		private void RegisterOAuthAppId(SPAppInstance instance)
		{
			string appPrincipalId = instance.AppPrincipalId;
			Guid productId = instance.App.ProductId;
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_AppManagement");
			SPAppLicenseManager.RegisterAppIdForProductId(productId, appPrincipalId, base.AppInstanceId);
			AppRegistrationAdmin.PutAppPrincipalAppInstance(appPrincipalId, base.AppInstanceId, productId, instance.App.AssetId, instance.App.ContentMarket, instance.App.Source);
			base.PopErrorFromContext();
		}

		// Token: 0x060044EA RID: 17642 RVA: 0x002204C8 File Offset: 0x0021E6C8
		private void UnregisterOAuthAppId(SPAppInstance instance, bool deleteAutoDeployedAppPrincipal)
		{
			string appPrincipalId = instance.AppPrincipalId;
			Guid productId = instance.App.ProductId;
			if (string.IsNullOrEmpty(appPrincipalId))
			{
				ULS.SendTraceTag(2413080U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "OAuthAppId is null for app instance {0} with product id {1}, do not call UnregisterAppIdForProductId", new object[] { base.AppInstanceId, productId });
			}
			else
			{
				SPAppLicenseManager.UnregisterAppIdForProductId(productId, appPrincipalId, base.AppInstanceId);
			}
			if (deleteAutoDeployedAppPrincipal)
			{
				SqlSession session = TaskContext.Current.Session;
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_AppManagement");
				SPAppPrincipalPermissionsManager.CleanupAppPrincipalPermissionsOnAppUninstall(session, base.SiteId, base.WebId, base.AppInstanceId, appPrincipalId, deleteAutoDeployedAppPrincipal);
				base.PopErrorFromContext();
			}
		}

		// Token: 0x060044EB RID: 17643 RVA: 0x00220570 File Offset: 0x0021E770
		public override TaskSuccess Deploy()
		{
			base.PushContentDBErrorToContext();
			SPAppInstance byId = SPAppInstance.GetById(base.SiteId, base.WebId, base.AppInstanceId);
			base.PopErrorFromContext();
			if (base.GetType() == typeof(SPAppOnInstalledCalloutTask))
			{
				this.RegisterOAuthAppId(byId);
			}
			if (this.ShouldCalloutOnDeploy)
			{
				return this.CallRemoteEventReceiver(byId);
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x060044EC RID: 17644 RVA: 0x002205D8 File Offset: 0x0021E7D8
		private TaskSuccess CallRemoteEventReceiver(SPAppInstance instance)
		{
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppLifecycleEventCalloutTask : CallRemoteEventReceiver - siteId '{0}', databaseTaskId '{1}'", new object[] { base.SiteId, base.DatabaseTaskId })))
			{
				Uri tokenizedUrl = this.GetTokenizedUrl();
				Uri uri = base.FixupUrl(tokenizedUrl);
				taskSuccess = this.CallRemoteEventReceiver(uri, instance);
			}
			return taskSuccess;
		}

		// Token: 0x060044ED RID: 17645 RVA: 0x00220658 File Offset: 0x0021E858
		private TaskSuccess CallRemoteEventReceiver(Uri url, SPAppInstance instance)
		{
			if (url == null)
			{
				return new BooleanTaskSuccess(true);
			}
			Uri uri;
			Uri uri2;
			this.GetWebUrls(instance, out uri, out uri2);
			SPApp previousAppVersion = instance.GetPreviousAppVersion();
			SPAppLifecycleRemoteEventProperties spappLifecycleRemoteEventProperties = new SPAppLifecycleRemoteEventProperties(instance.App.Version, (previousAppVersion == null) ? null : previousAppVersion.Version, instance.App.ProductId, instance.App.AssetId, instance.App.ContentMarket);
			SPUserToken spuserToken = null;
			if (base.User != null)
			{
				spuserToken = base.User.UserToken;
			}
			ULS.SendTraceTag(7659906U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppLifecycleEventCalloutTask:CallRemoteEventReceiver: Firing event {0} for app instance {1} with status {2}", new object[] { this.EventType, instance.Id, instance.Status });
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Callout_Transient");
			SPEventReceiverStatus speventReceiverStatus = SPEventManager.RunRemoteAppLifecycleEventReceiver(base.SiteId, spuserToken, url.AbsoluteUri, instance.AppPrincipalId, this.EventType, uri, uri2, spappLifecycleRemoteEventProperties);
			base.PopErrorFromContext();
			if (speventReceiverStatus == SPEventReceiverStatus.Continue)
			{
				return new BooleanTaskSuccess(true);
			}
			return new BooleanTaskSuccess(false)
			{
				FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.App, base.GetType(), "AppLifecycleError_Callout_Unsuccessful")
			};
		}

		// Token: 0x060044EE RID: 17646 RVA: 0x00220790 File Offset: 0x0021E990
		private void GetWebUrls(SPAppInstance instance, out Uri hostWebFullUrl, out Uri appWebFullUrl)
		{
			hostWebFullUrl = null;
			appWebFullUrl = null;
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite != null)
			{
				using (spsite)
				{
					SPWeb spweb = null;
					try
					{
						spweb = spsite.OpenWeb(base.WebId);
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(2242691U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppLifecycleEventCalloutTask: GetWebUrl: Web '{0}' doesn't exist", new object[] { base.WebId });
					}
					if (spweb != null)
					{
						using (spweb)
						{
							hostWebFullUrl = new Uri(spweb.Url, UriKind.Absolute);
							ULS.SendTraceTag(1845184U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppLifecycleEventCalloutTask: GetWebUrl: set hostWebFullUrl to '{0}'. {1}", new object[]
							{
								hostWebFullUrl,
								TaskContext.Current.ToString()
							});
						}
					}
				}
				appWebFullUrl = instance.AppWebFullUrl;
				if (appWebFullUrl != null)
				{
					ULS.SendTraceTag(1845185U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppLifecycleEventCalloutTask: GetWebUrl: set appWebFullUrl to '{0}'. {1}", new object[]
					{
						instance.AppWebFullUrl,
						TaskContext.Current.ToString()
					});
				}
			}
			base.PopErrorFromContext();
		}

		// Token: 0x060044EF RID: 17647 RVA: 0x002208D8 File Offset: 0x0021EAD8
		internal static bool IsAppLifecycleEvent(SPRemoteEventType eventType)
		{
			return eventType == SPRemoteEventType.AppInstalled || eventType == SPRemoteEventType.AppUninstalling || eventType == SPRemoteEventType.AppUpgraded;
		}

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x060044F0 RID: 17648 RVA: 0x002208F4 File Offset: 0x0021EAF4
		// (set) Token: 0x060044F1 RID: 17649 RVA: 0x002208FC File Offset: 0x0021EAFC
		protected override ITaskData TaskState
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = (SPAppLifecycleEventCalloutTaskState)value;
			}
		}

		// Token: 0x060044F2 RID: 17650
		public abstract Uri GetTokenizedUrl();

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x060044F3 RID: 17651
		public abstract SPRemoteEventType EventType { get; }

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x060044F4 RID: 17652
		public abstract bool ShouldCalloutOnDeploy { get; }

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x060044F5 RID: 17653
		public abstract bool ShouldCalloutOnRollback { get; }

		// Token: 0x04002BB7 RID: 11191
		private SPAppLifecycleEventCalloutTaskState state = new SPAppLifecycleEventCalloutTaskState();
	}
}
