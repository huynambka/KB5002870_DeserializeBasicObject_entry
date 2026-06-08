using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedStreamBufferOnMemory : SPCoordinatedStreamBuffer
{
	private const int E_INVALIDARG = -2147024809;

	private const int S_OK = 0;

	private SPCoordinatedMemoryStream m_cms;

	private SPChunkedArrayList<byte> m_buf;

	internal SPCoordinatedStreamBufferOnMemory(int cb)
		: base(cb)
	{
		m_cms = null;
		m_buf = new SPChunkedArrayList<byte>(cb);
	}

	public override void SetLength(long length)
	{
		if (0 > length || length > int.MaxValue)
		{
			throw new ArgumentException("length");
		}
		m_buf.SetLength((int)length);
	}

	public override long FillAtOffsetFromDataReader(long offset, SqlDataReader dr, int column)
	{
		long bytes = dr.GetBytes(column, 0L, null, 0, 0);
		if (offset > int.MaxValue || offset + bytes > int.MaxValue)
		{
			throw new ArgumentException("offset");
		}
		if (offset + bytes > m_buf.Length)
		{
			m_buf.SetLength((int)(offset + bytes));
		}
		int index = (int)offset;
		int num = (int)bytes;
		long num2 = 0L;
		int num3 = SPChunkedArray<byte>.GetChunkIndex(index);
		int offsetInChunk = SPChunkedArray<byte>.GetOffsetInChunk(index);
		SPArrayChunk<byte> chunk = m_buf.GetChunk(num3);
		byte[] arrayChunk = chunk.ArrayChunk;
		if (offsetInChunk + num <= SPChunkedArray<byte>.ChunkSize)
		{
			dr.GetBytes(column, num2, arrayChunk, offsetInChunk, num);
		}
		else
		{
			dr.GetBytes(column, num2, arrayChunk, offsetInChunk, SPChunkedArray<byte>.ChunkSize - offsetInChunk);
			num -= SPChunkedArray<byte>.ChunkSize - offsetInChunk;
			num2 += SPChunkedArray<byte>.ChunkSize - offsetInChunk;
			while (num > SPChunkedArray<byte>.ChunkSize)
			{
				num3++;
				chunk = m_buf.GetChunk(num3);
				arrayChunk = chunk.ArrayChunk;
				dr.GetBytes(column, num2, arrayChunk, 0, SPChunkedArray<byte>.ChunkSize);
				num -= SPChunkedArray<byte>.ChunkSize;
				num2 += SPChunkedArray<byte>.ChunkSize;
			}
			if (num > 0)
			{
				num3++;
				chunk = m_buf.GetChunk(num3);
				arrayChunk = chunk.ArrayChunk;
				dr.GetBytes(column, num2, arrayChunk, 0, num);
			}
		}
		MarkFilled(SPInterval.FromOffsetCount(offset, bytes));
		return bytes;
	}

	[PreserveSig]
	public unsafe override int FillAtOffsetFromIntPtr(long offset, byte* data, uint length)
	{
		if (offset > int.MaxValue || offset + length > int.MaxValue || length > int.MaxValue)
		{
			return -2147024809;
		}
		if (offset + length > m_buf.Length)
		{
			SetLength(offset + length);
		}
		SPChunkedStream.WriteAt(m_buf, offset, data, length);
		MarkFilled(SPInterval.FromOffsetCount(offset, length));
		return 0;
	}

	public override void FillAtOffsetFromByteArray(long offset, byte[] rgb, int length, int rgbOffset)
	{
		if (offset > int.MaxValue || offset + length > int.MaxValue)
		{
			throw new ArgumentException("offset");
		}
		if (offset + length > m_buf.Length)
		{
			m_buf.SetLength((int)(offset + length));
		}
		m_buf.WritePrivateChunk(rgb, rgbOffset, (int)offset, length);
		MarkFilled(SPInterval.FromOffsetCount(offset, length));
	}

	public override void FillFromChunkedByteArray(SPChunkedArray<byte> chunkedarr)
	{
		m_buf.FastCopyChunks(chunkedarr);
		MarkFilled(SPInterval.FromOffsetCount(0L, chunkedarr.Length));
	}

	public override Stream GetStream()
	{
		EnsureStream();
		return m_cms;
	}

	public override ILockBytes GetLockBytes()
	{
		EnsureStream();
		return m_cms.GetLockBytes();
	}

	private void EnsureStream()
	{
		if (m_cms == null)
		{
			m_cms = new SPCoordinatedMemoryStream(m_buf, this);
		}
	}
}
