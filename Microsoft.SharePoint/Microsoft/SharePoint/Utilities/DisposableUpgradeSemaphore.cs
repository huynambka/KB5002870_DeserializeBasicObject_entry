using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010EE RID: 4334
	internal class DisposableUpgradeSemaphore : IDisposable
	{
		// Token: 0x0600AE5A RID: 44634 RVA: 0x00460986 File Offset: 0x0045EB86
		public bool Enter()
		{
			if (this._disposed)
			{
				throw new InvalidOperationException("You are trying to use an upgrade semaphore that has been disposed.");
			}
			this._inSemaphore = DisposableUpgradeSemaphore.SingletonQueuedSemaphore.Instance.WaitOne(250);
			return this._inSemaphore;
		}

		// Token: 0x0600AE5B RID: 44635 RVA: 0x004609B6 File Offset: 0x0045EBB6
		public void Dispose()
		{
			if (this._disposed)
			{
				return;
			}
			if (this._inSemaphore)
			{
				DisposableUpgradeSemaphore.SingletonQueuedSemaphore.Instance.Release();
			}
			this._inSemaphore = false;
			this._disposed = true;
		}

		// Token: 0x040063EB RID: 25579
		public const int MaxAllowed = 1;

		// Token: 0x040063EC RID: 25580
		private bool _inSemaphore;

		// Token: 0x040063ED RID: 25581
		private bool _disposed;

		// Token: 0x020010EF RID: 4335
		private static class SingletonQueuedSemaphore
		{
			// Token: 0x170034B2 RID: 13490
			// (get) Token: 0x0600AE5D RID: 44637 RVA: 0x004609EC File Offset: 0x0045EBEC
			public static QueuedSemaphore Instance
			{
				get
				{
					if (DisposableUpgradeSemaphore.SingletonQueuedSemaphore._queuedSemaphore == null)
					{
						lock (DisposableUpgradeSemaphore.SingletonQueuedSemaphore._syncRoot)
						{
							if (DisposableUpgradeSemaphore.SingletonQueuedSemaphore._queuedSemaphore == null)
							{
								DisposableUpgradeSemaphore.SingletonQueuedSemaphore._queuedSemaphore = new QueuedSemaphore(0, 1);
							}
						}
					}
					return DisposableUpgradeSemaphore.SingletonQueuedSemaphore._queuedSemaphore;
				}
			}

			// Token: 0x040063EE RID: 25582
			private static volatile QueuedSemaphore _queuedSemaphore;

			// Token: 0x040063EF RID: 25583
			private static readonly object _syncRoot = new object();
		}
	}
}
