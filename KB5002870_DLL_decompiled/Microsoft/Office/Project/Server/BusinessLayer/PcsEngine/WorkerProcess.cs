using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Services;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal sealed class WorkerProcess : IDisposable
{
	private const int c_outputReadTimeout = 5000;

	private const int c_bufferSize = 1024;

	private Process m_process;

	private AnonymousPipeServerStream m_clientOutput;

	private byte[] m_readBuffer = new byte[1024];

	private Func<string, bool> m_outputDataHandler;

	private bool m_bReadingOutput;

	private EventWaitHandle m_canProcessOutput;

	private NativeMethods.PROCESS_INFORMATION m_processInformation;

	private bool _disposed;

	private SafeTokenHandle m_desktop = new SafeTokenHandle(IntPtr.Zero);

	internal IntPtr DangerousHandle
	{
		get
		{
			ValidateProcessStarted();
			return m_process.Handle;
		}
	}

	internal bool HasExited
	{
		get
		{
			ValidateProcessStarted();
			return m_process.HasExited;
		}
	}

	internal bool EnableRaisingEvents
	{
		get
		{
			ValidateProcessStarted();
			return m_process.EnableRaisingEvents;
		}
		set
		{
			ValidateProcessStarted();
			m_process.EnableRaisingEvents = value;
		}
	}

	internal int Id
	{
		get
		{
			ValidateProcessStarted();
			return m_process.Id;
		}
	}

	internal string FileName { get; set; }

	internal string Arguments { get; set; }

	internal Guid ProcessUid { get; set; }

	internal string CurrentDirectory { get; set; }

	internal void SetExitedEvent(Action<int> exitedEvent)
	{
		ValidateProcessStarted();
		int id = Id;
		m_process.Exited += delegate
		{
			exitedEvent(id);
		};
	}

	internal void Kill()
	{
		ValidateProcessStarted();
		m_process.Kill();
	}

	internal bool WaitForExit(int waitToExitWorker)
	{
		ValidateProcessStarted();
		return m_process.WaitForExit(waitToExitWorker);
	}

	internal WorkerProcess()
	{
		m_canProcessOutput = new EventWaitHandle(initialState: false, EventResetMode.ManualReset);
	}

	public WorkerProcess(Process process, Guid processUid)
	{
		m_process = process;
		FileName = process.StartInfo.FileName;
		Arguments = process.StartInfo.Arguments;
		ProcessUid = processUid;
	}

	~WorkerProcess()
	{
		Dispose(disposing: false);
	}

	internal void Start()
	{
		if (m_process != null)
		{
			throw new InvalidOperationException("Process was already started!");
		}
		IntPtr processWindowStation = Microsoft.Office.Project.Server.Services.Win32.GetProcessWindowStation();
		if (processWindowStation == IntPtr.Zero || !GetWindowStationName(processWindowStation, out var name))
		{
			string text = $"Failed to get the process window station name with errorCode:{Marshal.GetLastWin32Error()}";
			ULS.SendTraceTag(808797u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, text);
			throw new PcsManagerException(text);
		}
		IntPtr intPtr = Microsoft.Office.Project.Server.Services.Win32.CreateDesktop(ProcessUid.ToString(null, CultureInfo.InvariantCulture), null, IntPtr.Zero, 0u, 268435456u, null);
		if (intPtr == IntPtr.Zero)
		{
			string text2 = $"Failed to create a new desktop with errorCode:{Marshal.GetLastWin32Error()}";
			ULS.SendTraceTag(808798u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, text2);
			throw new PcsManagerException(text2);
		}
		m_desktop = new SafeTokenHandle(intPtr);
		string lpDesktop = $"{name}\\{ProcessUid}";
		m_clientOutput = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable);
		m_clientOutput.BeginRead(m_readBuffer, 0, 1024, OutputDataReceived, null);
		m_bReadingOutput = true;
		NativeMethods.STARTUPINFO lpStartupInfo = default(NativeMethods.STARTUPINFO);
		lpStartupInfo.cb = Marshal.SizeOf((object)lpStartupInfo);
		lpStartupInfo.lpDesktop = lpDesktop;
		lpStartupInfo.dwFlags = 256;
		lpStartupInfo.hStdOutput = m_clientOutput.ClientSafePipeHandle.DangerousGetHandle();
		string lpCommandLine = $"{FileName} {Arguments}";
		m_processInformation = default(NativeMethods.PROCESS_INFORMATION);
		try
		{
			if (!NativeMethods.CreateProcess(null, lpCommandLine, IntPtr.Zero, IntPtr.Zero, bInheritHandles: true, 32u, IntPtr.Zero, CurrentDirectory, ref lpStartupInfo, out m_processInformation))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				ULS.SendTraceTag(808799u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "Failed to create a new process! Error Code = {0}", lastWin32Error);
				throw new PcsManagerException($"Failed to create a new process! Error Code = {lastWin32Error}");
			}
			m_process = Process.GetProcessById(m_processInformation.dwProcessId);
			m_canProcessOutput.Set();
		}
		finally
		{
			if (m_processInformation.hThread != IntPtr.Zero)
			{
				Microsoft.Office.Project.Server.Services.Win32.CloseHandle(new HandleRef(this, m_processInformation.hThread));
			}
			if (m_processInformation.hProcess != IntPtr.Zero)
			{
				Microsoft.Office.Project.Server.Services.Win32.CloseHandle(new HandleRef(this, m_processInformation.hProcess));
			}
		}
	}

	internal void SetOutputDataReceivedHandler(Func<string, bool> outputDataHandler)
	{
		m_outputDataHandler = outputDataHandler;
	}

	internal void StopReadingOutput()
	{
		m_bReadingOutput = false;
	}

	private void OutputDataReceived(IAsyncResult asyncResult)
	{
		bool flag = false;
		try
		{
			ULS.SendTraceTag(808800u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Worker reply! Got a message from {0}", ProcessUid);
			if (m_outputDataHandler != null && m_canProcessOutput.WaitOne(5000))
			{
				flag = m_outputDataHandler(new string(Encoding.UTF8.GetChars(m_readBuffer)));
			}
			m_clientOutput.EndRead(asyncResult);
			if (m_bReadingOutput)
			{
				m_clientOutput.BeginRead(m_readBuffer, 0, 1024, OutputDataReceived, null);
			}
		}
		catch (PcsManagerException ex)
		{
			ULS.SendExceptionTag(808802u, ULSCat.msoulscat_PS_ProjectCalcService, ex);
		}
		if (!m_bReadingOutput && !flag)
		{
			if (m_process == null)
			{
				m_process = Process.GetProcessById(m_processInformation.dwProcessId);
			}
			m_process.Kill();
		}
	}

	private static bool GetWindowStationName(IntPtr hWinsta, out string name)
	{
		int lpnLengthNeeded = 0;
		bool flag = false;
		IntPtr intPtr = IntPtr.Zero;
		name = string.Empty;
		try
		{
			NativeMethods.GetUserObjectInformation(hWinsta, 2, IntPtr.Zero, 0, ref lpnLengthNeeded);
			intPtr = Marshal.AllocHGlobal(lpnLengthNeeded);
			flag = NativeMethods.GetUserObjectInformation(hWinsta, 2, intPtr, lpnLengthNeeded, ref lpnLengthNeeded);
			if (flag)
			{
				name = Marshal.PtrToStringAnsi(intPtr);
			}
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		return flag;
	}

	public bool IsRunning()
	{
		return m_process != null;
	}

	private void ValidateProcessStarted()
	{
		if (m_process == null)
		{
			throw new PcsManagerException("Process has not successfully started yet");
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (m_process != null)
			{
				m_process.Dispose();
				m_process = null;
			}
			if (m_clientOutput != null)
			{
				m_clientOutput.Dispose();
				m_clientOutput = null;
			}
			if (m_canProcessOutput != null)
			{
				m_canProcessOutput.Dispose();
				m_canProcessOutput = null;
			}
		}
		if (m_desktop != null)
		{
			m_desktop.Dispose();
			m_desktop = null;
		}
		_disposed = true;
	}
}
