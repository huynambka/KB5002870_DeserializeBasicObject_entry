using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle;

internal sealed class SPAppPrincipalAccessTokenTask : IsolationInvariantTask
{
	private const int EstimatedDurationMinutes = 7;

	private const int TimeoutMinutes = 3;

	private SPAppPrincipalAccessTokenTaskState state = new SPAppPrincipalAccessTokenTaskState();

	protected override ITaskData TaskState
	{
		get
		{
			return state;
		}
		set
		{
			state = (SPAppPrincipalAccessTokenTaskState)value;
		}
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 7;
	}

	public override TaskSuccess Rollback()
	{
		ULS.SendTraceTag(2404497u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Rollback: Doing nothing for Rollback");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Deploy()
	{
		using SPSite sPSite = new SPSite(base.SiteId);
		using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
		ULS.SendTraceTag(2404498u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Try to get access token for app {0} installed at {1}", base.AppInstanceId, sPWeb.Url);
		SPAppInstance appInstance = SPAppCatalog.GetAppInstance(sPWeb, base.AppInstanceId);
		string appPrincipalId = appInstance.AppPrincipalId;
		if (SPAppPrincipalInfo.IsInternalAppPrincipal(appPrincipalId))
		{
			ULS.SendTraceTag(2404499u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: The app principal {0} is internal", appPrincipalId);
			return new BooleanTaskSuccess(s: true);
		}
		SPUser sPUser = base.User;
		if (sPUser == null)
		{
			ULS.SendTraceTag(2404500u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: The user is null. Do not check app principal access token as user is null");
			return new BooleanTaskSuccess(s: true);
		}
		SPUserToken userToken = sPUser.UserToken;
		if (userToken == null)
		{
			ULS.SendTraceTag(2404501u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: The user is null. Do not check app principal access token as user token is null");
			return new BooleanTaskSuccess(s: true);
		}
		if (!SPSecurity.SPAppAllowRunAsSystemAccountScope.AllowRunAsSystemAccount && userToken.IsSystemAccount)
		{
			ULS.SendTraceTag(2404502u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: Do not check app principal access token as the creator is SHAREPOINT\\SYSTEM");
			return new BooleanTaskSuccess(s: true);
		}
		if (userToken.IsWindowsAuthentication)
		{
			ULS.SendTraceTag(2404503u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: Do not check app principal access token as the user {0} is Windows account instead of claims authentication account", sPUser.LoginName);
			return new BooleanTaskSuccess(s: true);
		}
		if (!SPServerToAppServerAccessTokenManager.IsAccessTokenServiceAvailable(SPServiceContext.GetContext(sPSite)))
		{
			ULS.SendTraceTag(2422675u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: Do not need to check app principal access token for {0} as there is no access token service available", appPrincipalId);
			return new BooleanTaskSuccess(s: true);
		}
		if (!SPServerToAppServerAccessTokenManager.ShouldAppDeploymentCheckAppPrincipalAccessToken)
		{
			ULS.SendTraceTag(2404504u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Deploy: Do not need to check app principal access token for {0} as ShouldAppDeploymentCheckAppPrincipalAccessToken is false", appPrincipalId);
			return new BooleanTaskSuccess(s: true);
		}
		return new AsyncDelegateTaskSuccess(delegate
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppPrincipalAccessTokenTask: GetAccessToken for app principal {0}", new object[1] { appPrincipalId })))
			{
				try
				{
					ULS.SendTraceTag(2404505u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Async: Getting access token for app principal {0}", appPrincipalId);
					string accessTokenForDeploymentTask = SPServerToAppServerAccessTokenManager.GetAccessTokenForDeploymentTask(base.SiteId, userToken, appPrincipalId);
					ULS.SendTraceTag(2404506u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppPrincipalAccessTokenTask: Async: Access token for app principal {0} is retrieved. AccessToken={1}", appPrincipalId, accessTokenForDeploymentTask);
					return true;
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(2404507u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Error when try to get access token when deploy AppInstanceId {0} with AppPrincipalId {1}. Exception={2}", base.AppInstanceId, appPrincipalId, ex.ToString());
					return (bool?)null;
				}
			}
		}, DateTime.UtcNow.AddMinutes(3.0), this);
	}

	internal override Guid GenerateIsolationKey()
	{
		return new Guid("d5a513dc-7e42-40af-828e-1a1174f97b28");
	}
}
