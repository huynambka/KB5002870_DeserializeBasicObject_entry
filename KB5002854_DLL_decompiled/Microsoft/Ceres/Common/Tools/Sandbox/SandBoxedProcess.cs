using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32.SafeHandles;
using SandBox;

namespace Microsoft.Ceres.Common.Tools.Sandbox;

public class SandBoxedProcess : IDisposable
{
	private unsafe ProcessInformation* _pspi;

	public unsafe string TempPath
	{
		get
		{
			//IL_0016: Expected I, but got I8
			ProcessInformation* pspi = _pspi;
			if (pspi == null)
			{
				return null;
			}
			return new string((char*)((ulong)(nint)pspi + 36uL));
		}
	}

	public unsafe string LogonSid
	{
		get
		{
			//IL_001d: Expected I, but got I8
			ProcessInformation* pspi = _pspi;
			if (pspi != null)
			{
				ulong num = *(ulong*)((ulong)(nint)pspi + 584uL);
				if (num != 0L)
				{
					return new string((char*)num);
				}
			}
			throw new Win32Exception(1, "_pspi or _pspi->wzLogonSid is null");
		}
	}

	public unsafe int Pid
	{
		get
		{
			//IL_0013: Expected I, but got I8
			ProcessInformation* pspi = _pspi;
			if (pspi == null)
			{
				return 0;
			}
			return (int)global::_003CModule_003E.GetProcessId((void*)(*(ulong*)pspi));
		}
	}

	public unsafe Process RunningProcess
	{
		get
		{
			//IL_0013: Expected I, but got I8
			ProcessInformation* pspi = _pspi;
			if (pspi == null)
			{
				return null;
			}
			return Process.GetProcessById((int)global::_003CModule_003E.GetProcessId((void*)(*(ulong*)pspi)));
		}
	}

	public unsafe SandBoxedProcess()
	{
		//IL_000e: Expected I, but got I8
		_pspi = null;
	}

	public unsafe void StartProcess(string userName, string domain, SecureString password, string exeName, string exeCommandLine, EnvironmentArg[] environmentArgs)
	{
		//IL_0064: Expected I, but got I8
		SandBoxedProcessArguments sandBoxedProcessArguments = new SandBoxedProcessArguments();
		sandBoxedProcessArguments.UserName = userName;
		sandBoxedProcessArguments.Domain = domain;
		sandBoxedProcessArguments.Password = password;
		sandBoxedProcessArguments.ExeName = exeName;
		sandBoxedProcessArguments.ExeCommandLine = exeCommandLine;
		sandBoxedProcessArguments.EnvironmentArgs = environmentArgs;
		ProcessInformation* pspi = _pspi;
		if (pspi != null)
		{
			global::_003CModule_003E.SandBox_002EProcessInformation_002E_007Bdtor_007D(pspi);
			global::_003CModule_003E.delete(pspi);
		}
		ProcessInformation* ptr = (ProcessInformation*)global::_003CModule_003E.@new(592uL);
		ProcessInformation* psandBoxProcessInfo = (_pspi = ((ptr == null) ? null : global::_003CModule_003E.SandBox_002EProcessInformation_002E_007Bctor_007D(ptr)));
		SandBoxInterop.Instance.StartProcess(sandBoxedProcessArguments, fSuspended: false, psandBoxProcessInfo);
	}

	public unsafe void StartProcessSuspended(SandBoxedProcessArguments sbpArgs)
	{
		//IL_0031: Expected I, but got I8
		ProcessInformation* pspi = _pspi;
		if (pspi != null)
		{
			global::_003CModule_003E.SandBox_002EProcessInformation_002E_007Bdtor_007D(pspi);
			global::_003CModule_003E.delete(pspi);
		}
		ProcessInformation* ptr = (ProcessInformation*)global::_003CModule_003E.@new(592uL);
		ProcessInformation* psandBoxProcessInfo = (_pspi = ((ptr == null) ? null : global::_003CModule_003E.SandBox_002EProcessInformation_002E_007Bctor_007D(ptr)));
		SandBoxInterop.Instance.StartProcess(sbpArgs, fSuspended: true, psandBoxProcessInfo);
	}

	public void StartProcessSuspended(string userName, string domain, SecureString password, string exeName, string exeCommandLine, EnvironmentArg[] environmentArgs, [MarshalAs(UnmanagedType.U1)] bool allowIIS)
	{
		SandBoxedProcessArguments sandBoxedProcessArguments = new SandBoxedProcessArguments();
		sandBoxedProcessArguments.UserName = userName;
		sandBoxedProcessArguments.Domain = domain;
		sandBoxedProcessArguments.Password = password;
		sandBoxedProcessArguments.ExeName = exeName;
		sandBoxedProcessArguments.ExeCommandLine = exeCommandLine;
		sandBoxedProcessArguments.EnvironmentArgs = environmentArgs;
		sandBoxedProcessArguments.AllowIIS = allowIIS;
		StartProcessSuspended(sandBoxedProcessArguments);
	}

	public void StartProcessSuspended(string userName, string domain, SecureString password, string exeName, string exeCommandLine, EnvironmentArg[] environmentArgs)
	{
		SandBoxedProcessArguments sandBoxedProcessArguments = new SandBoxedProcessArguments();
		sandBoxedProcessArguments.UserName = userName;
		sandBoxedProcessArguments.Domain = domain;
		sandBoxedProcessArguments.Password = password;
		sandBoxedProcessArguments.ExeName = exeName;
		sandBoxedProcessArguments.ExeCommandLine = exeCommandLine;
		sandBoxedProcessArguments.EnvironmentArgs = environmentArgs;
		StartProcessSuspended(sandBoxedProcessArguments);
	}

	public unsafe void AssociateJobWithCompletionPort(SafeWaitHandle completionPort, IntPtr completionKey)
	{
		SandBoxInterop.Instance.AssociateJobWithCompletionPort(_pspi, completionPort, completionKey);
	}

	public unsafe void SetJobWideRestrictions(JobRestrictions jobRestrictions)
	{
		SandBoxInterop.Instance.SetJobWideRestrictions(_pspi, jobRestrictions);
	}

	public unsafe void ResumeProcess()
	{
		//IL_000f: Expected I, but got I8
		global::_003CModule_003E.ResumeThread((void*)(*(ulong*)((ulong)(nint)_pspi + 8uL)));
	}

	private void _007ESandBoxedProcess()
	{
		_0021SandBoxedProcess();
	}

	private unsafe void _0021SandBoxedProcess()
	{
		//IL_001e: Expected I, but got I8
		ProcessInformation* pspi = _pspi;
		if (pspi != null)
		{
			global::_003CModule_003E.SandBox_002EProcessInformation_002E_007Bdtor_007D(pspi);
			global::_003CModule_003E.delete(pspi);
		}
		_pspi = null;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021SandBoxedProcess();
			return;
		}
		try
		{
			_0021SandBoxedProcess();
		}
		finally
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~SandBoxedProcess()
	{
		Dispose(A_0: false);
	}
}
