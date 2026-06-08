using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DFA RID: 3578
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum MeetingRequestTypeType
	{
		// Token: 0x040056F4 RID: 22260
		None,
		// Token: 0x040056F5 RID: 22261
		FullUpdate,
		// Token: 0x040056F6 RID: 22262
		InformationalUpdate,
		// Token: 0x040056F7 RID: 22263
		NewMeetingRequest,
		// Token: 0x040056F8 RID: 22264
		Outdated,
		// Token: 0x040056F9 RID: 22265
		SilentUpdate,
		// Token: 0x040056FA RID: 22266
		PrincipalWantsCopy
	}
}
