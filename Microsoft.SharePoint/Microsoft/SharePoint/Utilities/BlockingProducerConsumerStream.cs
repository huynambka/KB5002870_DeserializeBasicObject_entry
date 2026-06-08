using System;
using System.Collections.Concurrent;
using System.IO;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FBD RID: 8125
	internal sealed class BlockingProducerConsumerStream : Stream
	{
		// Token: 0x060140B9 RID: 82105 RVA: 0x007C3C7A File Offset: 0x007C1E7A
		public BlockingProducerConsumerStream(int capacity, long length)
		{
			this._blockBuffers = new BlockingCollection<byte[]>(capacity);
			this._length = length;
		}

		// Token: 0x17006077 RID: 24695
		// (get) Token: 0x060140BA RID: 82106 RVA: 0x007C3C95 File Offset: 0x007C1E95
		public override bool CanTimeout
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006078 RID: 24696
		// (get) Token: 0x060140BB RID: 82107 RVA: 0x007C3C98 File Offset: 0x007C1E98
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006079 RID: 24697
		// (get) Token: 0x060140BC RID: 82108 RVA: 0x007C3C9B File Offset: 0x007C1E9B
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700607A RID: 24698
		// (get) Token: 0x060140BD RID: 82109 RVA: 0x007C3C9E File Offset: 0x007C1E9E
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700607B RID: 24699
		// (get) Token: 0x060140BE RID: 82110 RVA: 0x007C3CA1 File Offset: 0x007C1EA1
		public override long Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x060140BF RID: 82111 RVA: 0x007C3CA9 File Offset: 0x007C1EA9
		public override void Flush()
		{
		}

		// Token: 0x1700607C RID: 24700
		// (get) Token: 0x060140C0 RID: 82112 RVA: 0x007C3CAB File Offset: 0x007C1EAB
		// (set) Token: 0x060140C1 RID: 82113 RVA: 0x007C3CB3 File Offset: 0x007C1EB3
		public long TotalBytesWritten { get; private set; }

		// Token: 0x1700607D RID: 24701
		// (get) Token: 0x060140C2 RID: 82114 RVA: 0x007C3CBC File Offset: 0x007C1EBC
		// (set) Token: 0x060140C3 RID: 82115 RVA: 0x007C3CC4 File Offset: 0x007C1EC4
		public int WriteCount { get; private set; }

		// Token: 0x1700607E RID: 24702
		// (get) Token: 0x060140C4 RID: 82116 RVA: 0x007C3CCD File Offset: 0x007C1ECD
		// (set) Token: 0x060140C5 RID: 82117 RVA: 0x007C3CD6 File Offset: 0x007C1ED6
		public override long Position
		{
			get
			{
				return (long)this._pos;
			}
			set
			{
				this._pos = (int)value;
			}
		}

		// Token: 0x060140C6 RID: 82118 RVA: 0x007C3CE0 File Offset: 0x007C1EE0
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060140C7 RID: 82119 RVA: 0x007C3CE7 File Offset: 0x007C1EE7
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060140C8 RID: 82120 RVA: 0x007C3CF0 File Offset: 0x007C1EF0
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			for (;;)
			{
				if (this._block != null)
				{
					int num2 = Math.Min(count - num, this._block.Length - this._pos);
					Buffer.BlockCopy(this._block, this._pos, buffer, offset + num, num2);
					this._pos += num2;
					num += num2;
					if (this._block.Length <= this._pos)
					{
						this._block = null;
						this._pos = 0;
					}
					if (num == count)
					{
						break;
					}
				}
				if (!this._blockBuffers.TryTake(out this._block, -1))
				{
					return num;
				}
			}
			return num;
		}

		// Token: 0x060140C9 RID: 82121 RVA: 0x007C3D80 File Offset: 0x007C1F80
		public override void Write(byte[] buffer, int offset, int count)
		{
			byte[] array = new byte[count];
			Buffer.BlockCopy(buffer, offset, array, 0, count);
			this._blockBuffers.Add(array);
			this.TotalBytesWritten += (long)count;
			this.WriteCount++;
		}

		// Token: 0x060140CA RID: 82122 RVA: 0x007C3DC7 File Offset: 0x007C1FC7
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				this._blockBuffers.Dispose();
			}
		}

		// Token: 0x0400D210 RID: 53776
		private byte[] _block;

		// Token: 0x0400D211 RID: 53777
		private int _pos;

		// Token: 0x0400D212 RID: 53778
		private long _length;

		// Token: 0x0400D213 RID: 53779
		private readonly BlockingCollection<byte[]> _blockBuffers;
	}
}
