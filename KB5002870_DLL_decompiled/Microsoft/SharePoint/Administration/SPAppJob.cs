using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPAppJob
{
	private Guid jobId;

	private Guid siteId;

	private Guid installationId;

	private SPAppJobOperation operation;

	internal Guid Id => jobId;

	internal Guid SiteId => siteId;

	public Guid InstallationId => installationId;

	public SPAppJobOperation Operation => operation;

	internal SPAppJob(Guid jobId, Guid installationId, Guid siteId, SPAppJobOperation operation)
	{
		this.jobId = jobId;
		this.installationId = installationId;
		this.siteId = siteId;
		this.operation = operation;
	}

	public void Cancel()
	{
		using SPSite sPSite = new SPSite(siteId);
		SPAppInstance instance = null;
		if (operation == SPAppJobOperation.Install)
		{
			SprocWrappers.TryGetAppInstanceBySiteAndAppInstanceId(sPSite.SqlSession, siteId, installationId, 0, out instance);
		}
		if (operation == SPAppJobOperation.Install && instance != null)
		{
			using (new SPServiceContextScope(SPServiceContext.GetContext(sPSite)))
			{
				SPAppPrincipalPermissionsManager.CleanupAppPrincipalPermissionsOnAppUninstall(sPSite.SqlSession, siteId, instance.WebId, installationId, instance.AppPrincipalId, deleteAutoDeployedAppPrincipal: true);
			}
		}
		SprocWrappers.CancelJob(sPSite.SqlSession, jobId, siteId);
	}

	public void GetProgress(out int tasksCompleted, out int totalTasks)
	{
		using SPSite sPSite = new SPSite(SiteId);
		SprocWrappers.GetProgress(sPSite.SqlSession, this, out tasksCompleted, out totalTasks);
	}

	internal IEnumerable<SPAppTask> GetTasks()
	{
		using SPSite sPSite = new SPSite(SiteId);
		return SprocWrappers.GetAllTasksForJob(sPSite.SqlSession, jobId, SiteId);
	}
}
