using System;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200113A RID: 4410
	internal class CopyOnWriteLockBytes : ILockBytes
	{
		// Token: 0x0600B0C8 RID: 45256 RVA: 0x00471192 File Offset: 0x0046F392
		public CopyOnWriteLockBytes(ILockBytes lockBytes, bool copyOnWrite = true)
		{
			this._underlyingLockBytes = lockBytes;
			this._needCopyOnWrite = copyOnWrite;
		}

		// Token: 0x0600B0C9 RID: 45257 RVA: 0x004711A8 File Offset: 0x0046F3A8
		public unsafe int ReadAt(long offset, byte* pv, uint cb, out uint pcbRead)
		{
			return this._underlyingLockBytes.ReadAt(offset, pv, cb, out pcbRead);
		}

		// Token: 0x0600B0CA RID: 45258 RVA: 0x004711BA File Offset: 0x0046F3BA
		public unsafe int WriteAt(long offset, byte* pv, uint cb, out uint pcbWritten)
		{
			this.EnsureCopiedOnWrite();
			return this._underlyingLockBytes.WriteAt(offset, pv, cb, out pcbWritten);
		}

		// Token: 0x0600B0CB RID: 45259 RVA: 0x004711D2 File Offset: 0x0046F3D2
		public void Flush()
		{
			this.EnsureCopiedOnWrite();
			this._underlyingLockBytes.Flush();
		}

		// Token: 0x0600B0CC RID: 45260 RVA: 0x004711E5 File Offset: 0x0046F3E5
		public void SetSize(long cb)
		{
			this.EnsureCopiedOnWrite();
			this._underlyingLockBytes.SetSize(cb);
		}

		// Token: 0x0600B0CD RID: 45261 RVA: 0x004711F9 File Offset: 0x0046F3F9
		public int LockRegion(long offset, ulong cb, LOCKTYPE lockType)
		{
			this.EnsureCopiedOnWrite();
			return this._underlyingLockBytes.LockRegion(offset, cb, lockType);
		}

		// Token: 0x0600B0CE RID: 45262 RVA: 0x0047120F File Offset: 0x0046F40F
		public int UnlockRegion(long offset, ulong cb, LOCKTYPE lockType)
		{
			this.EnsureCopiedOnWrite();
			return this._underlyingLockBytes.UnlockRegion(offset, cb, lockType);
		}

		// Token: 0x0600B0CF RID: 45263 RVA: 0x00471225 File Offset: 0x0046F425
		public void Stat(out STATSTG pstatstg, STATFLAG statFlag)
		{
			this._underlyingLockBytes.Stat(out pstatstg, statFlag);
		}

		// Token: 0x0600B0D0 RID: 45264 RVA: 0x00471234 File Offset: 0x0046F434
		private void EnsureCopiedOnWrite()
		{
			if (!this._needCopyOnWrite)
			{
				return;
			}
			ILockBytes lockBytes = SPStreamUtils.CreateEmptyLockBytes(this._underlyingLockBytes.GetLength());
			SPStreamUtils.CopyLockBytes(this._underlyingLockBytes, lockBytes);
			this._underlyingLockBytes = lockBytes;
			this._needCopyOnWrite = true;
		}

		// Token: 0x04006561 RID: 25953
		private ILockBytes _underlyingLockBytes;

		// Token: 0x04006562 RID: 25954
		private bool _needCopyOnWrite;
	}
}
