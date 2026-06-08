using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200067A RID: 1658
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPAppJob
	{
		// Token: 0x0600418C RID: 16780 RVA: 0x0020BBD0 File Offset: 0x00209DD0
		internal SPAppJob(Guid jobId, Guid installationId, Guid siteId, SPAppJobOperation operation)
		{
			this.jobId = jobId;
			this.installationId = installationId;
			this.siteId = siteId;
			this.operation = operation;
		}

		// Token: 0x0600418D RID: 16781 RVA: 0x0020BBF8 File Offset: 0x00209DF8
		public void Cancel()
		{
			using (SPSite spsite = new SPSite(this.siteId))
			{
				SPAppInstance spappInstance = null;
				if (this.operation == SPAppJobOperation.Install)
				{
					SprocWrappers.TryGetAppInstanceBySiteAndAppInstanceId(spsite.SqlSession, this.siteId, this.installationId, 0, out spappInstance);
				}
				if (this.operation == SPAppJobOperation.Install && spappInstance != null)
				{
					using (new SPServiceContextScope(SPServiceContext.GetContext(spsite)))
					{
						SPAppPrincipalPermissionsManager.CleanupAppPrincipalPermissionsOnAppUninstall(spsite.SqlSession, this.siteId, spappInstance.WebId, this.installationId, spappInstance.AppPrincipalId, true);
					}
				}
				SprocWrappers.CancelJob(spsite.SqlSession, this.jobId, this.siteId);
			}
		}

		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x0600418E RID: 16782 RVA: 0x0020BCC0 File Offset: 0x00209EC0
		internal Guid Id
		{
			get
			{
				return this.jobId;
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x0600418F RID: 16783 RVA: 0x0020BCC8 File Offset: 0x00209EC8
		internal Guid SiteId
		{
			get
			{
				return this.siteId;
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06004190 RID: 16784 RVA: 0x0020BCD0 File Offset: 0x00209ED0
		public Guid InstallationId
		{
			get
			{
				return this.installationId;
			}
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x06004191 RID: 16785 RVA: 0x0020BCD8 File Offset: 0x00209ED8
		public SPAppJobOperation Operation
		{
			get
			{
				return this.operation;
			}
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x0020BCE0 File Offset: 0x00209EE0
		public void GetProgress(out int tasksCompleted, out int totalTasks)
		{
			using (SPSite spsite = new SPSite(this.SiteId))
			{
				SprocWrappers.GetProgress(spsite.SqlSession, this, out tasksCompleted, out totalTasks);
			}
		}

		// Token: 0x06004193 RID: 16787 RVA: 0x0020BD24 File Offset: 0x00209F24
		internal IEnumerable<SPAppTask> GetTasks()
		{
			IEnumerable<SPAppTask> allTasksForJob;
			using (SPSite spsite = new SPSite(this.SiteId))
			{
				allTasksForJob = SprocWrappers.GetAllTasksForJob(spsite.SqlSession, this.jobId, this.SiteId);
			}
			return allTasksForJob;
		}

		// Token: 0x04002A16 RID: 10774
		private Guid jobId;

		// Token: 0x04002A17 RID: 10775
		private Guid siteId;

		// Token: 0x04002A18 RID: 10776
		private Guid installationId;

		// Token: 0x04002A19 RID: 10777
		private SPAppJobOperation operation;
	}
}
