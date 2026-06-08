using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Library;

internal class SPStreamOnCsiStreamBridge : Stream
{
	private IStreamBridge m_csistmb;

	private bool m_disposed;

	private long m_cbReadTotal;

	private long m_seekPos;

	public override bool CanRead => true;

	public override bool CanWrite => false;

	public override bool CanSeek => m_csistmb.CanSeek();

	public override long Length => (long)m_csistmb.Size();

	public override long Position
	{
		get
		{
			return (long)m_csistmb.Seek(0L, (tagSeekOrigin)1);
		}
		set
		{
			m_seekPos = (long)m_csistmb.Seek(value, (tagSeekOrigin)0);
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1802057782u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPStreamOnCsiStreamBridge::Position Offset {0}, NewPos {1}\n", value, m_seekPos);
			}
		}
	}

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
			if (num < 0)
			{
				throw new ArgumentOutOfRangeException("csistmb", SPResource.GetString("StreamReadNegativeCountException"));
			}
		}
		catch (COMException ex)
		{
			ULS.SendTraceTag(1802057781u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, "SPStreamOnCsiStreamBridge::GetStream Bridge.Size Error {0}\n", ex.ErrorCode);
		}
		if (num <= 4096 || (alwaysCloneStream && num <= SPUtility.GetLargeObjChunkSize()))
		{
			byte[] array = new byte[num];
			GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			try
			{
				csistmb.Read(gCHandle.AddrOfPinnedObject(), (uint)num);
			}
			finally
			{
				gCHandle.Free();
				CleanupHelper.CloseOrDispose(csistmb, releaseComObject: true);
			}
			return new MemoryStream(array, writable: false);
		}
		if (alwaysCloneStream)
		{
			SPChunkedStream sPChunkedStream = new SPChunkedStream();
			using SPStreamOnCsiStreamBridge sPStreamOnCsiStreamBridge = new SPStreamOnCsiStreamBridge(csistmb);
			sPStreamOnCsiStreamBridge.CopyTo(sPChunkedStream, sPChunkedStream.ChunkSize);
			return sPChunkedStream;
		}
		return new SPStreamOnCsiStreamBridge(csistmb);
	}

	private SPStreamOnCsiStreamBridge(IStreamBridge csistmb)
	{
		m_csistmb = csistmb;
	}

	protected override void Dispose(bool disposing)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		try
		{
			if (m_disposed)
			{
				return;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
			{
				try
				{
					ULS.SendTraceTag(1802057783u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPStreamOnCsiStreamBridge::Dispose Closing file. Total bytes Read:{0} of {1}\n", m_cbReadTotal, m_csistmb.Size());
				}
				catch
				{
				}
			}
			m_csistmb = (IStreamBridge)CleanupHelper.CloseOrDispose(m_csistmb, releaseComObject: true);
			m_disposed = true;
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public override void Flush()
	{
	}

	public override int Read([In][Out] byte[] buffer, int offset, int count)
	{
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count", SPResource.GetString("StreamReadNegativeCountException"));
		}
		uint num = 0u;
		byte[] array = null;
		if (offset != 0)
		{
			array = new byte[buffer.Length];
		}
		GCHandle gCHandle = ((array == null) ? GCHandle.Alloc(buffer, GCHandleType.Pinned) : GCHandle.Alloc(array, GCHandleType.Pinned));
		try
		{
			num = m_csistmb.Read(gCHandle.AddrOfPinnedObject(), (uint)count);
		}
		finally
		{
			gCHandle.Free();
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1802057784u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPStreamOnCsiStreamBridge::Read\tPos:{0}\tcbRequest\t{1}\tcbActual\t{2}\n", m_seekPos, count, num);
			m_cbReadTotal += num;
		}
		if (array != null && num != 0)
		{
			Array.Copy(array, 0L, buffer, offset, num);
		}
		m_seekPos += num;
		return (int)num;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (ULS.ShouldTrace(ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1802057785u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "SPStreamOnCsiStreamBridge::Seek Offset {0} origin {1}\n", offset, origin);
		}
		if (0 == offset && SeekOrigin.Current == origin)
		{
			return Position;
		}
		tagSeekOrigin val = (tagSeekOrigin)0;
		switch (origin)
		{
		case SeekOrigin.Begin:
			val = (tagSeekOrigin)0;
			break;
		case SeekOrigin.Current:
			val = (tagSeekOrigin)1;
			break;
		case SeekOrigin.End:
			val = (tagSeekOrigin)2;
			break;
		}
		m_seekPos = (long)m_csistmb.Seek(offset, val);
		return m_seekPos;
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}
}
