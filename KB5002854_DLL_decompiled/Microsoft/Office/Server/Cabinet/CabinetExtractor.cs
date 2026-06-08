using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.Office.Server.Cabinet;

internal class CabinetExtractor : CabinetEngine
{
	private NativeMethods.FDI.Handle fdiHandle;

	private NativeMethods.FDI.PFNALLOC fdiAllocMemHandler;

	private NativeMethods.FDI.PFNFREE fdiFreeMemHandler;

	private NativeMethods.FDI.PFNOPEN fdiOpenStreamHandler;

	private NativeMethods.FDI.PFNREAD fdiReadStreamHandler;

	private NativeMethods.FDI.PFNWRITE fdiWriteStreamHandler;

	private NativeMethods.FDI.PFNCLOSE fdiCloseStreamHandler;

	private NativeMethods.FDI.PFNSEEK fdiSeekStreamHandler;

	private ICabinetExtractStreamContext context;

	private IList<CabinetFileInfo> fileList;

	private int folderId;

	private Predicate<string> filter;

	private object innerLock = new object();

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public CabinetExtractor()
	{
		fdiAllocMemHandler = base.CabAllocMem;
		fdiFreeMemHandler = base.CabFreeMem;
		fdiOpenStreamHandler = base.CabOpenStream;
		fdiReadStreamHandler = base.CabReadStream;
		fdiWriteStreamHandler = base.CabWriteStream;
		fdiCloseStreamHandler = base.CabCloseStream;
		fdiSeekStreamHandler = base.CabSeekStream;
		fdiHandle = NativeMethods.FDI.Create(fdiAllocMemHandler, fdiFreeMemHandler, fdiOpenStreamHandler, fdiReadStreamHandler, fdiWriteStreamHandler, fdiCloseStreamHandler, fdiSeekStreamHandler, 1, base.ErfHandle.AddrOfPinnedObject());
		if (base.Erf.Error)
		{
			int oper = base.Erf.Oper;
			int type = base.Erf.Type;
			base.ErfHandle.Free();
			throw new CabinetException(oper, type, CabinetException.GetErrorMessage(oper, type, extracting: true));
		}
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public bool IsCabinet(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		lock (innerLock)
		{
			short id;
			int cabFolderCount;
			int fileCount;
			return IsCabinet(stream, out id, out cabFolderCount, out fileCount);
		}
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public long FindCabinetOffset(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		lock (innerLock)
		{
			long num = 4L;
			long length = stream.Length;
			for (long num2 = 0L; num2 < length; num2 = checked(num2 + num))
			{
				stream.Seek(num2, SeekOrigin.Begin);
				if (IsCabinet(stream, out var _, out var _, out var _))
				{
					return num2;
				}
			}
			return -1L;
		}
	}

	public IList<CabinetFileInfo> GetFileInfo(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		return GetFileInfo(new BasicExtractStreamContext(stream), chain: false, null);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public IList<CabinetFileInfo> GetFileInfo(ICabinetExtractStreamContext streamContext, bool chain, Predicate<string> fileFilter)
	{
		if (streamContext == null)
		{
			throw new ArgumentNullException("streamContext");
		}
		lock (innerLock)
		{
			context = streamContext;
			filter = fileFilter;
			base.NextCabinetName = string.Empty;
			fileList = new List<CabinetFileInfo>();
			short num = 0;
			while ((chain || num == 0) && base.NextCabinetName != null)
			{
				base.Erf.Clear();
				base.CabNumbers[base.NextCabinetName] = num;
				NativeMethods.FDI.Copy(fdiHandle, base.NextCabinetName, string.Empty, 0, CabListNotify, IntPtr.Zero, IntPtr.Zero);
				CheckError();
				num = checked((short)(num + 1));
			}
			IList<CabinetFileInfo> result = fileList;
			fileList = null;
			return result;
		}
	}

	public IList<string> GetFiles(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		return GetFiles(new BasicExtractStreamContext(stream), chain: false, null);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public IList<string> GetFiles(ICabinetExtractStreamContext streamContext, bool chain, Predicate<string> fileFilter)
	{
		if (streamContext == null)
		{
			throw new ArgumentNullException("streamContext");
		}
		IList<CabinetFileInfo> fileInfo = GetFileInfo(streamContext, chain, fileFilter);
		IList<string> list = new List<string>(fileInfo.Count);
		for (int i = 0; i < fileInfo.Count; i = checked(i + 1))
		{
			list.Add(fileInfo[i].Name);
		}
		return list;
	}

	public Stream Extract(Stream stream, string path)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		BasicExtractStreamContext basicExtractStreamContext = new BasicExtractStreamContext(stream);
		Extract(basicExtractStreamContext, chain: false, (string match) => string.Compare(match, path, ignoreCase: true, CultureInfo.InvariantCulture) == 0);
		Stream stream2 = basicExtractStreamContext.FileStream;
		if (stream2 != null)
		{
			stream2.Position = 0L;
		}
		return stream2;
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public void Extract(ICabinetExtractStreamContext streamContext, bool chain, Predicate<string> fileFilter)
	{
		if (streamContext == null)
		{
			throw new ArgumentNullException("streamContext");
		}
		checked
		{
			lock (innerLock)
			{
				try
				{
					IList<CabinetFileInfo> list = null;
					bool flag = base.SuppressProgressEvents;
					try
					{
						base.SuppressProgressEvents = true;
						list = GetFileInfo(streamContext, chain, fileFilter);
					}
					finally
					{
						base.SuppressProgressEvents = flag;
					}
					base.ProgressData = new CabinetProgressEventArgs();
					if (list != null)
					{
						base.ProgressData.TotalFiles = list.Count;
						for (int i = 0; i < list.Count; i++)
						{
							base.ProgressData.TotalFileBytes += list[i].Length;
							if (list[i].EndCabinetNumber >= base.ProgressData.TotalCabinets)
							{
								int num = list[i].EndCabinetNumber + 1;
								base.ProgressData.TotalCabinets = (short)num;
							}
						}
					}
					context = streamContext;
					fileList = null;
					base.NextCabinetName = string.Empty;
					folderId = -1;
					base.ProgressData.CurrentFileNumber = -1;
					short num2 = 0;
					while ((chain || num2 == 0) && base.NextCabinetName != null)
					{
						base.Erf.Clear();
						base.CabNumbers[base.NextCabinetName] = num2;
						NativeMethods.FDI.Copy(fdiHandle, base.NextCabinetName, string.Empty, 0, CabExtractNotify, IntPtr.Zero, IntPtr.Zero);
						CheckError();
						num2++;
					}
				}
				finally
				{
					if (base.CabStream != null)
					{
						context.CloseCabinetReadStream(base.ProgressData.CurrentCabinetNumber, base.ProgressData.CurrentCabinetName, base.CabStream);
						base.CabStream = null;
					}
					if (base.FileStream != null)
					{
						context.CloseFileWriteStream(base.ProgressData.CurrentFileName, base.FileStream, FileAttributes.Normal, DateTime.Now);
						base.FileStream = null;
					}
					context = null;
				}
			}
		}
	}

	internal override int CabOpenStreamEx(string path, int openFlags, int shareMode, out int err, IntPtr pv)
	{
		checked
		{
			if (base.CabNumbers.ContainsKey(path))
			{
				Stream stream = base.CabStream;
				if (stream == null)
				{
					int num = base.CabNumbers[path];
					stream = context.OpenCabinetReadStream(num, path);
					if (stream == null)
					{
						throw new FileNotFoundException(string.Format(CultureInfo.InvariantCulture, "Cabinet {0} not provided.", new object[1] { num }));
					}
					base.ProgressData.CurrentCabinetName = path;
					base.ProgressData.CurrentCabinetNumber = num;
					if (base.ProgressData.TotalCabinets <= base.ProgressData.CurrentCabinetNumber)
					{
						int num2 = base.ProgressData.CurrentCabinetNumber + 1;
						base.ProgressData.TotalCabinets = (short)num2;
					}
					base.ProgressData.CurrentCabinetTotalBytes = stream.Length;
					base.ProgressData.CurrentCabinetBytesProcessed = 0L;
					if (folderId != -3)
					{
						base.ProgressData.ProgressType = CabinetProgressType.StartCab;
						OnProgress();
					}
					base.CabStream = stream;
				}
				path = "%%CAB%%";
			}
			return base.CabOpenStreamEx(path, openFlags, shareMode, out err, pv);
		}
	}

	internal override int CabReadStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
	{
		int result = base.CabReadStreamEx(streamHandle, memory, cb, out err, pv);
		checked
		{
			if (err == 0 && base.CabStream != null && fileList == null)
			{
				Stream stream = base.StreamHandles[streamHandle];
				if (DuplicateStream.OriginalStream(stream) == DuplicateStream.OriginalStream(base.CabStream))
				{
					base.ProgressData.CurrentCabinetBytesProcessed += cb;
					if (base.ProgressData.CurrentCabinetBytesProcessed > base.ProgressData.CurrentCabinetTotalBytes)
					{
						base.ProgressData.CurrentCabinetBytesProcessed = base.ProgressData.CurrentCabinetTotalBytes;
					}
				}
			}
			return result;
		}
	}

	internal override int CabWriteStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
	{
		int num = base.CabWriteStreamEx(streamHandle, memory, cb, out err, pv);
		checked
		{
			if (num > 0 && err == 0)
			{
				base.ProgressData.CurrentFileBytesProcessed += cb;
				base.ProgressData.FileBytesProcessed += cb;
				base.ProgressData.ProgressType = CabinetProgressType.PartialFile;
				OnProgress();
			}
			return num;
		}
	}

	internal override int CabCloseStreamEx(int streamHandle, out int err, IntPtr pv)
	{
		Stream stream = DuplicateStream.OriginalStream(base.StreamHandles[streamHandle]);
		if (stream == DuplicateStream.OriginalStream(base.CabStream))
		{
			if (fileList == null && folderId >= 0)
			{
				base.ProgressData.ProgressType = CabinetProgressType.FinishFolder;
				OnProgress();
			}
			if (folderId != -3)
			{
				base.ProgressData.ProgressType = CabinetProgressType.FinishCab;
				OnProgress();
			}
			context.CloseCabinetReadStream(base.ProgressData.CurrentCabinetNumber, base.ProgressData.CurrentCabinetName, stream);
			base.ProgressData.CurrentCabinetName = base.NextCabinetName;
			CabinetProgressEventArgs e = base.ProgressData;
			long currentCabinetBytesProcessed = (base.ProgressData.CurrentCabinetTotalBytes = 0L);
			e.CurrentCabinetBytesProcessed = currentCabinetBytesProcessed;
			base.CabStream = null;
		}
		return base.CabCloseStreamEx(streamHandle, out err, pv);
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && fdiHandle != null)
			{
				fdiHandle.Dispose();
				fdiHandle = null;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private static string GetFileName(NativeMethods.FDI.NOTIFICATION notification)
	{
		Encoding encoding = (((notification.attribs & 0x80) != 0) ? Encoding.UTF8 : Encoding.Default);
		int i;
		for (i = 0; Marshal.ReadByte(notification.psz1, i) != 0; i = checked(i + 1))
		{
		}
		byte[] array = new byte[i];
		Marshal.Copy(notification.psz1, array, 0, i);
		return encoding.GetString(array);
	}

	private bool IsCabinet(Stream cabStream, out short id, out int cabFolderCount, out int fileCount)
	{
		int num = base.StreamHandles.AllocHandle(cabStream);
		try
		{
			base.Erf.Clear();
			NativeMethods.FDI.CABINFO pfdici;
			bool result = 0 != NativeMethods.FDI.IsCabinet(fdiHandle, num, out pfdici);
			if (base.Erf.Error)
			{
				if (base.Erf.Oper != 3)
				{
					throw new CabinetException(base.Erf.Oper, base.Erf.Type, CabinetException.GetErrorMessage(base.Erf.Oper, base.Erf.Type, extracting: true));
				}
				result = false;
			}
			id = pfdici.setID;
			cabFolderCount = pfdici.cFolders;
			fileCount = pfdici.cFiles;
			return result;
		}
		finally
		{
			base.StreamHandles.FreeHandle(num);
		}
	}

	private int CabListNotify(NativeMethods.FDI.NOTIFICATIONTYPE notificationType, NativeMethods.FDI.NOTIFICATION notification)
	{
		checked
		{
			switch (notificationType)
			{
			case NativeMethods.FDI.NOTIFICATIONTYPE.CABINET_INFO:
			{
				string text = Marshal.PtrToStringAnsi(notification.psz1);
				base.NextCabinetName = ((text.Length != 0) ? text : null);
				return 0;
			}
			case NativeMethods.FDI.NOTIFICATIONTYPE.PARTIAL_FILE:
				if (fileList.Count > 0)
				{
					fileList[fileList.Count - 1].EndCabinetNumber = base.ProgressData.CurrentCabinetNumber;
				}
				return 0;
			case NativeMethods.FDI.NOTIFICATIONTYPE.COPY_FILE:
			{
				string fileName = GetFileName(notification);
				if ((filter == null || filter(fileName)) && fileList != null)
				{
					FileAttributes fileAttributes = unchecked((FileAttributes)(notification.attribs & 0x27));
					if (fileAttributes == (FileAttributes)0)
					{
						fileAttributes = FileAttributes.Normal;
					}
					NativeMethods.FDI.CabDateAndTimeToDateTime(notification.date, notification.time, out var dateTime);
					long length = notification.cb;
					CabinetFileInfo item = new CabinetFileInfo(Path.GetFileName(fileName), Path.GetDirectoryName(fileName), notification.iFolder, notification.iCabinet, notification.iCabinet, fileAttributes, dateTime, length);
					fileList.Add(item);
					base.ProgressData.CurrentFileNumber = fileList.Count - 1;
					base.ProgressData.FileBytesProcessed += notification.cb;
				}
				base.ProgressData.TotalFiles++;
				base.ProgressData.TotalFileBytes += notification.cb;
				return 0;
			}
			default:
				return 0;
			}
		}
	}

	private int CabExtractNotify(NativeMethods.FDI.NOTIFICATIONTYPE notificationType, NativeMethods.FDI.NOTIFICATION notification)
	{
		switch (notificationType)
		{
		case NativeMethods.FDI.NOTIFICATIONTYPE.CABINET_INFO:
			if (base.NextCabinetName != null && base.NextCabinetName.StartsWith("?", StringComparison.Ordinal))
			{
				base.NextCabinetName = base.NextCabinetName.Substring(1);
			}
			else
			{
				string text = Marshal.PtrToStringAnsi(notification.psz1);
				base.NextCabinetName = ((text.Length != 0) ? text : null);
			}
			return 0;
		case NativeMethods.FDI.NOTIFICATIONTYPE.NEXT_CABINET:
		{
			string key = Marshal.PtrToStringAnsi(notification.psz1);
			base.CabNumbers[key] = notification.iCabinet;
			base.NextCabinetName = "?" + base.NextCabinetName;
			return 0;
		}
		case NativeMethods.FDI.NOTIFICATIONTYPE.COPY_FILE:
			return CabExtractCopyFile(notification);
		case NativeMethods.FDI.NOTIFICATIONTYPE.CLOSE_FILE_INFO:
			return CabExtractCloseFile(notification);
		default:
			return 0;
		}
	}

	private int CabExtractCopyFile(NativeMethods.FDI.NOTIFICATION notification)
	{
		checked
		{
			if (notification.iFolder != folderId)
			{
				if (notification.iFolder != -3)
				{
					if (folderId != -1)
					{
						base.ProgressData.ProgressType = CabinetProgressType.FinishFolder;
						OnProgress();
						base.ProgressData.CurrentFolderNumber++;
					}
					base.ProgressData.ProgressType = CabinetProgressType.StartFolder;
					OnProgress();
				}
				folderId = notification.iFolder;
			}
			string fileName = GetFileName(notification);
			if (filter == null || filter(fileName))
			{
				base.ProgressData.CurrentFileNumber++;
				base.ProgressData.CurrentFileName = fileName;
				base.ProgressData.CurrentFileBytesProcessed = 0L;
				base.ProgressData.CurrentFileTotalBytes = notification.cb;
				base.ProgressData.ProgressType = CabinetProgressType.StartFile;
				OnProgress();
				NativeMethods.FDI.CabDateAndTimeToDateTime(notification.date, notification.time, out var dateTime);
				Stream stream = context.OpenFileWriteStream(fileName, notification.cb, dateTime);
				if (stream != null)
				{
					base.FileStream = stream;
					return base.StreamHandles.AllocHandle(stream);
				}
				base.ProgressData.FileBytesProcessed += notification.cb;
				base.ProgressData.ProgressType = CabinetProgressType.FinishFile;
				OnProgress();
				base.ProgressData.CurrentFileName = null;
			}
			return 0;
		}
	}

	private int CabExtractCloseFile(NativeMethods.FDI.NOTIFICATION notification)
	{
		Stream stream = base.StreamHandles[notification.hf];
		base.StreamHandles.FreeHandle(notification.hf);
		string fileName = GetFileName(notification);
		FileAttributes fileAttributes = (FileAttributes)(notification.attribs & 0x27);
		if (fileAttributes == (FileAttributes)0)
		{
			fileAttributes = FileAttributes.Normal;
		}
		NativeMethods.FDI.CabDateAndTimeToDateTime(notification.date, notification.time, out var dateTime);
		stream.Flush();
		context.CloseFileWriteStream(fileName, stream, fileAttributes, dateTime);
		base.FileStream = null;
		checked
		{
			long num = base.ProgressData.CurrentFileTotalBytes - base.ProgressData.CurrentFileBytesProcessed;
			base.ProgressData.CurrentFileBytesProcessed += num;
			base.ProgressData.FileBytesProcessed += num;
			base.ProgressData.ProgressType = CabinetProgressType.FinishFile;
			OnProgress();
			base.ProgressData.CurrentFileName = null;
			return 1;
		}
	}

	private void CheckError()
	{
		if (base.Erf.Error)
		{
			throw new CabinetException(base.Erf.Oper, base.Erf.Type, CabinetException.GetErrorMessage(base.Erf.Oper, base.Erf.Type, extracting: true));
		}
	}
}
