using System;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200158E RID: 5518
	public enum SPMobileMessageServiceErrorCode
	{
		// Token: 0x04008D9C RID: 36252
		Success,
		// Token: 0x04008D9D RID: 36253
		WebConnectFailure,
		// Token: 0x04008D9E RID: 36254
		WebMessageLengthLimitExceeded,
		// Token: 0x04008D9F RID: 36255
		WebNameResolutionFailure,
		// Token: 0x04008DA0 RID: 36256
		WebProtocolError,
		// Token: 0x04008DA1 RID: 36257
		WebProxyNameResolutionFailure,
		// Token: 0x04008DA2 RID: 36258
		WebReceiveFailure,
		// Token: 0x04008DA3 RID: 36259
		WebRequestProhibitedByProxy,
		// Token: 0x04008DA4 RID: 36260
		WebSecureChannelFailure,
		// Token: 0x04008DA5 RID: 36261
		WebSendFailure,
		// Token: 0x04008DA6 RID: 36262
		WebTimeout,
		// Token: 0x04008DA7 RID: 36263
		WebTrustFailure,
		// Token: 0x04008DA8 RID: 36264
		SoapVersionMismatchFault,
		// Token: 0x04008DA9 RID: 36265
		SoapMustUnderstandFault,
		// Token: 0x04008DAA RID: 36266
		SoapClientFault,
		// Token: 0x04008DAB RID: 36267
		SoapServerFault,
		// Token: 0x04008DAC RID: 36268
		UnknownError,
		// Token: 0x04008DAD RID: 36269
		InvalidResponse
	}
}
