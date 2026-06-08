using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Library;

internal class SPCsiStreamBridge : IStreamBridge, IClose, IDisposable
{
	private Stream m_stm;

	private bool m_closeStream;

	private bool m_disposed;

	private long m_fileLength;

	private SPFile m_spfile;

	private ISPCoordinatedLockBytesSource m_clbs;

	private long m_prefetchOffset = -1L;

	private long m_prefetchOffsetChunky = -1L;

	private long m_prefetchCb = -1L;

	private long m_prefetchCbChunky = -1L;

	private long m_seekpos;

	private long m_cbReadTotal;

	private bool m_fCheckEtagAndContentTag = true;

	public SPCsiStreamBridge(Stream stm, bool closeStream)
	{
		if (stm == null)
		{
			throw SPUtility.GetStandardArgumentException("stm");
		}
		int largeObjChunkSize = SPUtility.GetLargeObjChunkSize();
		if (!stm.CanSeek)
		{
			m_stm = new SPChunkedStream();
			byte[] buffer = new byte[largeObjChunkSize];
			int num;
			do
			{
				num = stm.Read(buffer, 0, largeObjChunkSize);
				m_stm.Write(buffer, 0, num);
			}
			while (num > 0);
			if (closeStream)
			{
				stm = (Stream)CleanupHelper.CloseOrDispose(stm, releaseComObject: false);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057825u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::Cloning no seek stream. Size:{0}\n", m_stm.Length);
			}
			m_closeStream = true;
		}
		else
		{
			m_stm = stm;
			m_closeStream = closeStream;
		}
	}

	public SPCsiStreamBridge(SPFile spfile, bool closeStream, bool fCheckEtagAndContentTag = true)
	{
		if (spfile == null)
		{
			throw SPUtility.GetStandardArgumentException("spfile");
		}
		m_spfile = spfile;
		m_fileLength = spfile.Length;
		m_closeStream = closeStream;
		m_fCheckEtagAndContentTag = fCheckEtagAndContentTag;
	}

	public SPCsiStreamBridge(SPFolder spThicketFolder, string wzFileName, bool fCheckEtagAndContentTag = true)
		: this(spThicketFolder.Files.Web.GetFile(wzFileName), closeStream: true, fCheckEtagAndContentTag)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(528411u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "Opening {0} in prefetch mode.\n", (m_spfile == null) ? "No m_spfile" : m_spfile.Url);
		}
	}

	private void EnsureStream(bool fFromPrefetch)
	{
		if (m_stm != null)
		{
			return;
		}
		using (new SPMonitoredScope("SPCsiStreamBridge::EnsureStream", 2000u, new SPSqlQueryCounter(0)))
		{
			string etagNew;
			string contentTagNew;
			if (fFromPrefetch && m_fileLength > 102400)
			{
				etagNew = (contentTagNew = null);
				m_stm = null;
				m_clbs = null;
			}
			else
			{
				m_stm = m_spfile.OpenBinaryStream(SPOpenBinaryOptions.None, null, out etagNew, out contentTagNew);
				m_clbs = null;
			}
			bool equal = false;
			if (m_fCheckEtagAndContentTag && (!SPFile.CompareETags(m_spfile.ETag, etagNew, out equal) || !equal))
			{
				ULS.SendTraceTag(1802057827u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "EnsureStream: ETag does not match for server check for {0}, {1} != {2}.", m_spfile, m_spfile.ETag, etagNew);
				CleanupFileBinaryStream();
				m_spfile.Dirty();
				throw new COMException("ERROR_REMOTE_FILE_VERSION_MISMATCH", -2147018082);
			}
			int match = -1;
			if (m_fCheckEtagAndContentTag && (!SPFile.CompareContentTags(m_spfile.ContentTag, contentTagNew, strictMatch: true, out match) || match != 0))
			{
				ULS.SendTraceTag(1802057828u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "EnsureStream: ContentTag does not match for server check for {0}, it may have failed for file cleaning. {1} != {2}.", m_spfile, m_spfile.ContentTag, contentTagNew);
				CleanupFileBinaryStream();
				m_spfile.Dirty();
				throw new COMException("ERROR_REMOTE_FILE_VERSION_MISMATCH", -2147018082);
			}
			if (m_stm != null && m_stm.Length != m_fileLength)
			{
				ULS.SendTraceTag(1802057829u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "EnsureStream: Stream size does not match for {0}, {1} != {2}.", m_spfile, m_stm.Length, m_fileLength);
				CleanupFileBinaryStream();
				m_spfile.Dirty();
				throw new COMException("ERROR_REMOTE_FILE_SIZE_MISMATCH", -2147018082);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057830u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::EnsureStream Opening file\tName:{0}\tSize:{1}\n", m_spfile.ToString(), m_fileLength);
			}
		}
	}

	private void CleanupFileBinaryStream()
	{
		if (m_stm != null)
		{
			m_stm.Close();
			m_stm = null;
		}
	}

	unsafe uint IStreamBridge.Read(IntPtr pv, uint cb)
	{
		uint num = cb;
		EnsureStream(fFromPrefetch: false);
		if (m_clbs != null && m_prefetchOffset != -1)
		{
			long num2 = m_prefetchOffset + m_prefetchCb;
			long num3 = m_seekpos + num;
			if (m_seekpos >= m_prefetchOffset && m_seekpos < num2 && num3 > num2)
			{
				num = (uint)(num2 - m_seekpos);
				num3 = m_seekpos + num;
			}
			if (m_seekpos < m_prefetchOffset || num3 > num2)
			{
				m_clbs.RestrictFillInterval(SPInterval.FromOffsetCount(0L, m_fileLength));
				if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1802057832u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::READ OUTSIDE PREFETCH RANGE\tPos:{0}\tcbRequest\t{1}\tPFOffset\t{2}\tPFCb\t{3}\t{4}\n", m_seekpos, cb, m_prefetchOffset, m_prefetchCb, (m_spfile != null) ? m_spfile.ToString() : "No_m_spfile");
				}
				m_prefetchOffset = -1L;
				m_prefetchOffsetChunky = -1L;
			}
		}
		int num4;
		if (m_stm is SPChunkedStream sPChunkedStream)
		{
			num4 = (int)sPChunkedStream.ReadAt(sPChunkedStream.Position, (byte*)(void*)pv, num);
			sPChunkedStream.Position += num4;
		}
		else
		{
			byte[] array = new byte[num];
			num4 = m_stm.Read(array, 0, (int)num);
			Marshal.Copy(array, 0, pv, num4);
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
		{
			m_cbReadTotal += num4;
			ULS.SendTraceTag(1802057833u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::Read\tPos:{0}\tcbRequest\t{1}\tcbActual\t{2}\t{3}\n", m_seekpos, cb, num4, (m_spfile != null) ? m_spfile.ToString() : "No_m_spfile");
		}
		m_seekpos += num4;
		return (uint)num4;
	}

	ulong IStreamBridge.Size()
	{
		if (m_stm != null)
		{
			return (ulong)m_stm.Length;
		}
		return (ulong)m_fileLength;
	}

	bool IStreamBridge.CanSeek()
	{
		EnsureStream(fFromPrefetch: false);
		return m_stm.CanSeek;
	}

	ulong IStreamBridge.Seek(long cbDistance, tagSeekOrigin soOrigin)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected I4, but got Unknown
		long num = cbDistance;
		EnsureStream(fFromPrefetch: false);
		SeekOrigin seekOrigin = SeekOrigin.Begin;
		if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1802057834u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::Seek\tcbDistance\t{0}\torigin\t{1}\t{2}\n", cbDistance, seekOrigin.ToString(), (m_spfile != null) ? m_spfile.ToString() : "No_m_spfile");
		}
		switch ((int)soOrigin)
		{
		case 0:
			seekOrigin = SeekOrigin.Begin;
			num = cbDistance;
			break;
		case 1:
			seekOrigin = SeekOrigin.Current;
			num = m_seekpos + cbDistance;
			break;
		case 2:
			seekOrigin = SeekOrigin.End;
			num = m_fileLength + cbDistance;
			break;
		}
		if (m_clbs != null && m_prefetchOffset != -1 && (num < m_prefetchOffset || num >= m_prefetchOffset + m_prefetchCb))
		{
			m_clbs.RestrictFillInterval(SPInterval.FromOffsetCount(0L, m_fileLength));
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057835u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::SEEK OUTSIDE PREFETCH RANGE\tPos:{0}\t\tPFOffset\t{1}\tPFCb\t{2}\t{3}\n", num, m_prefetchOffset, m_prefetchCb, (m_spfile != null) ? m_spfile.ToString() : "No_m_spfile");
			}
			m_prefetchOffset = -1L;
			m_prefetchOffsetChunky = -1L;
		}
		m_seekpos = m_stm.Seek(cbDistance, seekOrigin);
		return (ulong)m_seekpos;
	}

	void IStreamBridge.PrefetchRange(long offset, long cb)
	{
		EnsureStream(fFromPrefetch: false);
		if (m_clbs == null)
		{
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1802057836u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::PrefetchRange\toffset\t{0}\tcb:\t{1}\t{2}\n", offset, cb, (m_spfile != null) ? m_spfile.ToString() : "No_m_spfile");
		}
		m_prefetchCb = cb;
		m_prefetchOffset = offset;
		if (offset >= m_prefetchOffsetChunky && offset + cb <= m_prefetchOffsetChunky + m_prefetchCbChunky)
		{
			return;
		}
		long num = cb;
		if (cb < 24120)
		{
			long num2 = (offset + cb) % 8040;
			if (cb + num2 < 24120)
			{
				num2 += 8040 * ((24120 - (cb + num2)) / 8040);
			}
			if (offset + cb > m_fileLength - num2)
			{
				num2 = m_fileLength - (offset + cb);
			}
			num += num2;
		}
		m_clbs.RestrictFillInterval(SPInterval.FromOffsetCount(offset, num));
		if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1802057837u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::PrefetchRange\toffsetChunky\t{0}\tcbChunky:\t{1}\t{2}\n", offset, num, (m_spfile != null) ? m_spfile.ToString() : "No_m_spfile");
		}
		m_prefetchCbChunky = num;
		m_prefetchOffsetChunky = offset;
	}

	void IDisposable.Dispose()
	{
		if (!m_disposed)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057838u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPCsiStreamBridge::Dispose Closing file\tName:{0}\tRead:{1}\tof Total:{2}\n", (m_spfile != null) ? m_spfile.Url : "No_m_spfile", m_cbReadTotal, m_fileLength);
			}
			if (m_closeStream && m_stm != null)
			{
				m_stm = (Stream)CleanupHelper.CloseOrDispose(m_stm, releaseComObject: false);
			}
			m_disposed = true;
		}
	}

	void IClose.Close()
	{
		((IDisposable)this).Dispose();
	}
}
