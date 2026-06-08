using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.Office.Server.Cabinet;

internal class CabinetCreator : CabinetEngine
{
	private const string TempStreamName = "%%TEMP%%";

	private NativeMethods.FCI.Handle fciHandle;

	private NativeMethods.FCI.PFNALLOC fciAllocMemHandler;

	private NativeMethods.FCI.PFNFREE fciFreeMemHandler;

	private NativeMethods.FCI.PFNOPEN fciOpenStreamHandler;

	private NativeMethods.FCI.PFNREAD fciReadStreamHandler;

	private NativeMethods.FCI.PFNWRITE fciWriteStreamHandler;

	private NativeMethods.FCI.PFNCLOSE fciCloseStreamHandler;

	private NativeMethods.FCI.PFNSEEK fciSeekStreamHandler;

	private NativeMethods.FCI.PFNFILEPLACED fciFilePlacedHandler;

	private NativeMethods.FCI.PFNDELETE fciDeleteFileHandler;

	private NativeMethods.FCI.PFNGETTEMPFILE fciGetTempFileHandler;

	private ICabinetCreateStreamContext context;

	private FileAttributes fileAttributes;

	private DateTime fileLastWriteTime;

	private int maxCabBytes;

	private long totalFolderBytesProcessedInCurrentCab;

	private CabinetCompressionLevel compressionLevel;

	private bool dontUseTempFiles;

	private IList<Stream> tempStreams;

	private object innerLock = new object();

	public bool UseTempFiles
	{
		get
		{
			return !dontUseTempFiles;
		}
		set
		{
			dontUseTempFiles = !value;
		}
	}

	public CabinetCompressionLevel CompressionLevel
	{
		get
		{
			return compressionLevel;
		}
		set
		{
			compressionLevel = value;
		}
	}

	public CabinetCreator()
	{
		fciAllocMemHandler = base.CabAllocMem;
		fciFreeMemHandler = base.CabFreeMem;
		fciOpenStreamHandler = CabOpenStreamEx;
		fciReadStreamHandler = CabReadStreamEx;
		fciWriteStreamHandler = CabWriteStreamEx;
		fciCloseStreamHandler = CabCloseStreamEx;
		fciSeekStreamHandler = CabSeekStreamEx;
		fciFilePlacedHandler = CabFilePlaced;
		fciDeleteFileHandler = CabDeleteFile;
		fciGetTempFileHandler = CabGetTempFile;
		tempStreams = new List<Stream>();
		compressionLevel = CabinetCompressionLevel.Normal;
	}

	public void Create(ICabinetCreateStreamContext streamContext, IList<string> files)
	{
		if (streamContext == null)
		{
			throw new ArgumentNullException("streamContext");
		}
		if (files == null)
		{
			throw new ArgumentNullException("files");
		}
		Create(streamContext, new IList<string>[1] { files }, 0L, 0L);
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	public void Create(ICabinetCreateStreamContext streamContext, IList<string>[] foldersAndFiles, long maxCabSize, long maxFolderSize)
	{
		if (streamContext == null)
		{
			throw new ArgumentNullException("streamContext");
		}
		if (foldersAndFiles == null)
		{
			throw new ArgumentNullException("foldersAndFiles");
		}
		checked
		{
			lock (innerLock)
			{
				try
				{
					context = streamContext;
					NativeMethods.FCI.CCAB cCAB = new NativeMethods.FCI.CCAB();
					if (maxCabSize > 0 && maxCabSize < cCAB.cb)
					{
						cCAB.cb = Math.Max(32768, (int)maxCabSize);
					}
					if (maxFolderSize > 0 && maxFolderSize < cCAB.cbFolderThresh)
					{
						cCAB.cbFolderThresh = (int)maxFolderSize;
					}
					maxCabBytes = cCAB.cb;
					cCAB.szCab = context.GetCabinetName(0);
					if (cCAB.szCab == null)
					{
						throw new FileNotFoundException(string.Format(CultureInfo.InvariantCulture, "Cabinet {0} not provided.", new object[1] { 0 }));
					}
					cCAB.setID = (short)new Random().Next(-32768, 32768);
					base.CabNumbers[cCAB.szCab] = 0;
					base.ProgressData.CurrentCabinetName = cCAB.szCab;
					base.ProgressData.TotalCabinets = 1;
					base.CabStream = null;
					base.Erf.Clear();
					fciHandle = NativeMethods.FCI.Create(base.ErfHandle.AddrOfPinnedObject(), fciFilePlacedHandler, fciAllocMemHandler, fciFreeMemHandler, fciOpenStreamHandler, fciReadStreamHandler, fciWriteStreamHandler, fciCloseStreamHandler, fciSeekStreamHandler, fciDeleteFileHandler, fciGetTempFileHandler, cCAB, IntPtr.Zero);
					CheckError();
					using (fciHandle)
					{
						foreach (IList<string> list in foldersAndFiles)
						{
							for (int j = 0; j < list.Count; j++)
							{
								FileAttributes attributes;
								DateTime lastWriteTime;
								Stream stream = context.OpenFileReadStream(list[j], out attributes, out lastWriteTime);
								if (stream != null)
								{
									base.ProgressData.TotalFileBytes += stream.Length;
									base.ProgressData.TotalFiles++;
									context.CloseFileReadStream(list[j], stream);
								}
							}
						}
						for (int k = 0; k < foldersAndFiles.Length; k++)
						{
							IList<string> list2 = foldersAndFiles[k];
							for (int l = 0; l < list2.Count; l++)
							{
								FileAttributes attributes2;
								DateTime lastWriteTime2;
								Stream stream2 = context.OpenFileReadStream(list2[l], out attributes2, out lastWriteTime2);
								if (stream2 == null)
								{
									continue;
								}
								if (base.ProgressData.CurrentFolderTotalBytes > 0)
								{
									base.ProgressData.CurrentFolderBytesProcessed = base.ProgressData.CurrentFolderTotalBytes;
									base.ProgressData.ProgressType = CabinetProgressType.FinishFolder;
									OnProgress();
									base.ProgressData.CurrentFolderBytesProcessed = 0L;
									base.ProgressData.CurrentFolderTotalBytes = 0L;
									if (k != 0 || l != 0)
									{
										base.ProgressData.CurrentFolderNumber++;
									}
								}
								base.ProgressData.CurrentFileName = list2[l];
								if (k != 0 || l != 0)
								{
									base.ProgressData.CurrentFileNumber++;
								}
								base.ProgressData.CurrentFileTotalBytes = stream2.Length;
								base.ProgressData.CurrentFileBytesProcessed = 0L;
								base.ProgressData.ProgressType = CabinetProgressType.StartFile;
								OnProgress();
								AddFile(list2[l], stream2, attributes2, lastWriteTime2, execute: false, compressionLevel);
							}
							FlushFolder();
						}
						FlushCabinet();
					}
					fciHandle = null;
				}
				finally
				{
					if (base.CabStream != null)
					{
						context.CloseCabinetWriteStream(base.ProgressData.CurrentCabinetNumber, base.ProgressData.CurrentCabinetName, base.CabStream);
						base.CabStream = null;
					}
					if (base.FileStream != null)
					{
						context.CloseFileReadStream(base.ProgressData.CurrentFileName, base.FileStream);
						base.FileStream = null;
					}
					context = null;
				}
			}
		}
	}

	internal override int CabOpenStreamEx(string path, int openFlags, int shareMode, out int err, IntPtr pv)
	{
		if (base.CabNumbers.ContainsKey(path))
		{
			Stream stream = base.CabStream;
			if (stream == null)
			{
				int num = base.CabNumbers[path];
				if (base.ProgressData.CurrentFolderTotalBytes > 0)
				{
					base.ProgressData.CurrentFolderBytesProcessed = base.ProgressData.CurrentFolderTotalBytes;
					base.ProgressData.ProgressType = CabinetProgressType.FinishFolder;
					OnProgress();
					CabinetProgressEventArgs e = base.ProgressData;
					long currentFolderBytesProcessed = (base.ProgressData.CurrentFolderTotalBytes = 0L);
					e.CurrentFolderBytesProcessed = currentFolderBytesProcessed;
				}
				stream = context.OpenCabinetWriteStream(num, path);
				if (stream == null)
				{
					throw new FileNotFoundException(string.Format(CultureInfo.InvariantCulture, "Cabinet {0} not provided.", new object[1] { num }));
				}
				base.ProgressData.CurrentCabinetName = path;
				base.ProgressData.CurrentCabinetTotalBytes = Math.Min(totalFolderBytesProcessedInCurrentCab, maxCabBytes);
				base.ProgressData.CurrentCabinetBytesProcessed = 0L;
				base.ProgressData.ProgressType = CabinetProgressType.StartCab;
				OnProgress();
				base.CabStream = stream;
			}
			path = "%%CAB%%";
		}
		else
		{
			if (path == "%%TEMP%%")
			{
				Stream stream2 = new MemoryStream();
				tempStreams.Add(stream2);
				int result = base.StreamHandles.AllocHandle(stream2);
				err = 0;
				return result;
			}
			if (path != "%%CAB%%")
			{
				path = Path.Combine(Path.GetTempPath(), path);
				Stream stream3 = new FileStream(path, FileMode.Open, FileAccess.ReadWrite);
				tempStreams.Add(stream3);
				stream3 = new DuplicateStream(stream3);
				int result2 = base.StreamHandles.AllocHandle(stream3);
				err = 0;
				return result2;
			}
		}
		return base.CabOpenStreamEx(path, openFlags, shareMode, out err, pv);
	}

	internal override int CabWriteStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
	{
		int num = base.CabWriteStreamEx(streamHandle, memory, cb, out err, pv);
		checked
		{
			if (num > 0 && err == 0)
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
			return num;
		}
	}

	internal override int CabCloseStreamEx(int streamHandle, out int err, IntPtr pv)
	{
		Stream stream = DuplicateStream.OriginalStream(base.StreamHandles[streamHandle]);
		checked
		{
			if (stream == DuplicateStream.OriginalStream(base.FileStream))
			{
				context.CloseFileReadStream(base.ProgressData.CurrentFileName, stream);
				base.FileStream = null;
				long num = base.ProgressData.CurrentFileTotalBytes - base.ProgressData.CurrentFileBytesProcessed;
				base.ProgressData.CurrentFileBytesProcessed += num;
				base.ProgressData.FileBytesProcessed += num;
				base.ProgressData.ProgressType = CabinetProgressType.FinishFile;
				OnProgress();
				base.ProgressData.CurrentFileTotalBytes = 0L;
				base.ProgressData.CurrentFileBytesProcessed = 0L;
				base.ProgressData.CurrentFileName = null;
			}
			else if (stream == DuplicateStream.OriginalStream(base.CabStream))
			{
				if (stream.CanWrite)
				{
					stream.Flush();
				}
				base.ProgressData.CurrentCabinetBytesProcessed = base.ProgressData.CurrentCabinetTotalBytes;
				base.ProgressData.ProgressType = CabinetProgressType.FinishCab;
				OnProgress();
				base.ProgressData.CurrentCabinetNumber++;
				base.ProgressData.TotalCabinets++;
				context.CloseCabinetWriteStream(base.ProgressData.CurrentCabinetNumber, base.ProgressData.CurrentCabinetName, stream);
				base.ProgressData.CurrentCabinetName = base.NextCabinetName;
				CabinetProgressEventArgs e = base.ProgressData;
				long currentCabinetBytesProcessed = (base.ProgressData.CurrentCabinetTotalBytes = 0L);
				e.CurrentCabinetBytesProcessed = currentCabinetBytesProcessed;
				totalFolderBytesProcessedInCurrentCab = 0L;
				base.CabStream = null;
			}
			else
			{
				stream.Close();
				tempStreams.Remove(stream);
			}
			return base.CabCloseStreamEx(streamHandle, out err, pv);
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && fciHandle != null)
			{
				fciHandle.Dispose();
				fciHandle = null;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private static NativeMethods.FCI.TCOMP GetCompressionType(CabinetCompressionLevel compLevel)
	{
		if (compLevel == CabinetCompressionLevel.MsZip)
		{
			return NativeMethods.FCI.TCOMP.TYPE_MSZIP;
		}
		if (compLevel <= CabinetCompressionLevel.None)
		{
			return NativeMethods.FCI.TCOMP.TYPE_NONE;
		}
		if (compLevel > CabinetCompressionLevel.Max)
		{
			compLevel = CabinetCompressionLevel.Max;
		}
		return (NativeMethods.FCI.TCOMP)checked((ushort)(3 | (3840 + (unchecked((int)checked(compLevel - 1)) << 8))));
	}

	private void AddFile(string name, Stream stream, FileAttributes attributes, DateTime lastWriteTime, bool execute, CabinetCompressionLevel compLevel)
	{
		base.FileStream = stream;
		fileAttributes = attributes & (FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Archive);
		fileLastWriteTime = lastWriteTime;
		base.ProgressData.CurrentFileName = name;
		NativeMethods.FCI.TCOMP compressionType = GetCompressionType(compLevel);
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			Encoding encoding = Encoding.ASCII;
			if (Encoding.UTF8.GetByteCount(name) > name.Length)
			{
				encoding = Encoding.UTF8;
				fileAttributes |= FileAttributes.Normal;
			}
			byte[] bytes = encoding.GetBytes(name);
			intPtr = Marshal.AllocHGlobal(checked(bytes.Length + 1));
			Marshal.Copy(bytes, 0, intPtr, bytes.Length);
			Marshal.WriteByte(intPtr, bytes.Length, 0);
			base.Erf.Clear();
			NativeMethods.FCI.AddFile(fciHandle, string.Empty, intPtr, execute, CabGetNextCabinet, CabCreateStatus, CabGetOpenInfo, compressionType);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		CheckError();
		base.FileStream = null;
		base.ProgressData.CurrentFileName = null;
	}

	private void FlushFolder()
	{
		base.Erf.Clear();
		NativeMethods.FCI.FlushFolder(fciHandle, CabGetNextCabinet, CabCreateStatus);
		CheckError();
	}

	private void FlushCabinet()
	{
		base.Erf.Clear();
		NativeMethods.FCI.FlushCabinet(fciHandle, fGetNextCab: false, CabGetNextCabinet, CabCreateStatus);
		CheckError();
	}

	private int CabGetOpenInfo(string path, out short date, out short time, out short attribs, out int err, IntPtr pv)
	{
		NativeMethods.FCI.DateTimeToCabDateAndTime(fileLastWriteTime, out date, out time);
		attribs = checked((short)fileAttributes);
		Stream stream = base.FileStream;
		base.FileStream = new DuplicateStream(stream);
		int result = base.StreamHandles.AllocHandle(stream);
		err = 0;
		return result;
	}

	private int CabFilePlaced(IntPtr pccab, string filePath, long fileSize, int continuation, IntPtr pv)
	{
		return 0;
	}

	private int CabGetNextCabinet(IntPtr pccab, uint prevCabSize, IntPtr pv)
	{
		NativeMethods.FCI.CCAB cCAB = new NativeMethods.FCI.CCAB();
		Marshal.PtrToStructure(pccab, (object)cCAB);
		cCAB.szDisk = string.Empty;
		cCAB.szCab = context.GetCabinetName(cCAB.iCab);
		base.CabNumbers[cCAB.szCab] = checked((short)cCAB.iCab);
		base.NextCabinetName = cCAB.szCab;
		Marshal.StructureToPtr((object)cCAB, pccab, fDeleteOld: false);
		return 1;
	}

	private int CabCreateStatus(NativeMethods.FCI.STATUS typeStatus, uint cb1, uint cb2, IntPtr pv)
	{
		checked
		{
			switch (typeStatus)
			{
			case NativeMethods.FCI.STATUS.FILE:
				if (cb2 != 0 && base.ProgressData.CurrentFileBytesProcessed < base.ProgressData.CurrentFileTotalBytes)
				{
					if (base.ProgressData.CurrentFileBytesProcessed + cb2 > base.ProgressData.CurrentFileTotalBytes)
					{
						cb2 = (uint)base.ProgressData.CurrentFileTotalBytes - (uint)base.ProgressData.CurrentFileBytesProcessed;
					}
					base.ProgressData.CurrentFileBytesProcessed += cb2;
					base.ProgressData.FileBytesProcessed += cb2;
					base.ProgressData.ProgressType = CabinetProgressType.PartialFile;
					OnProgress();
				}
				break;
			case NativeMethods.FCI.STATUS.FOLDER:
				if (cb1 == 0)
				{
					base.ProgressData.CurrentFolderBytesProcessed = cb1;
					base.ProgressData.CurrentFolderTotalBytes = cb2 - totalFolderBytesProcessedInCurrentCab;
					totalFolderBytesProcessedInCurrentCab = cb2;
					base.ProgressData.ProgressType = CabinetProgressType.StartFolder;
				}
				else if (base.ProgressData.CurrentFolderTotalBytes > 0)
				{
					base.ProgressData.CurrentFolderBytesProcessed = cb1;
					base.ProgressData.ProgressType = CabinetProgressType.PartialFolder;
				}
				else
				{
					base.ProgressData.ProgressType = CabinetProgressType.PartialCab;
				}
				OnProgress();
				break;
			}
			return 0;
		}
	}

	private int CabGetTempFile(IntPtr tempNamePtr, int tempNameSize, IntPtr pv)
	{
		string s = ((!dontUseTempFiles) ? Path.GetFileName(Path.GetTempFileName()) : "%%TEMP%%");
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		if (bytes.Length >= tempNameSize)
		{
			return -1;
		}
		Marshal.Copy(bytes, 0, tempNamePtr, bytes.Length);
		Marshal.WriteByte(tempNamePtr, bytes.Length, 0);
		return 1;
	}

	private int CabDeleteFile(string path, out int err, IntPtr pv)
	{
		try
		{
			if (path != "%%TEMP%%")
			{
				path = Path.Combine(Path.GetTempPath(), path);
				File.Delete(path);
			}
		}
		catch (IOException)
		{
		}
		err = 0;
		return 1;
	}

	private void CheckError()
	{
		if (base.Erf.Error)
		{
			throw new CabinetException(base.Erf.Oper, base.Erf.Type, CabinetException.GetErrorMessage(base.Erf.Oper, base.Erf.Type, extracting: false));
		}
	}
}
