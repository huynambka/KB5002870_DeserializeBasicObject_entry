using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020DB RID: 8411
	internal class SPSubStream : Stream
	{
		// Token: 0x06014A27 RID: 84519 RVA: 0x007FC5BB File Offset: 0x007FA7BB
		public SPSubStream(Stream baseStream, long start, long length)
			: this(baseStream, start, length, true)
		{
		}

		// Token: 0x06014A28 RID: 84520 RVA: 0x007FC5C7 File Offset: 0x007FA7C7
		public SPSubStream(Stream baseStream, long start, long length, bool seekBaseEachTime)
			: this(baseStream, start, length, seekBaseEachTime, true)
		{
		}

		// Token: 0x06014A29 RID: 84521 RVA: 0x007FC5D8 File Offset: 0x007FA7D8
		public SPSubStream(Stream baseStream, long start, long length, bool seekBaseEachTime, bool transferOwnership)
		{
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			if (!baseStream.CanSeek || !baseStream.CanRead)
			{
				throw new NotSupportedException("base stream must support seeking and reading");
			}
			if (start < 0L)
			{
				throw new ArgumentOutOfRangeException("start", start, "start position must not be negative");
			}
			if (start > baseStream.Length)
			{
				throw new ArgumentOutOfRangeException("start", start, "start position must be less than the total stream length (" + baseStream.Length.ToString() + ")");
			}
			if (length < 0L)
			{
				length = long.MaxValue;
			}
			this.m_length = Math.Min(length, baseStream.Length - start);
			this.m_baseStream = baseStream;
			this.m_start = start;
			this.m_seekBaseEachTime = seekBaseEachTime;
			this.m_ownsBaseStream = transferOwnership;
		}

		// Token: 0x170062BE RID: 25278
		// (get) Token: 0x06014A2A RID: 84522 RVA: 0x007FC6AF File Offset: 0x007FA8AF
		public override bool CanRead
		{
			get
			{
				return this.m_baseStream != null;
			}
		}

		// Token: 0x170062BF RID: 25279
		// (get) Token: 0x06014A2B RID: 84523 RVA: 0x007FC6BD File Offset: 0x007FA8BD
		public override bool CanSeek
		{
			get
			{
				return this.m_baseStream != null;
			}
		}

		// Token: 0x170062C0 RID: 25280
		// (get) Token: 0x06014A2C RID: 84524 RVA: 0x007FC6CB File Offset: 0x007FA8CB
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170062C1 RID: 25281
		// (get) Token: 0x06014A2D RID: 84525 RVA: 0x007FC6CE File Offset: 0x007FA8CE
		public override long Length
		{
			get
			{
				this.EnsureInitialized();
				return this.m_length;
			}
		}

		// Token: 0x170062C2 RID: 25282
		// (get) Token: 0x06014A2E RID: 84526 RVA: 0x007FC6DC File Offset: 0x007FA8DC
		// (set) Token: 0x06014A2F RID: 84527 RVA: 0x007FC6EA File Offset: 0x007FA8EA
		public override long Position
		{
			get
			{
				this.EnsureInitialized();
				return this.m_position;
			}
			set
			{
				if (value < 0L)
				{
					throw new IOException();
				}
				if (value > this.m_length)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06014A30 RID: 84528 RVA: 0x007FC714 File Offset: 0x007FA914
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.m_baseStream != null && this.m_ownsBaseStream)
				{
					this.m_baseStream.Close();
				}
			}
			finally
			{
				this.m_baseStream = null;
				base.Dispose(disposing);
			}
		}

		// Token: 0x06014A31 RID: 84529 RVA: 0x007FC760 File Offset: 0x007FA960
		public override void Flush()
		{
			this.m_baseStream.Flush();
		}

		// Token: 0x06014A32 RID: 84530 RVA: 0x007FC770 File Offset: 0x007FA970
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (this.m_baseStream == null)
			{
				throw new ObjectDisposedException("SubStream");
			}
			switch (origin)
			{
			case SeekOrigin.Begin:
				this.m_position = offset;
				break;
			case SeekOrigin.Current:
				this.m_position += offset;
				break;
			case SeekOrigin.End:
				this.m_position = this.m_length + offset;
				break;
			default:
				throw new ArgumentException("Unknown SeekOrigin value.");
			}
			this.m_neverSeeked = true;
			return this.m_position;
		}

		// Token: 0x06014A33 RID: 84531 RVA: 0x007FC7E7 File Offset: 0x007FA9E7
		public override void SetLength(long length)
		{
			if (length != this.m_length)
			{
				throw new ArgumentOutOfRangeException("length");
			}
		}

		// Token: 0x06014A34 RID: 84532 RVA: 0x007FC800 File Offset: 0x007FAA00
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.EnsureInitialized();
			long num = this.m_length - this.m_position;
			if ((long)count < num)
			{
				num = (long)count;
			}
			if (num == 0L)
			{
				return 0;
			}
			IDisposable disposable = null;
			if (!SPKillSwitch.IsActivated(SPSubStream.StreamAccessHintsKillSwitch, "2/7/2018", "StreamAccessHintsKillSwitch"))
			{
				disposable = new PushStreamAccessHints(new StreamAccessHints(StreamUpdateMode.Unknown, StreamReadMode.Sequential, uint.MaxValue, Range.CreateFromFirstAndSize(this.m_start, this.m_length)));
			}
			int num2;
			using (disposable)
			{
				num2 = this.m_baseStream.Read(buffer, offset, (int)num);
				this.UpdatePosition();
			}
			return num2;
		}

		// Token: 0x06014A35 RID: 84533 RVA: 0x007FCA04 File Offset: 0x007FAC04
		public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			this.EnsureInitialized();
			long numRemaining = this.m_length - this.m_position;
			if ((long)count < numRemaining)
			{
				numRemaining = (long)count;
			}
			int num;
			try
			{
				num = await this.m_baseStream.ReadAsync(buffer, offset, (int)numRemaining, cancellationToken);
			}
			finally
			{
				this.UpdatePosition();
			}
			return num;
		}

		// Token: 0x06014A36 RID: 84534 RVA: 0x007FCA6B File Offset: 0x007FAC6B
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException("The method or operation is not implemented.");
		}

		// Token: 0x06014A37 RID: 84535 RVA: 0x007FCA77 File Offset: 0x007FAC77
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			throw new NotImplementedException("The method or operation is not implemented.");
		}

		// Token: 0x06014A38 RID: 84536 RVA: 0x007FCA83 File Offset: 0x007FAC83
		private void UpdatePosition()
		{
			this.m_position = this.m_baseStream.Position - this.m_start;
		}

		// Token: 0x06014A39 RID: 84537 RVA: 0x007FCAA0 File Offset: 0x007FACA0
		private void EnsureInitialized()
		{
			if (this.m_baseStream == null)
			{
				throw new ObjectDisposedException("SPSubStream");
			}
			if (this.m_seekBaseEachTime || this.m_neverSeeked)
			{
				this.m_baseStream.Seek(this.m_start + this.m_position, SeekOrigin.Begin);
				if (this.m_neverSeeked)
				{
					this.m_neverSeeked = false;
				}
			}
		}

		// Token: 0x0400D756 RID: 55126
		private Stream m_baseStream;

		// Token: 0x0400D757 RID: 55127
		private long m_start;

		// Token: 0x0400D758 RID: 55128
		private long m_length;

		// Token: 0x0400D759 RID: 55129
		private long m_position;

		// Token: 0x0400D75A RID: 55130
		private bool m_seekBaseEachTime;

		// Token: 0x0400D75B RID: 55131
		private bool m_ownsBaseStream;

		// Token: 0x0400D75C RID: 55132
		private bool m_neverSeeked = true;

		// Token: 0x0400D75D RID: 55133
		private static readonly Guid StreamAccessHintsKillSwitch = new Guid("{6A903B33-F0F0-46FE-B717-8D432AF330BD}");
	}
}
