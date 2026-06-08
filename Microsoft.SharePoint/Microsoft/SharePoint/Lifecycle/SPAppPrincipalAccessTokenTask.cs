using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006ED RID: 1773
	internal sealed class SPAppPrincipalAccessTokenTask : IsolationInvariantTask
	{
		// Token: 0x06004508 RID: 17672 RVA: 0x00220B49 File Offset: 0x0021ED49
		public override int GetEstimatedDurationMinutes()
		{
			return 7;
		}

		// Token: 0x06004509 RID: 17673 RVA: 0x00220B4C File Offset: 0x0021ED4C
		public override TaskSuccess Rollback()
		{
			ULS.SendTraceTag(2404497U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Rollback: Doing nothing for Rollback");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x0600450A RID: 17674 RVA: 0x00220CB0 File Offset: 0x0021EEB0
		public override TaskSuccess Deploy()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(base.WebId))
				{
					ULS.SendTraceTag(2404498U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Try to get access token for app {0} installed at {1}", new object[] { base.AppInstanceId, spweb.Url });
					SPAppInstance appInstance = SPAppCatalog.GetAppInstance(spweb, base.AppInstanceId);
					string appPrincipalId = appInstance.AppPrincipalId;
					if (SPAppPrincipalInfo.IsInternalAppPrincipal(appPrincipalId))
					{
						ULS.SendTraceTag(2404499U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: The app principal {0} is internal", new object[] { appPrincipalId });
						taskSuccess = new BooleanTaskSuccess(true);
					}
					else
					{
						SPUser user = base.User;
						if (user == null)
						{
							ULS.SendTraceTag(2404500U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: The user is null. Do not check app principal access token as user is null");
							taskSuccess = new BooleanTaskSuccess(true);
						}
						else
						{
							SPUserToken userToken = user.UserToken;
							if (userToken == null)
							{
								ULS.SendTraceTag(2404501U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: The user is null. Do not check app principal access token as user token is null");
								taskSuccess = new BooleanTaskSuccess(true);
							}
							else if (!SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount && userToken.IsSystemAccount)
							{
								ULS.SendTraceTag(2404502U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: Do not check app principal access token as the creator is SHAREPOINT\\SYSTEM");
								taskSuccess = new BooleanTaskSuccess(true);
							}
							else if (userToken.IsWindowsAuthentication)
							{
								ULS.SendTraceTag(2404503U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: Do not check app principal access token as the user {0} is Windows account instead of claims authentication account", new object[] { user.LoginName });
								taskSuccess = new BooleanTaskSuccess(true);
							}
							else if (!SPServerToAppServerAccessTokenManager.IsAccessTokenServiceAvailable(SPServiceContext.GetContext(spsite)))
							{
								ULS.SendTraceTag(2422675U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: Do not need to check app principal access token for {0} as there is no access token service available", new object[] { appPrincipalId });
								taskSuccess = new BooleanTaskSuccess(true);
							}
							else if (!SPServerToAppServerAccessTokenManager.ShouldAppDeploymentCheckAppPrincipalAccessToken)
							{
								ULS.SendTraceTag(2404504U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: Do not need to check app principal access token for {0} as ShouldAppDeploymentCheckAppPrincipalAccessToken is false", new object[] { appPrincipalId });
								taskSuccess = new BooleanTaskSuccess(true);
							}
							else
							{
								taskSuccess = new AsyncDelegateTaskSuccess(delegate
								{
									bool? flag;
									using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppPrincipalAccessTokenTask: GetAccessToken for app principal {0}", new object[] { appPrincipalId })))
									{
										try
										{
											ULS.SendTraceTag(2404505U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Async: Getting access token for app principal {0}", new object[] { appPrincipalId });
											string accessTokenForDeploymentTask = SPServerToAppServerAccessTokenManager.GetAccessTokenForDeploymentTask(this.SiteId, userToken, appPrincipalId);
											ULS.SendTraceTag(2404506U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Async: Access token for app principal {0} is retrieved. AccessToken={1}", new object[] { appPrincipalId, accessTokenForDeploymentTask });
											flag = new bool?(true);
										}
										catch (Exception ex)
										{
											if (SPUtility.FIsFatalException(ex))
											{
												throw;
											}
											ULS.SendTraceTag(2404507U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Error when try to get access token when deploy AppInstanceId {0} with AppPrincipalId {1}. Exception={2}", new object[]
											{
												this.AppInstanceId,
												appPrincipalId,
												ex.ToString()
											});
											flag = null;
										}
									}
									return flag;
								}, DateTime.UtcNow.AddMinutes(3.0), this);
							}
						}
					}
				}
			}
			return taskSuccess;
		}

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x0600450B RID: 17675 RVA: 0x00220F58 File Offset: 0x0021F158
		// (set) Token: 0x0600450C RID: 17676 RVA: 0x00220F60 File Offset: 0x0021F160
		protected override ITaskData TaskState
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = (SPAppPrincipalAccessTokenTaskState)value;
			}
		}

		// Token: 0x0600450D RID: 17677 RVA: 0x00220F6E File Offset: 0x0021F16E
		internal override Guid GenerateIsolationKey()
		{
			return new Guid("d5a513dc-7e42-40af-828e-1a1174f97b28");
		}

		// Token: 0x04002BB8 RID: 11192
		private const int EstimatedDurationMinutes = 7;

		// Token: 0x04002BB9 RID: 11193
		private const int TimeoutMinutes = 3;

		// Token: 0x04002BBA RID: 11194
		private SPAppPrincipalAccessTokenTaskState state = new SPAppPrincipalAccessTokenTaskState();
	}
}
