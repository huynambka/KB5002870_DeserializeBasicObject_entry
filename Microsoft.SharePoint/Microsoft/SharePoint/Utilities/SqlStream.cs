using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200218A RID: 8586
	internal class SqlStream : Stream
	{
		// Token: 0x06015171 RID: 86385 RVA: 0x008201D5 File Offset: 0x0081E3D5
		public SqlStream(IDataReader reader, string columnName, bool ownsReader)
		{
			this.position = 0L;
			this.reader = reader;
			this.columnOrdinal = reader.GetOrdinal(columnName);
			this.ownsReader = ownsReader;
		}

		// Token: 0x06015172 RID: 86386 RVA: 0x00820200 File Offset: 0x0081E400
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06015173 RID: 86387 RVA: 0x00820208 File Offset: 0x0081E408
		public override int Read(byte[] buffer, int offset, int count)
		{
			long bytes = this.reader.GetBytes(this.columnOrdinal, this.position, buffer, offset, count);
			this.position += bytes;
			return (int)bytes;
		}

		// Token: 0x06015174 RID: 86388 RVA: 0x00820240 File Offset: 0x0081E440
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06015175 RID: 86389 RVA: 0x00820247 File Offset: 0x0081E447
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06015176 RID: 86390 RVA: 0x0082024E File Offset: 0x0081E44E
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x170064AE RID: 25774
		// (get) Token: 0x06015177 RID: 86391 RVA: 0x00820255 File Offset: 0x0081E455
		// (set) Token: 0x06015178 RID: 86392 RVA: 0x0082025C File Offset: 0x0081E45C
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170064AF RID: 25775
		// (get) Token: 0x06015179 RID: 86393 RVA: 0x00820263 File Offset: 0x0081E463
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170064B0 RID: 25776
		// (get) Token: 0x0601517A RID: 86394 RVA: 0x0082026A File Offset: 0x0081E46A
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170064B1 RID: 25777
		// (get) Token: 0x0601517B RID: 86395 RVA: 0x0082026D File Offset: 0x0081E46D
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170064B2 RID: 25778
		// (get) Token: 0x0601517C RID: 86396 RVA: 0x00820270 File Offset: 0x0081E470
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601517D RID: 86397 RVA: 0x00820273 File Offset: 0x0081E473
		protected override void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				if (this.ownsReader)
				{
					this.reader.Dispose();
				}
				this.disposed = true;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0400DBA3 RID: 56227
		private long position;

		// Token: 0x0400DBA4 RID: 56228
		private IDataReader reader;

		// Token: 0x0400DBA5 RID: 56229
		private int columnOrdinal;

		// Token: 0x0400DBA6 RID: 56230
		private bool disposed;

		// Token: 0x0400DBA7 RID: 56231
		private bool ownsReader;
	}
}
