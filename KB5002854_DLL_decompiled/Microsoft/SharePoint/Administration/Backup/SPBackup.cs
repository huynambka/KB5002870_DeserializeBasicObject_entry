using System;
using System.Collections;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class SPBackup : SPBackupRestore
{
	private SPBackupRestorePhaseType m_CurrentProcess;

	private int m_CurrentBackupItem;

	private bool m_RanAbort;

	internal override int NumberOfItemsCompleted => m_CurrentBackupItem;

	internal override SPBackupRestorePhaseType CurrentProcess => m_CurrentProcess;

	internal SPBackup(SPBackupRestoreSettings settings, SPBackupRestoreHistory mainHistory, SPBackupRestoreHistoryObject history)
		: base(settings, mainHistory)
	{
		m_CurrentProcess = SPBackupRestorePhaseType.NotStarted;
		SPBackupSettings sPBackupSettings = settings as SPBackupSettings;
		if (sPBackupSettings.Farm == null)
		{
			throw new SPException(SPResource.GetString("NoFarmObject"));
		}
		if (history != null)
		{
			SetParentId(history.SelfId);
			SetParentTopComponent(history.TopComponent);
		}
		IBackupRestore farm = sPBackupSettings.Farm;
		CreateTree(farm);
		if (history != null)
		{
			SPBackupRestoreObject sPBackupRestoreObject = FindTopComponent(history.TopComponent);
			if (sPBackupRestoreObject == null)
			{
				throw new SPException(SPResource.GetString("BackupComponentNotFound", history.TopComponent));
			}
			SetOnlyItem(sPBackupRestoreObject);
		}
	}

	internal override bool Run(SPBackupRestoreObject backupItem)
	{
		bool flag = true;
		CheckAbort();
		if (base.BackupMethod == SPBackupMethodType.None)
		{
			throw new SPException(SPResource.GetString("BackupMethodNeeded"));
		}
		SetBackupDevice(new SPBackupDirectoryDevice(base.Settings.BackupDevice, base.Settings.CurrentDirectoryNumber));
		ULSEvent.eventWSSFarmBackupRestoreInformation.Send(SPResource.GetString("BackupLowercase"), base.RequestedBy, base.BackupDevice.Location);
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupRestoreTree"));
		Log(SPBackupRestoreLogSeverity.None, FormatTree(new SPBackupRestoreTreeTextFormatter(expandObjectGroups: true)).ToString());
		if (backupItem == null)
		{
			backupItem = base.BackupRoot;
		}
		else if (!string.IsNullOrEmpty(base.ParentTopComponent))
		{
			SPBackupRestoreObject sPBackupRestoreObject = FindTopComponent(base.ParentTopComponent);
			if (sPBackupRestoreObject == null)
			{
				throw new SPException(SPResource.GetString("BackupComponentNotFound", base.ParentTopComponent));
			}
		}
		if (backupItem.IBackupRestore.Id != base.BackupRoot.IBackupRestore.Id)
		{
			SetOnlyItem(backupItem);
		}
		ulong num = DiskSizeRequired(backupItem) / 1048576;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("DiskSpaceRequired", string.Format(SPGlobal.ServerCulture, "{0:N0} MB", new object[1] { num })));
		ulong freeBytesAvailable = 0uL;
		ulong totalBytes = 0uL;
		try
		{
			SPBackupRestoreConsole.DiskSize(base.Settings.BackupDevice, out freeBytesAvailable, out totalBytes);
			freeBytesAvailable /= 1048576;
		}
		catch
		{
			freeBytesAvailable = (totalBytes = ulong.MaxValue);
		}
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ApproximateDiskSpace", string.Format(SPGlobal.ServerCulture, "{0:N0} MB", new object[1] { freeBytesAvailable })));
		Start();
		if (SPFarm.Local != null)
		{
			try
			{
				SPBackupDirectoryDevice sPBackupDirectoryDevice = base.BackupDevice as SPBackupDirectoryDevice;
				SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
				sPBackupRestoreConfigurationSettings.PreviousBackupLocation = base.Settings.BackupDevice;
				sPBackupRestoreConfigurationSettings.CurrentIsBackup = true;
				sPBackupRestoreConfigurationSettings.CurrentBackupLocation = sPBackupDirectoryDevice.Location;
				sPBackupRestoreConfigurationSettings.CurrentBackupXml = null;
				sPBackupRestoreConfigurationSettings.Update();
			}
			catch
			{
				throw;
			}
		}
		m_CurrentProcess = SPBackupRestorePhaseType.Starting;
		ConvertBackupTreeToBackupList();
		if (!OnPrepareBackup())
		{
			flag = false;
		}
		if (!flag)
		{
			flag = ResetWarningErrorCount(null);
		}
		if (!GenerateXml(forDisk: true))
		{
			base.FailureMessage = SPResource.GetString("BackupRestoreWritingXmlFailed");
			flag = false;
		}
		GenerateXml(forDisk: false);
		if (m_CurrentProcess == SPBackupRestorePhaseType.Abort)
		{
			if (!m_RanAbort)
			{
				CheckAbort();
			}
			flag = false;
		}
		else
		{
			if (!OnBackup())
			{
				flag = false;
			}
			if (m_CurrentProcess == SPBackupRestorePhaseType.Abort)
			{
				if (!m_RanAbort)
				{
					CheckAbort();
				}
				flag = false;
			}
			else
			{
				if (!OnBackupComplete())
				{
					flag = false;
				}
				if (m_CurrentProcess != SPBackupRestorePhaseType.Abort)
				{
					m_CurrentProcess = SPBackupRestorePhaseType.Done;
				}
			}
		}
		Stop();
		if (!GenerateXml(forDisk: true))
		{
			base.FailureMessage = SPResource.GetString("BackupRestoreWritingXmlFailed");
			flag = false;
		}
		GenerateXml(forDisk: false);
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupRestoreTree"));
		Log(SPBackupRestoreLogSeverity.None, FormatTree(new SPBackupRestoreTreeTextFormatter(expandObjectGroups: true)).ToString());
		LogWarningErrorCount();
		if (base.IsFailure)
		{
			Log(SPBackupRestoreLogSeverity.Error, SPResource.GetString("BackupFailedFor", base.FailureMessage));
		}
		else
		{
			Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("BackupSuccess"));
		}
		Log(SPBackupRestoreLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "-------------------------------------------------"));
		return flag;
	}

	internal ulong DiskSizeRequired()
	{
		return DiskSizeRequired(configurationOnly: false);
	}

	internal ulong DiskSizeRequired(bool configurationOnly)
	{
		ulong currentSize = 0uL;
		DiskSizeRequired(base.BackupRoot, ref currentSize, configurationOnly);
		return currentSize;
	}

	internal ulong DiskSizeRequired(SPBackupRestoreObject node)
	{
		return DiskSizeRequired(node, configurationOnly: false);
	}

	internal ulong DiskSizeRequired(SPBackupRestoreObject node, bool configurationOnly)
	{
		ulong currentSize = 0uL;
		DiskSizeRequired(node, ref currentSize, configurationOnly);
		return currentSize;
	}

	private void RunAbort()
	{
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingAbort"));
		RunFunction("OnAbort");
		base.FailureMessage = SPResource.GetString("AbortingBackup");
		Stop();
		if (!GenerateXml(forDisk: true))
		{
			base.FailureMessage = base.FailureMessage + "\n\t" + SPResource.GetString("BackupRestoreWritingXmlFailed");
		}
		GenerateXml(forDisk: false);
	}

	internal override bool Abort()
	{
		bool result = true;
		if (m_CurrentProcess == SPBackupRestorePhaseType.NotStarted || m_CurrentProcess == SPBackupRestorePhaseType.Done)
		{
			return result;
		}
		m_CurrentProcess = SPBackupRestorePhaseType.Abort;
		return result;
	}

	private void CheckAbort()
	{
		if (!m_RanAbort && m_CurrentProcess == SPBackupRestorePhaseType.Abort)
		{
			RunAbort();
			m_RanAbort = true;
		}
		else if (m_RanAbort && (m_CurrentProcess == SPBackupRestorePhaseType.Abort || m_CurrentProcess == SPBackupRestorePhaseType.Done))
		{
			throw new SPException(SPResource.GetString("BackupAlreadyAborted"));
		}
	}

	private bool OnPrepareBackup()
	{
		bool returnValue = true;
		m_CurrentProcess = SPBackupRestorePhaseType.OnPrepareBackup;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingPreBackup"));
		RecursivePrepareBackup(base.BackupRoot, ref returnValue);
		return returnValue;
	}

	private bool OnBackup()
	{
		bool flag = true;
		m_CurrentProcess = SPBackupRestorePhaseType.OnBackup;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingBackup"));
		return RunFunction("OnBackup");
	}

	private bool OnBackupComplete()
	{
		bool flag = true;
		m_CurrentProcess = SPBackupRestorePhaseType.OnBackupComplete;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingPostBackup"));
		return RunFunction("OnBackupComplete");
	}

	private bool RunFunction(string functionName)
	{
		bool flag = true;
		IDictionaryEnumerator enumerator = base.BackupList.GetEnumerator();
		m_CurrentBackupItem = 0;
		SPBackupSettings sPBackupSettings = base.Settings as SPBackupSettings;
		BackupThreadPool backupThreadPool = new BackupThreadPool(sPBackupSettings.BackupThreads);
		while (enumerator.MoveNext())
		{
			SPBackupRestoreObject sPBackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
			_ = (SPBackupInformation)sPBackupRestoreObject.Information;
			base.CurrentItem = sPBackupRestoreObject.FullPath;
			m_CurrentBackupItem++;
			if (sPBackupRestoreObject.CanBackup && sPBackupRestoreObject.IBackupRestore != null)
			{
				bool flag2 = functionName.Equals("OnPrepareBackup");
				bool flag3 = functionName.Equals("OnAbort");
				if (!flag2 && !flag3)
				{
					CheckAbort();
				}
				if (!flag2 && !flag3 && m_CurrentProcess == SPBackupRestorePhaseType.Abort)
				{
					return false;
				}
				backupThreadPool.Add(new BackupThread(this, sPBackupRestoreObject, functionName));
				GenerateXml(forDisk: false);
			}
		}
		backupThreadPool.WaitForAll();
		return !backupThreadPool.HasFailure;
	}

	private void DiskSizeRequired(SPBackupRestoreObject node, ref ulong currentSize, bool configurationOnly)
	{
		if (node == null)
		{
			return;
		}
		ulong num = 0uL;
		IBackupRestore iBackupRestore = node.IBackupRestore;
		try
		{
			if (!configurationOnly)
			{
				num = iBackupRestore.DiskSizeRequired;
			}
			else if (iBackupRestore is SPConfigurationDatabase)
			{
				num = iBackupRestore.DiskSizeRequired;
			}
		}
		catch
		{
			node.Information.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("IBackupRestoreDiskSizeRequiredInvalid"));
		}
		if (num < 1024)
		{
			num = 1024uL;
		}
		if (!configurationOnly)
		{
			num += 2048;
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
			DiskSizeRequired(children[i], ref currentSize, configurationOnly);
		}
	}

	private void RecursivePrepareBackup(SPBackupRestoreObject node, ref bool returnValue)
	{
		if (node == null)
		{
			return;
		}
		if (!RunPrepareBackup(node))
		{
			returnValue = false;
		}
		SPBackupRestoreObjectCollection children = node.Children;
		if (children != null && children.Count > 0)
		{
			for (int i = 0; i < children.Count; i++)
			{
				RecursivePrepareBackup(children[i], ref returnValue);
			}
		}
	}

	private bool RunPrepareBackup(SPBackupRestoreObject node)
	{
		bool flag = true;
		SetBackupInformation(node);
		SPBackupInformation sPBackupInformation = (SPBackupInformation)node.Information;
		base.CurrentItem = node.FullPath;
		try
		{
			LogNodeName(node);
			sPBackupInformation.IsReadOnly = false;
			SPPersistedObject sPPersistedObject = node.IBackupRestore as SPPersistedObject;
			if (sPPersistedObject != null)
			{
				Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SavingSPPersistedObjectState"));
				node.Information.BackupSPPersistedObjectState();
			}
			node.CurrentPhase = SPBackupRestorePhaseType.OnPrepareBackup;
			flag = node.IBackupRestore.OnPrepareBackup(this, sPBackupInformation);
			if (!node.CanBackup)
			{
				node.CurrentPhase = SPBackupRestorePhaseType.NotSelected;
			}
			if (!flag)
			{
				HandleFailureMessage(node, null, "OnPrepareBackup");
			}
		}
		catch (Exception exception)
		{
			flag = false;
			HandleFailureMessage(node, exception, "OnPrepareBackup");
		}
		finally
		{
			sPBackupInformation.IsReadOnly = true;
		}
		return flag;
	}
}
