using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.CoreServices.Tools.Management.SystemController;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Backup", "SPEnterpriseSearchServiceApplicationIndex", SupportsShouldProcess = true)]
internal sealed class BackupSearchServiceApplicationIndex : SPCmdlet
{
	private sealed class Output
	{
		public string BackupStatus { get; private set; }

		public bool BackupCompleted { get; private set; }

		public int Progress { get; private set; }

		public string Handle { get; private set; }

		public Output(string handle, string status, int progress)
		{
			Progress = progress;
			BackupStatus = status;
			BackupCompleted = progress == 100;
			Handle = handle;
		}

		public override string ToString()
		{
			return BackupStatus;
		}
	}

	private int retryPauseSeconds = 10;

	private IList<string> handles;

	private string currphase;

	private string indexSystemName;

	private Type[] exTypes = new Type[7]
	{
		typeof(EndpointNotFoundException),
		typeof(ServerTooBusyException),
		typeof(InvalidOperationException),
		typeof(TimeoutException),
		typeof(FaultException),
		typeof(ControllerException),
		typeof(CommunicationException)
	};

	private bool abort;

	private int retries = 5;

	private bool peerToPeer;

	private string CurrPhase
	{
		get
		{
			if (File.Exists(BackupHandleFile) && currphase == null)
			{
				string[] array = File.ReadAllLines(BackupHandleFile);
				if (array.Length > 1)
				{
					currphase = array[0];
				}
			}
			return currphase;
		}
		set
		{
			currphase = value;
			List<string> list = new List<string>();
			list.Add(currphase);
			list.AddRange(handles);
			File.WriteAllLines(BackupHandleFile, list.ToArray());
		}
	}

	private IEnumerable<string> BackupHandles
	{
		get
		{
			if (CurrPhase != null)
			{
				if (File.Exists(BackupHandleFile) && handles == null)
				{
					handles = (from x in File.ReadAllLines(BackupHandleFile).Skip(1)
						where !string.IsNullOrEmpty(x)
						select x).ToArray();
				}
				return handles;
			}
			return null;
		}
		set
		{
			handles = value.ToList();
			List<string> list = new List<string>();
			list.Add(currphase);
			list.AddRange(handles);
			File.WriteAllLines(BackupHandleFile, list.ToArray());
		}
	}

	[Parameter(Position = 0, ParameterSetName = "RunBackup", Mandatory = true)]
	public int Phase { get; set; }

	[Parameter(Position = 0, ParameterSetName = "AbortBackup", Mandatory = true)]
	public SwitchParameter Abort
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(abort);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			abort = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Position = 1, Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplication SearchApplication { get; set; }

	[Parameter(Position = 2, ParameterSetName = "RunBackup", Mandatory = true)]
	public string BackupFolder { get; set; }

	[Parameter(Position = 3, Mandatory = true)]
	public string BackupHandleFile { get; set; }

	[Parameter(Position = 4, Mandatory = false)]
	public int Retries
	{
		get
		{
			return retries;
		}
		set
		{
			retries = value;
		}
	}

	[Parameter(Position = 5, Mandatory = false)]
	public SwitchParameter PeerToPeer
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(peerToPeer);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			peerToPeer = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Position = 6, Mandatory = false)]
	public string SpecifiedBackupHandle { get; set; }

	protected override void InternalValidate()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (((PSCmdlet)this).ParameterSetName == "RunBackup")
		{
			if (Phase != 1 && Phase != 2)
			{
				((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(string.Format(StringResourceManager.GetString((LocStringId)2117), Phase)), (ErrorCategory)5, (object)SearchApplication);
			}
			SystemClient systemClient = SearchApplication.GetSystemClient((IList<Uri>)null);
			((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexControllerManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "indexController");
			if (BackupHandles == null && Phase == 2)
			{
				((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(string.Format(StringResourceManager.GetString((LocStringId)2118), BackupHandleFile)), (ErrorCategory)6, (object)SearchApplication);
			}
			if (SpecifiedBackupHandle == null && Phase == 1 && SwitchParameter.op_Implicit(PeerToPeer))
			{
				((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(string.Format(StringResourceManager.GetString((LocStringId)2118), BackupHandleFile)), (ErrorCategory)6, (object)SearchApplication);
			}
		}
	}

	protected override void InternalProcessRecord()
	{
		int num = 0;
		while (num++ <= Retries)
		{
			try
			{
				BackupIndex();
				break;
			}
			catch (Exception ex)
			{
				if (ex.GetType() == typeof(FaultException) && !ex.Message.Contains("IndexController not currently available"))
				{
					((SPCmdlet)this).ThrowTerminatingError(ex, (ErrorCategory)23, (object)SearchApplication);
				}
				if (exTypes.Contains(ex.GetType()) && num <= Retries)
				{
					Thread.Sleep(TimeSpan.FromSeconds(retryPauseSeconds));
				}
				else
				{
					((SPCmdlet)this).ThrowTerminatingError(ex, (ErrorCategory)23, (object)SearchApplication);
				}
			}
		}
	}

	private void BackupIndex()
	{
		if (CurrPhase == "3")
		{
			string status = string.Format(StringResourceManager.GetString((LocStringId)2119));
			{
				foreach (string backupHandle in BackupHandles)
				{
					Output output = new Output(backupHandle, status, 100);
					((SPCmdlet)this).WriteResult((object)output);
				}
				return;
			}
		}
		IIndexControllerManagementAgent val = null;
		SystemClient systemClient = SearchApplication.GetSystemClient((IList<Uri>)null);
		try
		{
			val = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexControllerManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "indexController");
			switch (((PSCmdlet)this).ParameterSetName)
			{
			case "RunBackup":
				if (Phase == 1)
				{
					BackupPhaseOne(val);
				}
				else if (Phase == 2)
				{
					BackupPhaseTwo(val);
				}
				break;
			case "AbortBackup":
				AbortBackup(val);
				break;
			}
		}
		finally
		{
			try
			{
				((AbstractSystemClient)systemClient).Disconnect();
			}
			catch
			{
			}
		}
	}

	private void BackupPhaseOne(IIndexControllerManagementAgent ic)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<string> indexSystemNames = ((IIndexManagement)ic).IndexSystemNames;
		if (BackupHandles == null)
		{
			SearchApplication.Pause((SearchApplicationPauseLevel)1, (SearchApplicationPauseReason)128);
			handles = new List<string>();
			foreach (string item in indexSystemNames)
			{
				if (SwitchParameter.op_Implicit(PeerToPeer))
				{
					string[] array = BackupFolder.Split(';');
					handles.Add(((IIndexBackupRestore)ic).StartFirstPhaseP2P(item, item + "->" + SpecifiedBackupHandle, (IList<string>)array));
				}
				else
				{
					handles.Add(((IIndexBackupRestore)ic).StartFirstPhase(item, BackupFolder));
				}
			}
			CurrPhase = "1";
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string handle in handles)
		{
			dictionary.Add(handle, ((IIndexBackupRestore)ic).ProgressFirstPhase(handle));
		}
		HandleResult(dictionary);
	}

	private void BackupPhaseTwo(IIndexControllerManagementAgent ic)
	{
		if (CurrPhase == "1")
		{
			if (!IsPhaseOneCompleted(ic))
			{
				return;
			}
			foreach (string backupHandle in BackupHandles)
			{
				((IIndexBackupRestore)ic).StartSecondPhase(backupHandle);
			}
			CurrPhase = "2";
		}
		Dictionary<string, int> backupProgress = GetBackupProgress(ic, handles);
		if (backupProgress.All((KeyValuePair<string, int> x) => x.Value == 100))
		{
			SearchApplication.Resume((SearchApplicationPauseLevel)1, (SearchApplicationPauseReason)128, true, true, true);
			CurrPhase = "3";
		}
		HandleResult(backupProgress);
	}

	private bool IsPhaseOneCompleted(IIndexControllerManagementAgent ic)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string backupHandle in BackupHandles)
		{
			dictionary.Add(backupHandle, ((IIndexBackupRestore)ic).ProgressFirstPhase(backupHandle));
		}
		bool flag = dictionary.All((KeyValuePair<string, int> x) => x.Value == 100);
		if (!flag)
		{
			HandleResult(dictionary);
		}
		return flag;
	}

	private Dictionary<string, int> GetBackupProgress(IIndexControllerManagementAgent ic, IEnumerable<string> handles)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (string handle in handles)
		{
			dictionary.Add(handle, ((IIndexBackupRestore)ic).ProgressSecondPhase(handle));
		}
		return dictionary;
	}

	private void AbortBackup(IIndexControllerManagementAgent ic)
	{
		if (BackupHandles == null)
		{
			return;
		}
		if (CurrPhase != "3")
		{
			foreach (string handle in handles)
			{
				((IIndexBackupRestore)ic).AbortBackup(handle);
			}
			SearchApplication.Resume((SearchApplicationPauseLevel)1, (SearchApplicationPauseReason)128, true, true, true);
		}
		File.Delete(BackupHandleFile);
	}

	private void HandleResult(Dictionary<string, int> progress)
	{
		foreach (KeyValuePair<string, int> item in progress)
		{
			string status = string.Format(StringResourceManager.GetString((LocStringId)2120), Phase, item);
			Output output = new Output(item.Key, status, item.Value);
			((SPCmdlet)this).WriteResult((object)output);
		}
	}
}
