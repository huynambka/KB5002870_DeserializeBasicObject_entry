using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003520 RID: 13600
	internal class DuplicateStream : Stream
	{
		// Token: 0x0601FB4D RID: 129869 RVA: 0x00AFE34A File Offset: 0x00AFC54A
		internal DuplicateStream(Stream source)
		{
			if (source == null)
			{
				throw new ArgumentNullException();
			}
			this.source = DuplicateStream.OriginalStream(source);
		}

		// Token: 0x1700A318 RID: 41752
		// (get) Token: 0x0601FB4E RID: 129870 RVA: 0x00AFE367 File Offset: 0x00AFC567
		internal Stream Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x1700A319 RID: 41753
		// (get) Token: 0x0601FB4F RID: 129871 RVA: 0x00AFE36F File Offset: 0x00AFC56F
		public override bool CanRead
		{
			get
			{
				return this.source.CanRead;
			}
		}

		// Token: 0x1700A31A RID: 41754
		// (get) Token: 0x0601FB50 RID: 129872 RVA: 0x00AFE37C File Offset: 0x00AFC57C
		public override bool CanWrite
		{
			get
			{
				return this.source.CanWrite;
			}
		}

		// Token: 0x1700A31B RID: 41755
		// (get) Token: 0x0601FB51 RID: 129873 RVA: 0x00AFE389 File Offset: 0x00AFC589
		public override bool CanSeek
		{
			get
			{
				return this.source.CanSeek;
			}
		}

		// Token: 0x1700A31C RID: 41756
		// (get) Token: 0x0601FB52 RID: 129874 RVA: 0x00AFE396 File Offset: 0x00AFC596
		public override long Length
		{
			get
			{
				return this.source.Length;
			}
		}

		// Token: 0x1700A31D RID: 41757
		// (get) Token: 0x0601FB53 RID: 129875 RVA: 0x00AFE3A3 File Offset: 0x00AFC5A3
		// (set) Token: 0x0601FB54 RID: 129876 RVA: 0x00AFE3AB File Offset: 0x00AFC5AB
		public override long Position
		{
			get
			{
				return this.position;
			}
			set
			{
				this.position = value;
			}
		}

		// Token: 0x0601FB55 RID: 129877 RVA: 0x00AFE3B4 File Offset: 0x00AFC5B4
		internal static Stream OriginalStream(Stream stream)
		{
			DuplicateStream duplicateStream = stream as DuplicateStream;
			if (duplicateStream == null)
			{
				return stream;
			}
			return duplicateStream.Source;
		}

		// Token: 0x0601FB56 RID: 129878 RVA: 0x00AFE3D3 File Offset: 0x00AFC5D3
		public override void Flush()
		{
			this.source.Flush();
		}

		// Token: 0x0601FB57 RID: 129879 RVA: 0x00AFE3E0 File Offset: 0x00AFC5E0
		public override void SetLength(long value)
		{
			this.source.SetLength(value);
		}

		// Token: 0x0601FB58 RID: 129880 RVA: 0x00AFE3EE File Offset: 0x00AFC5EE
		public override void Close()
		{
			this.source.Close();
		}

		// Token: 0x0601FB59 RID: 129881 RVA: 0x00AFE3FC File Offset: 0x00AFC5FC
		public override int Read(byte[] buffer, int offset, int count)
		{
			long num = this.source.Position;
			this.source.Position = this.position;
			int num2 = this.source.Read(buffer, offset, count);
			this.position = this.source.Position;
			this.source.Position = num;
			return num2;
		}

		// Token: 0x0601FB5A RID: 129882 RVA: 0x00AFE454 File Offset: 0x00AFC654
		public override void Write(byte[] buffer, int offset, int count)
		{
			long num = this.source.Position;
			this.source.Position = this.position;
			this.source.Write(buffer, offset, count);
			this.position = this.source.Position;
			this.source.Position = num;
		}

		// Token: 0x0601FB5B RID: 129883 RVA: 0x00AFE4AC File Offset: 0x00AFC6AC
		public override long Seek(long offset, SeekOrigin origin)
		{
			long num = 0L;
			if (origin == SeekOrigin.Current)
			{
				num = this.position;
			}
			else if (origin == SeekOrigin.End)
			{
				num = this.Length;
			}
			this.position = num + offset;
			return this.position;
		}

		// Token: 0x04019EA0 RID: 106144
		private Stream source;

		// Token: 0x04019EA1 RID: 106145
		private long position;
	}
}
