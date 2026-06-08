using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x02001390 RID: 5008
	[DataContract(Name = "SPRemoteEventServiceStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.SharePoint.Test")]
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	public enum SPRemoteEventServiceStatus
	{
		// Token: 0x040081D6 RID: 33238
		[EnumMember]
		Continue,
		// Token: 0x040081D7 RID: 33239
		[EnumMember]
		CancelNoError,
		// Token: 0x040081D8 RID: 33240
		[EnumMember]
		CancelWithError,
		// Token: 0x040081D9 RID: 33241
		[Obsolete("Default list forms are committed through asynchronous XmlHttpRequests, so redirect urls specified in this way aren't followed by default.  In order to force a list form to follow a cancelation redirect url, set the list form web part's CSRRenderMode property to CSRRenderMode.ServerRender")]
		[EnumMember]
		CancelWithRedirectUrl
	}
}
