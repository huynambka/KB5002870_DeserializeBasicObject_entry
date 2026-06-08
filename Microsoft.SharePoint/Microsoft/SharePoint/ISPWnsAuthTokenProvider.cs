using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200173B RID: 5947
	internal interface ISPWnsAuthTokenProvider
	{
		// Token: 0x0600F63C RID: 63036
		string GetAuthorizationToken();

		// Token: 0x0600F63D RID: 63037
		void ClearAuthorizationToken(string strToken);
	}
}
