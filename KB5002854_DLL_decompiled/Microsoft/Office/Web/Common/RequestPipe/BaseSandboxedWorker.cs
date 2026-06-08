using System;
using System.Diagnostics;
using System.Security.Principal;
using System.Text;
using Microsoft.Office.Web.Security;

namespace Microsoft.Office.Web.Common.RequestPipe;

public abstract class BaseSandboxedWorker : ISandboxedWorker, IDisposable
{
	private Sandbox _sandbox;

	private readonly BaseSandboxManager _sandboxManager;

	protected Sandbox Sandbox
	{
		get
		{
			return _sandbox;
		}
		set
		{
			_sandbox = value;
		}
	}

	protected SecurityIdentifier UniqueTemporarySidToAllow
	{
		get
		{
			if (_sandbox == null)
			{
				return null;
			}
			return _sandbox.SandboxSid;
		}
	}

	public abstract Guid Guid { get; }

	protected BaseSandboxedWorker(BaseSandboxManager sandboxManager)
	{
		_sandboxManager = sandboxManager;
	}

	protected void CreateSandBoxedProcess(string appServerHostExe, string workingDir, string arguments, uint quotaCommittedMemory, uint userTimeLimitInMilliSeconds, EnvironmentArg[] environmentArgs)
	{
		CreateSandBoxedProcess(appServerHostExe, workingDir, arguments, quotaCommittedMemory, userTimeLimitInMilliSeconds, environmentArgs, useAppContainer: false);
	}

	protected void CreateSandBoxedProcess(string appServerHostExe, string workingDir, string arguments, uint quotaCommittedMemory, uint userTimeLimitInMilliSeconds, EnvironmentArg[] environmentArgs, bool useAppContainer)
	{
		SandboxConfig sandboxConfig = new SandboxConfig();
		IntPtr key = _sandboxManager.JobCompletionPort.AssociateIAppWorkerWithJob(this);
		sandboxConfig.SetCompletionPort(_sandboxManager.JobCompletionPort.CompletionPort, key);
		checked
		{
			sandboxConfig.MemoryLimitInBytes = unchecked((ulong)quotaCommittedMemory) * 1024uL * 1024;
			sandboxConfig.TimeLimitInMsec = userTimeLimitInMilliSeconds;
			if (useAppContainer)
			{
				Log.TraceTag(21554388u, (LogCategory)759, Log.Level.Info, "Sandboxed processes are to be run inside AppContainer");
				sandboxConfig.EnableAppContainer = true;
				string appContainerCapabilitySid = SandboxedWorkerConstants.AppContainerCapabilitySid;
				sandboxConfig.CapabilityList = new SecurityIdentifier[1]
				{
					new SecurityIdentifier(appContainerCapabilitySid)
				};
				sandboxConfig.AppContainerUsesCreateProcess = true;
				Log.TraceTag(21554389u, (LogCategory)759, Log.Level.Verbose, "Added Capability SID to Sandbox config");
			}
			_sandbox = new Sandbox(sandboxConfig);
			Log.TraceTag(21554390u, (LogCategory)759, Log.Level.Verbose, "Created Sandbox object from config parameters");
			SandboxedProcessArgs sandboxedProcessArgs = new SandboxedProcessArgs();
			sandboxedProcessArgs.ExeName = GetFullyQualifiedExe(workingDir, appServerHostExe);
			sandboxedProcessArgs.ExeCommandLine = arguments;
			sandboxedProcessArgs.EnvironmentArgs = environmentArgs;
			_sandbox.CreateSandboxedProcess(sandboxedProcessArgs);
			Log.TraceTag(21554391u, (LogCategory)759, Log.Level.Info, "Created Sandbox process");
			_sandbox.ResumeProcess();
			Log.TraceTag(21554392u, (LogCategory)759, Log.Level.Info, "Sandbox process started");
		}
	}

	private bool DoesAppManagerBelongToWordConversionService()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("APP_POOL_ID");
		if (environmentVariable != null && environmentVariable.Equals("AUTOIISPOOL_WordConversionService", StringComparison.InvariantCultureIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static string GetFullyQualifiedExe(string workingDir, string appServerHostExe)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(workingDir))
		{
			stringBuilder.Append(workingDir);
			stringBuilder.Append("\\");
		}
		stringBuilder.Append(appServerHostExe);
		return stringBuilder.ToString();
	}

	public void Dispose()
	{
		Dispose(fDisposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool fDisposing)
	{
		if (fDisposing && _sandbox != null)
		{
			_sandbox.Dispose();
			_sandbox = null;
		}
	}

	public abstract void NotifyNewChildProcessInWorker(Process childProcess);
}
