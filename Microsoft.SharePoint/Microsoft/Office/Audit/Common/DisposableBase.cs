using System;

namespace Microsoft.Office.Audit.Common
{
	// Token: 0x02000285 RID: 645
	public abstract class DisposableBase : IDisposableImpl, IDisposable
	{
		// Token: 0x06002041 RID: 8257 RVA: 0x001D6680 File Offset: 0x001D4880
		protected DisposableBase()
		{
			this.disposableImpl = new DisposableImpl<DisposableBase>(this);
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x001D6694 File Offset: 0x001D4894
		~DisposableBase()
		{
			this.disposableImpl.FinalizeImpl(this);
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x001D66C8 File Offset: 0x001D48C8
		// (set) Token: 0x06002044 RID: 8260 RVA: 0x001D66CF File Offset: 0x001D48CF
		public static Func<IDisposable> DefualtDisposeTrackerFactory { get; set; }

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06002045 RID: 8261 RVA: 0x001D66D7 File Offset: 0x001D48D7
		public bool IsDisposed
		{
			get
			{
				return this.disposableImpl.IsDisposed;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x001D66E4 File Offset: 0x001D48E4
		public bool IsDisposing
		{
			get
			{
				return this.disposableImpl.IsDisposing;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x001D66F1 File Offset: 0x001D48F1
		// (set) Token: 0x06002048 RID: 8264 RVA: 0x001D66F8 File Offset: 0x001D48F8
		internal static int ActiveCount { get; private set; }

		// Token: 0x06002049 RID: 8265 RVA: 0x001D6700 File Offset: 0x001D4900
		public void Dispose()
		{
			this.disposableImpl.DisposeImpl(this);
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x001D670E File Offset: 0x001D490E
		IDisposable IDisposableImpl.InternalGetDisposeTracker()
		{
			return this.InternalGetDisposeTracker();
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x001D6716 File Offset: 0x001D4916
		void IDisposableImpl.InternalDispose(bool calledFromDispose)
		{
			this.InternalDispose(calledFromDispose);
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x001D671F File Offset: 0x001D491F
		protected void CheckDisposed()
		{
			this.disposableImpl.CheckDisposed(this);
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x001D6730 File Offset: 0x001D4930
		protected virtual IDisposable InternalGetDisposeTracker()
		{
			IDisposable disposable;
			if ((disposable = this.disposeTracker) == null)
			{
				disposable = (this.disposeTracker = ((DisposableBase.DefualtDisposeTrackerFactory != null) ? DisposableBase.DefualtDisposeTrackerFactory() : null) ?? new DisposableBase.DisposeTracker());
			}
			return disposable;
		}

		// Token: 0x0600204E RID: 8270
		protected abstract void InternalDispose(bool calledFromDispose);

		// Token: 0x040015EE RID: 5614
		private DisposableImpl<DisposableBase> disposableImpl;

		// Token: 0x040015EF RID: 5615
		private IDisposable disposeTracker;

		// Token: 0x02000286 RID: 646
		private class DisposeTracker : IDisposable
		{
			// Token: 0x0600204F RID: 8271 RVA: 0x001D676D File Offset: 0x001D496D
			public DisposeTracker()
			{
				DisposableBase.ActiveCount++;
			}

			// Token: 0x06002050 RID: 8272 RVA: 0x001D6781 File Offset: 0x001D4981
			public void Dispose()
			{
				DisposableBase.ActiveCount--;
			}
		}
	}
}
