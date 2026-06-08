using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001742 RID: 5954
	internal interface ISPWebRequestSendResponseHandler
	{
		// Token: 0x0600F676 RID: 63094
		void PostProcessResponse(object taskContext, SPWebRequestSendResult taskResult);
	}
}
