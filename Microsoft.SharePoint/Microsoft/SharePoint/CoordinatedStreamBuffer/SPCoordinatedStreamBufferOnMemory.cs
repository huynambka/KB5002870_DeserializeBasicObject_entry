using System;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A96 RID: 6806
	internal class SPCoordinatedStreamBufferOnMemory : SPCoordinatedStreamBuffer
	{
		// Token: 0x06011044 RID: 69700 RVA: 0x00695255 File Offset: 0x00693455
		internal SPCoordinatedStreamBufferOnMemory(int cb)
			: base((long)cb)
		{
			this.m_cms = null;
			this.m_buf = new SPChunkedArrayList<byte>(cb);
		}

		// Token: 0x06011045 RID: 69701 RVA: 0x00695272 File Offset: 0x00693472
		public override void SetLength(long length)
		{
			if (0L > length || length > 2147483647L)
			{
				throw new ArgumentException("length");
			}
			this.m_buf.SetLength((int)length);
		}

		// Token: 0x06011046 RID: 69702 RVA: 0x0069529C File Offset: 0x0069349C
		public override long FillAtOffsetFromDataReader(long offset, SqlDataReader dr, int column)
		{
			long bytes = dr.GetBytes(column, 0L, null, 0, 0);
			if (offset > 2147483647L || offset + bytes > 2147483647L)
			{
				throw new ArgumentException("offset");
			}
			if (offset + bytes > (long)this.m_buf.Length)
			{
				this.m_buf.SetLength((int)(offset + bytes));
			}
			int num = (int)offset;
			int i = (int)bytes;
			long num2 = 0L;
			int num3 = SPChunkedArray<byte>.GetChunkIndex(num);
			int offsetInChunk = SPChunkedArray<byte>.GetOffsetInChunk(num);
			SPArrayChunk<byte> sparrayChunk = this.m_buf.GetChunk(num3);
			byte[] array = sparrayChunk.ArrayChunk;
			if (offsetInChunk + i <= SPChunkedArray<byte>.ChunkSize)
			{
				dr.GetBytes(column, num2, array, offsetInChunk, i);
			}
			else
			{
				dr.GetBytes(column, num2, array, offsetInChunk, SPChunkedArray<byte>.ChunkSize - offsetInChunk);
				i -= SPChunkedArray<byte>.ChunkSize - offsetInChunk;
				num2 += (long)(SPChunkedArray<byte>.ChunkSize - offsetInChunk);
				while (i > SPChunkedArray<byte>.ChunkSize)
				{
					num3++;
					sparrayChunk = this.m_buf.GetChunk(num3);
					array = sparrayChunk.ArrayChunk;
					dr.GetBytes(column, num2, array, 0, SPChunkedArray<byte>.ChunkSize);
					i -= SPChunkedArray<byte>.ChunkSize;
					num2 += (long)SPChunkedArray<byte>.ChunkSize;
				}
				if (i > 0)
				{
					num3++;
					sparrayChunk = this.m_buf.GetChunk(num3);
					array = sparrayChunk.ArrayChunk;
					dr.GetBytes(column, num2, array, 0, i);
				}
			}
			base.MarkFilled(SPInterval.FromOffsetCount(offset, bytes));
			return bytes;
		}

		// Token: 0x06011047 RID: 69703 RVA: 0x006953F8 File Offset: 0x006935F8
		[PreserveSig]
		public unsafe override int FillAtOffsetFromIntPtr(long offset, byte* data, uint length)
		{
			if (offset > 2147483647L || offset + (long)((ulong)length) > 2147483647L || length > 2147483647U)
			{
				return -2147024809;
			}
			if (offset + (long)((ulong)length) > (long)this.m_buf.Length)
			{
				this.SetLength(offset + (long)((ulong)length));
			}
			SPChunkedStream.WriteAt(this.m_buf, offset, data, length);
			base.MarkFilled(SPInterval.FromOffsetCount(offset, (long)((ulong)length)));
			return 0;
		}

		// Token: 0x06011048 RID: 69704 RVA: 0x00695464 File Offset: 0x00693664
		public override void FillAtOffsetFromByteArray(long offset, byte[] rgb, int length, int rgbOffset)
		{
			if (offset > 2147483647L || offset + (long)length > 2147483647L)
			{
				throw new ArgumentException("offset");
			}
			if (offset + (long)length > (long)this.m_buf.Length)
			{
				this.m_buf.SetLength((int)(offset + (long)length));
			}
			this.m_buf.WritePrivateChunk(rgb, rgbOffset, (int)offset, length);
			base.MarkFilled(SPInterval.FromOffsetCount(offset, (long)length));
		}

		// Token: 0x06011049 RID: 69705 RVA: 0x006954D3 File Offset: 0x006936D3
		public override void FillFromChunkedByteArray(SPChunkedArray<byte> chunkedarr)
		{
			this.m_buf.FastCopyChunks(chunkedarr);
			base.MarkFilled(SPInterval.FromOffsetCount(0L, (long)chunkedarr.Length));
		}

		// Token: 0x0601104A RID: 69706 RVA: 0x006954F5 File Offset: 0x006936F5
		public override Stream GetStream()
		{
			this.EnsureStream();
			return this.m_cms;
		}

		// Token: 0x0601104B RID: 69707 RVA: 0x00695503 File Offset: 0x00693703
		public override ILockBytes GetLockBytes()
		{
			this.EnsureStream();
			return this.m_cms.GetLockBytes();
		}

		// Token: 0x0601104C RID: 69708 RVA: 0x00695516 File Offset: 0x00693716
		private void EnsureStream()
		{
			if (this.m_cms == null)
			{
				this.m_cms = new SPCoordinatedMemoryStream(this.m_buf, this);
			}
		}

		// Token: 0x0400AE64 RID: 44644
		private const int E_INVALIDARG = -2147024809;

		// Token: 0x0400AE65 RID: 44645
		private const int S_OK = 0;

		// Token: 0x0400AE66 RID: 44646
		private SPCoordinatedMemoryStream m_cms;

		// Token: 0x0400AE67 RID: 44647
		private SPChunkedArrayList<byte> m_buf;
	}
}
