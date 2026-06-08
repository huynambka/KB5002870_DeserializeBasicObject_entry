using System;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001139 RID: 4409
	internal class DisposableLockBytes : IDisposable
	{
		// Token: 0x0600B0C6 RID: 45254 RVA: 0x00471144 File Offset: 0x0046F344
		public DisposableLockBytes(ILockBytes lockBytes)
		{
			this._closeable = lockBytes as IClose;
			if (this._closeable == null)
			{
				ULS.SendTraceTag(21116376U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "input ILockBytes is not closeable.");
			}
		}

		// Token: 0x0600B0C7 RID: 45255 RVA: 0x00471176 File Offset: 0x0046F376
		public void Dispose()
		{
			if (this._closeable != null)
			{
				this._closeable.Close();
			}
			this._closeable = null;
		}

		// Token: 0x04006560 RID: 25952
		private IClose _closeable;
	}
}
