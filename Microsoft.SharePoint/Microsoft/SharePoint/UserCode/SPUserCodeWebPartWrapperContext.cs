using System;
using System.Threading;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F60 RID: 8032
	[Serializable]
	internal class SPUserCodeWebPartWrapperContext : SPUserCodeExecutionContext
	{
		// Token: 0x06013DBE RID: 81342 RVA: 0x007B2553 File Offset: 0x007B0753
		internal SPUserCodeWebPartWrapperContext(string pageUrl, bool isAppWeb)
		{
			this._pageUrl = pageUrl;
			this._isAppWeb = isAppWeb;
			this._currentCulture = Thread.CurrentThread.CurrentCulture.LCID;
			this._currentUICulture = Thread.CurrentThread.CurrentUICulture.LCID;
		}

		// Token: 0x0400CFB9 RID: 53177
		internal string _pageUrl;

		// Token: 0x0400CFBA RID: 53178
		internal bool _isAppWeb;

		// Token: 0x0400CFBB RID: 53179
		internal int _currentCulture;

		// Token: 0x0400CFBC RID: 53180
		internal int _currentUICulture;

		// Token: 0x0400CFBD RID: 53181
		internal WorkerRequestData _workerRequestData;

		// Token: 0x0400CFBE RID: 53182
		internal SPWebPartManagerData m_webPartManagerData;

		// Token: 0x0400CFBF RID: 53183
		internal WebPartData WebPartData;
	}
}
