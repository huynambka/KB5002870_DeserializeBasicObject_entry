using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006CF RID: 1743
	internal class SPAppQuotaManagementTask : IsolationInvariantTask
	{
		// Token: 0x0600445E RID: 17502 RVA: 0x0021B8C3 File Offset: 0x00219AC3
		public SPAppQuotaManagementTask()
		{
			this.taskData = new SPAppQuotaManagementTaskData();
		}

		// Token: 0x0600445F RID: 17503 RVA: 0x0021B8D8 File Offset: 0x00219AD8
		internal static bool IsTaskNeededForInstallOrUninstall(IEnumerable<SPAppDeploymentGroup> deploymentGroups, SPAppSource appSource)
		{
			bool flag = false;
			if (appSource != SPAppSource.Marketplace)
			{
				flag = SPAppQuotaManagementTask.ContainsRemoteWebsiteOrDatabaseDeploymentGroup(deploymentGroups);
			}
			return flag;
		}

		// Token: 0x06004460 RID: 17504 RVA: 0x0021B8F4 File Offset: 0x00219AF4
		internal static bool ContainsRemoteWebsiteOrDatabaseDeploymentGroup(IEnumerable<SPAppDeploymentGroup> deploymentGroups)
		{
			bool flag = false;
			foreach (SPAppDeploymentGroup spappDeploymentGroup in deploymentGroups)
			{
				if (spappDeploymentGroup is SPRemoteWebSiteDeploymentGroup)
				{
					flag = true;
					break;
				}
				if (spappDeploymentGroup is SPDatabaseDeploymentGroup)
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06004461 RID: 17505 RVA: 0x0021B950 File Offset: 0x00219B50
		public override int GetEstimatedDurationMinutes()
		{
			return 2;
		}

		// Token: 0x06004462 RID: 17506 RVA: 0x0021B954 File Offset: 0x00219B54
		public override TaskSuccess Deploy()
		{
			SqlSession session = TaskContext.Current.Session;
			SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(session, base.SiteId, base.WebId, base.AppInstanceId, 0);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagement");
			bool flag = false;
			if (SprocWrappers.SetAppInstallationQuotaCounterState(session, appInstanceById.Id, base.SiteId, 1))
			{
				SPSiteSubscriptionAutoHostedAppLicence.IncrementSiteSubscriptionAppInstanceCounter();
				flag = true;
			}
			base.PopErrorFromContext();
			try
			{
				ULS.SendTraceTag(2144355U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "AppInstallation_QuotaState_Transition AppInstanceID {0}, SiteId {1}, new state {2}", new object[] { appInstanceById.Id, base.SiteId, 2 });
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagementStateTransition");
				SprocWrappers.SetAppInstallationQuotaCounterState(session, appInstanceById.Id, base.SiteId, 2);
				base.PopErrorFromContext();
			}
			catch (Exception ex)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagement");
				if (flag)
				{
					ULS.SendTraceTag(2144384U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while calling SetAppInstallationQuotaManagementStatus AppInstanceID {0}, SiteId {1}, new Status {2}: {3}", new object[] { appInstanceById.Id, base.SiteId, 2, ex.Message });
					SPSiteSubscriptionAutoHostedAppLicence.DecrementSiteSubscriptionAppInstanceCounter();
				}
				base.PopErrorFromContext();
				throw;
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06004463 RID: 17507 RVA: 0x0021BAB0 File Offset: 0x00219CB0
		public override TaskSuccess Rollback()
		{
			SqlSession session = TaskContext.Current.Session;
			SPAppInstance appInstanceById = SprocWrappers.GetAppInstanceById(session, base.SiteId, base.WebId, base.AppInstanceId, 0);
			base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagement");
			bool flag = false;
			if (SprocWrappers.SetAppInstallationQuotaCounterState(session, appInstanceById.Id, base.SiteId, 3))
			{
				SPSiteSubscriptionAutoHostedAppLicence.DecrementSiteSubscriptionAppInstanceCounter();
				flag = true;
			}
			base.PopErrorFromContext();
			try
			{
				ULS.SendTraceTag(2144385U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "AppInstallation_QuotaState_Transition AppInstanceID {0}, SiteId {1}, new state {2}", new object[] { appInstanceById.Id, base.SiteId, 4 });
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagementStateTransition");
				SprocWrappers.SetAppInstallationQuotaCounterState(session, appInstanceById.Id, base.SiteId, 4);
				base.PopErrorFromContext();
			}
			catch (Exception ex)
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Autohosted_QuotaManagement");
				if (flag)
				{
					ULS.SendTraceTag(2144386U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while calling SetAppInstallationQuotaManagementStatus AppInstanceID {0}, SiteId {1}, new Status {2}: {3}", new object[] { appInstanceById.Id, base.SiteId, 4, ex.Message });
					SPSiteSubscriptionAutoHostedAppLicence.IncrementSiteSubscriptionAppInstanceCounter();
				}
				base.PopErrorFromContext();
				throw;
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x06004464 RID: 17508 RVA: 0x0021BC0C File Offset: 0x00219E0C
		// (set) Token: 0x06004465 RID: 17509 RVA: 0x0021BC14 File Offset: 0x00219E14
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskData;
			}
			set
			{
				SPAppQuotaManagementTaskData spappQuotaManagementTaskData = value as SPAppQuotaManagementTaskData;
				this.taskData = spappQuotaManagementTaskData;
			}
		}

		// Token: 0x06004466 RID: 17510 RVA: 0x0021BC2F File Offset: 0x00219E2F
		internal override Guid GenerateIsolationKey()
		{
			return new Guid("{5E8F358A-346A-483F-9A48-3D76F50E40D0}");
		}

		// Token: 0x04002B6F RID: 11119
		private SPAppQuotaManagementTaskData taskData;
	}
}
