using System;
using System.Collections;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C8A RID: 3210
	internal sealed class SPBackup : SPBackupRestore
	{
		// Token: 0x060089F9 RID: 35321 RVA: 0x003D1224 File Offset: 0x003CF424
		internal SPBackup(SPBackupRestoreSettings settings, SPBackupRestoreHistory mainHistory, SPBackupRestoreHistoryObject history)
			: base(settings, mainHistory)
		{
			this.m_CurrentProcess = SPBackupRestorePhaseType.NotStarted;
			SPBackupSettings spbackupSettings = settings as SPBackupSettings;
			if (spbackupSettings.Farm == null)
			{
				throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			if (history != null)
			{
				base.SetParentId(history.SelfId);
				base.SetParentTopComponent(history.TopComponent);
			}
			IBackupRestore farm = spbackupSettings.Farm;
			base.CreateTree(farm);
			if (history == null)
			{
				return;
			}
			SPBackupRestoreObject spbackupRestoreObject = base.FindTopComponent(history.TopComponent);
			if (spbackupRestoreObject != null)
			{
				base.SetOnlyItem(spbackupRestoreObject);
				return;
			}
			throw new SPException(SPResource.GetString("BackupComponentNotFound", new object[] { history.TopComponent }));
		}

		// Token: 0x1700293A RID: 10554
		// (get) Token: 0x060089FA RID: 35322 RVA: 0x003D12D0 File Offset: 0x003CF4D0
		internal override int NumberOfItemsCompleted
		{
			get
			{
				return this.m_CurrentBackupItem;
			}
		}

		// Token: 0x1700293B RID: 10555
		// (get) Token: 0x060089FB RID: 35323 RVA: 0x003D12D8 File Offset: 0x003CF4D8
		internal override SPBackupRestorePhaseType CurrentProcess
		{
			get
			{
				return this.m_CurrentProcess;
			}
		}

		// Token: 0x060089FC RID: 35324 RVA: 0x003D12E0 File Offset: 0x003CF4E0
		internal override bool Run(SPBackupRestoreObject backupItem)
		{
			bool flag = true;
			this.CheckAbort();
			if (base.BackupMethod == SPBackupMethodType.None)
			{
				throw new SPException(SPResource.GetString("BackupMethodNeeded", new object[0]));
			}
			base.SetBackupDevice(new SPBackupDirectoryDevice(base.Settings.BackupDevice, base.Settings.CurrentDirectoryNumber));
			ULSEvent.eventWSSFarmBackupRestoreInformation.Send(SPResource.GetString("BackupLowercase", new object[0]), base.RequestedBy, base.BackupDevice.Location);
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupRestoreTree", new object[0]));
			base.Log(SPBackupRestoreLogSeverity.None, base.FormatTree(new SPBackupRestoreTreeTextFormatter(true)).ToString());
			if (backupItem == null)
			{
				backupItem = base.BackupRoot;
			}
			else if (!string.IsNullOrEmpty(base.ParentTopComponent) && base.FindTopComponent(base.ParentTopComponent) == null)
			{
				throw new SPException(SPResource.GetString("BackupComponentNotFound", new object[] { base.ParentTopComponent }));
			}
			if (backupItem.IBackupRestore.Id != base.BackupRoot.IBackupRestore.Id)
			{
				base.SetOnlyItem(backupItem);
			}
			ulong num = this.DiskSizeRequired(backupItem) / 1048576UL;
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("DiskSpaceRequired", new object[] { string.Format(SPGlobal.ServerCulture, "{0:N0} MB", new object[] { num }) }));
			ulong num2 = 0UL;
			ulong num3 = 0UL;
			try
			{
				SPBackupRestoreConsole.DiskSize(base.Settings.BackupDevice, out num2, out num3);
				num2 /= 1048576UL;
			}
			catch
			{
				num3 = (num2 = ulong.MaxValue);
			}
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ApproximateDiskSpace", new object[] { string.Format(SPGlobal.ServerCulture, "{0:N0} MB", new object[] { num2 }) }));
			base.Start();
			if (SPFarm.Local != null)
			{
				try
				{
					SPBackupDirectoryDevice spbackupDirectoryDevice = base.BackupDevice as SPBackupDirectoryDevice;
					SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
					spbackupRestoreConfigurationSettings.PreviousBackupLocation = base.Settings.BackupDevice;
					spbackupRestoreConfigurationSettings.CurrentIsBackup = true;
					spbackupRestoreConfigurationSettings.CurrentBackupLocation = spbackupDirectoryDevice.Location;
					spbackupRestoreConfigurationSettings.CurrentBackupXml = null;
					spbackupRestoreConfigurationSettings.Update();
				}
				catch
				{
					throw;
				}
			}
			this.m_CurrentProcess = SPBackupRestorePhaseType.Starting;
			base.ConvertBackupTreeToBackupList();
			if (!this.OnPrepareBackup())
			{
				flag = false;
			}
			if (!flag)
			{
				flag = base.ResetWarningErrorCount(null);
			}
			if (!base.GenerateXml(true))
			{
				base.FailureMessage = SPResource.GetString("BackupRestoreWritingXmlFailed", new object[0]);
				flag = false;
			}
			base.GenerateXml(false);
			if (this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
			{
				if (!this.m_RanAbort)
				{
					this.CheckAbort();
				}
				flag = false;
			}
			else
			{
				if (!this.OnBackup())
				{
					flag = false;
				}
				if (this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
				{
					if (!this.m_RanAbort)
					{
						this.CheckAbort();
					}
					flag = false;
				}
				else
				{
					if (!this.OnBackupComplete())
					{
						flag = false;
					}
					if (this.m_CurrentProcess != SPBackupRestorePhaseType.Abort)
					{
						this.m_CurrentProcess = SPBackupRestorePhaseType.Done;
					}
				}
			}
			base.Stop();
			if (!base.GenerateXml(true))
			{
				base.FailureMessage = SPResource.GetString("BackupRestoreWritingXmlFailed", new object[0]);
				flag = false;
			}
			base.GenerateXml(false);
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupRestoreTree", new object[0]));
			base.Log(SPBackupRestoreLogSeverity.None, base.FormatTree(new SPBackupRestoreTreeTextFormatter(true)).ToString());
			base.LogWarningErrorCount();
			if (base.IsFailure)
			{
				base.Log(SPBackupRestoreLogSeverity.Error, SPResource.GetString("BackupFailedFor", new object[] { base.FailureMessage }));
			}
			else
			{
				base.Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("BackupSuccess", new object[0]));
			}
			base.Log(SPBackupRestoreLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "-------------------------------------------------", new object[0]));
			return flag;
		}

		// Token: 0x060089FD RID: 35325 RVA: 0x003D16BC File Offset: 0x003CF8BC
		internal ulong DiskSizeRequired()
		{
			return this.DiskSizeRequired(false);
		}

		// Token: 0x060089FE RID: 35326 RVA: 0x003D16C8 File Offset: 0x003CF8C8
		internal ulong DiskSizeRequired(bool configurationOnly)
		{
			ulong num = 0UL;
			this.DiskSizeRequired(base.BackupRoot, ref num, configurationOnly);
			return num;
		}

		// Token: 0x060089FF RID: 35327 RVA: 0x003D16E8 File Offset: 0x003CF8E8
		internal ulong DiskSizeRequired(SPBackupRestoreObject node)
		{
			return this.DiskSizeRequired(node, false);
		}

		// Token: 0x06008A00 RID: 35328 RVA: 0x003D16F4 File Offset: 0x003CF8F4
		internal ulong DiskSizeRequired(SPBackupRestoreObject node, bool configurationOnly)
		{
			ulong num = 0UL;
			this.DiskSizeRequired(node, ref num, configurationOnly);
			return num;
		}

		// Token: 0x06008A01 RID: 35329 RVA: 0x003D1710 File Offset: 0x003CF910
		private void RunAbort()
		{
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingAbort", new object[0]));
			this.RunFunction("OnAbort");
			base.FailureMessage = SPResource.GetString("AbortingBackup", new object[0]);
			base.Stop();
			if (!base.GenerateXml(true))
			{
				base.FailureMessage = base.FailureMessage + "\n\t" + SPResource.GetString("BackupRestoreWritingXmlFailed", new object[0]);
			}
			base.GenerateXml(false);
		}

		// Token: 0x06008A02 RID: 35330 RVA: 0x003D1794 File Offset: 0x003CF994
		internal override bool Abort()
		{
			bool flag = true;
			if (this.m_CurrentProcess == SPBackupRestorePhaseType.NotStarted || this.m_CurrentProcess == SPBackupRestorePhaseType.Done)
			{
				return flag;
			}
			this.m_CurrentProcess = SPBackupRestorePhaseType.Abort;
			return flag;
		}

		// Token: 0x06008A03 RID: 35331 RVA: 0x003D17C0 File Offset: 0x003CF9C0
		private void CheckAbort()
		{
			if (!this.m_RanAbort && this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
			{
				this.RunAbort();
				this.m_RanAbort = true;
				return;
			}
			if (this.m_RanAbort && (this.m_CurrentProcess == SPBackupRestorePhaseType.Abort || this.m_CurrentProcess == SPBackupRestorePhaseType.Done))
			{
				throw new SPException(SPResource.GetString("BackupAlreadyAborted", new object[0]));
			}
		}

		// Token: 0x06008A04 RID: 35332 RVA: 0x003D181C File Offset: 0x003CFA1C
		private bool OnPrepareBackup()
		{
			bool flag = true;
			this.m_CurrentProcess = SPBackupRestorePhaseType.OnPrepareBackup;
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingPreBackup", new object[0]));
			this.RecursivePrepareBackup(base.BackupRoot, ref flag);
			return flag;
		}

		// Token: 0x06008A05 RID: 35333 RVA: 0x003D1858 File Offset: 0x003CFA58
		private bool OnBackup()
		{
			this.m_CurrentProcess = SPBackupRestorePhaseType.OnBackup;
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingBackup", new object[0]));
			return this.RunFunction("OnBackup");
		}

		// Token: 0x06008A06 RID: 35334 RVA: 0x003D1894 File Offset: 0x003CFA94
		private bool OnBackupComplete()
		{
			this.m_CurrentProcess = SPBackupRestorePhaseType.OnBackupComplete;
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingPostBackup", new object[0]));
			return this.RunFunction("OnBackupComplete");
		}

		// Token: 0x06008A07 RID: 35335 RVA: 0x003D18D0 File Offset: 0x003CFAD0
		private bool RunFunction(string functionName)
		{
			IDictionaryEnumerator enumerator = base.BackupList.GetEnumerator();
			this.m_CurrentBackupItem = 0;
			SPBackupSettings spbackupSettings = base.Settings as SPBackupSettings;
			BackupThreadPool backupThreadPool = new BackupThreadPool(spbackupSettings.BackupThreads);
			while (enumerator.MoveNext())
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
				SPBackupInformation spbackupInformation = (SPBackupInformation)spbackupRestoreObject.Information;
				base.CurrentItem = spbackupRestoreObject.FullPath;
				this.m_CurrentBackupItem++;
				if (spbackupRestoreObject.CanBackup && spbackupRestoreObject.IBackupRestore != null)
				{
					bool flag = functionName.Equals("OnPrepareBackup");
					bool flag2 = functionName.Equals("OnAbort");
					if (!flag && !flag2)
					{
						this.CheckAbort();
					}
					if (!flag && !flag2 && this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
					{
						return false;
					}
					backupThreadPool.Add(new BackupThread(this, spbackupRestoreObject, functionName));
					base.GenerateXml(false);
				}
			}
			backupThreadPool.WaitForAll();
			return !backupThreadPool.HasFailure;
		}

		// Token: 0x06008A08 RID: 35336 RVA: 0x003D19C4 File Offset: 0x003CFBC4
		private void DiskSizeRequired(SPBackupRestoreObject node, ref ulong currentSize, bool configurationOnly)
		{
			if (node == null)
			{
				return;
			}
			ulong num = 0UL;
			IBackupRestore ibackupRestore = node.IBackupRestore;
			try
			{
				if (!configurationOnly)
				{
					num = ibackupRestore.DiskSizeRequired;
				}
				else if (ibackupRestore is SPConfigurationDatabase)
				{
					num = ibackupRestore.DiskSizeRequired;
				}
			}
			catch
			{
				node.Information.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("IBackupRestoreDiskSizeRequiredInvalid", new object[0]));
			}
			if (num < 1024UL)
			{
				num = 1024UL;
			}
			if (!configurationOnly)
			{
				num += 2048UL;
			}
			num += currentSize;
			if (num < currentSize)
			{
				currentSize = ulong.MaxValue;
				return;
			}
			currentSize = num;
			SPBackupRestoreObjectCollection children = node.Children;
			for (int i = 0; i < children.Count; i++)
			{
				this.DiskSizeRequired(children[i], ref currentSize, configurationOnly);
			}
		}

		// Token: 0x06008A09 RID: 35337 RVA: 0x003D1A80 File Offset: 0x003CFC80
		private void RecursivePrepareBackup(SPBackupRestoreObject node, ref bool returnValue)
		{
			if (node == null)
			{
				return;
			}
			if (!this.RunPrepareBackup(node))
			{
				returnValue = false;
			}
			SPBackupRestoreObjectCollection children = node.Children;
			if (children != null && children.Count > 0)
			{
				for (int i = 0; i < children.Count; i++)
				{
					this.RecursivePrepareBackup(children[i], ref returnValue);
				}
			}
		}

		// Token: 0x06008A0A RID: 35338 RVA: 0x003D1AD0 File Offset: 0x003CFCD0
		private bool RunPrepareBackup(SPBackupRestoreObject node)
		{
			bool flag = true;
			base.SetBackupInformation(node);
			SPBackupInformation spbackupInformation = (SPBackupInformation)node.Information;
			base.CurrentItem = node.FullPath;
			try
			{
				this.LogNodeName(node);
				spbackupInformation.IsReadOnly = false;
				SPPersistedObject sppersistedObject = node.IBackupRestore as SPPersistedObject;
				if (sppersistedObject != null)
				{
					base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SavingSPPersistedObjectState", new object[0]));
					node.Information.BackupSPPersistedObjectState();
				}
				node.CurrentPhase = SPBackupRestorePhaseType.OnPrepareBackup;
				flag = node.IBackupRestore.OnPrepareBackup(this, spbackupInformation);
				if (!node.CanBackup)
				{
					node.CurrentPhase = SPBackupRestorePhaseType.NotSelected;
				}
				if (!flag)
				{
					base.HandleFailureMessage(node, null, "OnPrepareBackup");
				}
			}
			catch (Exception ex)
			{
				flag = false;
				base.HandleFailureMessage(node, ex, "OnPrepareBackup");
			}
			finally
			{
				spbackupInformation.IsReadOnly = true;
			}
			return flag;
		}

		// Token: 0x04004D9B RID: 19867
		private SPBackupRestorePhaseType m_CurrentProcess;

		// Token: 0x04004D9C RID: 19868
		private int m_CurrentBackupItem;

		// Token: 0x04004D9D RID: 19869
		private bool m_RanAbort;
	}
}
