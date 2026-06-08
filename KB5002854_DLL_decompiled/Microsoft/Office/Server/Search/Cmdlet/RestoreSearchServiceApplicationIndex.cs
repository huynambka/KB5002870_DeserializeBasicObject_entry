using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.CoreServices.Tools.Management.SystemController;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Restore", "SPEnterpriseSearchServiceApplicationIndex", SupportsShouldProcess = true)]
internal sealed class RestoreSearchServiceApplicationIndex : SPCmdlet
{
	private sealed class RestoreProgressResult
	{
		public bool HasNonTransientException { get; private set; }

		public bool HasTransientException { get; private set; }

		public Exception Exception { get; private set; }

		public int PercentDone { get; private set; }

		public Dictionary<string, int> DetailedProgress { get; private set; }

		public RestoreProgressResult(int restoreProgress, Dictionary<string, int> detailedProgress)
			: this(null, restoreProgress, detailedProgress)
		{
		}

		public RestoreProgressResult(Exception e)
			: this(e, -1, null)
		{
		}

		private RestoreProgressResult(Exception exception, int slowestProgress, Dictionary<string, int> detailedProgress)
		{
			PercentDone = slowestProgress;
			Exception = exception;
			DetailedProgress = detailedProgress;
			if (Exception != null)
			{
				HasTransientException = IsTransientException(Exception);
				HasNonTransientException = !HasTransientException;
			}
		}

		public static bool IsTransientException(Exception e)
		{
			if (e.GetType() == typeof(FaultException) && !e.Message.Contains("IndexController not currently available"))
			{
				return false;
			}
			if (!(e.GetType() == typeof(ControllerException)) && !(e.GetType() == typeof(EndpointNotFoundException)) && !(e.GetType() == typeof(ServerTooBusyException)) && !(e.GetType() == typeof(InvalidOperationException)) && !(e.GetType() == typeof(TimeoutException)) && !(e.GetType() == typeof(FaultException)))
			{
				return e.GetType() == typeof(CommunicationException);
			}
			return true;
		}
	}

	private int retries = 5;

	private int retryPauseSeconds = 10;

	[Parameter(Position = 0, Mandatory = true)]
	public SearchServiceApplication SearchApplication { get; set; }

	[Parameter(Position = 1, Mandatory = true, ParameterSetName = "RestoreProgress")]
	public string Handle { get; set; }

	[Parameter(Position = 1, Mandatory = true, ParameterSetName = "Restore")]
	public string BackupFolder { get; set; }

	[Parameter(Position = 2, Mandatory = false, ParameterSetName = "Restore")]
	public SwitchParameter AllReplicas { get; set; }

	[Parameter(Position = 3, Mandatory = false, ParameterSetName = "Restore")]
	public SwitchParameter AllowMove { get; set; }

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
	public int RetryPauseSeconds
	{
		get
		{
			return retryPauseSeconds;
		}
		set
		{
			retryPauseSeconds = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		try
		{
			RetryFunction(ConnectAndRestore, Retries, RetryPauseSeconds);
		}
		catch (Exception ex)
		{
			if (IsRestoreProgressMode())
			{
				((Cmdlet)this).WriteObject((object)new RestoreProgressResult(ex));
			}
			else
			{
				((SPCmdlet)this).ThrowTerminatingError(ex, (ErrorCategory)23, (object)this);
			}
		}
	}

	private static void RetryFunction(Func<Exception> function, int numRetries, int retryTimeoutSeconds)
	{
		if (function == null)
		{
			throw new ArgumentNullException("function");
		}
		Exception ex = null;
		while (numRetries-- >= 0)
		{
			ex = function();
			if (ex == null)
			{
				return;
			}
			Thread.Sleep(TimeSpan.FromSeconds(retryTimeoutSeconds));
		}
		throw ex;
	}

	private Exception ConnectAndRestore()
	{
		SystemClient systemClient = SearchApplication.GetSystemClient((IList<Uri>)null);
		try
		{
			IIndexControllerManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexControllerManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "IndexController");
			if (IsRestoreProgressMode())
			{
				RestoreProgress(managementAgentClient);
			}
			else
			{
				RestoreIndex(managementAgentClient);
			}
			return null;
		}
		catch (Exception ex)
		{
			if (RestoreProgressResult.IsTransientException(ex))
			{
				return ex;
			}
			throw;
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

	private void RestoreIndex(IIndexControllerManagementAgent ic)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<string> indexSystemNames = ((IIndexManagement)ic).IndexSystemNames;
		List<string> list = new List<string>();
		foreach (string item in indexSystemNames)
		{
			list.Add(((IIndexBackupRestore)ic).Restore(item, BackupFolder, SwitchParameter.op_Implicit(AllReplicas), SwitchParameter.op_Implicit(AllowMove)));
		}
		((Cmdlet)this).WriteObject((object)string.Join(",", list));
	}

	private bool IsRestoreProgressMode()
	{
		if (((PSCmdlet)this).ParameterSetName.Equals("Restore"))
		{
			return false;
		}
		if (((PSCmdlet)this).ParameterSetName.Equals("RestoreProgress"))
		{
			return true;
		}
		throw new ArgumentException("Invalid ParameterSet Name");
	}

	private void RestoreProgress(IIndexControllerManagementAgent ic)
	{
		int num = int.MaxValue;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		string[] array = Handle.Split(',');
		foreach (string text in array)
		{
			int num2 = ((IIndexBackupRestore)ic).ProgressRestore(text);
			num = Math.Min(num2, num);
			dictionary.Add(text, num2);
		}
		RestoreProgressResult restoreProgressResult = new RestoreProgressResult(num, dictionary);
		((Cmdlet)this).WriteObject((object)restoreProgressResult);
	}
}
