using System;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.Web.Common.RequestPipe;

[DataContract]
public sealed class FileItem
{
	private string _fileName;

	private IntPtr _handle;

	[DataMember]
	public string FileName
	{
		get
		{
			return _fileName;
		}
		set
		{
			_fileName = value;
		}
	}

	[DataMember]
	public IntPtr Handle
	{
		get
		{
			return _handle;
		}
		set
		{
			_handle = value;
		}
	}

	public FileItem(string fileName, IntPtr handle)
	{
		_fileName = fileName;
		_handle = handle;
	}

	public FileStream GetFileStream()
	{
		if (ProcessManager.InvalidHandle != Handle)
		{
			return new FileStream(new SafeFileHandle(Handle, ownsHandle: false), FileAccess.Read);
		}
		return File.Open(FileName, FileMode.Open, FileAccess.Read);
	}
}
