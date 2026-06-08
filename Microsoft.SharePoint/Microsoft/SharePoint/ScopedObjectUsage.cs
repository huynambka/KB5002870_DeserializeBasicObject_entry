using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200121F RID: 4639
	internal class ScopedObjectUsage<T> : List<T>, IDisposable
	{
		// Token: 0x0600B836 RID: 47158 RVA: 0x004AC820 File Offset: 0x004AAA20
		public ScopedObjectUsage(T value, ScopedObjectUsage<T>.UsageCloser usageCloser)
		{
			Verify.ArgumentNotNullTag(1717909300U, ULSCat.msoulscat_WSS_General, value, "instance");
			Verify.ArgumentNotNullTag(1717909301U, ULSCat.msoulscat_WSS_General, usageCloser, "usageCloser");
			this.value = value;
			this.usageCloser = usageCloser;
		}

		// Token: 0x0600B837 RID: 47159 RVA: 0x004AC870 File Offset: 0x004AAA70
		~ScopedObjectUsage()
		{
			this.Dispose(false);
		}

		// Token: 0x0600B838 RID: 47160 RVA: 0x004AC8A0 File Offset: 0x004AAAA0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600B839 RID: 47161 RVA: 0x004AC8B0 File Offset: 0x004AAAB0
		private void Dispose(bool isDisposing)
		{
			if (!this.hasBeenDisposed && isDisposing)
			{
				if (this.usageCloser != null)
				{
					this.usageCloser(this.value, this);
				}
				else
				{
					ULS.SendTraceTag(946353761U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ScopedObjectUsage instance being disposed has a null 'usageCloser' value and can't finish using the object being wrapped.", new object[] { base.Count });
				}
			}
			this.hasBeenDisposed = true;
		}

		// Token: 0x04006CFC RID: 27900
		private T value;

		// Token: 0x04006CFD RID: 27901
		private ScopedObjectUsage<T>.UsageCloser usageCloser;

		// Token: 0x04006CFE RID: 27902
		private bool hasBeenDisposed;

		// Token: 0x02001220 RID: 4640
		// (Invoke) Token: 0x0600B83B RID: 47163
		public delegate void UsageCloser(T value, ScopedObjectUsage<T> wrapper);
	}
}
