using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001A8E RID: 6798
	internal class SPChunkedStream : Stream
	{
		// Token: 0x06010FD4 RID: 69588 RVA: 0x00693C78 File Offset: 0x00691E78
		public SPChunkedStream()
		{
			this.m_buf = new SPChunkedArrayList<byte>(4096);
			this.m_cPos = 0;
		}

		// Token: 0x06010FD5 RID: 69589 RVA: 0x00693C97 File Offset: 0x00691E97
		public SPChunkedStream(int capacity)
		{
			this.m_buf = new SPChunkedArrayList<byte>(capacity);
			this.m_cPos = 0;
		}

		// Token: 0x06010FD6 RID: 69590 RVA: 0x00693CB2 File Offset: 0x00691EB2
		public SPChunkedStream(SPChunkedArrayList<byte> buf)
		{
			if (buf == null)
			{
				throw new ArgumentNullException();
			}
			this.m_buf = buf;
			this.m_cPos = 0;
		}

		// Token: 0x06010FD7 RID: 69591 RVA: 0x00693CD1 File Offset: 0x00691ED1
		public override void Flush()
		{
		}

		// Token: 0x170053AE RID: 21422
		// (get) Token: 0x06010FD8 RID: 69592 RVA: 0x00693CD3 File Offset: 0x00691ED3
		public override long Length
		{
			get
			{
				if (this.m_buf == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return (long)this.m_buf.Length;
			}
		}

		// Token: 0x170053AF RID: 21423
		// (get) Token: 0x06010FD9 RID: 69593 RVA: 0x00693CFA File Offset: 0x00691EFA
		public long Capacity
		{
			get
			{
				if (this.m_buf == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return (long)this.m_buf.Capacity;
			}
		}

		// Token: 0x170053B0 RID: 21424
		// (get) Token: 0x06010FDA RID: 69594 RVA: 0x00693D21 File Offset: 0x00691F21
		// (set) Token: 0x06010FDB RID: 69595 RVA: 0x00693D43 File Offset: 0x00691F43
		public override long Position
		{
			get
			{
				if (this.m_buf == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return (long)this.m_cPos;
			}
			set
			{
				if (this.m_buf == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				if (value > SPChunkedStream.MaxValue)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_cPos = (int)value;
			}
		}

		// Token: 0x06010FDC RID: 69596 RVA: 0x00693D74 File Offset: 0x00691F74
		public override void SetLength(long value)
		{
			if (value > SPChunkedStream.MaxValue)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.m_buf.SetLength((int)value);
		}

		// Token: 0x06010FDD RID: 69597 RVA: 0x00693D94 File Offset: 0x00691F94
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (this.m_buf == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			long num;
			switch (origin)
			{
			case SeekOrigin.Begin:
				num = 0L;
				break;
			case SeekOrigin.Current:
				num = (long)this.m_cPos;
				break;
			case SeekOrigin.End:
				num = (long)this.m_buf.Length;
				break;
			default:
				num = 0L;
				break;
			}
			num += offset;
			if (num < 0L)
			{
				throw new IOException("Seeking before the beginning of the stream");
			}
			if (num > SPChunkedStream.MaxValue)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.m_cPos = (int)num;
			return (long)this.m_cPos;
		}

		// Token: 0x06010FDE RID: 69598 RVA: 0x00693E24 File Offset: 0x00692024
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.m_buf == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (this.m_cPos >= this.m_buf.Length)
			{
				return 0;
			}
			int num = this.m_buf.Read(buffer, offset, this.m_cPos, count);
			this.m_cPos += num;
			return num;
		}

		// Token: 0x06010FDF RID: 69599 RVA: 0x00693E84 File Offset: 0x00692084
		public override int ReadByte()
		{
			if (this.m_buf == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (this.m_cPos >= this.m_buf.Length)
			{
				return -1;
			}
			byte b = 0;
			if (this.m_buf.Read(this.m_cPos, ref b))
			{
				this.m_cPos++;
				return (int)b;
			}
			return -1;
		}

		// Token: 0x06010FE0 RID: 69600 RVA: 0x00693EE7 File Offset: 0x006920E7
		internal unsafe virtual uint ReadAt(long offset, byte* data, uint cb)
		{
			if (this.m_buf == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			return SPChunkedStream.ReadAt(this.m_buf, offset, data, cb);
		}

		// Token: 0x06010FE1 RID: 69601 RVA: 0x00693F10 File Offset: 0x00692110
		internal unsafe static uint ReadAt(SPChunkedArrayList<byte> buf, long offset, byte* data, uint cb)
		{
			int num = ((cb > (uint)SPChunkedStream.MaxValue) ? ((int)SPChunkedStream.MaxValue) : ((int)cb));
			if (offset > (long)buf.Length || offset > SPChunkedStream.MaxValue)
			{
				return 0U;
			}
			if (offset + (long)num > (long)buf.Length)
			{
				num = (int)((long)buf.Length - offset);
			}
			if (num == 0)
			{
				return 0U;
			}
			int num2 = (int)offset;
			int i = num;
			int num3 = SPChunkedArray<byte>.GetChunkIndex(num2);
			int offsetInChunk = SPChunkedArray<byte>.GetOffsetInChunk(num2);
			SPArrayChunk<byte> sparrayChunk = buf.GetChunk(num3);
			byte[] array = sparrayChunk.ArrayChunk;
			if (offsetInChunk + num <= SPChunkedArray<byte>.ChunkSize)
			{
				Marshal.Copy(array, offsetInChunk, (IntPtr)((void*)data), i);
			}
			else
			{
				Marshal.Copy(array, offsetInChunk, (IntPtr)((void*)data), SPChunkedArray<byte>.ChunkSize - offsetInChunk);
				i -= SPChunkedArray<byte>.ChunkSize - offsetInChunk;
				data += SPChunkedArray<byte>.ChunkSize - offsetInChunk;
				while (i > SPChunkedArray<byte>.ChunkSize)
				{
					num3++;
					sparrayChunk = buf.GetChunk(num3);
					array = sparrayChunk.ArrayChunk;
					Marshal.Copy(array, 0, (IntPtr)((void*)data), SPChunkedArray<byte>.ChunkSize);
					i -= SPChunkedArray<byte>.ChunkSize;
					data += SPChunkedArray<byte>.ChunkSize;
				}
				if (i > 0)
				{
					num3++;
					sparrayChunk = buf.GetChunk(num3);
					array = sparrayChunk.ArrayChunk;
					Marshal.Copy(array, 0, (IntPtr)((void*)data), i);
				}
			}
			return (uint)num;
		}

		// Token: 0x06010FE2 RID: 69602 RVA: 0x00694043 File Offset: 0x00692243
		internal unsafe uint WriteAt(long offset, byte* data, uint cb)
		{
			if (this.m_buf == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			return SPChunkedStream.WriteAt(this.m_buf, offset, data, cb);
		}

		// Token: 0x06010FE3 RID: 69603 RVA: 0x0069406C File Offset: 0x0069226C
		internal unsafe static uint WriteAt(SPChunkedArrayList<byte> buf, long offset, byte* data, uint cb)
		{
			if (offset > SPChunkedStream.MaxValue)
			{
				throw SPUtility.GetStandardArgumentException("offset");
			}
			if (offset + (long)((ulong)cb) > SPChunkedStream.MaxValue)
			{
				throw SPUtility.GetStandardArgumentException("cb");
			}
			if (offset + (long)((ulong)cb) > (long)buf.Length)
			{
				buf.SetLength((int)(offset + (long)((ulong)cb)));
			}
			int num = (int)offset;
			int num2 = SPChunkedArray<byte>.GetChunkIndex(num);
			int offsetInChunk = SPChunkedArray<byte>.GetOffsetInChunk(num);
			SPArrayChunk<byte> sparrayChunk = buf.GetChunk(num2);
			byte[] array = sparrayChunk.ArrayChunk;
			if (offsetInChunk + (int)cb <= SPChunkedArray<byte>.ChunkSize)
			{
				Marshal.Copy((IntPtr)((void*)data), array, offsetInChunk, (int)cb);
			}
			else
			{
				Marshal.Copy((IntPtr)((void*)data), array, offsetInChunk, SPChunkedArray<byte>.ChunkSize - offsetInChunk);
				int i = (int)(cb - (uint)(SPChunkedArray<byte>.ChunkSize - offsetInChunk));
				data += SPChunkedArray<byte>.ChunkSize - offsetInChunk;
				while (i > SPChunkedArray<byte>.ChunkSize)
				{
					num2++;
					sparrayChunk = buf.GetChunk(num2);
					array = sparrayChunk.ArrayChunk;
					Marshal.Copy((IntPtr)((void*)data), array, 0, SPChunkedArray<byte>.ChunkSize);
					i -= SPChunkedArray<byte>.ChunkSize;
					data += SPChunkedArray<byte>.ChunkSize;
				}
				if (i > 0)
				{
					num2++;
					sparrayChunk = buf.GetChunk(num2);
					array = sparrayChunk.ArrayChunk;
					Marshal.Copy((IntPtr)((void*)data), array, 0, i);
				}
			}
			return cb;
		}

		// Token: 0x06010FE4 RID: 69604 RVA: 0x00694195 File Offset: 0x00692395
		internal void WriteValue(XmlWriter writer)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06010FE5 RID: 69605 RVA: 0x0069419C File Offset: 0x0069239C
		internal void WriteString(XmlWriter writer)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06010FE6 RID: 69606 RVA: 0x006941A3 File Offset: 0x006923A3
		internal void WriteRaw(XmlWriter writer)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06010FE7 RID: 69607 RVA: 0x006941AA File Offset: 0x006923AA
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.m_buf == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			this.m_buf.Write(buffer, offset, this.m_cPos, count);
			this.m_cPos += count;
		}

		// Token: 0x06010FE8 RID: 69608 RVA: 0x006941E8 File Offset: 0x006923E8
		public override void WriteByte(byte value)
		{
			if (this.m_buf == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			this.m_buf.Write(value, this.m_cPos);
			this.m_cPos++;
		}

		// Token: 0x170053B1 RID: 21425
		// (get) Token: 0x06010FE9 RID: 69609 RVA: 0x00694223 File Offset: 0x00692423
		public override bool CanRead
		{
			get
			{
				if (this.m_buf == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return true;
			}
		}

		// Token: 0x170053B2 RID: 21426
		// (get) Token: 0x06010FEA RID: 69610 RVA: 0x0069423F File Offset: 0x0069243F
		public override bool CanSeek
		{
			get
			{
				if (this.m_buf == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return true;
			}
		}

		// Token: 0x170053B3 RID: 21427
		// (get) Token: 0x06010FEB RID: 69611 RVA: 0x0069425B File Offset: 0x0069245B
		public override bool CanTimeout
		{
			get
			{
				if (this.m_buf == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return false;
			}
		}

		// Token: 0x170053B4 RID: 21428
		// (get) Token: 0x06010FEC RID: 69612 RVA: 0x00694277 File Offset: 0x00692477
		public override bool CanWrite
		{
			get
			{
				if (this.m_buf == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return true;
			}
		}

		// Token: 0x170053B5 RID: 21429
		// (get) Token: 0x06010FED RID: 69613 RVA: 0x00694293 File Offset: 0x00692493
		public int ChunkSize
		{
			get
			{
				return SPChunkedArray<byte>.ChunkSize;
			}
		}

		// Token: 0x06010FEE RID: 69614 RVA: 0x0069429A File Offset: 0x0069249A
		public override void Close()
		{
			base.Close();
		}

		// Token: 0x06010FEF RID: 69615 RVA: 0x006942A2 File Offset: 0x006924A2
		protected override void Dispose(bool disposing)
		{
			if (this.m_disposed)
			{
				return;
			}
			if (disposing)
			{
				this.m_buf = null;
				this.m_disposed = true;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06010FF0 RID: 69616 RVA: 0x006942C8 File Offset: 0x006924C8
		public static void CopyStream(Stream sourceStream, SPChunkedStream destStream, long cbLength)
		{
			byte[] array = new byte[65536];
			try
			{
				sourceStream.Position = 0L;
				int num;
				do
				{
					num = sourceStream.Read(array, 0, array.Length);
					if (num > 0)
					{
						destStream.Write(array, 0, (cbLength < (long)num) ? ((int)cbLength) : num);
						cbLength -= (long)num;
					}
				}
				while (num >= array.Length && cbLength > 0L);
			}
			catch (Exception)
			{
				destStream.Close();
				destStream.Dispose();
				throw;
			}
		}

		// Token: 0x0400AE4C RID: 44620
		private SPChunkedArrayList<byte> m_buf;

		// Token: 0x0400AE4D RID: 44621
		private int m_cPos;

		// Token: 0x0400AE4E RID: 44622
		private bool m_disposed;

		// Token: 0x0400AE4F RID: 44623
		public static long MaxValue = 2147483647L;
	}
}
