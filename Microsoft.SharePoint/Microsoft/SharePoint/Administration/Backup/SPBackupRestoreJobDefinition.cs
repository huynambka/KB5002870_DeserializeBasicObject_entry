using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CAF RID: 3247
	[Guid("A1415D38-3CEB-4FA3-B89F-AFE7F80A41A8")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class SPBackupRestoreJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x06008B60 RID: 35680 RVA: 0x003D6F6D File Offset: 0x003D516D
		public SPBackupRestoreJobDefinition()
		{
		}

		// Token: 0x06008B61 RID: 35681 RVA: 0x003D6F88 File Offset: 0x003D5188
		public SPBackupRestoreJobDefinition(SPBackupRestoreSettings settings)
			: base("Backup/Restore", SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
			if (!SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
			{
				throw new SPException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
			this.m_RequestedBy = SPBackupRestore.GetRequestedBy();
			this.m_Settings = settings;
		}

		// Token: 0x170029C1 RID: 10689
		// (get) Token: 0x06008B62 RID: 35682 RVA: 0x003D6FF2 File Offset: 0x003D51F2
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("BackupRestoreTimerJobName", new object[0]);
			}
		}

		// Token: 0x170029C2 RID: 10690
		// (get) Token: 0x06008B63 RID: 35683 RVA: 0x003D7004 File Offset: 0x003D5204
		public new SPRunningJobStatus Status
		{
			get
			{
				return this.m_status;
			}
		}

		// Token: 0x170029C3 RID: 10691
		// (get) Token: 0x06008B64 RID: 35684 RVA: 0x003D700C File Offset: 0x003D520C
		public bool IsRunning
		{
			get
			{
				return this.m_bIsRunning;
			}
		}

		// Token: 0x170029C4 RID: 10692
		// (get) Token: 0x06008B65 RID: 35685 RVA: 0x003D7014 File Offset: 0x003D5214
		public SPBackupRestoreSettings BackupRestoreSettings
		{
			get
			{
				return this.m_Settings;
			}
		}

		// Token: 0x170029C5 RID: 10693
		public SPRestoreRenameObject this[Guid id]
		{
			get
			{
				return this.m_RestoreRenameList[id];
			}
		}

		// Token: 0x170029C6 RID: 10694
		// (get) Token: 0x06008B67 RID: 35687 RVA: 0x003D702A File Offset: 0x003D522A
		public string FailureMessage
		{
			get
			{
				return this.m_FailureMessage;
			}
		}

		// Token: 0x170029C7 RID: 10695
		// (get) Token: 0x06008B68 RID: 35688 RVA: 0x003D7032 File Offset: 0x003D5232
		public override string Description
		{
			get
			{
				return SPResource.GetString("BackupRestoreJobDefinitionDesctiption", new object[0]);
			}
		}

		// Token: 0x170029C8 RID: 10696
		// (get) Token: 0x06008B69 RID: 35689 RVA: 0x003D7044 File Offset: 0x003D5244
		internal static bool IsRunningOnCurrentThread
		{
			get
			{
				return SPBackupRestoreJobDefinition.s_isRunningOnCurrentThread;
			}
		}

		// Token: 0x06008B6A RID: 35690 RVA: 0x003D704C File Offset: 0x003D524C
		public override void Execute(Guid targetInstanceId)
		{
			try
			{
				try
				{
					SPBackupRestoreJobDefinition.s_isRunningOnCurrentThread = true;
					this.ExecuteInternal();
				}
				finally
				{
					SPBackupRestoreJobDefinition.s_isRunningOnCurrentThread = false;
				}
			}
			catch
			{
				SPBackupRestoreJobDefinition.s_isRunningOnCurrentThread = false;
				throw;
			}
		}

		// Token: 0x06008B6B RID: 35691 RVA: 0x003D7098 File Offset: 0x003D5298
		private void ExecuteInternal()
		{
			this.m_FailureMessage = null;
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			if (Thread.CurrentThread.CurrentCulture.DisplayName != this.BackupRestoreSettings.CurrentCulture.DisplayName)
			{
				Thread.CurrentThread.CurrentCulture = this.BackupRestoreSettings.CurrentCulture;
			}
			if (Thread.CurrentThread.CurrentUICulture.DisplayName != this.BackupRestoreSettings.CurrentUICulture.DisplayName)
			{
				Thread.CurrentThread.CurrentUICulture = this.BackupRestoreSettings.CurrentUICulture;
			}
			try
			{
				if (this.BackupRestoreSettings is SPRestoreSettings && (this.IsRunning || this.Status == SPRunningJobStatus.Failed || !string.IsNullOrEmpty(this.FailureMessage)))
				{
					throw new SPException(SPResource.GetString("RestoreTimerJobRestarted", new object[0]));
				}
				this.Run();
			}
			catch
			{
				SPBackupRestoreConsole.Abort();
				throw;
			}
			finally
			{
				this.UpdateJobIds();
				Thread.CurrentThread.CurrentCulture = currentCulture;
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
			}
		}

		// Token: 0x06008B6C RID: 35692 RVA: 0x003D71C8 File Offset: 0x003D53C8
		public bool ContainsRenameObject(Guid backupId)
		{
			return this.m_RestoreRenameList.ContainsKey(backupId);
		}

		// Token: 0x06008B6D RID: 35693 RVA: 0x003D71D6 File Offset: 0x003D53D6
		public void AddRestoreRenameObject(Guid backupId, SPRestoreRenameObject renameObject)
		{
			this.m_RestoreRenameList.Add(backupId, renameObject);
		}

		// Token: 0x06008B6E RID: 35694 RVA: 0x003D71E8 File Offset: 0x003D53E8
		public override void Update()
		{
			foreach (SPRestoreRenameObject sprestoreRenameObject in this.m_RestoreRenameList.Values)
			{
				sprestoreRenameObject.updatePassword();
			}
			base.Update();
		}

		// Token: 0x06008B6F RID: 35695 RVA: 0x003D7248 File Offset: 0x003D5448
		private void UpdateJobIds()
		{
			SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
			try
			{
				spbackupRestoreConfigurationSettings.PreviousFarmBackupJobId = base.Id;
				spbackupRestoreConfigurationSettings.Update();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06008B70 RID: 35696 RVA: 0x003D7288 File Offset: 0x003D5488
		private void RestoreRename(Guid guid, SPBackupRestoreObject node)
		{
			SPBackupRestoreObjectCollection restoreRenameList = SPBackupRestoreConsole.GetRestoreRenameList(guid, node);
			int num = 0;
			while (restoreRenameList != null && num < restoreRenameList.Count)
			{
				SPBackupRestoreObject spbackupRestoreObject = restoreRenameList[num];
				if (this.m_RestoreRenameList.ContainsKey(spbackupRestoreObject.Id))
				{
					SPRestoreRenameObject sprestoreRenameObject = this.m_RestoreRenameList[spbackupRestoreObject.Id];
					if (sprestoreRenameObject.Dictionary != null)
					{
						IDictionaryEnumerator dictionaryEnumerator = sprestoreRenameObject.Dictionary.GetEnumerator();
						while (dictionaryEnumerator.MoveNext())
						{
							spbackupRestoreObject.Rename((string)dictionaryEnumerator.Key, (string)dictionaryEnumerator.Value);
						}
					}
				}
				num++;
			}
			SPBackupRestoreObjectCollection userNamePasswordList = SPBackupRestoreConsole.GetUserNamePasswordList(guid, node);
			int num2 = 0;
			while (userNamePasswordList != null && num2 < userNamePasswordList.Count)
			{
				SPBackupRestoreObject spbackupRestoreObject2 = userNamePasswordList[num2];
				if (this.m_RestoreRenameList.ContainsKey(spbackupRestoreObject2.Id))
				{
					SPRestoreRenameObject sprestoreRenameObject2 = this.m_RestoreRenameList[spbackupRestoreObject2.Id];
					spbackupRestoreObject2.Information.SetUserNamePassword(sprestoreRenameObject2.UserName, sprestoreRenameObject2.Password);
				}
				num2++;
			}
		}

		// Token: 0x06008B71 RID: 35697 RVA: 0x003D7398 File Offset: 0x003D5598
		private void Run()
		{
			Guid guid = Guid.Empty;
			try
			{
				guid = SPBackupRestoreConsole.CreateBackupRestore(this.m_Settings);
			}
			catch
			{
				SPBackupRestoreConsole.Abort();
				guid = SPBackupRestoreConsole.CreateBackupRestore(this.m_Settings);
			}
			SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = SPBackupRestoreConsole.FindItems(guid, this.m_Settings.IndividualItem);
			SPBackupRestoreObject spbackupRestoreObject = null;
			if (spbackupRestoreObjectCollection.Count == 0)
			{
				this.m_status = SPRunningJobStatus.Failed;
				this.Update();
				throw new SPException(SPResource.GetString("BackupItemNotFound", new object[] { this.m_Settings.IndividualItem }));
			}
			if (spbackupRestoreObjectCollection.Count > 1)
			{
				this.m_status = SPRunningJobStatus.Failed;
				this.Update();
				throw new SPException(SPResource.GetString("BackupItemNotFound", new object[] { this.m_Settings.IndividualItem }));
			}
			if (spbackupRestoreObjectCollection.Count == 1)
			{
				spbackupRestoreObject = spbackupRestoreObjectCollection[0];
			}
			if (!this.m_Settings.IsBackup)
			{
				this.RestoreRename(guid, spbackupRestoreObject);
			}
			SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
			spbackupRestoreConfigurationSettings.CurrentBackupXml = null;
			spbackupRestoreConfigurationSettings.Update();
			this.m_bIsRunning = true;
			this.Update();
			if (!SPBackupRestoreConsole.SetActive(guid))
			{
				this.m_status = SPRunningJobStatus.Failed;
				this.m_bIsRunning = false;
				this.Update();
				throw new SPException(SPResource.GetString("BackupRestoreRunning", new object[0]));
			}
			SPBackupRestoreConsole.CurrentlyRunning.BackupRestore.RequestedBy = this.m_RequestedBy;
			if (SPBackupRestoreConsole.Run(guid, spbackupRestoreObject))
			{
				this.m_status = SPRunningJobStatus.Succeeded;
				this.m_bIsRunning = false;
				this.Update();
				base.UpdateProgress(100);
				return;
			}
			this.m_status = SPRunningJobStatus.Failed;
			this.m_bIsRunning = false;
			this.Update();
			if (this.m_Settings.IsBackup)
			{
				throw new SPException(SPResource.GetString("BackupFailed", new object[0]));
			}
			throw new SPException(SPResource.GetString("RestoreFailed", new object[0]));
		}

		// Token: 0x04004E38 RID: 20024
		[Persisted]
		private SPBackupRestoreSettings m_Settings;

		// Token: 0x04004E39 RID: 20025
		[Persisted]
		private string m_RequestedBy;

		// Token: 0x04004E3A RID: 20026
		[Persisted]
		private SPRunningJobStatus m_status = SPRunningJobStatus.Initialized;

		// Token: 0x04004E3B RID: 20027
		[Persisted]
		private bool m_bIsRunning;

		// Token: 0x04004E3C RID: 20028
		[Persisted]
		private string m_FailureMessage;

		// Token: 0x04004E3D RID: 20029
		[Persisted]
		private Dictionary<Guid, SPRestoreRenameObject> m_RestoreRenameList = new Dictionary<Guid, SPRestoreRenameObject>();

		// Token: 0x04004E3E RID: 20030
		[ThreadStatic]
		private static bool s_isRunningOnCurrentThread;
	}
}
