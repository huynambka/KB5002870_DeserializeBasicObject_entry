using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000694 RID: 1684
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPAppTask
	{
		// Token: 0x06004297 RID: 17047 RVA: 0x0020F6C4 File Offset: 0x0020D8C4
		internal SPAppTask(Task task, SPAppTaskOperation operation, bool isRollback)
		{
			this.task = task;
			this.operation = operation;
			this.isRollback = isRollback;
			this.taskId = task.DatabaseTaskId;
		}

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06004298 RID: 17048 RVA: 0x0020F6ED File Offset: 0x0020D8ED
		internal Task Task
		{
			get
			{
				return this.task;
			}
		}

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06004299 RID: 17049 RVA: 0x0020F6F5 File Offset: 0x0020D8F5
		internal SPAppTaskOperation Operation
		{
			get
			{
				return this.operation;
			}
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x0600429A RID: 17050 RVA: 0x0020F6FD File Offset: 0x0020D8FD
		public bool IsRollback
		{
			get
			{
				return this.isRollback;
			}
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x0600429B RID: 17051 RVA: 0x0020F705 File Offset: 0x0020D905
		// (set) Token: 0x0600429C RID: 17052 RVA: 0x0020F70D File Offset: 0x0020D90D
		public Guid TaskId
		{
			get
			{
				return this.taskId;
			}
			set
			{
				this.taskId = value;
			}
		}

		// Token: 0x0600429D RID: 17053 RVA: 0x0020F718 File Offset: 0x0020D918
		internal TaskSuccess ExecuteOperation()
		{
			switch (this.Operation)
			{
			case SPAppTaskOperation.Deploy:
				return this.DeployOperation();
			case SPAppTaskOperation.Swap:
				return this.SwapOperation();
			case SPAppTaskOperation.CopyAndUpgrade:
				return this.CopyAndUpgradeOperation();
			case SPAppTaskOperation.ReadOnly:
				return this.ReadOnlyOperation();
			case SPAppTaskOperation.DeprovisionOriginal:
				return this.DeprovisionOriginalOperation();
			case SPAppTaskOperation.Restore:
				return this.RestoreOperation();
			case SPAppTaskOperation.CreateBackup:
				return this.CreateBackupOperation();
			case SPAppTaskOperation.RestoreFromBackupAndUpgradeAndRemove:
				return this.RestoreFromBackupAndUpgradeAndRemoveOperation();
			case SPAppTaskOperation.UpgradeOriginal:
				return this.UpgradeOriginalOperation();
			case SPAppTaskOperation.SecretRoll:
				return this.SecretRollOperation(false);
			case SPAppTaskOperation.SecretRollOverwrite:
				return this.SecretRollOperation(true);
			case SPAppTaskOperation.RestoreFromRecycleBin:
				return this.RecycleOperation();
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600429E RID: 17054 RVA: 0x0020F7C4 File Offset: 0x0020D9C4
		internal TaskSuccess DeployOperation()
		{
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - Rollback", new object[] { this.Task.GetType().ToString() })))
				{
					return this.Task.Rollback();
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - Deploy", new object[] { this.Task.GetType().ToString() })))
			{
				taskSuccess = this.Task.Deploy();
			}
			return taskSuccess;
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x0020F88C File Offset: 0x0020DA8C
		internal TaskSuccess SwapOperation()
		{
			SPCopyUpgradeAppDeploymentGroup spcopyUpgradeAppDeploymentGroup = this.Task as SPCopyUpgradeAppDeploymentGroup;
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollbackSwap", new object[] { spcopyUpgradeAppDeploymentGroup.GetType().ToString() })))
				{
					return spcopyUpgradeAppDeploymentGroup.RollbackSwap();
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - Swap", new object[] { spcopyUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess = spcopyUpgradeAppDeploymentGroup.Swap();
			}
			return taskSuccess;
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x0020F94C File Offset: 0x0020DB4C
		internal TaskSuccess CopyAndUpgradeOperation()
		{
			SPCopyUpgradeAppDeploymentGroup spcopyUpgradeAppDeploymentGroup = this.Task as SPCopyUpgradeAppDeploymentGroup;
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollbackCreateOrUpgradeCopy", new object[] { spcopyUpgradeAppDeploymentGroup.GetType().ToString() })))
				{
					return spcopyUpgradeAppDeploymentGroup.RollbackCreateOrUpgradeCopy();
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - CreateCopy", new object[] { spcopyUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess = spcopyUpgradeAppDeploymentGroup.CreateCopy();
			}
			BooleanTaskSuccess booleanTaskSuccess = taskSuccess as BooleanTaskSuccess;
			if (booleanTaskSuccess.GetSuccess() == false)
			{
				return booleanTaskSuccess;
			}
			TaskSuccess taskSuccess2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - UpgradeCopy", new object[] { spcopyUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess2 = spcopyUpgradeAppDeploymentGroup.UpgradeCopy();
			}
			return taskSuccess2;
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x0020FA8C File Offset: 0x0020DC8C
		internal TaskSuccess ReadOnlyOperation()
		{
			SPAppDeploymentGroup spappDeploymentGroup = this.Task as SPAppDeploymentGroup;
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - UnSetReadOnly", new object[] { spappDeploymentGroup.GetType().ToString() })))
				{
					return spappDeploymentGroup.UnSetReadOnly();
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - SetReadOnly", new object[] { spappDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess = spappDeploymentGroup.SetReadOnly();
			}
			return taskSuccess;
		}

		// Token: 0x060042A2 RID: 17058 RVA: 0x0020FB4C File Offset: 0x0020DD4C
		internal TaskSuccess DeprovisionOriginalOperation()
		{
			SPCopyUpgradeAppDeploymentGroup spcopyUpgradeAppDeploymentGroup = this.Task as SPCopyUpgradeAppDeploymentGroup;
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - DeprovisionOriginal", new object[] { spcopyUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess = spcopyUpgradeAppDeploymentGroup.DeprovisionOriginal();
			}
			return taskSuccess;
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x0020FBB4 File Offset: 0x0020DDB4
		internal TaskSuccess RestoreOperation()
		{
			SPAppDeploymentGroup spappDeploymentGroup = this.Task as SPAppDeploymentGroup;
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollbackRestore", new object[] { spappDeploymentGroup.GetType().ToString() })))
				{
					return spappDeploymentGroup.RollbackRestore();
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - Restore", new object[] { spappDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess = spappDeploymentGroup.Restore();
			}
			return taskSuccess;
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x0020FC74 File Offset: 0x0020DE74
		private TaskSuccess CreateBackupOperation()
		{
			SPBackupUpgradeAppDeploymentGroup spbackupUpgradeAppDeploymentGroup = this.Task as SPBackupUpgradeAppDeploymentGroup;
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - CreateBackupRollback", new object[] { spbackupUpgradeAppDeploymentGroup.GetType().ToString() })))
				{
					return spbackupUpgradeAppDeploymentGroup.CreateBackupRollback();
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - CreateBackup", new object[] { spbackupUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess = spbackupUpgradeAppDeploymentGroup.CreateBackup();
			}
			return taskSuccess;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x0020FD34 File Offset: 0x0020DF34
		private TaskSuccess UpgradeOriginalOperation()
		{
			SPBackupUpgradeAppDeploymentGroup spbackupUpgradeAppDeploymentGroup = this.Task as SPBackupUpgradeAppDeploymentGroup;
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - UpgradeOriginalRollabck", new object[] { spbackupUpgradeAppDeploymentGroup.GetType().ToString() })))
				{
					return spbackupUpgradeAppDeploymentGroup.UpgradeOriginalRollback();
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - UpgradeOriginal", new object[] { spbackupUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess = spbackupUpgradeAppDeploymentGroup.UpgradeOriginal();
			}
			return taskSuccess;
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x0020FDF4 File Offset: 0x0020DFF4
		private TaskSuccess RestoreFromBackupAndUpgradeAndRemoveOperation()
		{
			SPBackupUpgradeAppDeploymentGroup spbackupUpgradeAppDeploymentGroup = this.Task as SPBackupUpgradeAppDeploymentGroup;
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RestoreFromBackupAndUpgradeAndRemoveRollback", new object[] { spbackupUpgradeAppDeploymentGroup.GetType().ToString() })))
				{
					return spbackupUpgradeAppDeploymentGroup.RestoreFromBackupAndUpgradeAndRemoveRollback();
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RestoreFromBackupAndUpgradeAndRemove", new object[] { spbackupUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				taskSuccess = spbackupUpgradeAppDeploymentGroup.RestoreFromBackupAndUpgradeAndRemove();
			}
			return taskSuccess;
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x0020FEB4 File Offset: 0x0020E0B4
		internal TaskSuccess SecretRollOperation(bool overwrite)
		{
			ISecretRoll secretRoll = this.Task as ISecretRoll;
			if (this.isRollback)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollSecretRollback", new object[] { secretRoll.GetType().ToString() })))
				{
					return secretRoll.RollbackSecretRoll(overwrite);
				}
			}
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollSecret", new object[] { secretRoll.GetType().ToString() })))
			{
				taskSuccess = secretRoll.SecretRoll();
			}
			return taskSuccess;
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x0020FF78 File Offset: 0x0020E178
		internal TaskSuccess RecycleOperation()
		{
			if (this.isRollback)
			{
				return this.Task.Recycle();
			}
			return this.Task.RestoreFromRecycleBin();
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x0020FF99 File Offset: 0x0020E199
		public void Retry()
		{
			this.Retry(false);
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x0020FFA4 File Offset: 0x0020E1A4
		internal void Retry(bool adminOperationMode)
		{
			using (SPSite spsite = new SPSite(this.task.SiteId))
			{
				spsite.AdministratorOperationMode = adminOperationMode;
				using (SPWeb spweb = spsite.OpenWeb(this.task.WebId))
				{
					SPAppAdministrationSecurityContext.DemandInstallRights(spweb);
				}
				SprocWrappers.MarkTaskForRetry(spsite.SqlSession, this);
			}
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x00210024 File Offset: 0x0020E224
		public void Abort()
		{
			SPAppAdministrationSecurityContext.DemandResourceManagementRights();
			using (SPSite spsite = new SPSite(this.task.SiteId))
			{
				SprocWrappers.FinishTask(spsite.SqlSession, this, true);
			}
		}

		// Token: 0x04002A96 RID: 10902
		private Task task;

		// Token: 0x04002A97 RID: 10903
		private SPAppTaskOperation operation;

		// Token: 0x04002A98 RID: 10904
		private bool isRollback;

		// Token: 0x04002A99 RID: 10905
		private Guid taskId;
	}
}
