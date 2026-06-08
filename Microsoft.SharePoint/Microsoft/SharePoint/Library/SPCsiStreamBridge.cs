using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Library
{
	// Token: 0x02002022 RID: 8226
	internal class SPCsiStreamBridge : IStreamBridge, IClose, IDisposable
	{
		// Token: 0x0601445A RID: 83034 RVA: 0x007D63D0 File Offset: 0x007D45D0
		public SPCsiStreamBridge(Stream stm, bool closeStream)
		{
			if (stm == null)
			{
				throw SPUtility.GetStandardArgumentException("stm");
			}
			int largeObjChunkSize = SPUtility.GetLargeObjChunkSize();
			if (!stm.CanSeek)
			{
				this.m_stm = new SPChunkedStream();
				byte[] array = new byte[largeObjChunkSize];
				int num;
				do
				{
					num = stm.Read(array, 0, largeObjChunkSize);
					this.m_stm.Write(array, 0, num);
				}
				while (num > 0);
				if (closeStream)
				{
					stm = (Stream)CleanupHelper.CloseOrDispose(stm, false);
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1802057825U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::Cloning no seek stream. Size:{0}\n", new object[] { this.m_stm.Length });
				}
				this.m_closeStream = true;
				return;
			}
			this.m_stm = stm;
			this.m_closeStream = closeStream;
		}

		// Token: 0x0601445B RID: 83035 RVA: 0x007D64C4 File Offset: 0x007D46C4
		public SPCsiStreamBridge(SPFile spfile, bool closeStream, bool fCheckEtagAndContentTag = true)
		{
			if (spfile == null)
			{
				throw SPUtility.GetStandardArgumentException("spfile");
			}
			this.m_spfile = spfile;
			this.m_fileLength = spfile.Length;
			this.m_closeStream = closeStream;
			this.m_fCheckEtagAndContentTag = fCheckEtagAndContentTag;
		}

		// Token: 0x0601445C RID: 83036 RVA: 0x007D6530 File Offset: 0x007D4730
		public SPCsiStreamBridge(SPFolder spThicketFolder, string wzFileName, bool fCheckEtagAndContentTag = true)
			: this(spThicketFolder.Files.Web.GetFile(wzFileName), true, fCheckEtagAndContentTag)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(528411U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "Opening {0} in prefetch mode.\n", new object[] { (this.m_spfile == null) ? "No m_spfile" : this.m_spfile.Url });
			}
		}

		// Token: 0x0601445D RID: 83037 RVA: 0x007D65A8 File Offset: 0x007D47A8
		private void EnsureStream(bool fFromPrefetch)
		{
			if (this.m_stm == null)
			{
				using (new SPMonitoredScope("SPCsiStreamBridge::EnsureStream", 2000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(0)
				}))
				{
					string text2;
					string text;
					if (fFromPrefetch && this.m_fileLength > 102400L)
					{
						text = (text2 = null);
						this.m_stm = null;
						this.m_clbs = null;
					}
					else
					{
						this.m_stm = this.m_spfile.OpenBinaryStream(SPOpenBinaryOptions.None, null, out text2, out text);
						this.m_clbs = null;
					}
					bool flag = false;
					if (this.m_fCheckEtagAndContentTag && (!SPFile.CompareETags(this.m_spfile.ETag, text2, out flag) || !flag))
					{
						ULS.SendTraceTag(1802057827U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "EnsureStream: ETag does not match for server check for {0}, {1} != {2}.", new object[]
						{
							this.m_spfile,
							this.m_spfile.ETag,
							text2
						});
						this.CleanupFileBinaryStream();
						this.m_spfile.Dirty();
						throw new COMException("ERROR_REMOTE_FILE_VERSION_MISMATCH", -2147018082);
					}
					int num = -1;
					if (this.m_fCheckEtagAndContentTag && (!SPFile.CompareContentTags(this.m_spfile.ContentTag, text, true, out num) || num != 0))
					{
						ULS.SendTraceTag(1802057828U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "EnsureStream: ContentTag does not match for server check for {0}, it may have failed for file cleaning. {1} != {2}.", new object[]
						{
							this.m_spfile,
							this.m_spfile.ContentTag,
							text
						});
						this.CleanupFileBinaryStream();
						this.m_spfile.Dirty();
						throw new COMException("ERROR_REMOTE_FILE_VERSION_MISMATCH", -2147018082);
					}
					if (this.m_stm != null && this.m_stm.Length != this.m_fileLength)
					{
						ULS.SendTraceTag(1802057829U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "EnsureStream: Stream size does not match for {0}, {1} != {2}.", new object[]
						{
							this.m_spfile,
							this.m_stm.Length,
							this.m_fileLength
						});
						this.CleanupFileBinaryStream();
						this.m_spfile.Dirty();
						throw new COMException("ERROR_REMOTE_FILE_SIZE_MISMATCH", -2147018082);
					}
					if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
					{
						ULS.SendTraceTag(1802057830U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::EnsureStream Opening file\tName:{0}\tSize:{1}\n", new object[]
						{
							this.m_spfile.ToString(),
							this.m_fileLength
						});
					}
				}
			}
		}

		// Token: 0x0601445E RID: 83038 RVA: 0x007D6834 File Offset: 0x007D4A34
		private void CleanupFileBinaryStream()
		{
			if (this.m_stm != null)
			{
				this.m_stm.Close();
				this.m_stm = null;
			}
		}

		// Token: 0x0601445F RID: 83039 RVA: 0x007D6850 File Offset: 0x007D4A50
		unsafe uint IStreamBridge.Read(IntPtr pv, uint cb)
		{
			uint num = cb;
			this.EnsureStream(false);
			if (this.m_clbs != null && this.m_prefetchOffset != -1L)
			{
				long num2 = this.m_prefetchOffset + this.m_prefetchCb;
				long num3 = this.m_seekpos + (long)((ulong)num);
				if (this.m_seekpos >= this.m_prefetchOffset && this.m_seekpos < num2 && num3 > num2)
				{
					num = (uint)(num2 - this.m_seekpos);
					num3 = this.m_seekpos + (long)((ulong)num);
				}
				if (this.m_seekpos < this.m_prefetchOffset || num3 > num2)
				{
					this.m_clbs.RestrictFillInterval(SPInterval.FromOffsetCount(0L, this.m_fileLength));
					if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
					{
						ULS.SendTraceTag(1802057832U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::READ OUTSIDE PREFETCH RANGE\tPos:{0}\tcbRequest\t{1}\tPFOffset\t{2}\tPFCb\t{3}\t{4}\n", new object[]
						{
							this.m_seekpos,
							cb,
							this.m_prefetchOffset,
							this.m_prefetchCb,
							(this.m_spfile != null) ? this.m_spfile.ToString() : "No_m_spfile"
						});
					}
					this.m_prefetchOffset = -1L;
					this.m_prefetchOffsetChunky = -1L;
				}
			}
			SPChunkedStream spchunkedStream = this.m_stm as SPChunkedStream;
			int num4;
			if (spchunkedStream != null)
			{
				num4 = (int)spchunkedStream.ReadAt(spchunkedStream.Position, (byte*)(void*)pv, num);
				spchunkedStream.Position += (long)num4;
			}
			else
			{
				byte[] array = new byte[num];
				num4 = this.m_stm.Read(array, 0, (int)num);
				Marshal.Copy(array, 0, pv, num4);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				this.m_cbReadTotal += (long)num4;
				ULS.SendTraceTag(1802057833U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::Read\tPos:{0}\tcbRequest\t{1}\tcbActual\t{2}\t{3}\n", new object[]
				{
					this.m_seekpos,
					cb,
					num4,
					(this.m_spfile != null) ? this.m_spfile.ToString() : "No_m_spfile"
				});
			}
			this.m_seekpos += (long)num4;
			return (uint)num4;
		}

		// Token: 0x06014460 RID: 83040 RVA: 0x007D6A7B File Offset: 0x007D4C7B
		ulong IStreamBridge.Size()
		{
			if (this.m_stm != null)
			{
				return (ulong)this.m_stm.Length;
			}
			return (ulong)this.m_fileLength;
		}

		// Token: 0x06014461 RID: 83041 RVA: 0x007D6A97 File Offset: 0x007D4C97
		bool IStreamBridge.CanSeek()
		{
			this.EnsureStream(false);
			return this.m_stm.CanSeek;
		}

		// Token: 0x06014462 RID: 83042 RVA: 0x007D6AAC File Offset: 0x007D4CAC
		ulong IStreamBridge.Seek(long cbDistance, tagSeekOrigin soOrigin)
		{
			long num = cbDistance;
			this.EnsureStream(false);
			SeekOrigin seekOrigin = SeekOrigin.Begin;
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057834U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::Seek\tcbDistance\t{0}\torigin\t{1}\t{2}\n", new object[]
				{
					cbDistance,
					seekOrigin.ToString(),
					(this.m_spfile != null) ? this.m_spfile.ToString() : "No_m_spfile"
				});
			}
			switch (soOrigin)
			{
			case tagSeekOrigin.soBeginning:
				seekOrigin = SeekOrigin.Begin;
				num = cbDistance;
				break;
			case tagSeekOrigin.soCurrent:
				seekOrigin = SeekOrigin.Current;
				num = this.m_seekpos + cbDistance;
				break;
			case tagSeekOrigin.soEnd:
				seekOrigin = SeekOrigin.End;
				num = this.m_fileLength + cbDistance;
				break;
			}
			if (this.m_clbs != null && this.m_prefetchOffset != -1L && (num < this.m_prefetchOffset || num >= this.m_prefetchOffset + this.m_prefetchCb))
			{
				this.m_clbs.RestrictFillInterval(SPInterval.FromOffsetCount(0L, this.m_fileLength));
				if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1802057835U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::SEEK OUTSIDE PREFETCH RANGE\tPos:{0}\t\tPFOffset\t{1}\tPFCb\t{2}\t{3}\n", new object[]
					{
						num,
						this.m_prefetchOffset,
						this.m_prefetchCb,
						(this.m_spfile != null) ? this.m_spfile.ToString() : "No_m_spfile"
					});
				}
				this.m_prefetchOffset = -1L;
				this.m_prefetchOffsetChunky = -1L;
			}
			this.m_seekpos = this.m_stm.Seek(cbDistance, seekOrigin);
			return (ulong)this.m_seekpos;
		}

		// Token: 0x06014463 RID: 83043 RVA: 0x007D6C50 File Offset: 0x007D4E50
		void IStreamBridge.PrefetchRange(long offset, long cb)
		{
			this.EnsureStream(false);
			if (this.m_clbs == null)
			{
				return;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057836U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::PrefetchRange\toffset\t{0}\tcb:\t{1}\t{2}\n", new object[]
				{
					offset,
					cb,
					(this.m_spfile != null) ? this.m_spfile.ToString() : "No_m_spfile"
				});
			}
			this.m_prefetchCb = cb;
			this.m_prefetchOffset = offset;
			if (offset >= this.m_prefetchOffsetChunky && offset + cb <= this.m_prefetchOffsetChunky + this.m_prefetchCbChunky)
			{
				return;
			}
			long num = cb;
			if (cb < 24120L)
			{
				long num2 = (offset + cb) % 8040L;
				if (cb + num2 < 24120L)
				{
					num2 += 8040L * ((24120L - (cb + num2)) / 8040L);
				}
				if (offset + cb > this.m_fileLength - num2)
				{
					num2 = this.m_fileLength - (offset + cb);
				}
				num += num2;
			}
			this.m_clbs.RestrictFillInterval(SPInterval.FromOffsetCount(offset, num));
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057837U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::PrefetchRange\toffsetChunky\t{0}\tcbChunky:\t{1}\t{2}\n", new object[]
				{
					offset,
					num,
					(this.m_spfile != null) ? this.m_spfile.ToString() : "No_m_spfile"
				});
			}
			this.m_prefetchCbChunky = num;
			this.m_prefetchOffsetChunky = offset;
		}

		// Token: 0x06014464 RID: 83044 RVA: 0x007D6DD4 File Offset: 0x007D4FD4
		void IDisposable.Dispose()
		{
			if (!this.m_disposed)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1802057838U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::Dispose Closing file\tName:{0}\tRead:{1}\tof Total:{2}\n", new object[]
					{
						(this.m_spfile != null) ? this.m_spfile.Url : "No_m_spfile",
						this.m_cbReadTotal,
						this.m_fileLength
					});
				}
				if (this.m_closeStream && this.m_stm != null)
				{
					this.m_stm = (Stream)CleanupHelper.CloseOrDispose(this.m_stm, false);
				}
				this.m_disposed = true;
			}
		}

		// Token: 0x06014465 RID: 83045 RVA: 0x007D6E85 File Offset: 0x007D5085
		void IClose.Close()
		{
			((IDisposable)this).Dispose();
		}

		// Token: 0x0400D42A RID: 54314
		private Stream m_stm;

		// Token: 0x0400D42B RID: 54315
		private bool m_closeStream;

		// Token: 0x0400D42C RID: 54316
		private bool m_disposed;

		// Token: 0x0400D42D RID: 54317
		private long m_fileLength;

		// Token: 0x0400D42E RID: 54318
		private SPFile m_spfile;

		// Token: 0x0400D42F RID: 54319
		private ISPCoordinatedLockBytesSource m_clbs;

		// Token: 0x0400D430 RID: 54320
		private long m_prefetchOffset = -1L;

		// Token: 0x0400D431 RID: 54321
		private long m_prefetchOffsetChunky = -1L;

		// Token: 0x0400D432 RID: 54322
		private long m_prefetchCb = -1L;

		// Token: 0x0400D433 RID: 54323
		private long m_prefetchCbChunky = -1L;

		// Token: 0x0400D434 RID: 54324
		private long m_seekpos;

		// Token: 0x0400D435 RID: 54325
		private long m_cbReadTotal;

		// Token: 0x0400D436 RID: 54326
		private bool m_fCheckEtagAndContentTag = true;
	}
}
