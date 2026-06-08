using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint
{
	// Token: 0x020026F6 RID: 9974
	internal class SeekableBinaryReader : IDisposable
	{
		// Token: 0x0601802D RID: 98349 RVA: 0x00915E6C File Offset: 0x0091406C
		internal SeekableBinaryReader(Stream stream, Encoding encoding)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			if (!stream.CanSeek)
			{
				throw new ArgumentException("stream must support Seek");
			}
			bool flag = true;
			this.binaryReader = new BinaryReader(stream, encoding, flag);
			this.initialPositionOffset = stream.Position;
			this.bytesRead = 0L;
			this.stream = stream;
			this.encoding = encoding;
		}

		// Token: 0x170073F7 RID: 29687
		// (get) Token: 0x0601802E RID: 98350 RVA: 0x00915EE0 File Offset: 0x009140E0
		// (set) Token: 0x0601802F RID: 98351 RVA: 0x00915EEF File Offset: 0x009140EF
		internal long Position
		{
			get
			{
				return this.initialPositionOffset + this.bytesRead;
			}
			set
			{
				this.Seek(value);
			}
		}

		// Token: 0x170073F8 RID: 29688
		// (get) Token: 0x06018030 RID: 98352 RVA: 0x00915EF8 File Offset: 0x009140F8
		internal bool StreamPositionEqualsLength
		{
			get
			{
				return this.stream.Length == this.stream.Position;
			}
		}

		// Token: 0x06018031 RID: 98353 RVA: 0x00915F12 File Offset: 0x00914112
		void IDisposable.Dispose()
		{
			this.binaryReader.Dispose();
		}

		// Token: 0x06018032 RID: 98354 RVA: 0x00915F20 File Offset: 0x00914120
		internal byte[] ReadBytes(int count)
		{
			byte[] array = this.binaryReader.ReadBytes(count);
			this.bytesRead += (long)count;
			return array;
		}

		// Token: 0x06018033 RID: 98355 RVA: 0x00915F4A File Offset: 0x0091414A
		internal byte ReadByte()
		{
			this.bytesRead += 1L;
			return this.binaryReader.ReadByte();
		}

		// Token: 0x06018034 RID: 98356 RVA: 0x00915F66 File Offset: 0x00914166
		internal bool ReadBoolean()
		{
			this.bytesRead += 1L;
			return this.binaryReader.ReadBoolean();
		}

		// Token: 0x06018035 RID: 98357 RVA: 0x00915F82 File Offset: 0x00914182
		internal short ReadInt16()
		{
			this.bytesRead += 2L;
			return this.binaryReader.ReadInt16();
		}

		// Token: 0x06018036 RID: 98358 RVA: 0x00915F9E File Offset: 0x0091419E
		internal int ReadInt32()
		{
			this.bytesRead += 4L;
			return this.binaryReader.ReadInt32();
		}

		// Token: 0x06018037 RID: 98359 RVA: 0x00915FBA File Offset: 0x009141BA
		internal long ReadInt64()
		{
			this.bytesRead += 8L;
			return this.binaryReader.ReadInt64();
		}

		// Token: 0x06018038 RID: 98360 RVA: 0x00915FD6 File Offset: 0x009141D6
		internal double ReadDouble()
		{
			this.bytesRead += 8L;
			return this.binaryReader.ReadDouble();
		}

		// Token: 0x06018039 RID: 98361 RVA: 0x00915FF4 File Offset: 0x009141F4
		internal char[] ReadChars(int count)
		{
			char[] array = this.binaryReader.ReadChars(count);
			int byteCount = this.encoding.GetEncoder().GetByteCount(array, 0, array.Length, true);
			this.bytesRead += (long)byteCount;
			return array;
		}

		// Token: 0x0601803A RID: 98362 RVA: 0x00916038 File Offset: 0x00914238
		internal string ReadString()
		{
			string text = this.binaryReader.ReadString();
			char[] array = text.ToCharArray();
			int byteCount = this.encoding.GetEncoder().GetByteCount(array, 0, array.Length, true);
			int sevenBitLengthHeaderByteCount = SeekableBinaryReader.GetSevenBitLengthHeaderByteCount(byteCount);
			this.bytesRead += (long)(byteCount + sevenBitLengthHeaderByteCount);
			return text;
		}

		// Token: 0x0601803B RID: 98363 RVA: 0x00916088 File Offset: 0x00914288
		internal decimal ReadDecimal()
		{
			this.bytesRead += 16L;
			return this.binaryReader.ReadDecimal();
		}

		// Token: 0x0601803C RID: 98364 RVA: 0x009160A8 File Offset: 0x009142A8
		private static int GetSevenBitLengthHeaderByteCount(int p)
		{
			int num = 1;
			while (p > 127)
			{
				p /= 128;
				num++;
			}
			return num;
		}

		// Token: 0x0601803D RID: 98365 RVA: 0x009160CC File Offset: 0x009142CC
		private void Seek(long position)
		{
			bool flag = true;
			this.stream.Seek(position, SeekOrigin.Begin);
			this.binaryReader.Dispose();
			this.binaryReader = new BinaryReader(this.stream, this.encoding, flag);
			this.bytesRead = position - this.initialPositionOffset;
		}

		// Token: 0x0400F4D8 RID: 62680
		private long initialPositionOffset;

		// Token: 0x0400F4D9 RID: 62681
		private BinaryReader binaryReader;

		// Token: 0x0400F4DA RID: 62682
		private long bytesRead;

		// Token: 0x0400F4DB RID: 62683
		private Stream stream;

		// Token: 0x0400F4DC RID: 62684
		private Encoding encoding;
	}
}
