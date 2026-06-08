using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200135E RID: 4958
	[SubsetCallableType]
	public enum SPEventReceiverStatus
	{
		// Token: 0x04007FDF RID: 32735
		Continue,
		// Token: 0x04007FE0 RID: 32736
		CancelNoError,
		// Token: 0x04007FE1 RID: 32737
		CancelWithError,
		// Token: 0x04007FE2 RID: 32738
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("Default list forms are committed through asynchronous XmlHttpRequests, so redirect urls specified in this way aren't followed by default.  In order to force a list form to follow a cancelation redirect url, set the list form web part's CSRRenderMode property to CSRRenderMode.ServerRender")]
		CancelWithRedirectUrl
	}
}
