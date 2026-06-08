using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003517 RID: 13591
	internal abstract class CabinetEngine : IDisposable
	{
		// Token: 0x0601FA85 RID: 129669 RVA: 0x00AFAED8 File Offset: 0x00AF90D8
		internal CabinetEngine()
		{
			this.streamHandles = new HandleManager<Stream>();
			this.erf = new NativeMethods.ERF();
			this.erfHandle = GCHandle.Alloc(this.erf, GCHandleType.Pinned);
			this.progressData = new CabinetProgressEventArgs();
			this.cabNumbers = new Dictionary<string, int>(1);
			this.buf = new byte[32768];
		}

		// Token: 0x0601FA86 RID: 129670 RVA: 0x00AFAF3C File Offset: 0x00AF913C
		~CabinetEngine()
		{
			this.Dispose(false);
		}

		// Token: 0x140000DB RID: 219
		// (add) Token: 0x0601FA87 RID: 129671 RVA: 0x00AFAF6C File Offset: 0x00AF916C
		// (remove) Token: 0x0601FA88 RID: 129672 RVA: 0x00AFAFA4 File Offset: 0x00AF91A4
		internal event EventHandler<CabinetProgressEventArgs> Progress;

		// Token: 0x1700A2E5 RID: 41701
		// (get) Token: 0x0601FA89 RID: 129673 RVA: 0x00AFAFD9 File Offset: 0x00AF91D9
		// (set) Token: 0x0601FA8A RID: 129674 RVA: 0x00AFAFE1 File Offset: 0x00AF91E1
		internal CabinetProgressEventArgs ProgressData
		{
			get
			{
				return this.progressData;
			}
			set
			{
				this.progressData = value;
			}
		}

		// Token: 0x1700A2E6 RID: 41702
		// (get) Token: 0x0601FA8B RID: 129675 RVA: 0x00AFAFEA File Offset: 0x00AF91EA
		internal NativeMethods.ERF Erf
		{
			get
			{
				return this.erf;
			}
		}

		// Token: 0x1700A2E7 RID: 41703
		// (get) Token: 0x0601FA8C RID: 129676 RVA: 0x00AFAFF2 File Offset: 0x00AF91F2
		internal GCHandle ErfHandle
		{
			get
			{
				return this.erfHandle;
			}
		}

		// Token: 0x1700A2E8 RID: 41704
		// (get) Token: 0x0601FA8D RID: 129677 RVA: 0x00AFAFFA File Offset: 0x00AF91FA
		internal HandleManager<Stream> StreamHandles
		{
			get
			{
				return this.streamHandles;
			}
		}

		// Token: 0x1700A2E9 RID: 41705
		// (get) Token: 0x0601FA8E RID: 129678 RVA: 0x00AFB002 File Offset: 0x00AF9202
		// (set) Token: 0x0601FA8F RID: 129679 RVA: 0x00AFB00A File Offset: 0x00AF920A
		internal bool SuppressProgressEvents
		{
			get
			{
				return this.suppressProgressEvents;
			}
			set
			{
				this.suppressProgressEvents = value;
			}
		}

		// Token: 0x1700A2EA RID: 41706
		// (get) Token: 0x0601FA90 RID: 129680 RVA: 0x00AFB013 File Offset: 0x00AF9213
		internal IDictionary<string, int> CabNumbers
		{
			get
			{
				return this.cabNumbers;
			}
		}

		// Token: 0x1700A2EB RID: 41707
		// (get) Token: 0x0601FA91 RID: 129681 RVA: 0x00AFB01B File Offset: 0x00AF921B
		// (set) Token: 0x0601FA92 RID: 129682 RVA: 0x00AFB023 File Offset: 0x00AF9223
		internal string NextCabinetName
		{
			get
			{
				return this.nextCabinetName;
			}
			set
			{
				this.nextCabinetName = value;
			}
		}

		// Token: 0x1700A2EC RID: 41708
		// (get) Token: 0x0601FA93 RID: 129683 RVA: 0x00AFB02C File Offset: 0x00AF922C
		// (set) Token: 0x0601FA94 RID: 129684 RVA: 0x00AFB034 File Offset: 0x00AF9234
		internal Stream CabStream
		{
			get
			{
				return this.cabStream;
			}
			set
			{
				this.cabStream = value;
			}
		}

		// Token: 0x1700A2ED RID: 41709
		// (get) Token: 0x0601FA95 RID: 129685 RVA: 0x00AFB03D File Offset: 0x00AF923D
		// (set) Token: 0x0601FA96 RID: 129686 RVA: 0x00AFB045 File Offset: 0x00AF9245
		internal Stream FileStream
		{
			get
			{
				return this.fileStream;
			}
			set
			{
				this.fileStream = value;
			}
		}

		// Token: 0x0601FA97 RID: 129687 RVA: 0x00AFB04E File Offset: 0x00AF924E
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0601FA98 RID: 129688 RVA: 0x00AFB060 File Offset: 0x00AF9260
		internal void OnProgress()
		{
			if (!this.suppressProgressEvents && this.Progress != null)
			{
				CabinetProgressEventArgs e = new CabinetProgressEventArgs(this.progressData.ProgressType, this.progressData.CurrentFileName, (this.progressData.CurrentFileNumber >= 0) ? this.progressData.CurrentFileNumber : 0, this.progressData.TotalFiles, this.progressData.CurrentFileBytesProcessed, this.progressData.CurrentFileTotalBytes, this.progressData.CurrentFolderNumber, this.progressData.CurrentFolderBytesProcessed, this.progressData.CurrentFolderTotalBytes, this.progressData.CurrentCabinetName, this.progressData.CurrentCabinetNumber, this.progressData.TotalCabinets, this.progressData.CurrentCabinetBytesProcessed, this.progressData.CurrentCabinetTotalBytes, this.progressData.FileBytesProcessed, this.progressData.TotalFileBytes);
				this.Progress(this, e);
			}
		}

		// Token: 0x0601FA99 RID: 129689 RVA: 0x00AFB158 File Offset: 0x00AF9358
		internal IntPtr CabAllocMem(int byteCount)
		{
			return Marshal.AllocHGlobal((IntPtr)byteCount);
		}

		// Token: 0x0601FA9A RID: 129690 RVA: 0x00AFB172 File Offset: 0x00AF9372
		internal void CabFreeMem(IntPtr memPointer)
		{
			Marshal.FreeHGlobal(memPointer);
		}

		// Token: 0x0601FA9B RID: 129691 RVA: 0x00AFB17C File Offset: 0x00AF937C
		internal int CabOpenStream(string path, int openFlags, int shareMode)
		{
			int num;
			return this.CabOpenStreamEx(path, openFlags, shareMode, out num, IntPtr.Zero);
		}

		// Token: 0x0601FA9C RID: 129692 RVA: 0x00AFB19C File Offset: 0x00AF939C
		internal virtual int CabOpenStreamEx(string path, int openFlags, int shareMode, out int err, IntPtr pv)
		{
			path = path.Trim();
			Stream stream = this.cabStream;
			this.cabStream = new DuplicateStream(stream);
			int num = this.streamHandles.AllocHandle(stream);
			err = 0;
			return num;
		}

		// Token: 0x0601FA9D RID: 129693 RVA: 0x00AFB1D8 File Offset: 0x00AF93D8
		internal int CabReadStream(int streamHandle, IntPtr memory, int cb)
		{
			int num;
			return this.CabReadStreamEx(streamHandle, memory, cb, out num, IntPtr.Zero);
		}

		// Token: 0x0601FA9E RID: 129694 RVA: 0x00AFB1F8 File Offset: 0x00AF93F8
		internal virtual int CabReadStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
		{
			Stream stream = this.streamHandles[streamHandle];
			if (cb > this.buf.Length)
			{
				this.buf = new byte[cb];
			}
			int num = stream.Read(this.buf, 0, cb);
			Marshal.Copy(this.buf, 0, memory, num);
			err = 0;
			return num;
		}

		// Token: 0x0601FA9F RID: 129695 RVA: 0x00AFB250 File Offset: 0x00AF9450
		internal int CabWriteStream(int streamHandle, IntPtr memory, int cb)
		{
			int num;
			return this.CabWriteStreamEx(streamHandle, memory, cb, out num, IntPtr.Zero);
		}

		// Token: 0x0601FAA0 RID: 129696 RVA: 0x00AFB270 File Offset: 0x00AF9470
		internal virtual int CabWriteStreamEx(int streamHandle, IntPtr memory, int cb, out int err, IntPtr pv)
		{
			Stream stream = this.streamHandles[streamHandle];
			if (cb > this.buf.Length)
			{
				this.buf = new byte[cb];
			}
			Marshal.Copy(memory, this.buf, 0, cb);
			stream.Write(this.buf, 0, cb);
			err = 0;
			return cb;
		}

		// Token: 0x0601FAA1 RID: 129697 RVA: 0x00AFB2C4 File Offset: 0x00AF94C4
		internal int CabCloseStream(int streamHandle)
		{
			int num;
			return this.CabCloseStreamEx(streamHandle, out num, IntPtr.Zero);
		}

		// Token: 0x0601FAA2 RID: 129698 RVA: 0x00AFB2DF File Offset: 0x00AF94DF
		internal virtual int CabCloseStreamEx(int streamHandle, out int err, IntPtr pv)
		{
			this.streamHandles.FreeHandle(streamHandle);
			err = 0;
			return 0;
		}

		// Token: 0x0601FAA3 RID: 129699 RVA: 0x00AFB2F4 File Offset: 0x00AF94F4
		internal int CabSeekStream(int streamHandle, int offset, int seekOrigin)
		{
			int num;
			return this.CabSeekStreamEx(streamHandle, offset, seekOrigin, out num, IntPtr.Zero);
		}

		// Token: 0x0601FAA4 RID: 129700 RVA: 0x00AFB314 File Offset: 0x00AF9514
		internal virtual int CabSeekStreamEx(int streamHandle, int offset, int seekOrigin, out int err, IntPtr pv)
		{
			Stream stream = this.streamHandles[streamHandle];
			offset = (int)stream.Seek((long)offset, (SeekOrigin)seekOrigin);
			err = 0;
			return offset;
		}

		// Token: 0x0601FAA5 RID: 129701 RVA: 0x00AFB340 File Offset: 0x00AF9540
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.cabStream != null)
				{
					this.cabStream.Close();
					this.cabStream = null;
				}
				if (this.fileStream != null)
				{
					this.fileStream.Close();
					this.fileStream = null;
				}
			}
			if (this.erfHandle.IsAllocated)
			{
				this.erfHandle.Free();
			}
		}

		// Token: 0x04019E46 RID: 106054
		internal const string CabStreamName = "%%CAB%%";

		// Token: 0x04019E47 RID: 106055
		private HandleManager<Stream> streamHandles;

		// Token: 0x04019E48 RID: 106056
		private Stream cabStream;

		// Token: 0x04019E49 RID: 106057
		private Stream fileStream;

		// Token: 0x04019E4A RID: 106058
		private NativeMethods.ERF erf;

		// Token: 0x04019E4B RID: 106059
		private GCHandle erfHandle;

		// Token: 0x04019E4C RID: 106060
		private CabinetProgressEventArgs progressData;

		// Token: 0x04019E4D RID: 106061
		private IDictionary<string, int> cabNumbers;

		// Token: 0x04019E4E RID: 106062
		private string nextCabinetName;

		// Token: 0x04019E4F RID: 106063
		private bool suppressProgressEvents;

		// Token: 0x04019E50 RID: 106064
		private byte[] buf;
	}
}
