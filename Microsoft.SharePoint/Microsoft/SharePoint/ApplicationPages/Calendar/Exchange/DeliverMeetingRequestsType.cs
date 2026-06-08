using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DBD RID: 3517
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum DeliverMeetingRequestsType
	{
		// Token: 0x04005544 RID: 21828
		DelegatesOnly,
		// Token: 0x04005545 RID: 21829
		DelegatesAndMe,
		// Token: 0x04005546 RID: 21830
		DelegatesAndSendInformationToMe
	}
}
