using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Web.Common.RequestPipe;

public static class ProcessManager
{
	[Flags]
	public enum DesiredAccess : uint
	{
		DuplicateSameAccess = 2u
	}

	public static IntPtr InvalidHandle => (IntPtr)(-1);

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern uint DuplicateHandle(IntPtr hSourceProcessHandle, IntPtr hSourceHandle, IntPtr hTargetProcessHandle, ref IntPtr lpTargetHandle, uint dwDesiredAccess, uint bInheritHandle, uint dwOptions);

	public static bool DuplicateHandleIntoWorker(Process workerProcess, IntPtr handleSource, out IntPtr handleTarget)
	{
		if (workerProcess == null)
		{
			throw new ArgumentException("null value for workerProcess");
		}
		handleTarget = InvalidHandle;
		if (DuplicateHandle(Process.GetCurrentProcess().Handle, handleSource, workerProcess.Handle, ref handleTarget, 0u, 0u, 2u) != 0)
		{
			return true;
		}
		Log.TraceTag(842496100u, (LogCategory)684, Log.Level.Verbose, "DuplicateHandle failed with error code:" + Marshal.GetLastWin32Error());
		return false;
	}

	public static void WatchProcessExit(Process process, EventHandler procExitCallback)
	{
		process.EnableRaisingEvents = true;
		process.Exited += procExitCallback;
	}

	public static void StopProcess(Guid appWorkerGuid, Process process)
	{
		if (!process.HasExited)
		{
			process.EnableRaisingEvents = false;
			TryKillProcess(appWorkerGuid, process);
		}
	}

	public static string TryGetProcessName(Process process, string defaultName)
	{
		if (process == null)
		{
			throw new ArgumentNullException("process parameter is null");
		}
		string result = defaultName;
		try
		{
			if (process != null && process.MainModule != null)
			{
				result = process.MainModule.ModuleName;
			}
		}
		catch (Win32Exception ex)
		{
			Log.TraceTag(1630564717u, (LogCategory)684, Log.Level.Info, "Failed to get child process name: {0} ", ex);
		}
		catch (InvalidOperationException ex2)
		{
			Log.TraceTag(1630564718u, (LogCategory)684, Log.Level.Info, "Failed to get child process name: {0} ", ex2);
		}
		catch (NullReferenceException ex3)
		{
			Log.TraceTag(1634168628u, (LogCategory)684, Log.Level.Info, "Failed to get child process name: {0} ", ex3);
		}
		return result;
	}

	public static Process TryGetProcessObject(int pid)
	{
		Process result = null;
		try
		{
			result = Process.GetProcessById(pid);
		}
		catch (ArgumentException ex)
		{
			Log.TraceTag(1647407416u, (LogCategory)684, Log.Level.Warning, "Failed to create process object for pid {0} with exception {1}.", pid, ex);
		}
		catch (Win32Exception ex2)
		{
			Log.TraceTag(1647407417u, (LogCategory)684, Log.Level.Warning, "Failed to create process object for pid {0} with exception {1}.", pid, ex2);
		}
		return result;
	}

	public static bool TryKillProcess(Guid appWorkerGuid, Process process)
	{
		if (process == null)
		{
			return false;
		}
		try
		{
			Log.TraceTag(1647407457u, (LogCategory)684, Log.Level.Info, "Shutting down process with force processId: {0} belonging to AppWorker {1}", process.Id, appWorkerGuid);
			process.Kill();
			return true;
		}
		catch (Win32Exception ex)
		{
			Log.TraceTag(1647407458u, (LogCategory)684, Log.Level.Warning, "Exception while killing a process Exe: {0}, Exception: {1}", process.StartInfo.FileName, ex);
		}
		catch (InvalidOperationException ex2)
		{
			Log.TraceTag(1647407459u, (LogCategory)684, Log.Level.Warning, "Exception while killing a process Exe: {0}, Exception: {1}", process.StartInfo.FileName, ex2);
		}
		return false;
	}

	public static int TryGetProcessId(Process process)
	{
		if (process == null)
		{
			return 0;
		}
		try
		{
			return process.Id;
		}
		catch (InvalidOperationException)
		{
			return 0;
		}
	}
}
