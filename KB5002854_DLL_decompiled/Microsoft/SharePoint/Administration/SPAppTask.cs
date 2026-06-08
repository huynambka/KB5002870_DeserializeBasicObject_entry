using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPAppTask
{
	private Task task;

	private SPAppTaskOperation operation;

	private bool isRollback;

	private Guid taskId;

	internal Task Task => task;

	internal SPAppTaskOperation Operation => operation;

	public bool IsRollback => isRollback;

	public Guid TaskId
	{
		get
		{
			return taskId;
		}
		set
		{
			taskId = value;
		}
	}

	internal SPAppTask(Task task, SPAppTaskOperation operation, bool isRollback)
	{
		this.task = task;
		this.operation = operation;
		this.isRollback = isRollback;
		taskId = task.DatabaseTaskId;
	}

	internal TaskSuccess ExecuteOperation()
	{
		return Operation switch
		{
			SPAppTaskOperation.Deploy => DeployOperation(), 
			SPAppTaskOperation.Swap => SwapOperation(), 
			SPAppTaskOperation.CopyAndUpgrade => CopyAndUpgradeOperation(), 
			SPAppTaskOperation.ReadOnly => ReadOnlyOperation(), 
			SPAppTaskOperation.DeprovisionOriginal => DeprovisionOriginalOperation(), 
			SPAppTaskOperation.Restore => RestoreOperation(), 
			SPAppTaskOperation.CreateBackup => CreateBackupOperation(), 
			SPAppTaskOperation.UpgradeOriginal => UpgradeOriginalOperation(), 
			SPAppTaskOperation.RestoreFromBackupAndUpgradeAndRemove => RestoreFromBackupAndUpgradeAndRemoveOperation(), 
			SPAppTaskOperation.SecretRoll => SecretRollOperation(overwrite: false), 
			SPAppTaskOperation.SecretRollOverwrite => SecretRollOperation(overwrite: true), 
			SPAppTaskOperation.RestoreFromRecycleBin => RecycleOperation(), 
			_ => throw new InvalidOperationException(), 
		};
	}

	internal TaskSuccess DeployOperation()
	{
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - Rollback", new object[1] { Task.GetType().ToString() })))
			{
				return Task.Rollback();
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - Deploy", new object[1] { Task.GetType().ToString() })))
		{
			return Task.Deploy();
		}
	}

	internal TaskSuccess SwapOperation()
	{
		SPCopyUpgradeAppDeploymentGroup sPCopyUpgradeAppDeploymentGroup = Task as SPCopyUpgradeAppDeploymentGroup;
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollbackSwap", new object[1] { sPCopyUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				return sPCopyUpgradeAppDeploymentGroup.RollbackSwap();
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - Swap", new object[1] { sPCopyUpgradeAppDeploymentGroup.GetType().ToString() })))
		{
			return sPCopyUpgradeAppDeploymentGroup.Swap();
		}
	}

	internal TaskSuccess CopyAndUpgradeOperation()
	{
		SPCopyUpgradeAppDeploymentGroup sPCopyUpgradeAppDeploymentGroup = Task as SPCopyUpgradeAppDeploymentGroup;
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollbackCreateOrUpgradeCopy", new object[1] { sPCopyUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				return sPCopyUpgradeAppDeploymentGroup.RollbackCreateOrUpgradeCopy();
			}
		}
		TaskSuccess taskSuccess;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - CreateCopy", new object[1] { sPCopyUpgradeAppDeploymentGroup.GetType().ToString() })))
		{
			taskSuccess = sPCopyUpgradeAppDeploymentGroup.CreateCopy();
		}
		BooleanTaskSuccess booleanTaskSuccess = taskSuccess as BooleanTaskSuccess;
		if (booleanTaskSuccess.GetSuccess() == false)
		{
			return booleanTaskSuccess;
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - UpgradeCopy", new object[1] { sPCopyUpgradeAppDeploymentGroup.GetType().ToString() })))
		{
			return sPCopyUpgradeAppDeploymentGroup.UpgradeCopy();
		}
	}

	internal TaskSuccess ReadOnlyOperation()
	{
		SPAppDeploymentGroup sPAppDeploymentGroup = Task as SPAppDeploymentGroup;
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - UnSetReadOnly", new object[1] { sPAppDeploymentGroup.GetType().ToString() })))
			{
				return sPAppDeploymentGroup.UnSetReadOnly();
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - SetReadOnly", new object[1] { sPAppDeploymentGroup.GetType().ToString() })))
		{
			return sPAppDeploymentGroup.SetReadOnly();
		}
	}

	internal TaskSuccess DeprovisionOriginalOperation()
	{
		SPCopyUpgradeAppDeploymentGroup sPCopyUpgradeAppDeploymentGroup = Task as SPCopyUpgradeAppDeploymentGroup;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - DeprovisionOriginal", new object[1] { sPCopyUpgradeAppDeploymentGroup.GetType().ToString() })))
		{
			return sPCopyUpgradeAppDeploymentGroup.DeprovisionOriginal();
		}
	}

	internal TaskSuccess RestoreOperation()
	{
		SPAppDeploymentGroup sPAppDeploymentGroup = Task as SPAppDeploymentGroup;
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollbackRestore", new object[1] { sPAppDeploymentGroup.GetType().ToString() })))
			{
				return sPAppDeploymentGroup.RollbackRestore();
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - Restore", new object[1] { sPAppDeploymentGroup.GetType().ToString() })))
		{
			return sPAppDeploymentGroup.Restore();
		}
	}

	private TaskSuccess CreateBackupOperation()
	{
		SPBackupUpgradeAppDeploymentGroup sPBackupUpgradeAppDeploymentGroup = Task as SPBackupUpgradeAppDeploymentGroup;
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - CreateBackupRollback", new object[1] { sPBackupUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				return sPBackupUpgradeAppDeploymentGroup.CreateBackupRollback();
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - CreateBackup", new object[1] { sPBackupUpgradeAppDeploymentGroup.GetType().ToString() })))
		{
			return sPBackupUpgradeAppDeploymentGroup.CreateBackup();
		}
	}

	private TaskSuccess UpgradeOriginalOperation()
	{
		SPBackupUpgradeAppDeploymentGroup sPBackupUpgradeAppDeploymentGroup = Task as SPBackupUpgradeAppDeploymentGroup;
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - UpgradeOriginalRollabck", new object[1] { sPBackupUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				return sPBackupUpgradeAppDeploymentGroup.UpgradeOriginalRollback();
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - UpgradeOriginal", new object[1] { sPBackupUpgradeAppDeploymentGroup.GetType().ToString() })))
		{
			return sPBackupUpgradeAppDeploymentGroup.UpgradeOriginal();
		}
	}

	private TaskSuccess RestoreFromBackupAndUpgradeAndRemoveOperation()
	{
		SPBackupUpgradeAppDeploymentGroup sPBackupUpgradeAppDeploymentGroup = Task as SPBackupUpgradeAppDeploymentGroup;
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RestoreFromBackupAndUpgradeAndRemoveRollback", new object[1] { sPBackupUpgradeAppDeploymentGroup.GetType().ToString() })))
			{
				return sPBackupUpgradeAppDeploymentGroup.RestoreFromBackupAndUpgradeAndRemoveRollback();
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RestoreFromBackupAndUpgradeAndRemove", new object[1] { sPBackupUpgradeAppDeploymentGroup.GetType().ToString() })))
		{
			return sPBackupUpgradeAppDeploymentGroup.RestoreFromBackupAndUpgradeAndRemove();
		}
	}

	internal TaskSuccess SecretRollOperation(bool overwrite)
	{
		ISecretRoll secretRoll = Task as ISecretRoll;
		if (isRollback)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollSecretRollback", new object[1] { secretRoll.GetType().ToString() })))
			{
				return secretRoll.RollbackSecretRoll(overwrite);
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPAppDatabaseTask: {0} - RollSecret", new object[1] { secretRoll.GetType().ToString() })))
		{
			return secretRoll.SecretRoll();
		}
	}

	internal TaskSuccess RecycleOperation()
	{
		if (isRollback)
		{
			return Task.Recycle();
		}
		return Task.RestoreFromRecycleBin();
	}

	public void Retry()
	{
		Retry(adminOperationMode: false);
	}

	internal void Retry(bool adminOperationMode)
	{
		using SPSite sPSite = new SPSite(task.SiteId);
		sPSite.AdministratorOperationMode = adminOperationMode;
		using (SPWeb web = sPSite.OpenWeb(task.WebId))
		{
			SPAppAdministrationSecurityContext.DemandInstallRights(web);
		}
		SprocWrappers.MarkTaskForRetry(sPSite.SqlSession, this);
	}

	public void Abort()
	{
		SPAppAdministrationSecurityContext.DemandResourceManagementRights();
		using SPSite sPSite = new SPSite(task.SiteId);
		SprocWrappers.FinishTask(sPSite.SqlSession, this, successful: true);
	}
}
