using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x0200351A RID: 13594
	internal class CabinetExtractor : CabinetEngine
	{
		// Token: 0x0601FAC7 RID: 129735 RVA: 0x00AFC2D8 File Offset: 0x00AFA4D8
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		internal CabinetExtractor()
		{
			this.fdiAllocMemHandler = new NativeMethods.FDI.PFNALLOC(base.CabAllocMem);
			this.fdiFreeMemHandler = new NativeMethods.FDI.PFNFREE(base.CabFreeMem);
			this.fdiOpenStreamHandler = new NativeMethods.FDI.PFNOPEN(base.CabOpenStream);
			this.fdiReadStreamHandler = new NativeMethods.FDI.PFNREAD(base.CabReadStream);
			this.fdiWriteStreamHandler = new NativeMethods.FDI.PFNWRITE(base.CabWriteStream);
			this.fdiCloseStreamHandler = new NativeMethods.FDI.PFNCLOSE(base.CabCloseStream);
			this.fdiSeekStreamHandler = new NativeMethods.FDI.PFNSEEK(base.CabSeekStream);
			this.fdiHandle = NativeMethods.FDI.Create(this.fdiAllocMemHandler, this.fdiFreeMemHandler, this.fdiOpenStreamHandler, this.fdiReadStreamHandler, this.fdiWriteStreamHandler, this.fdiCloseStreamHandler, this.fdiSeekStreamHandler, 1, base.ErfHandle.AddrOfPinnedObject());
			if (base.Erf.Error)
			{
				int oper = base.Erf.Oper;
				int type = base.Erf.Type;
				base.ErfHandle.Free();
				throw new CabinetException(oper, type, CabinetException.GetErrorMessage(oper, type, true));
			}
		}

		// Token: 0x0601FAC8 RID: 129736 RVA: 0x00AFC408 File Offset: 0x00AFA608
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		internal bool IsCabinet(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			bool flag2;
			lock (this.innerLock)
			{
				short num;
				int num2;
				int num3;
				flag2 = this.IsCabinet(stream, out num, out num2, out num3);
			}
			return flag2;
		}

		// Token: 0x0601FAC9 RID: 129737 RVA: 0x00AFC464 File Offset: 0x00AFA664
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		internal long FindCabinetOffset(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			long num6;
			lock (this.innerLock)
			{
				long num = 4L;
				long length = stream.Length;
				for (long num2 = 0L; num2 < length; num2 += num)
				{
					stream.Seek(num2, SeekOrigin.Begin);
					short num3;
					int num4;
					int num5;
					if (this.IsCabinet(stream, out num3, out num4, out num5))
					{
						return num2;
					}
				}
				num6 = -1L;
			}
			return num6;
		}

		// Token: 0x0601FACA RID: 129738 RVA: 0x00AFC4F4 File Offset: 0x00AFA6F4
		internal IList<CabinetFileInfo> GetFileInfo(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			return this.GetFileInfo(new BasicExtractStreamContext(stream), false, null);
		}

		// Token: 0x0601FACB RID: 129739 RVA: 0x00AFC514 File Offset: 0x00AFA714
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		internal IList<CabinetFileInfo> GetFileInfo(ICabinetExtractStreamContext streamContext, bool chain, Predicate<string> fileFilter)
		{
			if (streamContext == null)
			{
				throw new ArgumentNullException("streamContext");
			}
			IList<CabinetFileInfo> list2;
			lock (this.innerLock)
			{
				this.context = streamContext;
				this.filter = fileFilter;
				base.NextCabinetName = string.Empty;
				this.fileList = new List<CabinetFileInfo>();
				short num = 0;
				while ((chain || num == 0) && base.NextCabinetName != null)
				{
					base.Erf.Clear();
					base.CabNumbers[base.NextCabinetName] = (int)num;
					NativeMethods.FDI.Copy(this.fdiHandle, base.NextCabinetName, string.Empty, 0, new NativeMethods.FDI.PFNNOTIFY(this.CabListNotify), IntPtr.Zero, IntPtr.Zero);
					this.CheckError();
					num += 1;
				}
				IList<CabinetFileInfo> list = this.fileList;
				this.fileList = null;
				list2 = list;
			}
			return list2;
		}

		// Token: 0x0601FACC RID: 129740 RVA: 0x00AFC5FC File Offset: 0x00AFA7FC
		internal IList<string> GetFiles(Stream stream, Predicate<string> fileFilter)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			return this.GetFiles(new BasicExtractStreamContext(stream), false, fileFilter);
		}

		// Token: 0x0601FACD RID: 129741 RVA: 0x00AFC61C File Offset: 0x00AFA81C
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		internal IList<string> GetFiles(ICabinetExtractStreamContext streamContext, bool chain, Predicate<string> fileFilter)
		{
			if (streamContext == null)
			{
				throw new ArgumentNullException("streamContext");
			}
			IList<CabinetFileInfo> fileInfo = this.GetFileInfo(streamContext, chain, fileFilter);
			IList<string> list = new List<string>(fileInfo.Count);
			for (int i = 0; i < fileInfo.Count; i++)
			{
				list.Add(fileInfo[i].Name);
			}
			return list;
		}

		// Token: 0x0601FACE RID: 129742 RVA: 0x00AFC68C File Offset: 0x00AFA88C
		internal bool Exists(Stream stream, string path)
		{
			IList<string> files = this.GetFiles(stream, (string match) => string.Compare(match, path, StringComparison.OrdinalIgnoreCase) == 0);
			return files != null && files.Count > 0;
		}

		// Token: 0x0601FACF RID: 129743 RVA: 0x00AFC6E4 File Offset: 0x00AFA8E4
		internal Stream Extract(Stream stream, string path)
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
			this.Extract(basicExtractStreamContext, false, (string match) => string.Compare(match, path, StringComparison.OrdinalIgnoreCase) == 0);
			Stream fileStream = basicExtractStreamContext.FileStream;
			if (fileStream != null)
			{
				fileStream.Position = 0L;
			}
			return fileStream;
		}

		// Token: 0x0601FAD0 RID: 129744 RVA: 0x00AFC750 File Offset: 0x00AFA950
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		internal void Extract(ICabinetExtractStreamContext streamContext, bool chain, Predicate<string> fileFilter)
		{
			if (streamContext == null)
			{
				throw new ArgumentNullException("streamContext");
			}
			lock (this.innerLock)
			{
				try
				{
					IList<CabinetFileInfo> list = null;
					bool suppressProgressEvents = base.SuppressProgressEvents;
					try
					{
						base.SuppressProgressEvents = true;
						list = this.GetFileInfo(streamContext, chain, fileFilter);
					}
					finally
					{
						base.SuppressProgressEvents = suppressProgressEvents;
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
								base.ProgressData.TotalCabinets = (int)((short)num);
							}
						}
					}
					this.context = streamContext;
					this.fileList = null;
					base.NextCabinetName = string.Empty;
					this.folderId = -1;
					base.ProgressData.CurrentFileNumber = -1;
					short num2 = 0;
					while ((chain || num2 == 0) && base.NextCabinetName != null)
					{
						base.Erf.Clear();
						base.CabNumbers[base.NextCabinetName] = (int)num2;
						NativeMethods.FDI.Copy(this.fdiHandle, base.NextCabinetName, string.Empty, 0, new NativeMethods.FDI.PFNNOTIFY(this.CabExtractNotify), IntPtr.Zero, IntPtr.Zero);
						this.CheckError();
						num2 += 1;
					}
				}
				finally
				{
					if (base.CabStream != null)
					{
						this.context.CloseCabinetReadStream(base.ProgressData.CurrentCabinetNumber, base.ProgressData.CurrentCabinetName, base.CabStream);
						base.CabStream = null;
					}
					if (base.FileStream != null)
					{
						this.context.CloseFileWriteStream(base.ProgressData.CurrentFileName, base.FileStream, FileAttributes.Normal, DateTime.Now);
						base.FileStream = null;
					}
					this.context = null;
				}
			}
		}

		// Token: 0x0601FAD1 RID: 129745 RVA: 0x00AFC990 File Offset: 0x00AFAB90
		internal override int CabOpenStreamEx(string path, int openFlags, int shareMode, out int err, IntPtr pv)
		{
			if (base.CabNumbers.ContainsKey(path))
			{
				if (base.CabStream == null)
				{
					int num = base.CabNumbers[path];
					Stream stream = this.context.OpenCabinetReadStream(num, path);
					if (stream == null)
					{
						throw new FileNotFoundException(string.Format(CultureInfo.InvariantCulture, "Cabinet {0} not provided.", new object[] { num }));
					}
					base.ProgressData.CurrentCabinetName = path;
					base.ProgressData.CurrentCabinetNumber = num;
					if (base.ProgressData.TotalCabinets <= base.ProgressData.CurrentCabinetNumber)
					{
						int num2 = base.ProgressData.CurrentCabinetNumber + 1;
						base.ProgressData.TotalCabinets = (int)((short)num2);
					}
					base.ProgressData.CurrentCabinetTotalBytes = stream.Length;
					base.ProgressData.CurrentCabinetBytesProcessed = 0L;
					if (this.folderId != -3)
					{
						base.ProgressData.ProgressType = CabinetProgressType.StartCab;
						base.OnProgress();
					}
					base.CabStream = stream;
				}
				path = "%%CAB%%";
			}
			return base.CabOpenStreamEx(path, openFlags, shareMode, out err, pv);
		}

		// Token: 0x0601FAD2 RID: 129746 RVA: 0x00AFCAA0 File Offset: 0x00AFACA0
		internal override int CabReadStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
		{
			int num = base.CabReadStreamEx(streamHandle, memory, cb, out err, pv);
			if (err == 0 && base.CabStream != null && this.fileList == null)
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

		// Token: 0x0601FAD3 RID: 129747 RVA: 0x00AFCB34 File Offset: 0x00AFAD34
		internal override int CabWriteStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
		{
			int num = base.CabWriteStreamEx(streamHandle, memory, cb, out err, pv);
			if (num > 0 && err == 0)
			{
				base.ProgressData.CurrentFileBytesProcessed += (long)cb;
				base.ProgressData.FileBytesProcessed += (long)cb;
				base.ProgressData.ProgressType = CabinetProgressType.PartialFile;
				base.OnProgress();
			}
			return num;
		}

		// Token: 0x0601FAD4 RID: 129748 RVA: 0x00AFCB94 File Offset: 0x00AFAD94
		internal override int CabCloseStreamEx(int streamHandle, out int err, IntPtr pv)
		{
			Stream stream = DuplicateStream.OriginalStream(base.StreamHandles[streamHandle]);
			if (stream == DuplicateStream.OriginalStream(base.CabStream))
			{
				if (this.fileList == null && this.folderId >= 0)
				{
					base.ProgressData.ProgressType = CabinetProgressType.FinishFolder;
					base.OnProgress();
				}
				if (this.folderId != -3)
				{
					base.ProgressData.ProgressType = CabinetProgressType.FinishCab;
					base.OnProgress();
				}
				this.context.CloseCabinetReadStream(base.ProgressData.CurrentCabinetNumber, base.ProgressData.CurrentCabinetName, stream);
				base.ProgressData.CurrentCabinetName = base.NextCabinetName;
				base.ProgressData.CurrentCabinetBytesProcessed = (base.ProgressData.CurrentCabinetTotalBytes = 0L);
				base.CabStream = null;
			}
			return base.CabCloseStreamEx(streamHandle, out err, pv);
		}

		// Token: 0x0601FAD5 RID: 129749 RVA: 0x00AFCC64 File Offset: 0x00AFAE64
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (IntPtr.Zero != this.fdiHandle)
				{
					NativeMethods.FDI.Destroy(this.fdiHandle);
					this.fdiHandle = IntPtr.Zero;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0601FAD6 RID: 129750 RVA: 0x00AFCCB4 File Offset: 0x00AFAEB4
		private static string GetFileName(NativeMethods.FDI.NOTIFICATION notification)
		{
			Encoding encoding = (((notification.attribs & 128) != 0) ? Encoding.UTF8 : Encoding.Default);
			int num = 0;
			while (Marshal.ReadByte(notification.psz1, num) != 0)
			{
				num++;
			}
			byte[] array = new byte[num];
			Marshal.Copy(notification.psz1, array, 0, num);
			return encoding.GetString(array);
		}

		// Token: 0x0601FAD7 RID: 129751 RVA: 0x00AFCD18 File Offset: 0x00AFAF18
		private bool IsCabinet(Stream cabStream, out short id, out int cabFolderCount, out int fileCount)
		{
			int num = base.StreamHandles.AllocHandle(cabStream);
			bool flag2;
			try
			{
				base.Erf.Clear();
				NativeMethods.FDI.CABINFO cabinfo;
				bool flag = 0 != NativeMethods.FDI.IsCabinet(this.fdiHandle, num, out cabinfo);
				if (base.Erf.Error)
				{
					if (base.Erf.Oper != 3)
					{
						throw new CabinetException(base.Erf.Oper, base.Erf.Type, CabinetException.GetErrorMessage(base.Erf.Oper, base.Erf.Type, true));
					}
					flag = false;
				}
				id = cabinfo.setID;
				cabFolderCount = (int)cabinfo.cFolders;
				fileCount = (int)cabinfo.cFiles;
				flag2 = flag;
			}
			finally
			{
				base.StreamHandles.FreeHandle(num);
			}
			return flag2;
		}

		// Token: 0x0601FAD8 RID: 129752 RVA: 0x00AFCDE8 File Offset: 0x00AFAFE8
		private int CabListNotify(NativeMethods.FDI.NOTIFICATIONTYPE notificationType, NativeMethods.FDI.NOTIFICATION notification)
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
				if (this.fileList.Count > 0)
				{
					this.fileList[this.fileList.Count - 1].EndCabinetNumber = base.ProgressData.CurrentCabinetNumber;
				}
				return 0;
			case NativeMethods.FDI.NOTIFICATIONTYPE.COPY_FILE:
			{
				string fileName = CabinetExtractor.GetFileName(notification);
				if ((this.filter == null || this.filter(fileName)) && this.fileList != null)
				{
					FileAttributes fileAttributes = (FileAttributes)(notification.attribs & 39);
					if (fileAttributes == (FileAttributes)0)
					{
						fileAttributes = FileAttributes.Normal;
					}
					DateTime dateTime;
					NativeMethods.FDI.CabDateAndTimeToDateTime(notification.date, notification.time, out dateTime);
					long num = (long)notification.cb;
					CabinetFileInfo cabinetFileInfo = new CabinetFileInfo(Path.GetFileName(fileName), Path.GetDirectoryName(fileName), (int)notification.iFolder, (int)notification.iCabinet, (int)notification.iCabinet, fileAttributes, dateTime, num);
					this.fileList.Add(cabinetFileInfo);
					base.ProgressData.CurrentFileNumber = this.fileList.Count - 1;
					base.ProgressData.FileBytesProcessed += (long)notification.cb;
				}
				base.ProgressData.TotalFiles++;
				base.ProgressData.TotalFileBytes += (long)notification.cb;
				return 0;
			}
			default:
				return 0;
			}
		}

		// Token: 0x0601FAD9 RID: 129753 RVA: 0x00AFCF58 File Offset: 0x00AFB158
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
			case NativeMethods.FDI.NOTIFICATIONTYPE.COPY_FILE:
				return this.CabExtractCopyFile(notification);
			case NativeMethods.FDI.NOTIFICATIONTYPE.CLOSE_FILE_INFO:
				return this.CabExtractCloseFile(notification);
			case NativeMethods.FDI.NOTIFICATIONTYPE.NEXT_CABINET:
			{
				string text2 = Marshal.PtrToStringAnsi(notification.psz1);
				base.CabNumbers[text2] = (int)notification.iCabinet;
				base.NextCabinetName = "?" + base.NextCabinetName;
				return 0;
			}
			}
			return 0;
		}

		// Token: 0x0601FADA RID: 129754 RVA: 0x00AFD01C File Offset: 0x00AFB21C
		private int CabExtractCopyFile(NativeMethods.FDI.NOTIFICATION notification)
		{
			if ((int)notification.iFolder != this.folderId)
			{
				if (notification.iFolder != -3)
				{
					if (this.folderId != -1)
					{
						base.ProgressData.ProgressType = CabinetProgressType.FinishFolder;
						base.OnProgress();
						base.ProgressData.CurrentFolderNumber++;
					}
					base.ProgressData.ProgressType = CabinetProgressType.StartFolder;
					base.OnProgress();
				}
				this.folderId = (int)notification.iFolder;
			}
			string fileName = CabinetExtractor.GetFileName(notification);
			if (this.filter == null || this.filter(fileName))
			{
				base.ProgressData.CurrentFileNumber++;
				base.ProgressData.CurrentFileName = fileName;
				base.ProgressData.CurrentFileBytesProcessed = 0L;
				base.ProgressData.CurrentFileTotalBytes = (long)notification.cb;
				base.ProgressData.ProgressType = CabinetProgressType.StartFile;
				base.OnProgress();
				DateTime dateTime;
				NativeMethods.FDI.CabDateAndTimeToDateTime(notification.date, notification.time, out dateTime);
				Stream stream = this.context.OpenFileWriteStream(fileName, (long)notification.cb, dateTime);
				if (stream != null)
				{
					base.FileStream = stream;
					return base.StreamHandles.AllocHandle(stream);
				}
				base.ProgressData.FileBytesProcessed += (long)notification.cb;
				base.ProgressData.ProgressType = CabinetProgressType.FinishFile;
				base.OnProgress();
				base.ProgressData.CurrentFileName = null;
			}
			return 0;
		}

		// Token: 0x0601FADB RID: 129755 RVA: 0x00AFD178 File Offset: 0x00AFB378
		private int CabExtractCloseFile(NativeMethods.FDI.NOTIFICATION notification)
		{
			Stream stream = base.StreamHandles[notification.hf];
			base.StreamHandles.FreeHandle(notification.hf);
			string fileName = CabinetExtractor.GetFileName(notification);
			FileAttributes fileAttributes = (FileAttributes)(notification.attribs & 39);
			if (fileAttributes == (FileAttributes)0)
			{
				fileAttributes = FileAttributes.Normal;
			}
			DateTime dateTime;
			NativeMethods.FDI.CabDateAndTimeToDateTime(notification.date, notification.time, out dateTime);
			stream.Flush();
			this.context.CloseFileWriteStream(fileName, stream, fileAttributes, dateTime);
			base.FileStream = null;
			long num = base.ProgressData.CurrentFileTotalBytes - base.ProgressData.CurrentFileBytesProcessed;
			base.ProgressData.CurrentFileBytesProcessed += num;
			base.ProgressData.FileBytesProcessed += num;
			base.ProgressData.ProgressType = CabinetProgressType.FinishFile;
			base.OnProgress();
			base.ProgressData.CurrentFileName = null;
			return 1;
		}

		// Token: 0x0601FADC RID: 129756 RVA: 0x00AFD254 File Offset: 0x00AFB454
		private void CheckError()
		{
			if (base.Erf.Error)
			{
				throw new CabinetException(base.Erf.Oper, base.Erf.Type, CabinetException.GetErrorMessage(base.Erf.Oper, base.Erf.Type, true));
			}
		}

		// Token: 0x04019E69 RID: 106089
		private IntPtr fdiHandle = IntPtr.Zero;

		// Token: 0x04019E6A RID: 106090
		private NativeMethods.FDI.PFNALLOC fdiAllocMemHandler;

		// Token: 0x04019E6B RID: 106091
		private NativeMethods.FDI.PFNFREE fdiFreeMemHandler;

		// Token: 0x04019E6C RID: 106092
		private NativeMethods.FDI.PFNOPEN fdiOpenStreamHandler;

		// Token: 0x04019E6D RID: 106093
		private NativeMethods.FDI.PFNREAD fdiReadStreamHandler;

		// Token: 0x04019E6E RID: 106094
		private NativeMethods.FDI.PFNWRITE fdiWriteStreamHandler;

		// Token: 0x04019E6F RID: 106095
		private NativeMethods.FDI.PFNCLOSE fdiCloseStreamHandler;

		// Token: 0x04019E70 RID: 106096
		private NativeMethods.FDI.PFNSEEK fdiSeekStreamHandler;

		// Token: 0x04019E71 RID: 106097
		private ICabinetExtractStreamContext context;

		// Token: 0x04019E72 RID: 106098
		private IList<CabinetFileInfo> fileList;

		// Token: 0x04019E73 RID: 106099
		private int folderId;

		// Token: 0x04019E74 RID: 106100
		private Predicate<string> filter;

		// Token: 0x04019E75 RID: 106101
		private object innerLock = new object();
	}
}
