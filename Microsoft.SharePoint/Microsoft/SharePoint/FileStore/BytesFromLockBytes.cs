using System;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001138 RID: 4408
	internal class BytesFromLockBytes : Bytes
	{
		// Token: 0x0600B0BD RID: 45245 RVA: 0x00471014 File Offset: 0x0046F214
		public BytesFromLockBytes(ILockBytes lockBytes)
		{
			if (lockBytes == null)
			{
				throw new ArgumentException("Initializing BytesFromLockBytes with null ILockBytes.");
			}
			this._lockBytes = lockBytes;
		}

		// Token: 0x0600B0BE RID: 45246 RVA: 0x00471031 File Offset: 0x0046F231
		public override void Flush()
		{
			this._lockBytes.Flush();
		}

		// Token: 0x0600B0BF RID: 45247 RVA: 0x0047103E File Offset: 0x0046F23E
		public override void SetLength(long value)
		{
			this._lockBytes.SetSize(value);
		}

		// Token: 0x0600B0C0 RID: 45248 RVA: 0x0047104C File Offset: 0x0046F24C
		public unsafe override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			fixed (byte* ptr = &buffer[offset])
			{
				uint num;
				if (this._lockBytes.ReadAt((long)rangeToRead.Min, ptr, (uint)rangeToRead.Length, out num) != 0)
				{
					throw new IOException("BytesFromLockBytes failed to read.");
				}
				return (int)num;
			}
		}

		// Token: 0x0600B0C1 RID: 45249 RVA: 0x00471094 File Offset: 0x0046F294
		public unsafe override void Write(Range rangeToWrite, byte[] buffer, int offset)
		{
			fixed (byte* ptr = &buffer[offset])
			{
				uint num;
				if (this._lockBytes.WriteAt((long)rangeToWrite.Min, ptr, (uint)rangeToWrite.Length, out num) != 0)
				{
					throw new IOException("BytesFromLockBytes failed to write.");
				}
			}
		}

		// Token: 0x1700352D RID: 13613
		// (get) Token: 0x0600B0C2 RID: 45250 RVA: 0x004710D8 File Offset: 0x0046F2D8
		public override bool CanRead
		{
			get
			{
				STATSTG statstg;
				this._lockBytes.Stat(out statstg, STATFLAG.NONAME);
				return (statstg.grfMode & 1) == 0;
			}
		}

		// Token: 0x1700352E RID: 13614
		// (get) Token: 0x0600B0C3 RID: 45251 RVA: 0x00471100 File Offset: 0x0046F300
		public override bool CanWrite
		{
			get
			{
				STATSTG statstg;
				this._lockBytes.Stat(out statstg, STATFLAG.NONAME);
				return 0 == 0;
			}
		}

		// Token: 0x1700352F RID: 13615
		// (get) Token: 0x0600B0C4 RID: 45252 RVA: 0x00471120 File Offset: 0x0046F320
		public override long Length
		{
			get
			{
				STATSTG statstg;
				this._lockBytes.Stat(out statstg, STATFLAG.NONAME);
				return statstg.cbSize;
			}
		}

		// Token: 0x0600B0C5 RID: 45253 RVA: 0x00471142 File Offset: 0x0046F342
		public override void EnsureConnected()
		{
		}

		// Token: 0x0400655F RID: 25951
		private readonly ILockBytes _lockBytes;
	}
}
