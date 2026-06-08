using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Library
{
	// Token: 0x02002021 RID: 8225
	internal class SPStreamOnCsiStreamBridge : Stream
	{
		// Token: 0x0601444C RID: 83020 RVA: 0x007D5F8C File Offset: 0x007D418C
		public static Stream GetStream(IStreamBridge csistmb, bool alwaysCloneStream = false)
		{
			if (csistmb == null)
			{
				throw SPUtility.GetStandardArgumentException("csistmb");
			}
			long num = long.MaxValue;
			try
			{
				num = (long)csistmb.Size();
				if (num < 0L)
				{
					throw new ArgumentOutOfRangeException("csistmb", SPResource.GetString("StreamReadNegativeCountException", new object[0]));
				}
			}
			catch (COMException ex)
			{
				ULS.SendTraceTag(1802057781U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "SPStreamOnCsiStreamBridge::GetStream Bridge.Size Error {0}\n", new object[] { ex.ErrorCode });
			}
			if (num <= 4096L || (alwaysCloneStream && num <= (long)SPUtility.GetLargeObjChunkSize()))
			{
				byte[] array = new byte[num];
				GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
				try
				{
					csistmb.Read(gchandle.AddrOfPinnedObject(), (uint)num);
				}
				finally
				{
					gchandle.Free();
					CleanupHelper.CloseOrDispose(csistmb, true);
				}
				return new MemoryStream(array, false);
			}
			if (alwaysCloneStream)
			{
				SPChunkedStream spchunkedStream = new SPChunkedStream();
				using (SPStreamOnCsiStreamBridge spstreamOnCsiStreamBridge = new SPStreamOnCsiStreamBridge(csistmb))
				{
					spstreamOnCsiStreamBridge.CopyTo(spchunkedStream, spchunkedStream.ChunkSize);
				}
				return spchunkedStream;
			}
			return new SPStreamOnCsiStreamBridge(csistmb);
		}

		// Token: 0x0601444D RID: 83021 RVA: 0x007D60BC File Offset: 0x007D42BC
		private SPStreamOnCsiStreamBridge(IStreamBridge csistmb)
		{
			this.m_csistmb = csistmb;
		}

		// Token: 0x17006171 RID: 24945
		// (get) Token: 0x0601444E RID: 83022 RVA: 0x007D60CB File Offset: 0x007D42CB
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006172 RID: 24946
		// (get) Token: 0x0601444F RID: 83023 RVA: 0x007D60CE File Offset: 0x007D42CE
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006173 RID: 24947
		// (get) Token: 0x06014450 RID: 83024 RVA: 0x007D60D1 File Offset: 0x007D42D1
		public override bool CanSeek
		{
			get
			{
				return this.m_csistmb.CanSeek();
			}
		}

		// Token: 0x17006174 RID: 24948
		// (get) Token: 0x06014451 RID: 83025 RVA: 0x007D60DE File Offset: 0x007D42DE
		public override long Length
		{
			get
			{
				return (long)this.m_csistmb.Size();
			}
		}

		// Token: 0x17006175 RID: 24949
		// (get) Token: 0x06014452 RID: 83026 RVA: 0x007D60EB File Offset: 0x007D42EB
		// (set) Token: 0x06014453 RID: 83027 RVA: 0x007D60FC File Offset: 0x007D42FC
		public override long Position
		{
			get
			{
				return (long)this.m_csistmb.Seek(0L, tagSeekOrigin.soCurrent);
			}
			set
			{
				this.m_seekPos = (long)this.m_csistmb.Seek(value, tagSeekOrigin.soBeginning);
				if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1802057782U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPStreamOnCsiStreamBridge::Position Offset {0}, NewPos {1}\n", new object[] { value, this.m_seekPos });
				}
			}
		}

		// Token: 0x06014454 RID: 83028 RVA: 0x007D6168 File Offset: 0x007D4368
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this.m_disposed)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
					{
						try
						{
							ULS.SendTraceTag(1802057783U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPStreamOnCsiStreamBridge::Dispose Closing file. Total bytes Read:{0} of {1}\n", new object[]
							{
								this.m_cbReadTotal,
								this.m_csistmb.Size()
							});
						}
						catch
						{
						}
					}
					this.m_csistmb = (IStreamBridge)CleanupHelper.CloseOrDispose(this.m_csistmb, true);
					this.m_disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06014455 RID: 83029 RVA: 0x007D621C File Offset: 0x007D441C
		public override void Flush()
		{
		}

		// Token: 0x06014456 RID: 83030 RVA: 0x007D6220 File Offset: 0x007D4420
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", SPResource.GetString("StreamReadNegativeCountException", new object[0]));
			}
			uint num = 0U;
			byte[] array = null;
			if (offset != 0)
			{
				array = new byte[buffer.Length];
			}
			GCHandle gchandle = ((array == null) ? GCHandle.Alloc(buffer, GCHandleType.Pinned) : GCHandle.Alloc(array, GCHandleType.Pinned));
			try
			{
				num = this.m_csistmb.Read(gchandle.AddrOfPinnedObject(), (uint)count);
			}
			finally
			{
				gchandle.Free();
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057784U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPStreamOnCsiStreamBridge::Read\tPos:{0}\tcbRequest\t{1}\tcbActual\t{2}\n", new object[] { this.m_seekPos, count, num });
				this.m_cbReadTotal += (long)((ulong)num);
			}
			if (array != null && num > 0U)
			{
				Array.Copy(array, 0L, buffer, (long)offset, (long)((ulong)num));
			}
			this.m_seekPos += (long)((ulong)num);
			return (int)num;
		}

		// Token: 0x06014457 RID: 83031 RVA: 0x007D6324 File Offset: 0x007D4524
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057785U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPStreamOnCsiStreamBridge::Seek Offset {0} origin {1}\n", new object[] { offset, origin });
			}
			if (0L == offset && SeekOrigin.Current == origin)
			{
				return this.Position;
			}
			tagSeekOrigin tagSeekOrigin = tagSeekOrigin.soBeginning;
			switch (origin)
			{
			case SeekOrigin.Begin:
				tagSeekOrigin = tagSeekOrigin.soBeginning;
				break;
			case SeekOrigin.Current:
				tagSeekOrigin = tagSeekOrigin.soCurrent;
				break;
			case SeekOrigin.End:
				tagSeekOrigin = tagSeekOrigin.soEnd;
				break;
			}
			this.m_seekPos = (long)this.m_csistmb.Seek(offset, tagSeekOrigin);
			return this.m_seekPos;
		}

		// Token: 0x06014458 RID: 83032 RVA: 0x007D63C0 File Offset: 0x007D45C0
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06014459 RID: 83033 RVA: 0x007D63C7 File Offset: 0x007D45C7
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400D426 RID: 54310
		private IStreamBridge m_csistmb;

		// Token: 0x0400D427 RID: 54311
		private bool m_disposed;

		// Token: 0x0400D428 RID: 54312
		private long m_cbReadTotal;

		// Token: 0x0400D429 RID: 54313
		private long m_seekPos;
	}
}
