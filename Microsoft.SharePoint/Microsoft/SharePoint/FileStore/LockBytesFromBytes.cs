using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Cobalt.Base.IO;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001137 RID: 4407
	internal class LockBytesFromBytes : ILockBytes
	{
		// Token: 0x0600B0B5 RID: 45237 RVA: 0x00470E24 File Offset: 0x0046F024
		public LockBytesFromBytes(Bytes bytes)
		{
			if (bytes == null)
			{
				throw new ArgumentException("Initializing LockBytesFromBytes with null Bytes.");
			}
			this._bytes = bytes;
		}

		// Token: 0x0600B0B6 RID: 45238 RVA: 0x00470E54 File Offset: 0x0046F054
		public unsafe int WriteAt(long offset, byte* pv, uint cb, out uint pcbWritten)
		{
			uint num = cb;
			while (num > 0U)
			{
				uint num2 = ((num < 64320U) ? num : 64320U);
				Marshal.Copy((IntPtr)((void*)pv), this._buffer, 0, (int)num2);
				this._bytes.Write(offset, this._buffer, 0, (int)num2);
				num -= num2;
				offset += (long)((ulong)num2);
				pv += num2;
			}
			pcbWritten = cb;
			return 0;
		}

		// Token: 0x0600B0B7 RID: 45239 RVA: 0x00470EB8 File Offset: 0x0046F0B8
		public unsafe int ReadAt(long offset, byte* pv, uint cb, out uint pcbRead)
		{
			uint num = cb;
			while (num > 0U)
			{
				uint num2 = ((num < 64320U) ? num : 64320U);
				int num3 = this._bytes.ReadIfPossible(offset, this._buffer, 0, (int)num2);
				if (num3 == 0)
				{
					break;
				}
				Marshal.Copy(this._buffer, 0, (IntPtr)((void*)pv), num3);
				num -= (uint)num3;
				offset += (long)num3;
				pv += num3;
			}
			pcbRead = cb - num;
			return 0;
		}

		// Token: 0x0600B0B8 RID: 45240 RVA: 0x00470F1F File Offset: 0x0046F11F
		public void Flush()
		{
			if (!(this._bytes is Atom))
			{
				this._bytes.Flush();
			}
		}

		// Token: 0x0600B0B9 RID: 45241 RVA: 0x00470F39 File Offset: 0x0046F139
		public void SetSize(long cb)
		{
			this._bytes.SetLength(cb);
		}

		// Token: 0x0600B0BA RID: 45242 RVA: 0x00470F47 File Offset: 0x0046F147
		public int LockRegion(long offset, ulong cb, LOCKTYPE lockType)
		{
			return -2147287039;
		}

		// Token: 0x0600B0BB RID: 45243 RVA: 0x00470F4E File Offset: 0x0046F14E
		public int UnlockRegion(long offset, ulong cb, LOCKTYPE lockType)
		{
			return -2147287039;
		}

		// Token: 0x0600B0BC RID: 45244 RVA: 0x00470F58 File Offset: 0x0046F158
		public void Stat(out global::System.Runtime.InteropServices.ComTypes.STATSTG statStorage, STATFLAG flags)
		{
			global::System.Runtime.InteropServices.ComTypes.STATSTG statstg = default(global::System.Runtime.InteropServices.ComTypes.STATSTG);
			statstg.cbSize = this._bytes.Length;
			statstg.pwcsName = null;
			statstg.type = 3;
			statstg.mtime.dwLowDateTime = 0;
			statstg.mtime.dwHighDateTime = 0;
			statstg.ctime.dwLowDateTime = 0;
			statstg.ctime.dwHighDateTime = 0;
			statstg.atime.dwLowDateTime = 0;
			statstg.atime.dwHighDateTime = 0;
			statstg.grfMode = 67108930;
			statstg.grfLocksSupported = 0;
			statstg.clsid = Guid.Empty;
			statstg.grfStateBits = 0;
			statstg.reserved = 0;
			statStorage = statstg;
		}

		// Token: 0x0400655D RID: 25949
		private readonly Bytes _bytes;

		// Token: 0x0400655E RID: 25950
		private readonly byte[] _buffer = new byte[64320];
	}
}
