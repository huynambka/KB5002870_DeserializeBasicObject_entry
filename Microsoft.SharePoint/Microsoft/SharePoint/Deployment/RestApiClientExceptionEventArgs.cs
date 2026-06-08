using System;
using System.Net;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017C2 RID: 6082
	internal class RestApiClientExceptionEventArgs : EventArgs
	{
		// Token: 0x0600FCC3 RID: 64707 RVA: 0x0063801C File Offset: 0x0063621C
		public RestApiClientExceptionEventArgs(Exception exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			this.Exception = exception;
			WebException ex = exception as WebException;
			if (ex != null)
			{
				HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
			}
		}

		// Token: 0x17004DAB RID: 19883
		// (get) Token: 0x0600FCC4 RID: 64708 RVA: 0x0063805C File Offset: 0x0063625C
		// (set) Token: 0x0600FCC5 RID: 64709 RVA: 0x00638064 File Offset: 0x00636264
		public Exception Exception { get; set; }
	}
}
