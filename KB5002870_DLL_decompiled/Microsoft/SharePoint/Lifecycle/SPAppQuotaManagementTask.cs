using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle;

internal class SPAppQuotaManagementTask : IsolationInvariantTask
{
	private SPAppQuotaManagementTaskData taskData;

	protected override ITaskData TaskState
	{
		get
		{
			return taskData;
		}
		set
		{
			SPAppQuotaManagementTaskData sPAppQuotaManagementTaskData = value as SPAppQuotaManagementTaskData;
			taskData = sPAppQuotaManagementTaskData;
		}
	}

	public SPAppQuotaManagementTask()
	{
		taskData = new SPAppQuotaManagementTaskData();
	}

	internal static bool IsTaskNeededForInstallOrUninstall(IEnumerable<SPAppDeploymentGroup> deploymentGroups, SPAppSource appSource)
	{
		bool result = false;
		if (appSource != SPAppSource.Marketplace)
		{
			result = ContainsRemoteWebsiteOrDatabaseDeploymentGroup(deploymentGroups);
		}
		return result;
	}

	internal static bool ContainsRemoteWebsiteOrDatabaseDeploymentGroup(IEnumerable<SPAppDeploymentGroup> deploymentGroups)
	{
		bool result = false;
		foreach (SPAppDeploymentGroup deploymentGroup in deploymentGroups)
		{
			if (deploymentGroup is SPRemoteWebSiteDeploymentGroup)
			{
				result = true;
				break;
			}
			if (deploymentGroup is SPDatabaseDeploymentGroup)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 2;
	}

	public override TaskSuccess Deploy()
	{
		SqlSession session = TaskContext.Current.Session;
		SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(session, base.SiteId, base.WebId, base.AppInstanceId, 0);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagement");
		bool flag = false;
		if (SprocWrappers.SetAppInstallationQuotaCounterState(session, appInstanceById.Id, base.SiteId, 1))
		{
			SPSiteSubscriptionAutoHostedAppLicence.IncrementSiteSubscriptionAppInstanceCounter();
			flag = true;
		}
		PopErrorFromContext();
		try
		{
			ULS.SendTraceTag(2144355u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "AppInstallation_QuotaState_Transition AppInstanceID {0}, SiteId {1}, new state {2}", appInstanceById.Id, base.SiteId, 2);
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagementStateTransition");
			SprocWrappers.SetAppInstallationQuotaCounterState(session, appInstanceById.Id, base.SiteId, 2);
			PopErrorFromContext();
		}
		catch (Exception ex)
		{
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagement");
			if (flag)
			{
				ULS.SendTraceTag(2144384u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while calling SetAppInstallationQuotaManagementStatus AppInstanceID {0}, SiteId {1}, new Status {2}: {3}", appInstanceById.Id, base.SiteId, 2, ex.Message);
				SPSiteSubscriptionAutoHostedAppLicence.DecrementSiteSubscriptionAppInstanceCounter();
			}
			PopErrorFromContext();
			throw;
		}
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Rollback()
	{
		SqlSession session = TaskContext.Current.Session;
		SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(session, base.SiteId, base.WebId, base.AppInstanceId, 0);
		PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagement");
		bool flag = false;
		if (SprocWrappers.SetAppInstallationQuotaCounterState(session, appInstanceById.Id, base.SiteId, 3))
		{
			SPSiteSubscriptionAutoHostedAppLicence.DecrementSiteSubscriptionAppInstanceCounter();
			flag = true;
		}
		PopErrorFromContext();
		try
		{
			ULS.SendTraceTag(2144385u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "AppInstallation_QuotaState_Transition AppInstanceID {0}, SiteId {1}, new state {2}", appInstanceById.Id, base.SiteId, 4);
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagementStateTransition");
			SprocWrappers.SetAppInstallationQuotaCounterState(session, appInstanceById.Id, base.SiteId, 4);
			PopErrorFromContext();
		}
		catch (Exception ex)
		{
			PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagement");
			if (flag)
			{
				ULS.SendTraceTag(2144386u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while calling SetAppInstallationQuotaManagementStatus AppInstanceID {0}, SiteId {1}, new Status {2}: {3}", appInstanceById.Id, base.SiteId, 4, ex.Message);
				SPSiteSubscriptionAutoHostedAppLicence.IncrementSiteSubscriptionAppInstanceCounter();
			}
			PopErrorFromContext();
			throw;
		}
		return new BooleanTaskSuccess(s: true);
	}

	internal override Guid GenerateIsolationKey()
	{
		return new Guid("{5E8F358A-346A-483F-9A48-3D76F50E40D0}");
	}
}
