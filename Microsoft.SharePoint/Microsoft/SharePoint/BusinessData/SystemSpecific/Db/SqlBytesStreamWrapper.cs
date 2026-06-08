using System;
using System.Data.SqlTypes;
using System.IO;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x0200375F RID: 14175
	internal class SqlBytesStreamWrapper : Stream
	{
		// Token: 0x06020D48 RID: 134472 RVA: 0x00B5E977 File Offset: 0x00B5CB77
		public SqlBytesStreamWrapper(SqlBytes inBytes)
		{
			this.bytes = inBytes;
			this.location = 0L;
		}

		// Token: 0x1700A71A RID: 42778
		// (get) Token: 0x06020D49 RID: 134473 RVA: 0x00B5E98E File Offset: 0x00B5CB8E
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700A71B RID: 42779
		// (get) Token: 0x06020D4A RID: 134474 RVA: 0x00B5E991 File Offset: 0x00B5CB91
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700A71C RID: 42780
		// (get) Token: 0x06020D4B RID: 134475 RVA: 0x00B5E994 File Offset: 0x00B5CB94
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06020D4C RID: 134476 RVA: 0x00B5E997 File Offset: 0x00B5CB97
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700A71D RID: 42781
		// (get) Token: 0x06020D4D RID: 134477 RVA: 0x00B5E99E File Offset: 0x00B5CB9E
		public override long Length
		{
			get
			{
				return this.bytes.Length;
			}
		}

		// Token: 0x1700A71E RID: 42782
		// (get) Token: 0x06020D4E RID: 134478 RVA: 0x00B5E9AB File Offset: 0x00B5CBAB
		// (set) Token: 0x06020D4F RID: 134479 RVA: 0x00B5E9B3 File Offset: 0x00B5CBB3
		public override long Position
		{
			get
			{
				return this.location;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06020D50 RID: 134480 RVA: 0x00B5E9BC File Offset: 0x00B5CBBC
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = (int)this.bytes.Read(this.location, buffer, offset, count);
			this.location += (long)num;
			return num;
		}

		// Token: 0x06020D51 RID: 134481 RVA: 0x00B5E9F0 File Offset: 0x00B5CBF0
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (origin == SeekOrigin.Begin)
			{
				if (offset < 0L)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				this.location = offset;
				return this.location;
			}
			else if (origin == SeekOrigin.Current)
			{
				if (offset < 0L)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				this.location += offset;
				return this.location;
			}
			else
			{
				if (origin != SeekOrigin.End)
				{
					throw new InvalidProgramException();
				}
				if (offset > 0L)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				this.location = this.Length + offset;
				return this.location;
			}
		}

		// Token: 0x06020D52 RID: 134482 RVA: 0x00B5EA75 File Offset: 0x00B5CC75
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06020D53 RID: 134483 RVA: 0x00B5EA7C File Offset: 0x00B5CC7C
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0401AAF3 RID: 109299
		private SqlBytes bytes;

		// Token: 0x0401AAF4 RID: 109300
		private long location;
	}
}
