using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.Web.Common.RequestPipe;

public sealed class JobCompletionPort : IDisposable
{
	private enum JobObjectMessages
	{
		jobObjectMsgEndOfJobTime = 1,
		jobObjectMsgActiveProcessZero = 4,
		jobObjectMsgNewProcess = 6,
		jobObjectMsgJobMemoryLimit = 10
	}

	private SafeWaitHandle _completionPort;

	private Thread _thread;

	private readonly object _jobLock;

	private Dictionary<IntPtr, ISandboxedWorker> _jobWorkerMap;

	private int _completionKeyCounter;

	private const uint _exitJobMessageLoop = 99999u;

	public SafeWaitHandle CompletionPort => _completionPort;

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint GetQueuedCompletionStatus(SafeWaitHandle completionPort, ref IntPtr lpNumberOfBytesTransferred, ref IntPtr lpCompletionKey, ref IntPtr lpOverlapped, uint dwMilliseconds);

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint PostQueuedCompletionStatus(SafeWaitHandle completionPort, uint dwNumberOfBytesTransferred, IntPtr dwCompletionKey, IntPtr lpOverlapped);

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateIoCompletionPort(IntPtr fileHandle, IntPtr existingCompletionPort, UIntPtr completionKey, uint numberOfConcurrentThreads);

	public JobCompletionPort()
	{
		_jobLock = new object();
		_jobWorkerMap = new Dictionary<IntPtr, ISandboxedWorker>();
		IntPtr intPtr = CreateIoCompletionPort(ProcessManager.InvalidHandle, IntPtr.Zero, UIntPtr.Zero, 1u);
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		_completionPort = new SafeWaitHandle(intPtr, ownsHandle: true);
		_thread = new Thread(LoopForJobMessages);
		_thread.IsBackground = true;
		_thread.Start();
	}

	public IntPtr AssociateIAppWorkerWithJob(ISandboxedWorker worker)
	{
		lock (_jobLock)
		{
			IntPtr intPtr = (IntPtr)checked(_completionKeyCounter++);
			_jobWorkerMap[intPtr] = worker;
			return intPtr;
		}
	}

	public void DisassociateWorker(ISandboxedWorker worker)
	{
		lock (_jobLock)
		{
			IntPtr key = IntPtr.Zero;
			bool flag = false;
			foreach (KeyValuePair<IntPtr, ISandboxedWorker> item in _jobWorkerMap)
			{
				if (item.Value == worker)
				{
					key = item.Key;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Log.TraceTag(1752117365u, (LogCategory)684, Log.Level.Info, "worker {0} is missing from _jobWorkerMap", worker.Guid);
			}
			else
			{
				_jobWorkerMap.Remove(key);
			}
		}
	}

	private void LoopForJobMessages()
	{
		IntPtr lpNumberOfBytesTransferred = IntPtr.Zero;
		IntPtr lpCompletionKey = IntPtr.Zero;
		IntPtr lpOverlapped = IntPtr.Zero;
		try
		{
			while (true)
			{
				if (GetQueuedCompletionStatus(_completionPort, ref lpNumberOfBytesTransferred, ref lpCompletionKey, ref lpOverlapped, uint.MaxValue) == 0)
				{
					Log.TraceTag(879978800u, (LogCategory)684, Log.Level.Warning, "GetQueuedCompletionStatus failed with Win32 error code {0}", Marshal.GetLastWin32Error());
					return;
				}
				Log.TraceTag(2967449u, (LogCategory)684, Log.Level.Verbose, "CompletionPort::LoopForJobMessages jobEvent:{0} completionKey:{1} jobMessage:{2}", (JobObjectMessages)(int)lpNumberOfBytesTransferred, lpCompletionKey.ToInt64(), lpOverlapped.ToInt64());
				if (checked(99999 == (uint)(int)lpCompletionKey && 99999 == (uint)(int)lpNumberOfBytesTransferred))
				{
					break;
				}
				ISandboxedWorker value;
				lock (_jobLock)
				{
					_jobWorkerMap.TryGetValue(lpCompletionKey, out value);
				}
				if (value == null)
				{
					continue;
				}
				Log.CorrelationStart(value.Guid);
				switch ((JobObjectMessages)(int)lpNumberOfBytesTransferred)
				{
				case JobObjectMessages.jobObjectMsgNewProcess:
					NewChildProcess(value, lpOverlapped.ToInt32());
					break;
				case JobObjectMessages.jobObjectMsgActiveProcessZero:
					DisassociateWorker(value);
					break;
				case JobObjectMessages.jobObjectMsgJobMemoryLimit:
				{
					Log.TraceTag(1630691638u, (LogCategory)684, Log.Level.Error, "A worker process has exceeded its memory quota and it is going to be terminated. pid {0}", lpOverlapped.ToInt32());
					Process process = ProcessManager.TryGetProcessObject(lpOverlapped.ToInt32());
					if (process != null)
					{
						ProcessManager.TryKillProcess(value.Guid, process);
					}
					break;
				}
				case JobObjectMessages.jobObjectMsgEndOfJobTime:
					Log.TraceTag(1698183526u, (LogCategory)684, Log.Level.Error, "A worker process has exceeded its time quota and it is going to be terminated");
					break;
				}
				Log.CorrelationEnd();
			}
			Log.TraceTag(1681220401u, (LogCategory)684, Log.Level.Info, "Job completion port thread is exiting.");
		}
		catch (ObjectDisposedException ex)
		{
			Log.TraceTag(316866u, (LogCategory)684, Log.Level.Info, "ObjectDisposedException in LoopForJobMessages: {0}", ex);
		}
		catch (Exception ex2)
		{
			Log.TraceTag(316867u, (LogCategory)684, Log.Level.Error, "Exception in LoopForJobMessages: {0}", ex2);
			if (ExceptionUtils.IsFatalException(ex2))
			{
				throw;
			}
		}
	}

	private void NewChildProcess(ISandboxedWorker worker, int pid)
	{
		Process process = ProcessManager.TryGetProcessObject(pid);
		Log.TraceTag(879978855u, (LogCategory)684, Log.Level.Info, "ChildProcess {0} is launched inside worker {1}. Pid {2}", (process != null) ? ProcessManager.TryGetProcessName(process, "NewChildProcess()") : "null", worker.Guid, pid);
		if (process != null)
		{
			worker.NotifyNewChildProcessInWorker(process);
		}
	}

	public void Dispose()
	{
		uint num = PostQueuedCompletionStatus(_completionPort, 99999u, (IntPtr)99999L, IntPtr.Zero);
		Log.TraceTag(316868u, (LogCategory)684, Log.Level.Info, "Job completion port disposing with result {0}", num);
		_completionPort.Dispose();
		_thread.Join();
	}
}
