using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200121C RID: 4636
	internal class ScopedObject<T> : IDisposable
	{
		// Token: 0x17003731 RID: 14129
		// (get) Token: 0x0600B82B RID: 47147 RVA: 0x004AC6C1 File Offset: 0x004AA8C1
		public T Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0600B82C RID: 47148 RVA: 0x004AC6C9 File Offset: 0x004AA8C9
		public ScopedObject(T value, ScopedObject<T>.WrappedObjectCloser closer)
		{
			Verify.ArgumentNotNullTag(1717909299U, ULSCat.msoulscat_WSS_General, value, "value");
			this.value = value;
			this.closer = closer;
		}

		// Token: 0x0600B82D RID: 47149 RVA: 0x004AC6FC File Offset: 0x004AA8FC
		~ScopedObject()
		{
			this.Dispose(false);
		}

		// Token: 0x0600B82E RID: 47150 RVA: 0x004AC72C File Offset: 0x004AA92C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600B82F RID: 47151 RVA: 0x004AC73C File Offset: 0x004AA93C
		private void Dispose(bool isDisposing)
		{
			if (!this.hasBeenDisposed && isDisposing)
			{
				if (this.closer != null)
				{
					this.closer(this.value, this);
				}
				else
				{
					ULS.SendTraceTag(946353507U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ScopedObject instance being disposed has a null 'closer' value and can't close the object being wrapped before it too is disposed.");
				}
				IDisposable disposable = this.value as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				this.value = default(T);
			}
			this.hasBeenDisposed = true;
		}

		// Token: 0x04006CF8 RID: 27896
		private ScopedObject<T>.WrappedObjectCloser closer;

		// Token: 0x04006CF9 RID: 27897
		private T value;

		// Token: 0x04006CFA RID: 27898
		private bool hasBeenDisposed;

		// Token: 0x0200121D RID: 4637
		// (Invoke) Token: 0x0600B831 RID: 47153
		public delegate void WrappedObjectCloser(T value, ScopedObject<T> wrapper);
	}
}
