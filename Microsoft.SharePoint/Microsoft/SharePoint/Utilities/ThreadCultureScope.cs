using System;
using System.Globalization;
using System.Threading;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200214F RID: 8527
	internal class ThreadCultureScope : IDisposable
	{
		// Token: 0x06014DD3 RID: 85459 RVA: 0x0080A066 File Offset: 0x00808266
		public ThreadCultureScope(SPWeb web)
		{
			SPUtility.SetThreadCulture(web);
		}

		// Token: 0x06014DD4 RID: 85460 RVA: 0x0080A094 File Offset: 0x00808294
		public ThreadCultureScope(CultureInfo culture, CultureInfo uiCulture)
		{
			SPUtility.SetThreadCulture(culture, uiCulture);
		}

		// Token: 0x06014DD5 RID: 85461 RVA: 0x0080A0C3 File Offset: 0x008082C3
		public void Dispose()
		{
			if (!this.m_fDisposed)
			{
				this.m_fDisposed = true;
				SPUtility.SetThreadCulture(this.m_culture, this.m_uiCulture);
			}
		}

		// Token: 0x0400D94C RID: 55628
		private bool m_fDisposed;

		// Token: 0x0400D94D RID: 55629
		private CultureInfo m_culture = Thread.CurrentThread.CurrentCulture;

		// Token: 0x0400D94E RID: 55630
		private CultureInfo m_uiCulture = Thread.CurrentThread.CurrentUICulture;
	}
}
