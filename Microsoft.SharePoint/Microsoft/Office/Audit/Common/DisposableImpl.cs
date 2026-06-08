using System;
using System.Threading;

namespace Microsoft.Office.Audit.Common
{
	// Token: 0x02000283 RID: 643
	public struct DisposableImpl<T> where T : class, IDisposableImpl
	{
		// Token: 0x06002037 RID: 8247 RVA: 0x001D655F File Offset: 0x001D475F
		public DisposableImpl(T disposable)
		{
			this.disposeTracker = disposable.InternalGetDisposeTracker();
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06002038 RID: 8248 RVA: 0x001D6574 File Offset: 0x001D4774
		public bool IsDisposed
		{
			get
			{
				return object.ReferenceEquals(this.disposeTracker, DisposableImpl<T>.Disposed);
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06002039 RID: 8249 RVA: 0x001D6586 File Offset: 0x001D4786
		public bool IsDisposing
		{
			get
			{
				return object.ReferenceEquals(this.disposeTracker, DisposableImpl<T>.Disposing);
			}
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x001D6598 File Offset: 0x001D4798
		public void DisposeImpl(T disposable)
		{
			this.Dispose(disposable, true);
			GC.SuppressFinalize(disposable);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x001D65AD File Offset: 0x001D47AD
		public void FinalizeImpl(T disposable)
		{
			this.Dispose(disposable, false);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x001D65B7 File Offset: 0x001D47B7
		public void CheckDisposed(T disposable)
		{
			if (object.ReferenceEquals(this.disposeTracker, DisposableImpl<T>.Disposed))
			{
				throw new ObjectDisposedException(disposable.GetType().ToString());
			}
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x001D65E4 File Offset: 0x001D47E4
		private void Dispose(T disposable, bool calledFromDispose)
		{
			IDisposable disposable2 = Interlocked.Exchange<IDisposable>(ref this.disposeTracker, DisposableImpl<T>.Disposing);
			if (!object.ReferenceEquals(disposable2, DisposableImpl<T>.Disposing))
			{
				try
				{
					if (!object.ReferenceEquals(disposable2, DisposableImpl<T>.Disposed))
					{
						if (calledFromDispose && disposable2 != null)
						{
							disposable2.Dispose();
							disposable2 = null;
						}
						disposable.InternalDispose(calledFromDispose);
						disposable2 = DisposableImpl<T>.Disposed;
					}
				}
				finally
				{
					Interlocked.Exchange<IDisposable>(ref this.disposeTracker, disposable2);
				}
			}
		}

		// Token: 0x040015EB RID: 5611
		private static readonly IDisposable Disposing = new DisposableImpl<T>.FakeFlag();

		// Token: 0x040015EC RID: 5612
		private static readonly IDisposable Disposed = new DisposableImpl<T>.FakeFlag();

		// Token: 0x040015ED RID: 5613
		private IDisposable disposeTracker;

		// Token: 0x02000284 RID: 644
		private class FakeFlag : IDisposable
		{
			// Token: 0x0600203F RID: 8255 RVA: 0x001D6676 File Offset: 0x001D4876
			public void Dispose()
			{
			}
		}
	}
}
