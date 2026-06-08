using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Cabinet;

internal abstract class CabinetEngine : IDisposable
{
	internal const string CabStreamName = "%%CAB%%";

	private HandleManager<Stream> streamHandles;

	private Stream cabStream;

	private Stream fileStream;

	private NativeMethods.ERF erf;

	private GCHandle erfHandle;

	private CabinetProgressEventArgs progressData;

	private IDictionary<string, int> cabNumbers;

	private string nextCabinetName;

	private bool suppressProgressEvents;

	private byte[] buf;

	internal CabinetProgressEventArgs ProgressData
	{
		get
		{
			return progressData;
		}
		set
		{
			progressData = value;
		}
	}

	internal NativeMethods.ERF Erf => erf;

	internal GCHandle ErfHandle => erfHandle;

	internal HandleManager<Stream> StreamHandles => streamHandles;

	internal bool SuppressProgressEvents
	{
		get
		{
			return suppressProgressEvents;
		}
		set
		{
			suppressProgressEvents = value;
		}
	}

	internal IDictionary<string, int> CabNumbers => cabNumbers;

	internal string NextCabinetName
	{
		get
		{
			return nextCabinetName;
		}
		set
		{
			nextCabinetName = value;
		}
	}

	internal Stream CabStream
	{
		get
		{
			return cabStream;
		}
		set
		{
			cabStream = value;
		}
	}

	internal Stream FileStream
	{
		get
		{
			return fileStream;
		}
		set
		{
			fileStream = value;
		}
	}

	public event EventHandler<CabinetProgressEventArgs> Progress;

	internal CabinetEngine()
	{
		streamHandles = new HandleManager<Stream>();
		erf = new NativeMethods.ERF();
		erfHandle = GCHandle.Alloc(erf, GCHandleType.Pinned);
		progressData = new CabinetProgressEventArgs();
		cabNumbers = new Dictionary<string, int>(1);
		buf = new byte[32768];
	}

	~CabinetEngine()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal void OnProgress()
	{
		if (!suppressProgressEvents && this.Progress != null)
		{
			CabinetProgressEventArgs e = new CabinetProgressEventArgs(progressData.ProgressType, progressData.CurrentFileName, (progressData.CurrentFileNumber >= 0) ? progressData.CurrentFileNumber : 0, progressData.TotalFiles, progressData.CurrentFileBytesProcessed, progressData.CurrentFileTotalBytes, progressData.CurrentFolderNumber, progressData.CurrentFolderBytesProcessed, progressData.CurrentFolderTotalBytes, progressData.CurrentCabinetName, progressData.CurrentCabinetNumber, progressData.TotalCabinets, progressData.CurrentCabinetBytesProcessed, progressData.CurrentCabinetTotalBytes, progressData.FileBytesProcessed, progressData.TotalFileBytes);
			this.Progress(this, e);
		}
	}

	internal IntPtr CabAllocMem(int byteCount)
	{
		return Marshal.AllocHGlobal((IntPtr)byteCount);
	}

	internal void CabFreeMem(IntPtr memPointer)
	{
		Marshal.FreeHGlobal(memPointer);
	}

	internal int CabOpenStream(string path, int openFlags, int shareMode)
	{
		int err;
		return CabOpenStreamEx(path, openFlags, shareMode, out err, IntPtr.Zero);
	}

	internal virtual int CabOpenStreamEx(string path, int openFlags, int shareMode, out int err, IntPtr pv)
	{
		path = path.Trim();
		Stream stream = cabStream;
		cabStream = new DuplicateStream(stream);
		int result = streamHandles.AllocHandle(stream);
		err = 0;
		return result;
	}

	internal int CabReadStream(int streamHandle, IntPtr memory, int cb)
	{
		int err;
		return CabReadStreamEx(streamHandle, memory, cb, out err, IntPtr.Zero);
	}

	internal virtual int CabReadStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
	{
		Stream stream = streamHandles[streamHandle];
		int num = cb;
		if (num > buf.Length)
		{
			buf = new byte[num];
		}
		num = stream.Read(buf, 0, num);
		Marshal.Copy(buf, 0, memory, num);
		err = 0;
		return num;
	}

	internal int CabWriteStream(int streamHandle, IntPtr memory, int cb)
	{
		int err;
		return CabWriteStreamEx(streamHandle, memory, cb, out err, IntPtr.Zero);
	}

	internal virtual int CabWriteStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
	{
		Stream stream = streamHandles[streamHandle];
		if (cb > buf.Length)
		{
			buf = new byte[cb];
		}
		Marshal.Copy(memory, buf, 0, cb);
		stream.Write(buf, 0, cb);
		err = 0;
		return cb;
	}

	internal int CabCloseStream(int streamHandle)
	{
		int err;
		return CabCloseStreamEx(streamHandle, out err, IntPtr.Zero);
	}

	internal virtual int CabCloseStreamEx(int streamHandle, out int err, IntPtr pv)
	{
		streamHandles.FreeHandle(streamHandle);
		err = 0;
		return 0;
	}

	internal int CabSeekStream(int streamHandle, int offset, int seekOrigin)
	{
		int err;
		return CabSeekStreamEx(streamHandle, offset, seekOrigin, out err, IntPtr.Zero);
	}

	internal virtual int CabSeekStreamEx(int streamHandle, int offset, int seekOrigin, out int err, IntPtr pv)
	{
		Stream stream = streamHandles[streamHandle];
		checked
		{
			offset = (int)stream.Seek(offset, unchecked((SeekOrigin)seekOrigin));
			err = 0;
			return offset;
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (cabStream != null)
			{
				cabStream.Close();
				cabStream = null;
			}
			if (fileStream != null)
			{
				fileStream.Close();
				fileStream = null;
			}
		}
		if (erfHandle.IsAllocated)
		{
			erfHandle.Free();
		}
	}
}
