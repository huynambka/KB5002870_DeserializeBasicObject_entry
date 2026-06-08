using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Web.Common.RequestPipe;

public sealed class FileManager : IFileManager
{
	private IFileService _fileService;

	private ILoggingService _loggingService;

	private FileItem _fileItem;

	private Dictionary<IntPtr, string> _handles;

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, EntryPoint = "CloseHandle", SetLastError = true)]
	private static extern uint WindowsCloseHandle(IntPtr handle);

	public FileManager(IFileService fileService, ILoggingService loggingService)
	{
		_fileService = fileService;
		_loggingService = loggingService;
		_handles = new Dictionary<IntPtr, string>();
	}

	public void RegisterInputItem(FileItem fileItem)
	{
		_fileItem = fileItem;
	}

	public FileManagerResult GetReadHandle(string fileName, out IntPtr handle)
	{
		handle = ProcessManager.InvalidHandle;
		if (string.Compare(fileName, _fileItem.FileName, StringComparison.OrdinalIgnoreCase) == 0)
		{
			handle = _fileItem.Handle;
		}
		if (!(handle != ProcessManager.InvalidHandle))
		{
			return (FileManagerResult)1;
		}
		return (FileManagerResult)0;
	}

	public FileManagerResult GetWriteHandle(string fileName, out IntPtr handle)
	{
		FileItem fileItemForWrite = _fileService.GetFileItemForWrite(fileName);
		handle = fileItemForWrite.Handle;
		if (_handles.ContainsKey(handle))
		{
			_loggingService.DebugAssertTag(1633956198u, "This handle is already in the dictionary");
		}
		_handles[handle] = fileName;
		if (handle != ProcessManager.InvalidHandle)
		{
			return (FileManagerResult)0;
		}
		return (FileManagerResult)1;
	}

	public void CloseHandle(IntPtr handle)
	{
		if (WindowsCloseHandle(handle) == 0)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			_loggingService.DebugAssertTag(1633956199u, "CloseHandle() failed with GetLastError(): " + lastWin32Error);
		}
		if ((_fileItem == null || !(_fileItem.Handle == handle)) && !_handles.ContainsKey(handle))
		{
			_loggingService.TraceTag(1633956200u, (LogCategory)684, Log.Level.Error, "Closing unknown handle");
		}
		if (_handles.ContainsKey(handle))
		{
			_fileService.NotifyClosed(_handles[handle]);
			_handles.Remove(handle);
		}
	}
}
