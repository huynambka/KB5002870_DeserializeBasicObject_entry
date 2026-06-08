using System;
using System.IO;
using System.Text;
using System.Threading;

namespace BranchCache
{
	// Token: 0x02001FE2 RID: 8162
	internal class HashGenerator : IDisposable
	{
		// Token: 0x060141B9 RID: 82361 RVA: 0x007C82CB File Offset: 0x007C64CB
		public HashGenerator()
		{
			this._minBytesToHash = 1024L;
			this._maxHashSize = 1126400L;
		}

		// Token: 0x060141BA RID: 82362 RVA: 0x007C82EB File Offset: 0x007C64EB
		public HashGenerator(long minBytesToHash)
		{
			this._minBytesToHash = 1024L;
			this._maxHashSize = 1126400L;
			if (minBytesToHash > 256L)
			{
				this._minBytesToHash = minBytesToHash;
			}
		}

		// Token: 0x060141BB RID: 82363 RVA: 0x007C831C File Offset: 0x007C651C
		private bool FEnsurePeerDistInstance()
		{
			if (this._fActiveInstance)
			{
				return true;
			}
			if (this._fPeerDistStartupThrow)
			{
				return false;
			}
			try
			{
				if (PeerDist.Startup(1U, out this._hPeerDistInstance) == 0U)
				{
					this._fActiveInstance = true;
				}
			}
			catch (Exception)
			{
				this._fPeerDistStartupThrow = true;
			}
			return this._fActiveInstance;
		}

		// Token: 0x060141BC RID: 82364 RVA: 0x007C8374 File Offset: 0x007C6574
		private void EnsureBuffer()
		{
			if (this._readBuffer == null)
			{
				this._readBuffer = new byte[65536];
			}
		}

		// Token: 0x060141BD RID: 82365 RVA: 0x007C8390 File Offset: 0x007C6590
		public PeerDistStatus GetHashingStatus()
		{
			if (!this.FEnsurePeerDistInstance())
			{
				return PeerDistStatus.PEERDIST_STATUS_DISABLED;
			}
			PeerDistStatus peerDistStatus;
			uint status = PeerDist.GetStatus(this._hPeerDistInstance, out peerDistStatus);
			if (status == 0U && PeerDistStatus.PEERDIST_STATUS_AVAILABLE == peerDistStatus)
			{
				return peerDistStatus;
			}
			this.Dispose();
			if (status == 0U)
			{
				return peerDistStatus;
			}
			if (status == 5U)
			{
				return PeerDistStatus.PEERDIST_STATUS_UNAVAILABLE;
			}
			return PeerDistStatus.PEERDIST_STATUS_DISABLED;
		}

		// Token: 0x060141BE RID: 82366 RVA: 0x007C83D0 File Offset: 0x007C65D0
		public bool GenerateHashForData(Stream inputStream, Stream outputHashStream)
		{
			if (!this.FEnsurePeerDistInstance())
			{
				return false;
			}
			outputHashStream.SetLength(0L);
			if (inputStream.Length < this._minBytesToHash)
			{
				return false;
			}
			int managedThreadId = Thread.CurrentThread.ManagedThreadId;
			UIntPtr uintPtr = (UIntPtr)((ulong)((long)managedThreadId));
			IntPtr intPtr = (IntPtr)(-1);
			IntPtr intPtr2 = PeerDist.CreateCompletionPort(intPtr, IntPtr.Zero, uintPtr, 0U);
			if (intPtr2 == IntPtr.Zero)
			{
				return true;
			}
			UIntPtr zero = UIntPtr.Zero;
			uint num = 0U;
			try
			{
				byte[] bytes = BitConverter.GetBytes(managedThreadId);
				byte[] bytes2 = Encoding.ASCII.GetBytes("BranchCacheCID00");
				int num2 = bytes.Length;
				Array.Resize<byte>(ref bytes, num2 + bytes2.Length);
				Buffer.BlockCopy(bytes2, 0, bytes, num2, bytes2.Length);
				peerdist_publication_options_tag peerdist_publication_options_tag = new peerdist_publication_options_tag();
				peerdist_publication_options_tag.dwVersion = 1;
				this.EnsureBuffer();
				num = PeerDist.ServerPublishStream(this._hPeerDistInstance, (uint)bytes.Length, bytes, (ulong)inputStream.Length, ref peerdist_publication_options_tag, intPtr2, uintPtr, out zero);
				bool flag = true;
				if (num == 0U)
				{
					inputStream.Seek(0L, SeekOrigin.Begin);
					for (;;)
					{
						uint num3 = (uint)inputStream.Read(this._readBuffer, 0, this._readBuffer.Length);
						if (num3 == 0U)
						{
							break;
						}
						num = PeerDist.ServerPublishAddToStreamAndWaitForIoCompletion(this._hPeerDistInstance, zero, this._readBuffer, num3, intPtr2);
						if (num != 0U && num != 997U)
						{
							goto IL_012D;
						}
					}
					num = 0U;
				}
				IL_012D:
				if (num == 0U)
				{
					num = PeerDist.ServerPublishCompleteStreamAndWaitForIoCompletion(this._hPeerDistInstance, zero, intPtr2);
				}
				if (num == 0U)
				{
					UIntPtr zero2 = UIntPtr.Zero;
					num = PeerDist.ServerOpenContentInformation(this._hPeerDistInstance, (uint)bytes.Length, bytes, 0UL, 0UL, intPtr2, uintPtr, out zero2);
					if (num == 0U)
					{
						for (;;)
						{
							uint num4;
							num = PeerDist.ServerRetrieveContentInformationAndWaitForIoCompletion(this._hPeerDistInstance, zero2, this._readBuffer, (uint)this._readBuffer.Length, intPtr2, out num4);
							if (num == 4053U)
							{
								break;
							}
							if (num != 0U)
							{
								goto IL_01C4;
							}
							if (outputHashStream.Length > this._maxHashSize)
							{
								goto Block_14;
							}
							outputHashStream.Write(this._readBuffer, 0, (int)num4);
						}
						num = 0U;
						goto IL_01C4;
						Block_14:
						num = 1U;
						IL_01C4:
						if (zero2 != UIntPtr.Zero)
						{
							PeerDist.ServerCloseContentInformation(this._hPeerDistInstance, zero2);
						}
					}
				}
				if (flag)
				{
					num = PeerDist.ServerUnpublish(this._hPeerDistInstance, (uint)bytes.Length, bytes);
				}
			}
			finally
			{
				if (intPtr2 != IntPtr.Zero)
				{
					PeerDist.CloseCompletionPort(intPtr2);
				}
				if (zero != UIntPtr.Zero)
				{
					PeerDist.ServerCloseStreamHandle(this._hPeerDistInstance, zero);
				}
			}
			return num == 0U && outputHashStream.Length > 0L;
		}

		// Token: 0x060141BF RID: 82367 RVA: 0x007C8634 File Offset: 0x007C6834
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060141C0 RID: 82368 RVA: 0x007C8643 File Offset: 0x007C6843
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				if (this._fActiveInstance)
				{
					PeerDist.Shutdown(this._hPeerDistInstance);
					this._hPeerDistInstance.SetHandleAsInvalid();
					this._fActiveInstance = false;
				}
				this._disposed = true;
			}
		}

		// Token: 0x0400D29B RID: 53915
		private const uint ERROR_SUCCESS = 0U;

		// Token: 0x0400D29C RID: 53916
		private const uint ERROR_GENERICFAILURE = 1U;

		// Token: 0x0400D29D RID: 53917
		private const uint ERROR_ACCESS_DENIED = 5U;

		// Token: 0x0400D29E RID: 53918
		private const uint ERROR_IO_PENDING = 997U;

		// Token: 0x0400D29F RID: 53919
		private const uint PEERDIST_PUBLICATION_OPTIONS_VERSION_1 = 1U;

		// Token: 0x0400D2A0 RID: 53920
		private const uint PEERDIST_ERROR_NO_MORE = 4053U;

		// Token: 0x0400D2A1 RID: 53921
		private bool _disposed;

		// Token: 0x0400D2A2 RID: 53922
		private bool _fActiveInstance;

		// Token: 0x0400D2A3 RID: 53923
		private bool _fPeerDistStartupThrow;

		// Token: 0x0400D2A4 RID: 53924
		private PeerDistInstanceSafeHandle _hPeerDistInstance;

		// Token: 0x0400D2A5 RID: 53925
		private long _minBytesToHash;

		// Token: 0x0400D2A6 RID: 53926
		private long _maxHashSize;

		// Token: 0x0400D2A7 RID: 53927
		private byte[] _readBuffer;
	}
}
