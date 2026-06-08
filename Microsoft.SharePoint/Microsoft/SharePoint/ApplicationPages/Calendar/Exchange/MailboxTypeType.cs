using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DCF RID: 3535
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum MailboxTypeType
	{
		// Token: 0x040055E4 RID: 21988
		Mailbox,
		// Token: 0x040055E5 RID: 21989
		PublicDL,
		// Token: 0x040055E6 RID: 21990
		PrivateDL,
		// Token: 0x040055E7 RID: 21991
		Contact,
		// Token: 0x040055E8 RID: 21992
		PublicFolder
	}
}
