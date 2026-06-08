using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x02003543 RID: 13635
	internal class OffsetStream : Stream
	{
		// Token: 0x0601FBCC RID: 129996 RVA: 0x00AFE6A0 File Offset: 0x00AFC8A0
		internal OffsetStream(Stream source, long offset)
		{
			if (source == null)
			{
				throw new ArgumentNullException();
			}
			this.source = source;
			this.offset = offset;
			this.source.Seek(offset, SeekOrigin.Current);
		}

		// Token: 0x1700A323 RID: 41763
		// (get) Token: 0x0601FBCD RID: 129997 RVA: 0x00AFE6CD File Offset: 0x00AFC8CD
		public override bool CanRead
		{
			get
			{
				return this.source.CanRead;
			}
		}

		// Token: 0x1700A324 RID: 41764
		// (get) Token: 0x0601FBCE RID: 129998 RVA: 0x00AFE6DA File Offset: 0x00AFC8DA
		public override bool CanWrite
		{
			get
			{
				return this.source.CanWrite;
			}
		}

		// Token: 0x1700A325 RID: 41765
		// (get) Token: 0x0601FBCF RID: 129999 RVA: 0x00AFE6E7 File Offset: 0x00AFC8E7
		public override bool CanSeek
		{
			get
			{
				return this.source.CanSeek;
			}
		}

		// Token: 0x1700A326 RID: 41766
		// (get) Token: 0x0601FBD0 RID: 130000 RVA: 0x00AFE6F4 File Offset: 0x00AFC8F4
		public override long Length
		{
			get
			{
				return this.source.Length - this.offset;
			}
		}

		// Token: 0x1700A327 RID: 41767
		// (get) Token: 0x0601FBD1 RID: 130001 RVA: 0x00AFE708 File Offset: 0x00AFC908
		// (set) Token: 0x0601FBD2 RID: 130002 RVA: 0x00AFE71C File Offset: 0x00AFC91C
		public override long Position
		{
			get
			{
				return this.source.Position - this.offset;
			}
			set
			{
				this.source.Position = value + this.offset;
			}
		}

		// Token: 0x0601FBD3 RID: 130003 RVA: 0x00AFE731 File Offset: 0x00AFC931
		public override int Read(byte[] buffer, int start, int count)
		{
			return this.source.Read(buffer, start, count);
		}

		// Token: 0x0601FBD4 RID: 130004 RVA: 0x00AFE741 File Offset: 0x00AFC941
		public override void Write(byte[] buffer, int start, int count)
		{
			this.source.Write(buffer, start, count);
		}

		// Token: 0x0601FBD5 RID: 130005 RVA: 0x00AFE751 File Offset: 0x00AFC951
		public override int ReadByte()
		{
			return this.source.ReadByte();
		}

		// Token: 0x0601FBD6 RID: 130006 RVA: 0x00AFE75E File Offset: 0x00AFC95E
		public override void WriteByte(byte value)
		{
			this.source.WriteByte(value);
		}

		// Token: 0x0601FBD7 RID: 130007 RVA: 0x00AFE76C File Offset: 0x00AFC96C
		public override void Flush()
		{
			this.source.Flush();
		}

		// Token: 0x0601FBD8 RID: 130008 RVA: 0x00AFE779 File Offset: 0x00AFC979
		public override long Seek(long seekOffset, SeekOrigin seekOrigin)
		{
			return this.source.Seek(seekOffset + ((seekOrigin == SeekOrigin.Begin) ? this.offset : 0L), seekOrigin) - this.offset;
		}

		// Token: 0x0601FBD9 RID: 130009 RVA: 0x00AFE79D File Offset: 0x00AFC99D
		public override void SetLength(long value)
		{
			this.source.SetLength(value + this.offset);
		}

		// Token: 0x0601FBDA RID: 130010 RVA: 0x00AFE7B2 File Offset: 0x00AFC9B2
		public override void Close()
		{
			this.source.Close();
		}

		// Token: 0x04019F0C RID: 106252
		private Stream source;

		// Token: 0x04019F0D RID: 106253
		private long offset;
	}
}
