using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A2 RID: 5794
	public struct SPAlertHandlerParams
	{
		// Token: 0x04009401 RID: 37889
		public SPAlert a;

		// Token: 0x04009402 RID: 37890
		public Guid siteId;

		// Token: 0x04009403 RID: 37891
		public Guid webId;

		// Token: 0x04009404 RID: 37892
		public string siteUrl;

		// Token: 0x04009405 RID: 37893
		public string webUrl;

		// Token: 0x04009406 RID: 37894
		public SPAlertEventData[] eventData;

		// Token: 0x04009407 RID: 37895
		public string handlerProperties;

		// Token: 0x04009408 RID: 37896
		public string body;

		// Token: 0x04009409 RID: 37897
		public StringDictionary headers;

		// Token: 0x0400940A RID: 37898
		public int lcid;
	}
}
