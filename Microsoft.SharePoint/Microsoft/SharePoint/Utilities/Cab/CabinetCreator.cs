using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003518 RID: 13592
	internal class CabinetCreator : CabinetEngine
	{
		// Token: 0x0601FAA6 RID: 129702 RVA: 0x00AFB39C File Offset: 0x00AF959C
		internal CabinetCreator()
		{
			this.fciAllocMemHandler = new NativeMethods.FCI.PFNALLOC(base.CabAllocMem);
			this.fciFreeMemHandler = new NativeMethods.FCI.PFNFREE(base.CabFreeMem);
			this.fciOpenStreamHandler = new NativeMethods.FCI.PFNOPEN(this.CabOpenStreamEx);
			this.fciReadStreamHandler = new NativeMethods.FCI.PFNREAD(this.CabReadStreamEx);
			this.fciWriteStreamHandler = new NativeMethods.FCI.PFNWRITE(this.CabWriteStreamEx);
			this.fciCloseStreamHandler = new NativeMethods.FCI.PFNCLOSE(this.CabCloseStreamEx);
			this.fciSeekStreamHandler = new NativeMethods.FCI.PFNSEEK(this.CabSeekStreamEx);
			this.fciFilePlacedHandler = new NativeMethods.FCI.PFNFILEPLACED(this.CabFilePlaced);
			this.fciDeleteFileHandler = new NativeMethods.FCI.PFNDELETE(this.CabDeleteFile);
			this.fciGetTempFileHandler = new NativeMethods.FCI.PFNGETTEMPFILE(this.CabGetTempFile);
			this.tempStreams = new List<Stream>();
			this.compressionLevel = CabinetCompressionLevel.MsZip;
		}

		// Token: 0x1700A2EE RID: 41710
		// (get) Token: 0x0601FAA7 RID: 129703 RVA: 0x00AFB490 File Offset: 0x00AF9690
		// (set) Token: 0x0601FAA8 RID: 129704 RVA: 0x00AFB49B File Offset: 0x00AF969B
		internal bool UseTempFiles
		{
			get
			{
				return !this.dontUseTempFiles;
			}
			set
			{
				this.dontUseTempFiles = !value;
			}
		}

		// Token: 0x1700A2EF RID: 41711
		// (get) Token: 0x0601FAA9 RID: 129705 RVA: 0x00AFB4A7 File Offset: 0x00AF96A7
		// (set) Token: 0x0601FAAA RID: 129706 RVA: 0x00AFB4AF File Offset: 0x00AF96AF
		internal CabinetCompressionLevel CompressionLevel
		{
			get
			{
				return this.compressionLevel;
			}
			set
			{
				this.compressionLevel = value;
			}
		}

		// Token: 0x0601FAAB RID: 129707 RVA: 0x00AFB4B8 File Offset: 0x00AF96B8
		internal void Create(ICabinetCreateStreamContext streamContext, IList<string> files)
		{
			if (streamContext == null)
			{
				throw new ArgumentNullException("streamContext");
			}
			if (files == null)
			{
				throw new ArgumentNullException("files");
			}
			this.Create(streamContext, new IList<string>[] { files }, 0L, 0L);
		}

		// Token: 0x0601FAAC RID: 129708 RVA: 0x00AFB4F8 File Offset: 0x00AF96F8
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		internal void Create(ICabinetCreateStreamContext streamContext, IList<string>[] foldersAndFiles, long maxCabSize, long maxFolderSize)
		{
			if (streamContext == null)
			{
				throw new ArgumentNullException("streamContext");
			}
			if (foldersAndFiles == null)
			{
				throw new ArgumentNullException("foldersAndFiles");
			}
			lock (this.innerLock)
			{
				try
				{
					this.context = streamContext;
					NativeMethods.FCI.CCAB ccab = new NativeMethods.FCI.CCAB();
					if (maxCabSize > 0L && maxCabSize < (long)ccab.cb)
					{
						ccab.cb = Math.Max(32768, (int)maxCabSize);
					}
					if (maxFolderSize > 0L && maxFolderSize < (long)ccab.cbFolderThresh)
					{
						ccab.cbFolderThresh = (int)maxFolderSize;
					}
					this.maxCabBytes = ccab.cb;
					ccab.szCab = this.context.GetCabinetName(0);
					if (ccab.szCab == null)
					{
						throw new FileNotFoundException(string.Format(CultureInfo.InvariantCulture, "Cabinet {0} not provided.", new object[] { 0 }));
					}
					ccab.setID = (short)new Random().Next(-32768, 32768);
					base.CabNumbers[ccab.szCab] = 0;
					base.ProgressData.CurrentCabinetName = ccab.szCab;
					base.ProgressData.TotalCabinets = 1;
					base.CabStream = null;
					base.Erf.Clear();
					this.fciHandle = NativeMethods.FCI.Create(base.ErfHandle.AddrOfPinnedObject(), this.fciFilePlacedHandler, this.fciAllocMemHandler, this.fciFreeMemHandler, this.fciOpenStreamHandler, this.fciReadStreamHandler, this.fciWriteStreamHandler, this.fciCloseStreamHandler, this.fciSeekStreamHandler, this.fciDeleteFileHandler, this.fciGetTempFileHandler, ccab, IntPtr.Zero);
					this.CheckError();
					foreach (IList<string> list in foldersAndFiles)
					{
						for (int j = 0; j < list.Count; j++)
						{
							FileAttributes fileAttributes;
							DateTime dateTime;
							Stream stream = this.context.OpenFileReadStream(list[j], out fileAttributes, out dateTime);
							if (stream != null)
							{
								base.ProgressData.TotalFileBytes += stream.Length;
								base.ProgressData.TotalFiles++;
								this.context.CloseFileReadStream(list[j], stream);
							}
						}
					}
					for (int k = 0; k < foldersAndFiles.Length; k++)
					{
						IList<string> list2 = foldersAndFiles[k];
						for (int l = 0; l < list2.Count; l++)
						{
							FileAttributes fileAttributes2;
							DateTime dateTime2;
							Stream stream2 = this.context.OpenFileReadStream(list2[l], out fileAttributes2, out dateTime2);
							if (stream2 != null)
							{
								if (base.ProgressData.CurrentFolderTotalBytes > 0L)
								{
									base.ProgressData.CurrentFolderBytesProcessed = base.ProgressData.CurrentFolderTotalBytes;
									base.ProgressData.ProgressType = CabinetProgressType.FinishFolder;
									base.OnProgress();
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
								base.OnProgress();
								this.AddFile(list2[l], stream2, fileAttributes2, dateTime2, false, this.compressionLevel);
							}
						}
						this.FlushFolder();
					}
					this.FlushCabinet();
				}
				finally
				{
					this.DisposeFciHandle();
					if (base.CabStream != null)
					{
						this.context.CloseCabinetWriteStream(base.ProgressData.CurrentCabinetNumber, base.ProgressData.CurrentCabinetName, base.CabStream);
						base.CabStream = null;
					}
					if (base.FileStream != null)
					{
						this.context.CloseFileReadStream(base.ProgressData.CurrentFileName, base.FileStream);
						base.FileStream = null;
					}
					this.context = null;
				}
			}
		}

		// Token: 0x0601FAAD RID: 129709 RVA: 0x00AFB90C File Offset: 0x00AF9B0C
		internal override int CabOpenStreamEx(string path, int openFlags, int shareMode, out int err, IntPtr pv)
		{
			if (base.CabNumbers.ContainsKey(path))
			{
				if (base.CabStream == null)
				{
					int num = base.CabNumbers[path];
					if (base.ProgressData.CurrentFolderTotalBytes > 0L)
					{
						base.ProgressData.CurrentFolderBytesProcessed = base.ProgressData.CurrentFolderTotalBytes;
						base.ProgressData.ProgressType = CabinetProgressType.FinishFolder;
						base.OnProgress();
						base.ProgressData.CurrentFolderBytesProcessed = (base.ProgressData.CurrentFolderTotalBytes = 0L);
					}
					Stream stream = this.context.OpenCabinetWriteStream(num, path);
					if (stream == null)
					{
						throw new FileNotFoundException(string.Format(CultureInfo.InvariantCulture, "Cabinet {0} not provided.", new object[] { num }));
					}
					base.ProgressData.CurrentCabinetName = path;
					base.ProgressData.CurrentCabinetTotalBytes = Math.Min(this.totalFolderBytesProcessedInCurrentCab, (long)this.maxCabBytes);
					base.ProgressData.CurrentCabinetBytesProcessed = 0L;
					base.ProgressData.ProgressType = CabinetProgressType.StartCab;
					base.OnProgress();
					base.CabStream = stream;
				}
				path = "%%CAB%%";
			}
			else
			{
				if (path == "%%TEMP%%")
				{
					Stream stream2 = new MemoryStream();
					this.tempStreams.Add(stream2);
					int num2 = base.StreamHandles.AllocHandle(stream2);
					err = 0;
					return num2;
				}
				if (path != "%%CAB%%")
				{
					path = Path.Combine(Path.GetTempPath(), path);
					Stream stream3 = new FileStream(path, FileMode.Open, FileAccess.ReadWrite);
					this.tempStreams.Add(stream3);
					stream3 = new DuplicateStream(stream3);
					int num3 = base.StreamHandles.AllocHandle(stream3);
					err = 0;
					return num3;
				}
			}
			return base.CabOpenStreamEx(path, openFlags, shareMode, out err, pv);
		}

		// Token: 0x0601FAAE RID: 129710 RVA: 0x00AFBABC File Offset: 0x00AF9CBC
		internal override int CabWriteStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
		{
			int num = base.CabWriteStreamEx(streamHandle, memory, cb, out err, pv);
			if (num > 0 && err == 0)
			{
				Stream stream = base.StreamHandles[streamHandle];
				if (DuplicateStream.OriginalStream(stream) == DuplicateStream.OriginalStream(base.CabStream))
				{
					base.ProgressData.CurrentCabinetBytesProcessed += (long)cb;
					if (base.ProgressData.CurrentCabinetBytesProcessed > base.ProgressData.CurrentCabinetTotalBytes)
					{
						base.ProgressData.CurrentCabinetBytesProcessed = base.ProgressData.CurrentCabinetTotalBytes;
					}
				}
			}
			return num;
		}

		// Token: 0x0601FAAF RID: 129711 RVA: 0x00AFBB44 File Offset: 0x00AF9D44
		internal override int CabCloseStreamEx(int streamHandle, out int err, IntPtr pv)
		{
			Stream stream = DuplicateStream.OriginalStream(base.StreamHandles[streamHandle]);
			if (stream == DuplicateStream.OriginalStream(base.FileStream))
			{
				this.context.CloseFileReadStream(base.ProgressData.CurrentFileName, stream);
				base.FileStream = null;
				long num = base.ProgressData.CurrentFileTotalBytes - base.ProgressData.CurrentFileBytesProcessed;
				base.ProgressData.CurrentFileBytesProcessed += num;
				base.ProgressData.FileBytesProcessed += num;
				base.ProgressData.ProgressType = CabinetProgressType.FinishFile;
				base.OnProgress();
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
				base.OnProgress();
				base.ProgressData.CurrentCabinetNumber++;
				base.ProgressData.TotalCabinets++;
				this.context.CloseCabinetWriteStream(base.ProgressData.CurrentCabinetNumber, base.ProgressData.CurrentCabinetName, stream);
				base.ProgressData.CurrentCabinetName = base.NextCabinetName;
				base.ProgressData.CurrentCabinetBytesProcessed = (base.ProgressData.CurrentCabinetTotalBytes = 0L);
				this.totalFolderBytesProcessedInCurrentCab = 0L;
				base.CabStream = null;
			}
			else
			{
				stream.Close();
				this.tempStreams.Remove(stream);
			}
			return base.CabCloseStreamEx(streamHandle, out err, pv);
		}

		// Token: 0x0601FAB0 RID: 129712 RVA: 0x00AFBCF8 File Offset: 0x00AF9EF8
		protected override void Dispose(bool disposing)
		{
			try
			{
				this.DisposeFciHandle();
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0601FAB1 RID: 129713 RVA: 0x00AFBD28 File Offset: 0x00AF9F28
		private void DisposeFciHandle()
		{
			if (this.fciHandle != IntPtr.Zero)
			{
				NativeMethods.FCI.Destroy(this.fciHandle);
				this.fciHandle = IntPtr.Zero;
			}
		}

		// Token: 0x0601FAB2 RID: 129714 RVA: 0x00AFBD53 File Offset: 0x00AF9F53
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
			throw new ArgumentOutOfRangeException("compLevel");
		}

		// Token: 0x0601FAB3 RID: 129715 RVA: 0x00AFBD6C File Offset: 0x00AF9F6C
		private void AddFile(string name, Stream stream, FileAttributes attributes, DateTime lastWriteTime, bool execute, CabinetCompressionLevel compLevel)
		{
			base.FileStream = stream;
			this.fileAttributes = attributes & (FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Archive);
			this.fileLastWriteTime = lastWriteTime;
			base.ProgressData.CurrentFileName = name;
			NativeMethods.FCI.TCOMP compressionType = CabinetCreator.GetCompressionType(compLevel);
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				Encoding encoding = Encoding.ASCII;
				if (Encoding.UTF8.GetByteCount(name) > name.Length)
				{
					encoding = Encoding.UTF8;
					this.fileAttributes |= FileAttributes.Normal;
				}
				byte[] bytes = encoding.GetBytes(name);
				intPtr = Marshal.AllocHGlobal(bytes.Length + 1);
				Marshal.Copy(bytes, 0, intPtr, bytes.Length);
				Marshal.WriteByte(intPtr, bytes.Length, 0);
				base.Erf.Clear();
				NativeMethods.FCI.AddFile(this.fciHandle, string.Empty, intPtr, execute, new NativeMethods.FCI.PFNGETNEXTCABINET(this.CabGetNextCabinet), new NativeMethods.FCI.PFNSTATUS(this.CabCreateStatus), new NativeMethods.FCI.PFNGETOPENINFO(this.CabGetOpenInfo), compressionType);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			this.CheckError();
			base.FileStream = null;
			base.ProgressData.CurrentFileName = null;
		}

		// Token: 0x0601FAB4 RID: 129716 RVA: 0x00AFBE88 File Offset: 0x00AFA088
		private void FlushFolder()
		{
			base.Erf.Clear();
			NativeMethods.FCI.FlushFolder(this.fciHandle, new NativeMethods.FCI.PFNGETNEXTCABINET(this.CabGetNextCabinet), new NativeMethods.FCI.PFNSTATUS(this.CabCreateStatus));
			this.CheckError();
		}

		// Token: 0x0601FAB5 RID: 129717 RVA: 0x00AFBEBF File Offset: 0x00AFA0BF
		private void FlushCabinet()
		{
			base.Erf.Clear();
			NativeMethods.FCI.FlushCabinet(this.fciHandle, false, new NativeMethods.FCI.PFNGETNEXTCABINET(this.CabGetNextCabinet), new NativeMethods.FCI.PFNSTATUS(this.CabCreateStatus));
			this.CheckError();
		}

		// Token: 0x0601FAB6 RID: 129718 RVA: 0x00AFBEF8 File Offset: 0x00AFA0F8
		private int CabGetOpenInfo(string path, out short date, out short time, out short attribs, out int err, IntPtr pv)
		{
			NativeMethods.FCI.DateTimeToCabDateAndTime(this.fileLastWriteTime, out date, out time);
			attribs = (short)this.fileAttributes;
			Stream fileStream = base.FileStream;
			base.FileStream = new DuplicateStream(fileStream);
			int num = base.StreamHandles.AllocHandle(fileStream);
			err = 0;
			return num;
		}

		// Token: 0x0601FAB7 RID: 129719 RVA: 0x00AFBF41 File Offset: 0x00AFA141
		private int CabFilePlaced(IntPtr pccab, string filePath, long fileSize, int continuation, IntPtr pv)
		{
			return 0;
		}

		// Token: 0x0601FAB8 RID: 129720 RVA: 0x00AFBF44 File Offset: 0x00AFA144
		private int CabGetNextCabinet(IntPtr pccab, uint prevCabSize, IntPtr pv)
		{
			NativeMethods.FCI.CCAB ccab = new NativeMethods.FCI.CCAB();
			Marshal.PtrToStructure(pccab, ccab);
			ccab.szDisk = string.Empty;
			ccab.szCab = this.context.GetCabinetName(ccab.iCab);
			base.CabNumbers[ccab.szCab] = (int)((short)ccab.iCab);
			base.NextCabinetName = ccab.szCab;
			Marshal.StructureToPtr(ccab, pccab, false);
			return 1;
		}

		// Token: 0x0601FAB9 RID: 129721 RVA: 0x00AFBFB0 File Offset: 0x00AFA1B0
		private int CabCreateStatus(NativeMethods.FCI.STATUS typeStatus, uint cb1, uint cb2, IntPtr pv)
		{
			switch (typeStatus)
			{
			case NativeMethods.FCI.STATUS.FILE:
				if (cb2 > 0U && base.ProgressData.CurrentFileBytesProcessed < base.ProgressData.CurrentFileTotalBytes)
				{
					if (base.ProgressData.CurrentFileBytesProcessed + (long)((ulong)cb2) > base.ProgressData.CurrentFileTotalBytes)
					{
						cb2 = (uint)base.ProgressData.CurrentFileTotalBytes - (uint)base.ProgressData.CurrentFileBytesProcessed;
					}
					base.ProgressData.CurrentFileBytesProcessed += (long)((ulong)cb2);
					base.ProgressData.FileBytesProcessed += (long)((ulong)cb2);
					base.ProgressData.ProgressType = CabinetProgressType.PartialFile;
					base.OnProgress();
				}
				break;
			case NativeMethods.FCI.STATUS.FOLDER:
				if (cb1 == 0U)
				{
					base.ProgressData.CurrentFolderBytesProcessed = (long)((ulong)cb1);
					base.ProgressData.CurrentFolderTotalBytes = (long)((ulong)cb2 - (ulong)this.totalFolderBytesProcessedInCurrentCab);
					this.totalFolderBytesProcessedInCurrentCab = (long)((ulong)cb2);
					base.ProgressData.ProgressType = CabinetProgressType.StartFolder;
				}
				else if (base.ProgressData.CurrentFolderTotalBytes > 0L)
				{
					base.ProgressData.CurrentFolderBytesProcessed = (long)((ulong)cb1);
					base.ProgressData.ProgressType = CabinetProgressType.PartialFolder;
				}
				else
				{
					base.ProgressData.ProgressType = CabinetProgressType.PartialCab;
				}
				base.OnProgress();
				break;
			}
			return 0;
		}

		// Token: 0x0601FABA RID: 129722 RVA: 0x00AFC0E4 File Offset: 0x00AFA2E4
		private int CabGetTempFile(IntPtr tempNamePtr, int tempNameSize, IntPtr pv)
		{
			string text;
			if (this.dontUseTempFiles)
			{
				text = "%%TEMP%%";
			}
			else
			{
				text = Path.GetFileName(Path.GetTempFileName());
			}
			byte[] bytes = Encoding.ASCII.GetBytes(text);
			if (bytes.Length >= tempNameSize)
			{
				return -1;
			}
			Marshal.Copy(bytes, 0, tempNamePtr, bytes.Length);
			Marshal.WriteByte(tempNamePtr, bytes.Length, 0);
			return 1;
		}

		// Token: 0x0601FABB RID: 129723 RVA: 0x00AFC138 File Offset: 0x00AFA338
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

		// Token: 0x0601FABC RID: 129724 RVA: 0x00AFC180 File Offset: 0x00AFA380
		private void CheckError()
		{
			if (base.Erf.Error)
			{
				throw new CabinetException(base.Erf.Oper, base.Erf.Type, CabinetException.GetErrorMessage(base.Erf.Oper, base.Erf.Type, false));
			}
		}

		// Token: 0x04019E52 RID: 106066
		private const string TempStreamName = "%%TEMP%%";

		// Token: 0x04019E53 RID: 106067
		private IntPtr fciHandle = IntPtr.Zero;

		// Token: 0x04019E54 RID: 106068
		private NativeMethods.FCI.PFNALLOC fciAllocMemHandler;

		// Token: 0x04019E55 RID: 106069
		private NativeMethods.FCI.PFNFREE fciFreeMemHandler;

		// Token: 0x04019E56 RID: 106070
		private NativeMethods.FCI.PFNOPEN fciOpenStreamHandler;

		// Token: 0x04019E57 RID: 106071
		private NativeMethods.FCI.PFNREAD fciReadStreamHandler;

		// Token: 0x04019E58 RID: 106072
		private NativeMethods.FCI.PFNWRITE fciWriteStreamHandler;

		// Token: 0x04019E59 RID: 106073
		private NativeMethods.FCI.PFNCLOSE fciCloseStreamHandler;

		// Token: 0x04019E5A RID: 106074
		private NativeMethods.FCI.PFNSEEK fciSeekStreamHandler;

		// Token: 0x04019E5B RID: 106075
		private NativeMethods.FCI.PFNFILEPLACED fciFilePlacedHandler;

		// Token: 0x04019E5C RID: 106076
		private NativeMethods.FCI.PFNDELETE fciDeleteFileHandler;

		// Token: 0x04019E5D RID: 106077
		private NativeMethods.FCI.PFNGETTEMPFILE fciGetTempFileHandler;

		// Token: 0x04019E5E RID: 106078
		private ICabinetCreateStreamContext context;

		// Token: 0x04019E5F RID: 106079
		private FileAttributes fileAttributes;

		// Token: 0x04019E60 RID: 106080
		private DateTime fileLastWriteTime;

		// Token: 0x04019E61 RID: 106081
		private int maxCabBytes;

		// Token: 0x04019E62 RID: 106082
		private long totalFolderBytesProcessedInCurrentCab;

		// Token: 0x04019E63 RID: 106083
		private CabinetCompressionLevel compressionLevel;

		// Token: 0x04019E64 RID: 106084
		private bool dontUseTempFiles;

		// Token: 0x04019E65 RID: 106085
		private IList<Stream> tempStreams;

		// Token: 0x04019E66 RID: 106086
		private object innerLock = new object();
	}
}
